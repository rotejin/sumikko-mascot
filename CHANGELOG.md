# 変更履歴 / Changelog

このプロジェクトの主な変更を記録します。
All notable changes to this project are recorded here.

## [Unreleased]

## [0.1.2] - 2026-12-03

アプリの不具合を直した版です。 / Bug fixes in the app.

### 修正

- 「動きの調整」の画面を、画面に収まる大きさで開くようにしました。1920×1080・150% 表示などでは、画面の上下（下の「閉じる」のボタンなど）がはみ出していました。
- あくびの途中で「動きを抑える」を ON にしたり、マウスの移動範囲の画面を開いたりすると、あくびの涙が消えずに残るのを直しました。
- 起動できない時（見本の画像を読み込めないなど）に、何も言わずに終わっていたのを、理由を表示するようにしました。動作中に思わぬ問題が起きた時も、知らせてから終了します。
- 前回のキャラクターを表示できずに見本へ戻した時は、通知で知らせるようにしました。キャラクターの切り替えに失敗した時は、本当の理由を出し、目と口を 2 枚に分けた画像（`eyes-closed.png`・`mouth-open.png`）の場合も案内するようにしました。
- 動きの調整を読み込めなかった時の案内に、実際のファイル名（キャラクターごとの `tuning-<フォルダ名>.txt`）を出すようにしました。
- アプリの起動中に、ソースが変わった状態で `Start.cmd` を開くと、警告がすぐに消えて読めなかったのを、画面を止めて読めるようにしました。
- 一時的に隠している間にキャラクターを切り替えると、表示した時のあいさつが出なかったのを直しました。
- ペンやタッチでキャラを動かそうとした時に、アプリが落ちることがあり得たのを防ぎました。
- 「キャラクターのフォルダを開く」は、Windows の `explorer.exe` をフルパスで起動するようにしました。
- `character.txt` の値の確かめを増やしました。数値としては読めても描けない値（袖口までの長さが 0、袖口の向きの長さが 1 でない・y が 0、肩の線が手首の線より下や画像の外、まぶたの曲線の点の数が違う・下まぶたと片方だけ、アホ毛の根元の 2 点が同じ、手と袖口の境目の点が手を回す中心と同じ、だ円の半径が 0 以下）は、黙って描画が崩れたり、起動・切り替えに失敗したりする代わりに、「読めないところ」として知らせ、見本の値を使います。
- `closedEyesImage`・`openMouthImage` に Windows で使えない文字があると、その行から後が読まれなかったのを、その行だけを問題にするようにしました。`.` と `..` も受け付けません。
- オーディオデバイス設定の「試す」を止めた時に、マイクのドライバがすぐに手放さないと、アプリを終了するまでマイクが使用中のまま残ることがあったのを、あとから手放すようにしました（一時的に隠している間も）。
- マイクが何も知らせずに音を送ってこなくなった時（機器が外れた・ドライバが止まったなど）に、口パクが止まったままになっていたのを、5 秒たったら取り直すようにしました。
- 回帰検査が、画面のロック中などでマウスの位置を読めずに落ちることがあったのを直しました。
- 「動きの細かい調整」で値を変えてすぐに画面を閉じた時や、画面を開いたままアプリを終了した時に、保存に失敗しても何も知らせなかったのを、理由を出して、もう一度保存するか尋ねるようにしました。保存しないまま閉じた変更は、次にこの画面を開いた時に保存し直します。
- 起動時に設定を読み込めなかったあと、設定の画面（動きの細かい調整など）を開いたまま「設定を読み込み直す」を選ぶと、前回のキャラクターに戻らず、表示中のキャラクターで設定を上書きしていたのを直しました。設定の画面を開いている間は、この項目を選べません。読み込み直したキャラクターを表示できなかった時は、起動時と同じように理由を知らせます。
- なでなでで、ポインターを右へ動かし始めると、左へ動かし始めた時より 1 回多く折り返さないと反応しなかったのを直しました。
- キーを離したあとも Windows が押されたままと伝えてくる時（無線のキーボードの信号が途切れた時や、ほかのソフトが離した操作を受け取ってしまった時など）に、手が小刻みに震え続け、そのキーをもう一度押すまで止まらなかったのを直しました。長押しの連打は最後に押したキーだけが続け、押したままでも 5 秒で止まります。

### English

