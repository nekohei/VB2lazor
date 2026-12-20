# VB2lazor

VB.NET + ASP.NET Core + Blazor（Interactive Server）でつくる、リアルタイムチャットです。
`.razor` ファイルも自前の JavaScript も使わず、画面は `ComponentBase` を継承した VB.NET クラスの
`BuildRenderTree` で `RenderTreeBuilder` を使って組み立てています。メッセージはサーバーに保存しません。

## 構成

| ファイル | 役割 |
|---|---|
| `Components/App.vb` | HTML 文書全体（静的レンダリング）。`Routes` をサーバー対話モードで配置 |
| `Components/Routes.vb` | `Router` / `RouteView` によるルーティング |
| `Components/Pages/ChatPage.vb` | チャットページ（`/`） |
| `Services/ChatRoom.vb` | 入力検証と全画面へのメッセージ配信（シングルトン） |
| `wwwroot/styles.css` | スタイル |

## 実行方法

1. .NET 10 SDK をインストールします。
2. プロジェクトのディレクトリで次を実行します。

   ```powershell
   dotnet run
   ```

3. `http://localhost:5187` をブラウザーで開きます。複数のタブで開くと、投稿が各タブにリアルタイムで反映されます。

## ポイント

- `.razor` ファイルが無いと SDK が `blazor.web.js` を組み込まないため、`VB2lazor.vbproj` で `RequiresAspNetWebAssets` を `true` にしています。
- 開発実行時は `Development` 環境（`My Project/launchSettings.json`）で起動します。`Production` 環境で `dotnet run` すると `blazor.web.js` を配信できません（publish 後は問題ありません）。
- タイムラインは CSS の `flex-direction: column-reverse` で常に最新行が見えるようにしており、スクロール用の JavaScript は不要です。

## ライセンス

[MIT License](LICENSE)
