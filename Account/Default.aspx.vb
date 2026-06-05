Public Class _Default1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub cmdSignOut_ServerClick(sender As Object, e As EventArgs) Handles cmdSignOut.ServerClick
        FormsAuthentication.SignOut()
        Response.Redirect("Login.aspx", True)
    End Sub
End Class