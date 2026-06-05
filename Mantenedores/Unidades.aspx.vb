Imports Npgsql
Public Class MantGranja
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Private dap As New SqlDataAdapter("select * from Usuarios", cn)
    'Private ds As New DataSet
    'Public c As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dap As New NpgsqlDataAdapter("SELECT U.UnidadCodigo as CODIGO,U.UnidadNOmbre as NOMBRE,U.UnidadMonto AS MONTO,CC.CENTROCOSTONombre FROM UNIDAD U inner join CENTROCOSTO CC on U.CENTROCOSTOCodigo=CC.CENTROCOSTOCodigo Order by CC.CENTROCOSTONombre asc, U.UNIDADNombre asc", cn)
        Dim dtp As New DataTable
        dap.Fill(dtp)
        GVGranja.DataSource = dtp
        Me.GVGranja.DataBind()
    End Sub
    Protected Sub BtnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnBuscar.Click
        'Dim MyDataAdapter As New SqlDataAdapter("SP_GranjaBusquedaRegistros", cn)
        'MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure
        'MyDataAdapter.SelectCommand.Parameters.Add(New SqlParameter("@GranjaNombre", SqlDbType.VarChar, 40))
        'MyDataAdapter.SelectCommand.Parameters("@GranjaNombre").Value = (TxtNombreGranja.Text).Trim()
        'MyDataAdapter.SelectCommand.Parameters.Add(New SqlParameter("@RowCount", SqlDbType.Int, 4))
        'MyDataAdapter.SelectCommand.Parameters("@RowCount").Direction = ParameterDirection.Output
        'MyDataAdapter.Fill(ds, "GRANJA")
        'GVGranja.DataSource = ds.Tables("GRANJA").DefaultView
        'GVGranja.DataBind()
        'MyDataAdapter.Dispose()
        'cn.Close()
    End Sub
    Protected Sub BtnAgregar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnAgregar.Click
        Response.Redirect("MantUnidades.aspx")
    End Sub

    Protected Sub GVGranja_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVGranja.SelectedIndexChanged

    End Sub
End Class