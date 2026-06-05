
Public Class Clientes
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub ButtoEviar_Click(sender As Object, e As EventArgs) Handles ButtoEviar.Click
        Response.Redirect("ClienteMantenedor.aspx")
    End Sub

    

    
End Class