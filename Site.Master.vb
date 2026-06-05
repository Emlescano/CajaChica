Imports System.Data.SqlClient

Public Class Site
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'Dim v = ValidateUser()
        'LblUsuario.Text = Session("UsuariosNombre")
    End Sub
    Private Function ValidateUser(ByVal UserName As String, ByVal Password As String) As Boolean
        Dim conn As SqlConnection
        Dim cmd As SqlCommand
        Dim lookupPassword As String
        lookupPassword = Nothing
        If ((UserName Is Nothing)) Then
            System.Diagnostics.Trace.WriteLine("[ValidateUser] Input validation Of userName failed")
            Return False
        End If
        If ((UserName.Length = 0) Or (UserName.Length > 15)) Then
            System.Diagnostics.Trace.WriteLine("[ValidateUser] Input validation Of userName failed")
            Return False
        End If

        If ((Password Is Nothing)) Then
            System.Diagnostics.Trace.WriteLine("[ValidateUser] Input validation Of userName failed")
            Return False
        End If
        If ((Password.Length = 0) Or (Password.Length > 25)) Then
            System.Diagnostics.Trace.WriteLine("[ValidateUser] Input validation Of userName failed")
            Return False
        End If
        Try
            conn = New SqlConnection("Server = LOCALHOST; Integrated Security=SSPI;database=CAJACHICA_UNAS")
            cmd = New SqlCommand("Select pwd from users where uname=@username", conn)
            cmd.Parameters.Add("@username", SqlDbType.VarChar, 25)
            cmd.Parameters("@username").Value = UserName
            lookupPassword = cmd.ExecuteScalar()
            cmd.Dispose()
            conn.Dispose()
        Catch ex As Exception
            System.Diagnostics.Trace.WriteLine("[ValidateUser] Exception" & ex.Message)
        End Try
        If (lookupPassword Is Nothing) Then
            Return False
        End If
        Return (String.Compare(lookupPassword, Password, False) = 0)
    End Function
    Protected Sub Menu1_MenuItemClick(sender As Object, e As MenuEventArgs)
        ' Capturar el texto y el valor del ítem seleccionado
        Dim textoSeleccionado As String = e.Item.Text
        Dim valorSeleccionado As String = e.Item.Value

        ' Ejemplo: guardar en Session para usarlo en las páginas hijas
        Session("MenuSeleccionado") = textoSeleccionado
    End Sub
End Class