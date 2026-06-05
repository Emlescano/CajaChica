Imports System.Web.Mvc
Public Class DeclaracionJurada
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim rutaCarpeta As String = "D:\"
            Dim archivos As New List(Of Object)

            For Each archivo In System.IO.Directory.GetFiles(rutaCarpeta, "*.pdf")
                archivos.Add(New With {.Nombre = System.IO.Path.GetFileName(archivo)})
            Next

            gvArchivos.DataSource = archivos
            gvArchivos.DataBind()
        End If
    End Sub
    Protected Sub gvArchivos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Ver" Then
            Dim index As Integer = Convert.ToInt32(e.CommandArgument)
            Dim nombreArchivo As String = gvArchivos.Rows(index).Cells(0).Text
            Dim ruta As String = "D:\" & nombreArchivo
            visorPDF.Attributes("src") = "MantDeclaracionJurada.aspx?doc=" & nombreArchivo
        End If
    End Sub
    Protected Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        'VerPDF_Click()
    End Sub
    Public Sub VerPDF_Click()
        Dim ruta As String = "D:\Registro188.pdf"

        If System.IO.File.Exists(ruta) Then
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", "inline; filename=Registro189.pdf")
            Response.WriteFile(ruta)
            Response.End()
        Else
            Response.Write("El archivo no existe en la ruta especificada.")
        End If
    End Sub
End Class