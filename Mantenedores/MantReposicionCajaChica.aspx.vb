Imports Npgsql

Public Class MantReposicionCajaChica
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim negocio As New CajaChicaNegocio
            Dim CajaChicaCodigo = Request.Params.Get("idc")
            'TxtCodigo.Text = CajaChicaCodigo
            Dim modelo = negocio.CAJACHICA_OBTENERNOMBRE(CajaChicaCodigo)
            Me.TxtCodigo.Text = CajaChicaCodigo
            'Me.TxtCodigo.Text = modelo.CAJACHICACodigo
            'Me.DDLCentroCosto.Text = modelo.CENTROCOSTOCodigo
            Me.DDLUnidad.Text = modelo.UNIDADCodigo
            Me.TxtConcepto.Text = modelo.CAJACHICAConcepto
            Me.TxtMonto.Text = modelo.CAJACHICAMonto
            Me.TxtFecha.Text = modelo.CAJACHICAFecha
            'DDL PARA CENTRO COSTO

            'DDL PARA UNIDAD
            Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD"
            Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
            Dim pd1 As New DataTable
            ql1.Fill(pd1)
            Me.DDLUnidad.DataSource = pd1
            DDLUnidad.DataValueField = "CODIGO"
            DDLUnidad.DataTextField = "NOMBRE"
            DDLUnidad.DataBind()


        End If
    End Sub

    Protected Sub BtnGrabar_Click(sender As Object, e As EventArgs) Handles BtnGrabar.Click
        Try
            'Dim fila As DataRow
            'Dim nombre As String = ""

            'dap.SelectCommand.CommandText = "select UsuariosCodigo from USUARIOS where UsuariosNombre='" + Session("UsuariosNombre") + "'"
            'dap.Fill(ds, "dato")
            'For Each fila In ds.Tables("dato").Rows
            'nombreusuario = fila("UsuariosCodigo").ToString
            'Next

            'Dim consulta = New SqlDataAdapter("select count(*) from CAMALES", cn)
            'ds.Reset()
            'consulta.Fill(ds, "CAMALES")
            'If (ds.Tables("CAMALES").Rows.Count) > 0 Then
            'c = ds.Tables("CAMALES").Rows(0)(0).ToString
            'End If
            'c = c + 1
            'LblCodigoCamal.Text = Format("CAM0" + c)


            Dim negocio As New ReposicionNegocio
            negocio.REPOSICION_INSERTAR(Me.TxtCodigo.Text, TxtConcepto.Text, TxtFecha.Text, TxtMonto.Text, DDLUnidad.SelectedValue, DDLUnidad.SelectedValue)
            MsgBox("REGISTRO INGRESADO")
            'GuardarPDFSimple()
            Response.Redirect("ReposicionCajaChica.ASPX")
        Catch ex As Exception

        End Try
    End Sub
End Class