- The motion tuning window now shrinks to fit the screen. At large display scales (for example 1920 × 1080 at 150%) its top and bottom, including the Close button, were off screen.
- The tear of a yawn no longer stays on the face when reduced motion is switched on, or the mouse range window is opened, in the middle of the yawn.
- When the app cannot start (for example the sample artwork cannot be read) it now says why instead of quietly ending, and an unexpected problem while running is reported before the app closes.
- A notification now says when the character chosen last time could not be shown and the sample is shown instead. A failed character switch gives the real reason and also mentions the split images (`eyes-closed.png` and `mouth-open.png`).
- The message about tuning that could not be read names the actual file (`tuning-<folder>.txt` for an added character).
- When `Start.cmd` is opened while the app is running and the source has changed, its window now stays open so the warning can be read.
- Switching characters while the mascot is hidden no longer skips the hello when it is shown again.
- Dragging the mascot with a pen or touch can no longer crash the app.
- "Open the character folder" starts Windows' `explorer.exe` by its full path.
- `character.txt` is checked further. Numbers that read but cannot be drawn (a forearm length of 0, a cuff direction whose length is not 1 or whose y is 0, a shoulder line not above the wrist line or outside the picture, a lid curve with the wrong number of points or without its lower lid, an ahoge root line whose two points are the same, a hand edge point on the hand's turning point, an ellipse radius of 0 or less) are now reported as problems and the built-in values used, instead of the drawing quietly breaking or the character failing to start or switch.
- A character Windows does not allow in `closedEyesImage` or `openMouthImage` no longer stops the rest of the file from being read; only that line is reported. `.` and `..` are refused too.
- Stopping a device test in the audio device window no longer leaves the microphone in use until the app quits when its driver is slow to let go; it is released later, also while the mascot is hidden.
- When a microphone silently stops delivering sound (unplugged, or its driver stopped), lip sync no longer stays stopped: the microphone is acquired again after 5 seconds.
- The regression checks no longer fail when the pointer position cannot be read (for example while the screen is locked).
- A failed save of the fine motion tuning went unnoticed when its window was closed right after a change, or when the app quit with the window open. The reason is now shown, with the choice to try again, and a change closed without being saved is saved again the next time the window opens.
- After the settings could not be read at start-up, reloading them while a settings window (such as fine motion tuning) was open kept the character on screen and saved it over the one chosen last time. The settings cannot be reloaded while a settings window is open, and a character that cannot be shown after a reload is reported with the reason, as at start-up.
- Petting that started with the pointer moving to the right needed one more turn back than petting that started to the left.
- When Windows went on reporting a key as down after it was let go (a lost wireless report, or another program taking the release), the hand kept shaking until that key was pressed again. Only the key pressed last now hammers, and it stops 5 seconds after it went down even if it is still held.

## [0.1.1] - 2026-11-18

文書だけの更新です。アプリの動作は v0.1.0 と同じです。 / Documentation-only update; the app itself is unchanged.

- おすすめのモデルを GPT-6.2 Sol（推論 high）にしました。
- 目の閉じ方・手の動き・パーツの切れ目などを、追加の指示でピンポイントに直す方法と、指示の例を足しました。
- 英語の案内は、動作を確かめた日本語の依頼文をそのまま使う形にしました（英語で返事がほしいときに足す一文つき）。
- 作者の連絡先（X: @rotejin）を、README・サポート・セキュリティポリシー・Issue の案内に足しました。
- README に、日本語名が「隅っこキャラ」であることを書き足しました。

### English

- Recommended model: GPT-6.2 Sol (reasoning effort: high).
- Added how to polish a character with pinpoint follow-up requests (how the eyes close, hand motion, seams between parts), with example requests.
- The English guide now uses the tested Japanese prompt as it is, with one line to add for replies in English.
- Added the author's contact (X: @rotejin) to the READMEs, the support and security policies and the issue chooser.
- The READMEs now explain that the Japanese name is 隅っこキャラ.

## [0.1.0] - 2026-11-18

最初の公開版です。 / First public release.

### アプリ

- Windows 用のデスクトップマスコット（WPF / .NET Framework）。キー入力に合わせてキーボードを叩き、マウス操作に合わせて手元のマウスを動かします。
- まばたき、口パク（マイク・仮想入力・PC 再生の音量）、アホ毛の揺れ。
- しぐさ: あいさつ、居眠りと起床、やりきった、なでなで、考え中、必死の汗。
- 右クリックメニューと通知領域から、キャラクターの切り替え、表示サイズ、クリック透過、オーディオデバイス、マウスの移動範囲、約 50 項目の動きの調整。
- ネットワーク通信なし。設定はフォルダ内の `bin/` にだけ保存します。
- `Start.cmd` は初回と、更新でソースが変わったときに自動でビルドします。ビルドに失敗したときは、画面を閉じずにエラーを表示します。

### キャラクター作り

- 参考画像 1 枚とプロンプト 1 つで、ChatGPT デスクトップアプリの Codex または Codex CLI にキャラクターを作ってもらう依頼文（日本語・英語）。
- パーツの参考シートと生成プロンプト、レイヤーの照合ツール、コマの書き出しツール。
- 同梱のキャラクター: 妹尾トマリ（見本）、ピンクちゃん、工事ちゃん。

### 文書と検証

- README・使い方・キャラクターの追加・開発・パーツ作りの英語版。
- 画像の利用条件（ASSETS.md）、セキュリティポリシー、サポート、開発への参加の案内、Issue と Pull Request のテンプレート。
- 回帰検査 298 項目（`verify.ps1`）と、GitHub Actions での自動検査。

### English

- A desktop mascot for Windows (WPF / .NET Framework) that types along with your keyboard and moves its mouse with yours, with blinks, volume-based lip sync, ahoge sway and gestures (hello, dozing and waking, cheering, head pats, thinking, sweating).
- Menu and notification-area settings: character switching, size, click-through, audio device, mouse range and about 50 motion tuning values. No network access; settings stay in `bin/`.
- `Start.cmd` builds on the first run and again after an update changes the source, and keeps its window open with the error if the build fails.
- A prompt (Japanese and English) that has Codex in the ChatGPT desktop app or Codex CLI make a character from one reference picture, plus reference sheets, generation prompts, a layer checker and a frame renderer.
- Bundled characters: Tomari (sample), Pink-chan and Koji-chan.
- English versions of the README and the guides; asset license, security policy, support and contributing guides, issue and pull request templates.
- 298 regression checks (`verify.ps1`) and CI on GitHub Actions.

[Unreleased]: https://github.com/rotejin/sumikko-mascot/compare/v0.1.2...HEAD
[0.1.2]: https://github.com/rotejin/sumikko-mascot/releases/tag/v0.1.2
[0.1.1]: https://github.com/rotejin/sumikko-mascot/releases/tag/v0.1.1
[0.1.0]: https://github.com/rotejin/sumikko-mascot/releases/tag/v0.1.0
