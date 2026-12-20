# VB2lazor 仕様書

## 概要

リアルタイムチャット。接続中の全画面に投稿を即時配信する。メッセージは永続化しない（画面を開いている間だけ表示）。

## 技術構成

- .NET 10 / ASP.NET Core / Blazor Web App（Interactive Server レンダーモード）
- 言語: VB.NET（Option Strict / Explicit / Infer On）
- UI は `ComponentBase` 継承クラスの `BuildRenderTree` で `RenderTreeBuilder` を使って構築。`.razor`・自前 JavaScript は使用しない
- ブラウザー⇔サーバーの通信は Blazor 標準（`blazor.web.js` + SignalR 回線）

## コンポーネント

| クラス | レンダリング | 内容 |
|---|---|---|
| `Components.App` | 静的 SSR | `<html>` 全体。`Routes` を `RenderMode.InteractiveServer` で配置。`blazor.web.js` を読み込む |
| `Components.Routes` | Interactive Server | `Router`（`AppAssembly` = 自アセンブリ）→ `RouteView` |
| `Components.Pages.ChatPage` | Interactive Server | ルート `/`。チャット画面 |

### ChatPage の挙動

- 接続状態: `RendererInfo.IsInteractive` が False（プリレンダー中）は「接続しています...」、True で「接続中」。未接続時は送信ボタンを無効化
- 入力: 名前（初期値「ゲスト」、maxlength 40）、メッセージ（maxlength 500）。`onchange` バインダーで値を保持
- 送信: フォーム `onsubmit`（preventDefault）→ `ChatRoom.TryPost`。成功時はメッセージ欄を空にしてフォーカス、失敗時はエラー文を `.form-status` に表示
- 受信: `ChatRoom.MessagePosted` を購読し、`InvokeAsync` 内でリストに追加して再描画。`Dispose` で購読解除
- 表示形式: `[yyyy-MM-dd HH:mm:ss zzz] 送信者: 本文`（本文は `AddContent` で HTML エスケープ）
- スクロール: `.timeline` を `flex-direction: column-reverse` にして常に最下部を表示

## ChatRoom（シングルトンサービス）

`TryPost(sender, message, ByRef errorMessage) As Boolean`

| 条件（前後空白除去後） | エラーメッセージ |
|---|---|
| 送信者名が空 | 送信者名を入力してください。 |
| メッセージが空 | メッセージを入力してください。 |
| 送信者名 > 40 文字 | 送信者名は40文字以内で入力してください。 |
| メッセージ > 500 文字 | メッセージは500文字以内で入力してください。 |

成功時はタイムスタンプ（サーバー現地時刻、InvariantCulture）付きの `ChatMessage`（Id は Guid）を `MessagePosted` イベントで配信する。

## ビルド・実行上の注意

- `VB2lazor.vbproj` に `RequiresAspNetWebAssets=true` が必須（`.razor` が無いと SDK が `blazor.web.js` を組み込まないため）
- `dotnet run` は `My Project/launchSettings.json` により Development 環境・`http://localhost:5187` で起動
- パイプライン: `UseAntiforgery` → `MapStaticAssets` → `MapRazorComponents(Of App).AddInteractiveServerRenderMode`

## 変更履歴

- 2026-12-15: `Qiita\VBazor`（SignalR Hub + JavaScript 版）からコピーし、フロントを VB.NET の ComponentBase / RenderTreeBuilder による Blazor Server へ書き直し。`ChatHub` を `ChatRoom` サービスに置換
