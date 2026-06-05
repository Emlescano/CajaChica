Imports Npgsql

Public Class ReposicionCajaChica
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dap As New NpgsqlDataAdapter("select * from REPOSICIONCAJACHICA", cn)
        Dim dtp As New DataTable
        dap.Fill(dtp)
        GVCamales.DataSource = dtp
        Me.GVCamales.DataBind()
    End Sub

    Protected Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        Response.Redirect("MantReposicionCajaChica.aspx")
    End Sub
End Class