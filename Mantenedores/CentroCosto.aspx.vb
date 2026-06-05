Imports Npgsql

Public Class Bancos
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Private dap As New NpgsqlDataAdapter("select * from Usrios", cn)
    Private ds As New DataSet
    Public c As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim dap As New NpgsqlDataAdapter("select * from CENTROCOSTO", cn)
        Dim dtp As New DataTable
        dap.Fill(dtp)
        GVBancos.DataSource = dtp
        Me.GVBancos.DataBind()
    End Sub
    Protected Sub BtnAgregar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnAgregar.Click
        Response.Redirect("MantCentroCosto.aspx")
    End Sub
End Class