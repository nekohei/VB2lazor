Imports System.Globalization

Namespace Services
    ''' <summary>チャットの1件のメッセージ。</summary>
    Public NotInheritable Class ChatMessage
        Public Sub New(timestamp As String, sender As String, text As String)
            Me.Id = Guid.NewGuid()
            Me.Timestamp = timestamp
            Me.Sender = sender
            Me.Text = text
        End Sub

        Public ReadOnly Property Id As Guid
        Public ReadOnly Property Timestamp As String
        Public ReadOnly Property Sender As String
        Public ReadOnly Property Text As String
    End Class

    ''' <summary>
    ''' 接続中の全画面へメッセージを配信する部屋（シングルトン）。
    ''' メッセージは保存せず、イベントで通知するだけ。
    ''' </summary>
    Public Class ChatRoom
        Public Const MaxSenderLength As Integer = 40
        Public Const MaxMessageLength As Integer = 500

        Public Event MessagePosted As Action(Of ChatMessage)

        ''' <summary>入力を検証して配信する。失敗時は errorMessage に理由を入れて False を返す。</summary>
        Public Function TryPost(sender As String, message As String, ByRef errorMessage As String) As Boolean
            Dim normalizedSender = If(sender, "").Trim()
            Dim normalizedMessage = If(message, "").Trim()

            If normalizedSender.Length = 0 Then
                errorMessage = "送信者名を入力してください。"
                Return False
            End If

            If normalizedMessage.Length = 0 Then
                errorMessage = "メッセージを入力してください。"
                Return False
            End If

            If normalizedSender.Length > MaxSenderLength Then
                errorMessage = $"送信者名は{MaxSenderLength}文字以内で入力してください。"
                Return False
            End If

            If normalizedMessage.Length > MaxMessageLength Then
                errorMessage = $"メッセージは{MaxMessageLength}文字以内で入力してください。"
                Return False
            End If

            Dim timestamp = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture)
            RaiseEvent MessagePosted(New ChatMessage(timestamp, normalizedSender, normalizedMessage))
            errorMessage = Nothing
            Return True
        End Function
    End Class
End Namespace
