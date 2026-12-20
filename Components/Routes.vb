Imports Microsoft.AspNetCore.Components
Imports Microsoft.AspNetCore.Components.Rendering
Imports Microsoft.AspNetCore.Components.Routing

Namespace Components
    ''' <summary>URL に対応するページ（Route 属性付きコンポーネント）を表示する。</summary>
    Public Class Routes
        Inherits ComponentBase

        Protected Overrides Sub BuildRenderTree(builder As RenderTreeBuilder)
            builder.OpenComponent(Of Router)(0)
            builder.AddComponentParameter(1, NameOf(Router.AppAssembly), GetType(Routes).Assembly)
            builder.AddComponentParameter(2, NameOf(Router.Found), New RenderFragment(Of RouteData)(AddressOf RenderFound))
            builder.CloseComponent()
        End Sub

        Private Function RenderFound(routeData As RouteData) As RenderFragment
            Return Sub(builder As RenderTreeBuilder)
                       builder.OpenComponent(Of RouteView)(0)
                       builder.AddComponentParameter(1, NameOf(RouteView.RouteData), routeData)
                       builder.CloseComponent()
                   End Sub
        End Function
    End Class
End Namespace
