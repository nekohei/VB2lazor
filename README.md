# VB2lazor

VB.NET + ASP.NET Core + Blazor（Interactive Server）でつくる、リアルタイムチャットです。
`.razor` ファイルも自前の JavaScript も使わず、画面は `ComponentBase` を継承した VB.NET クラスの
`BuildRenderTree` で `RenderTreeBuilder` を使って組み立てています。過去ログはサーバーに保存しません。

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
- `dotnet run` は `My Project/launchSettings.json` により `Development` 環境で起動します。`launchSettings.json` を使わずに起動すると（`dotnet run --no-launch-profile` など）`Production` 環境になり、`blazor.web.js` の取得が 500 エラーになります。
  - `blazor.web.js` の実体の場所はビルド時のマニフェスト（`bin/Debug/net10.0/VB2lazor.staticwebassets.runtime.json`）に書かれており、`WebApplication.CreateBuilder` はこれを `Development` 環境でしか読み込まないためです。
  - `dotnet publish` した成果物は `wwwroot/_framework` に `blazor.web.js` がコピーされるため、`Production` でも動きます。
  - publish せずに `Production` で確認したい場合は、`Program.vb` で `builder.WebHost.UseStaticWebAssets()` を呼びます（ローカル確認用）。
- タイムラインは CSS の `flex-direction: column-reverse` で常に最新行が見えるようにしており、スクロール用の JavaScript は不要です。

## ライセンス

[MIT License](LICENSE)
