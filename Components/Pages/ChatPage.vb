Imports Microsoft.AspNetCore.Components
Imports Microsoft.AspNetCore.Components.Rendering
Imports Microsoft.AspNetCore.Components.Web
Imports VB2lazor.Services

Namespace Components.Pages
    ''' <summary>チャットページ。JavaScript を書かず、RenderTreeBuilder で画面を組み立てる。</summary>
    <Route("/")>
    Public Class ChatPage
        Inherits ComponentBase
        Implements IDisposable

        <Inject>
        Private Property Room As ChatRoom

        Private ReadOnly _messages As New List(Of ChatMessage)()
        Private _sender As String = "ゲスト"
        Private _message As String = ""
        Private _status As String = ""
        Private _messageInput As ElementReference

        Protected Overrides Sub OnInitialized()
            AddHandler Room.MessagePosted, AddressOf OnMessagePosted
        End Sub

        ' 他の画面（回線）から呼ばれるので、InvokeAsync でこの画面の同期コンテキストに戻す
        Private Sub OnMessagePosted(message As ChatMessage)
            InvokeAsync(Sub()
                            _messages.Add(message)
                            StateHasChanged()
                        End Sub)
        End Sub

        Private Async Function SendAsync() As Task
            _status = ""

            Dim errorMessage As String = Nothing
            If Not Room.TryPost(_sender, _message, errorMessage) Then
                _status = errorMessage
                Return
            End If

            _message = ""
            Await _messageInput.FocusAsync()
        End Function

        Protected Overrides Sub BuildRenderTree(builder As RenderTreeBuilder)
            ' プリレンダー中は False、サーバーとつながると True
            Dim connected = RendererInfo.IsInteractive

            builder.OpenElement(0, "main")
            builder.AddAttribute(1, "class", "page")

            '--- ヘッダー
            builder.OpenElement(2, "header")
            builder.AddAttribute(3, "class", "page-header")
            builder.AddMarkupContent(4,
                "<a class=""brand"" href=""/"" aria-label=""VB2lazor ホーム"">" &
                "<span class=""brand-mark"">V</span><span>VB2lazor</span></a>")
            builder.OpenElement(5, "span")
            builder.AddAttribute(6, "class", "connection")
            builder.OpenElement(7, "span")
            builder.AddAttribute(8, "class", If(connected, "indicator is-connected", "indicator"))
            builder.CloseElement()
            builder.OpenElement(9, "span")
            builder.AddContent(10, If(connected, "接続中", "接続しています..."))
            builder.CloseElement()
            builder.CloseElement() ' .connection
            builder.CloseElement() ' header

            builder.AddMarkupContent(11,
                "<section class=""intro"" aria-labelledby=""page-title"">" &
                "<p class=""eyebrow"">VB.NET × ASP.NET Core × Blazor</p>" &
                "<h1 id=""page-title"">リアルタイムチャット</h1></section>")

            '--- チャット
            builder.OpenElement(12, "section")
            builder.AddAttribute(13, "class", "chat-card")
            builder.AddAttribute(14, "aria-label", "チャット")

            builder.AddMarkupContent(15,
                "<div class=""timeline-heading""><div><h2>タイムライン</h2>" &
                "<p>この画面を開いている間だけ表示されます</p></div>" &
                "<span class=""live-badge""><span></span> LIVE</span></div>")

            ' column-reverse のおかげで、JavaScript なしでも常に最新行までスクロールされる
            builder.OpenElement(16, "div")
            builder.AddAttribute(17, "class", "timeline")
            builder.AddAttribute(18, "role", "log")
            builder.AddAttribute(19, "aria-live", "polite")
            builder.AddAttribute(20, "aria-label", "タイムラインのメッセージ")
            builder.OpenElement(21, "div")
            builder.AddAttribute(22, "class", "timeline-inner")

            If _messages.Count = 0 Then
                builder.AddMarkupContent(23,
                    "<p class=""timeline-empty"">まだメッセージはありません。最初のひとことを送ってみましょう！</p>")
            Else
                For Each item In _messages
                    builder.OpenElement(24, "p")
                    builder.SetKey(item.Id)
                    builder.AddAttribute(25, "class", "message")
                    builder.OpenElement(26, "span")
                    builder.AddAttribute(27, "class", "message-time")
                    builder.AddContent(28, $"[{item.Timestamp}]")
                    builder.CloseElement()
                    builder.OpenElement(29, "span")
                    builder.AddAttribute(30, "class", "message-sender")
                    builder.AddContent(31, $"{item.Sender}:")
                    builder.CloseElement()
                    builder.OpenElement(32, "span")
                    builder.AddAttribute(33, "class", "message-text")
                    builder.AddContent(34, item.Text) ' AddContent は自動で HTML エスケープされる
                    builder.CloseElement()
                    builder.CloseElement() ' p
                Next
            End If

            builder.CloseElement() ' .timeline-inner
            builder.CloseElement() ' .timeline

            builder.AddMarkupContent(35, "<p class=""footnote"">メッセージは保存されません。ページを閉じると消えます。</p>")

            '--- 入力フォーム
            builder.OpenElement(36, "form")
            builder.AddAttribute(37, "class", "composer")
            builder.AddAttribute(38, "onsubmit", EventCallback.Factory.Create(Me, New Func(Of Task)(AddressOf SendAsync)))
            builder.AddEventPreventDefaultAttribute(39, "onsubmit", True)

            builder.OpenElement(40, "div")
            builder.AddAttribute(41, "class", "field-row")

            ' 名前（@bind 相当: value + onchange バインダー）
            builder.OpenElement(42, "label")
            builder.AddAttribute(43, "class", "field sender-field")
            builder.AddMarkupContent(44, "<span>あなたの名前</span>")
            builder.OpenElement(45, "input")
            builder.AddAttribute(46, "type", "text")
            builder.AddAttribute(47, "maxlength", ChatRoom.MaxSenderLength)
            builder.AddAttribute(48, "autocomplete", "nickname")
            builder.AddAttribute(49, "required", True)
            builder.AddAttribute(50, "value", _sender)
            builder.AddAttribute(51, "onchange", EventCallback.Factory.CreateBinder(Me, Sub(value As String) _sender = value, _sender))
            builder.SetUpdatesAttributeName("value")
            builder.CloseElement() ' input
            builder.CloseElement() ' label

            ' メッセージ
            builder.OpenElement(52, "label")
            builder.AddAttribute(53, "class", "field message-field")
            builder.AddMarkupContent(54, "<span>メッセージ</span>")
            builder.OpenElement(55, "input")
            builder.AddAttribute(56, "type", "text")
            builder.AddAttribute(57, "maxlength", ChatRoom.MaxMessageLength)
            builder.AddAttribute(58, "placeholder", "メッセージを入力...")
            builder.AddAttribute(59, "autocomplete", "off")
            builder.AddAttribute(60, "required", True)
            builder.AddAttribute(61, "value", _message)
            builder.AddAttribute(62, "onchange", EventCallback.Factory.CreateBinder(Me, Sub(value As String) _message = value, _message))
            builder.SetUpdatesAttributeName("value")
            builder.AddElementReferenceCapture(63, Sub(reference) _messageInput = reference)
            builder.CloseElement() ' input
            builder.CloseElement() ' label

            builder.OpenElement(64, "button")
            builder.AddAttribute(65, "type", "submit")
            builder.AddAttribute(66, "disabled", Not connected)
            builder.AddMarkupContent(67, "送信する <span aria-hidden=""true"">→</span>")
            builder.CloseElement() ' button

            builder.CloseElement() ' .field-row

            builder.OpenElement(68, "p")
            builder.AddAttribute(69, "class", "form-status")
            builder.AddAttribute(70, "role", "status")
            builder.AddAttribute(71, "aria-live", "polite")
            builder.AddContent(72, _status)
            builder.CloseElement() ' p

            builder.CloseElement() ' form
            builder.CloseElement() ' section
            builder.CloseElement() ' main
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            RemoveHandler Room.MessagePosted, AddressOf OnMessagePosted
        End Sub
    End Class
End Namespace
