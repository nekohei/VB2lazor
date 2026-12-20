Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.DependencyInjection
Imports VB2lazor.Components
Imports VB2lazor.Services

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        builder.Services.AddRazorComponents().AddInteractiveServerComponents()
        builder.Services.AddSingleton(Of ChatRoom)()

        Dim app = builder.Build()
        app.UseAntiforgery()
        app.MapStaticAssets()
        app.MapRazorComponents(Of App)().AddInteractiveServerRenderMode()
        app.Run()
    End Sub
End Module
