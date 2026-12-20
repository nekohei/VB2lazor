Imports Microsoft.AspNetCore.Components
Imports Microsoft.AspNetCore.Components.Rendering
Imports Microsoft.AspNetCore.Components.Web

Namespace Components
    ''' <summary>HTML文書全体を出力するルートコンポーネント（静的にレンダリング）。</summary>
    Public Class App
        Inherits ComponentBase

        Protected Overrides Sub BuildRenderTree(builder As RenderTreeBuilder)
            builder.AddMarkupContent(0, "<!DOCTYPE html>")
            builder.OpenElement(1, "html")
            builder.AddAttribute(2, "lang", "ja")

            builder.AddMarkupContent(3,
                "<head>" &
                "<meta charset=""utf-8"">" &
                "<meta name=""viewport"" content=""width=device-width, initial-scale=1"">" &
                "<meta name=""theme-color"" content=""#f5f7fb"">" &
                "<base href=""/"">" &
                "<title>VB2lazor - リアルタイムチャット</title>" &
                "<link rel=""stylesheet"" href=""styles.css"">" &
                "</head>")

            builder.OpenElement(4, "body")

            ' ここから下をサーバー対話モード（Blazor Server）で動かす
            builder.OpenComponent(Of Routes)(5)
            builder.AddComponentRenderMode(RenderMode.InteractiveServer)
            builder.CloseComponent()

            builder.AddMarkupContent(6,
                "<div id=""blazor-error-ui"">エラーが発生しました。" &
                "<a href="""" class=""reload"">再読み込み</a></div>")

            ' Blazor フレームワーク自身のスクリプト（自前の JavaScript ではない）
            builder.AddMarkupContent(7, "<script src=""_framework/blazor.web.js""></script>")

            builder.CloseElement() ' body
            builder.CloseElement() ' html
        End Sub
    End Class
End Namespace
