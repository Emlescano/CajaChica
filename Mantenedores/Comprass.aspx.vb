Imports System.Configuration
Imports System.Data.SqlClient
Public Class Comprass
    Inherits System.Web.UI.Page
    Public cn As String = ConfigurationManager.ConnectionStrings("Cnx").ConnectionString
    Private dap As New SqlDataAdapter("select * from compras", cn)
    Private ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

    End Sub
End Class