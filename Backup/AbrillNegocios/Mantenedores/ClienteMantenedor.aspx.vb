Public Class ClienteMantenedor
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ButtoLimpiar_Click(sender As Object, e As EventArgs) Handles ButtoLimpiar.Click
        TextDNI.Text = ""
        TextAPaterno.Text = ""
        TextAMaterno.Text = ""
        TextNombres.Text = ""
        Textdireccion.Text = ""
        TextFijo.Text = ""
        TextFNaci.Text = ""
        TextDepa.Text = ""
        TextProv.Text = ""
        TextDistr.Text = ""
        TextCorreo.Text = ""
    End Sub

    Protected Sub ButtoRregresar_Click(sender As Object, e As EventArgs) Handles ButtoRregresar.Click
        Response.Redirect("Clientes.aspx")
    End Sub
End Class