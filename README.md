# ファム・スール ぴょんぴょん / FemmeSoulePyonPyon

『PUKEY GODDESS SHOT TRICK』のファム・スールをイメージした Windows 10 / 11 向け非公式デスクトップマスコット。

## 最新版をダウンロード

[Windows x64（Intel・AMD）](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases/latest/download/FemmeSoulePyonPyon-win-x64.zip) ｜ [Windows ARM64（Snapdragon など）](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases/latest/download/FemmeSoulePyonPyon-win-arm64.zip)

ZIP を展開して FemmeSoulePyonPyon.exe を起動してください。

## スタンプ一覧

[SigStick「Femme Soule」](https://www.sigstick.com/pack/L8bWkXq07kONrnt5WUyA-femme-soule)（投稿者 chudiazai）の掲載順で11枚を収録。画像の権利は各権利者に帰属します。画像の二次利用許諾は確認していません。

既定で行動ごとにGIFが切り替わります。通知領域のアイコンをダブルクリックし、「行動に合わせてGIFを自動切替」をオフにすると01番に固定できます。

| GIF | 行動 |
|---|---|
| 01 | 通常移動 |
| 02 | 休憩・ウィンドウに着地 |
| 03 | カーソルから逃げる |
| 04 | カーソルを追う |
| 05 | 巨大化・四散 |
| 06 | 集合 |
| 07 | 仲間と衝突・ドラッグ中 |
| 08 | 行進 |
| 09 | 退場 |
| 10 | 千鳥足が有効なとき、5分経過後の通常移動中に約30秒ごと |
| 11 | ボス登場・ボスの通常移動 |

通知領域の右クリックメニューで追跡、逃走、行進、集合、ボス登場をすぐに試せます。ボス登場の最初の一周は退場以外の動作より優先します。

stickers/index.html で全11枚を確認できます。別のGIFを Start.cmd にドラッグ＆ドロップすると1枚固定の .NET Framework 版を生成します。自動切替に戻すには mascot.gif を置かずに Start.cmd をダブルクリックしてください。

![01](stickers/01.gif) ![02](stickers/02.gif) ![03](stickers/03.gif) ![04](stickers/04.gif) ![05](stickers/05.gif) ![06](stickers/06.gif) ![07](stickers/07.gif) ![08](stickers/08.gif) ![09](stickers/09.gif) ![10](stickers/10.gif) ![11](stickers/11.gif)

## 起動と終了

- exe 同梱版は ZIP を展開し、FemmeSoulePyonPyon.exe をダブルクリック。インストール不要。署名なし。
- GitHub のソース版では、Start.cmd を実行します。.NET Framework 4.x 付属の C# コンパイラで画像を埋め込みます。差し替える場合はアプリ終了後に再ビルドしてください。
- 通知領域の ∧ にあるアプリのアイコンを右クリック →「今すぐ終了」。ダブルクリックで設定が開きます。
- 再起動で最初から。自動起動・ネットワーク通信なし。設定は %LOCALAPPDATA% 下の FemmeSoulePyonPyon/options.xml に保存。終了してこのファイルを消すと初期状態になります。

## 遊び方

起動直後から各キャラの大きさに応じて間隔を保ちます。集合時とマウス追跡時は1体ごとに別の位置を目指し、行進時に横幅が足りなければ複数列に並びます。15分後の衝突演出をオフにしても間隔の調整は続きます。画面が狭い場合や大きな個体が多い場合は一部重なることがあります。


最初は1体。標準では5分間隔で1体追加、上限12体。角の近くで跳ねたときは1/8で分裂します。分裂や手動追加も上限に含みます。金色は誕生時1%。ときどき6秒間巨大化し、時間とともに千鳥足になります。

| 経過 | 自動演出 |
|---|---|
| 15分 | 仲間と衝突 |
| 30分 | ときどきカーソルを追い、その後逃げる |
| 45分 | 行進、集合、四散 |
| 60分 | 先頭がボスに変身 |
| 65分 | 整列して右へ退場し、約8秒後に終了 |

「早送り」は1秒で1分進み、短い演出を見やすく調整します。終了も早まります。「最初から」で通常速度に戻ります。メニューから一時停止、個体数の増減、演出の手動再生もできます。

## 設定

- 増加間隔 1〜60分、上限 1〜32体、サイズ 64〜256px、速度 25〜250%、不透明度 20〜100%。間隔を変更すると次の追加までの時間をリセットします。
- 既定はクリック透過。「つかんで投げる」を有効にすると左ドラッグで投げられます。
- 各演出を個別に切り替えられます。通知領域のアイコンをダブルクリックし、「65分で退場してアプリを自動終了」をオフにして「保存して反映」を押すと、65分を過ぎてもリセットせず動き続けます。「60分でボス登場」は独立して設定できます。初期値は両方オンです。旧版の共通設定は両方に引き継ぎます。手動終了は常に使えます。
- 通常は連続したモニター間を移動。集団行動はメイン画面に集合。作業領域の下端でときどき休みます。手前のウィンドウ上辺を下向きに通過したときは1/3で5秒ほど乗り、同じウィンドウの移動に追従します。デスクトップアイコンとは衝突しません。
- 前面ウィンドウがモニター全体を覆うと自動的に隠れて時計も停止。タスクバー自動非表示などで最大化画面も対象になる場合があります。
- 透過色は #00FF00。GIF は300コマ以内、幅×高さ×コマ数は1億以下。実行には Windows の .NET Framework 4.x が必要です。

## Windows ビルドとリリース

[Windows CI and release](https://github.com/aujs1bzd/FemmeSoulePyonPyon/actions/workflows/windows.yml) は main への push、プルリクエスト、手動実行、v で始まるタグの push で動作します。

- Intel / AMD の Windows は win-x64、Snapdragon などの Windows on Arm は win-arm64 を選択します。
- 各 Windows ランナーで .NET 10 の自己完結型 exe を生成し、実行中の CPU アーキテクチャ、5分ごとの増加、60分のボス・65分の退場、GIF、設定画面の生成を確認します。通常のアプリ起動に .NET の別途インストールは不要です。
- Actions の Artifacts から各 ZIP と SHA-256 を14日間取得できます。main の最新 push は build-実行番号、v で始まるタグの push はそのタグ名で、両方のテストとハッシュ検証の成功後に [Releases](https://github.com/aujs1bzd/FemmeSoulePyonPyon/releases) に配布します。PR と手動実行はテストと Artifacts のみです。署名はありません。
- Start.cmd は既存の .NET Framework 版を再生成し、同名 exe を上書きします。CPU 別のビルドを維持する場合は、別フォルダーで実行してください。

Windows と .NET 10 SDK での再現手順です。ARM64 では x64 を arm64 に置き換えてください。

```powershell
dotnet publish FemmeSoulePyonPyon.csproj -c Release -r win-x64 --self-contained true -o publish
(Start-Process .\publish\FemmeSoulePyonPyon.exe -ArgumentList '--self-test','x64' -Wait -PassThru).ExitCode
```

終了コード 0 が成功です。テストは画面にマスコットを表示せずに終了します。
