Public Class MantDeclaracionJurada
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim nombreArchivo As String = Request.QueryString("doc")
        Dim ruta As String = "D:\" & nombreArchivo

        If System.IO.File.Exists(ruta) Then
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", "inline; filename=" & nombreArchivo)
            Response.WriteFile(ruta)
            Response.End()
        Else
            Response.Write("El archivo no existe.")
        End If
    End Sub

End Class