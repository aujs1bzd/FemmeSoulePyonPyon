# Femme Soule Pyon Pyon

[日本語](README.md) · [Release history](RELEASES.md) · [Watch the Short](https://youtube.com/shorts/xB6dn0B5Sqs) · [Latest release](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases/latest)

**Getting any work done?** Femme Soule bounces around your Windows 11 desktop. Every five minutes another one joins her. This is an unofficial fan project inspired by [PUKEY GODDESS SHOT TRICK](https://store.steampowered.com/app/4150720/).

[![The mascots march along the taskbar and gather in the middle](docs/parade.gif)](https://youtube.com/shorts/xB6dn0B5Sqs)

## Download for Windows 11

| Processor | Latest ZIP |
| --- | --- |
| Intel or AMD | [Download x64](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases/latest/download/FemmeSoulePyonPyon-win-x64.zip) |
| Windows on Arm, including Snapdragon | [Download ARM64](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases/latest/download/FemmeSoulePyonPyon-win-arm64.zip) |

Extract the entire ZIP and run `FemmeSoulePyonPyon.exe`. The executable is unsigned and self-contained. No installer or separate .NET runtime is required.

## Your first minute

- **Try a parade.** Right-click the app icon in the notification area (look under ∧) to start a march, chase or gathering. You can also pause, add mascots or remove them.
- **Open settings.** Double-click the tray icon. Select 保存して反映 to save your changes. The Japanese labels below match the app.
- **Keep her around.** Under 時間・終了, turn off 65分で退場してアプリを自動終了 and save. The 60-minute boss event has its own switch.
- **Quit anytime.** Right-click the tray icon and select 今すぐ終了.

## What happens over time?

| Time | Default behavior |
| --- | --- |
| Start | One mascot. Another arrives every five minutes, up to 12. Corner bounces can also cause a split. |
| 15 min | Mascots can bump into each other. |
| 30 min | They sometimes chase your cursor, then run away. |
| 45 min | They march, gather and scatter. |
| 60 min | The leader becomes the boss. |
| 65 min | They line up and walk off the screen. The app closes about eight seconds later. |

Try 早送り to advance one minute per second. 最初から restarts at normal speed. The clock pauses while the tray menu is open or a foreground window covers the entire monitor.

## Make it yours

Set the interval (1–60 minutes), limit (1–32), size (64–256 px), speed (25–250%) and opacity (20–100%). Mascots ignore clicks by default. Enable つかんで投げる to drag and throw them. Under 操作・画面, toggle 起動時に通知を表示 to control the next startup notification.

The app switches between [11 animations](stickers/index.html) for movement, resting, fleeing, chasing, growing or scattering, gathering, collisions or dragging, marching, leaving, staggering and the boss. Disable 行動に合わせてGIFを自動切替 to keep the first one. Open the gallery locally from the source archive.

The app does not start with Windows or connect to the network. To reset preferences, quit and remove only `%LOCALAPPDATA%\FemmeSoulePyonPyon\options.xml`.

## Build and test

On Windows with the .NET 10 SDK, run the following in PowerShell. Replace both instances of `x64` with `arm64` on Arm. A successful test exits with code 0.

```powershell
dotnet publish FemmeSoulePyonPyon.csproj -c Release -r win-x64 --self-contained true -o publish
(Start-Process .\publish\FemmeSoulePyonPyon.exe -ArgumentList '--self-test','x64' -Wait -PassThru).ExitCode
```

[Windows CI and release](https://github.com/aujs1bzd/FemmeSoulePyonPyon/actions/workflows/windows.yml) builds and tests both architectures. See [Releases](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases) for ZIP files and SHA-256 checksums.

Main publishes the next patch after both architectures pass, starting at v1.0.0. Markdown and docs-only pushes skip publication. Push a vX.Y.Z tag for a minor or major release. Preview names v0.1.0 through v0.1.10 map to the original build-3 through build-13 tags in publication order.
