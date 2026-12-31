"""Release helpers for Windows CI. Run from the repository root."""
import base64
import datetime as dt
import json
import os
import re
import subprocess
import sys
from pathlib import Path


def run(*args, **kwargs):
    return subprocess.check_output(args, text=True, **kwargs).strip()


def semver(tag):
    if re.fullmatch(r"v(?:0|[1-9][0-9]*)(?:\.(?:0|[1-9][0-9]*)){2}", tag):
        return tuple(map(int, tag[1:].split(".")))


def choose(tags, requested, current):
    versions = {v: t for t in tags if (v := semver(t))}
    if requested:
        if not semver(requested):
            raise ValueError("Expected vMAJOR.MINOR.PATCH")
        return requested
    if current:
        return max(current, key=semver)
    if not versions:
        return "v1.0.0"
    major, minor, patch = max(versions)
    return f"v{major}.{minor}.{patch + 1}"


def plan():
    tags = run("git", "tag").splitlines()
    current = [t for t in run("git", "tag", "--points-at", "HEAD").splitlines() if semver(t)]
    requested = os.environ["GITHUB_REF_NAME"] if os.environ["GITHUB_REF_TYPE"] == "tag" else None
    tag = choose(tags, requested, current)
    with open(os.environ["GITHUB_OUTPUT"], "a") as output:
        print("tag=" + tag, file=output)
        print("version=" + tag[1:], file=output)


def releases():
    pages = json.loads(run("gh", "api", "--paginate", "--slurp", "repos/{owner}/{repo}/releases?per_page=100"))
    return [r for page in pages for r in page if not r["draft"] and r["published_at"]]


LEGACY = {f"build-{n}": f"v0.1.{n-3}" for n in range(3, 14)}


def rename_previews(rows):
    for row in rows:
        tag = row["tag_name"]
        if tag in LEGACY:
            title = f"Femme Soule Pyon Pyon {LEGACY[tag]} · Preview ({tag})"
            if row["name"] == title:
                continue
            if row["name"] != f"FemmeSoulePyonPyon · {tag}":
                print("Preserving custom title for", tag)
                continue
            run("gh", "api", "--method", "PATCH", "repos/{owner}/{repo}/releases/" + str(row["id"]),
                "-f", "name=" + title, "-f", "make_latest=false")


def history(rows, repo):
    zone = dt.timezone(dt.timedelta(hours=9))
    lines = ["# 公開履歴 / Release history", "",
             f"[最新版 / Latest](https://github.com/{repo}/releases/latest) · [日本語](README.md) · [English](README.en.md)", "",
             "公開日時の新しい順です。各バージョンから配布ファイルを開けます。  ",
             "Newest first. Select a version to see its downloads.", "",
             "| 公開日時 / Published (JST) | Version | 区分 / Channel |",
             "| --- | --- | --- |"]
    for row in sorted(rows, key=lambda r: r["published_at"], reverse=True):
        tag = row["tag_name"]
        stamp = dt.datetime.fromisoformat(row["published_at"].replace("Z", "+00:00")).astimezone(zone)
        kind = "正式版 / Stable" if semver(tag) and not row.get("prerelease") else "開発版 / Preview"
        label = f"{LEGACY[tag]} ({tag})" if tag in LEGACY else tag
        lines.append(f"| {stamp:%Y-%m-%d %H:%M:%S} | [{label}](https://github.com/{repo}/releases/tag/{tag}) | {kind} |")
    return "\n".join(lines) + "\n"


def update_history(rows, repo):
    path = "repos/{owner}/{repo}/contents/RELEASES.md"
    previous = json.loads(run("gh", "api", path + "?ref=main"))
    content = history(rows, repo).encode()
    if base64.b64decode(previous["content"]) == content:
        return
    data = {"message": "Refresh release history", "branch": "main", "sha": previous["sha"],
            "content": base64.b64encode(content).decode()}
    run("gh", "api", "--method", "PUT", path, "--input", "-", input=json.dumps(data))


def notes(tag, previous, repo, sha):
    first = tag == "v1.0.0"
    intro = ("初の正式版です。5分ごとに仲間が増え、行動に合わせて11種類のGIFが切り替わります。\n\n"
             "First stable release. A new mascot joins every five minutes, with 11 animations that change as they play."
             if first else "Windows 11 向け更新版です。変更点は下記の差分をご覧ください。\n\n"
             "Updated Windows 11 build. See the comparison below for the changes.")
    base = f"https://github.com/{repo}"
    changes = f"[変更点 / Changes since {previous}]({base}/compare/{previous}...{tag})" if previous else ""
    return f"""## ファム・スール ぴょんぴょん {tag}

{intro}

| Windows 11 | ZIP |
| --- | --- |
| Intel / AMD | [x64]({base}/releases/download/{tag}/FemmeSoulePyonPyon-win-x64.zip) |
| Windows on Arm | [ARM64]({base}/releases/download/{tag}/FemmeSoulePyonPyon-win-arm64.zip) |

ZIP を展開して `FemmeSoulePyonPyon.exe` を起動。通知領域のアイコンをダブルクリックすると設定が開きます。署名なし。  
Extract the ZIP and run `FemmeSoulePyonPyon.exe`. Double-click the tray icon for settings. The executable is unsigned.

{changes}

[使い方]({base}/blob/{sha}/README.md) · [English guide]({base}/blob/{sha}/README.en.md) · [Source]({base}/commit/{sha})
"""


def publish():
    repo, sha, tag = (os.environ[k] for k in ("GITHUB_REPOSITORY", "GITHUB_SHA", "RELEASE_TAG"))
    assert semver(tag)
    rows = releases()
    existing = next((r for r in rows if r["tag_name"] == tag), None)
    if existing:
        if run("gh", "api", f"repos/{repo}/commits/{tag}", "--jq", ".sha") != sha:
            raise RuntimeError("Version already published from another commit")
    else:
        older = [r for r in rows if semver(r["tag_name"]) and not r["prerelease"]]
        prev = max(older, key=lambda r: semver(r["tag_name"]), default={}).get("tag_name")
        explicit = os.environ["GITHUB_REF_TYPE"] == "tag"
        if not explicit:
            head = run("gh", "api", f"repos/{repo}/commits/main", "--jq", ".sha")
            if head != sha:
                run("git", "fetch", "origin", head)
            if head != sha and run("git", "diff", "--name-only", sha, head, "--", ".", ":(exclude)*.md", ":(exclude)docs/**"):
                print("Superseded by a newer build")
                return
        latest = not prev or semver(tag) > semver(prev)
        files = [f"dist/FemmeSoulePyonPyon-win-{a}.zip{s}" for a in ("x64", "arm64") for s in ("", ".sha256")]
        Path("notes.md").write_text(notes(tag, prev, repo, sha), encoding="utf-8")
        run("gh", "release", "create", tag, *files, "--title", f"Femme Soule Pyon Pyon {tag}",
            "--notes-file", "notes.md", "--latest=" + str(latest).lower(),
            *(["--verify-tag"] if explicit else ["--target", sha]))
        rows = releases()
    release = next(r for r in rows if r["tag_name"] == tag)
    names = {a["name"] for a in release["assets"] if a["state"] == "uploaded"}
    if any(p.name not in names for p in Path("dist").glob("*.zip*")):
        raise RuntimeError("Missing published assets")
    if tag == "v1.0.0":
        rename_previews(rows)
    update_history(rows, repo)


if __name__ == "__main__":
    {"plan": plan, "publish": publish}[sys.argv[1]]()
