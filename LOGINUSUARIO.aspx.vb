Imports Npgsql

Public Class LOGINUSUARIO
    Inherits System.Web.UI.Page
    Public cn As String = ConfigurationManager.ConnectionStrings("Cnx").ConnectionString
    Private dap As New NpgsqlDataAdapter("select * from users", cn)
    'Private dap As New np
    Private ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub Login1_Authenticate(sender As Object, e As AuthenticateEventArgs) Handles Login1.Authenticate
        Dim fila As DataRow
        Dim nombre As String = ""
        dap.SelectCommand.CommandText = "Select * from Users where uname='" + Login1.UserName + "' and  Pwd='" + Login1.Password + "'"
        dap.Fill(ds, "dato")
        If ds.Tables("dato").Rows.Count = 0 Then

            Response.Redirect("LOGINUSUARIO.ASPX")
        End If
        For Each fila In ds.Tables("dato").Rows
            nombre = fila("uname")
        Next

        Session.Add("uname", nombre)

        Response.Redirect("Mantenedores/Principal.ASPX")
    End Sub
End Class