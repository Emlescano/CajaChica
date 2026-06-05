Imports Npgsql

Public Class MantRegistroEncargoInterno
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim c As String = Session("Uname")
        If Session("Uname") <> "ELESCANO" Then
            Dim dap As New NpgsqlDataAdapter("SELECT s.sencargointernocodigo as CODIGO,c.centrocostonombre as CENTROCOSTO, u.unidadnombre as UNIDAD,e.encargointernofecha as FECHA,tc.tipocomprobantenombre as TIPOCOMPROBANTE,
e.encargointernodocumento as Documento,e.encargointernoconcepto as DESCRIPCION,e.encargointernoruc,e.encargointernorazonsocial,e.encargointernomonto
FROM ENCARGOINTERNO E 
inner join sencargointerno S on e.encargointernocodigo=s.sencargointernocodigo
inner join centrocosto c on e.centrocostocodigo=c.centrocostocodigo
inner join unidad u on e.unidadcodigo = u.unidadcodigo
inner join tipocomprobante tc on e.tipocomprobantecodigo=tc.tipocomprobantecodigo", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVDetalleRegistroEInterno.DataSource = dtp
            Me.GVDetalleRegistroEInterno.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        Else
            Dim dap As New NpgsqlDataAdapter("SELECT s.sencargointernocodigo as CODIGO,c.centrocostonombre as CENTROCOSTO, u.unidadnombre as UNIDAD,e.encargointernofecha as FECHA,tc.tipocomprobantenombre as TIPOCOMPROBANTE,
e.encargointernodocumento as Documento,e.encargointernoconcepto as DESCRIPCION,e.encargointernoruc,e.encargointernorazonsocial,e.encargointernomonto
FROM ENCARGOINTERNO E 
inner join sencargointerno S on e.encargointernocodigo=s.sencargointernocodigo
inner join centrocosto c on e.centrocostocodigo=c.centrocostocodigo
inner join unidad u on e.unidadcodigo = u.unidadcodigo
inner join tipocomprobante tc on e.tipocomprobantecodigo=tc.tipocomprobantecodigo", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVDetalleRegistroEInterno.DataSource = dtp
            Me.GVDetalleRegistroEInterno.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        End If

        If Not Page.IsPostBack Then
            Label17.Visible = True
            Dim negocio As New SEncargoInternoNegocio
            Dim CajaChicaCodigo As String = Request.Params.Get("idc")
            'TxtCodigo.Text = CajaChicaCodigo

            Dim modelo = negocio.SENCARGOINTERNO_OBTENERNOMBRE(CajaChicaCodigo)
            If String.IsNullOrEmpty(CajaChicaCodigo) Then
                ' AGREGAR → generar nuevo código
                Dim fechainicioactividad As Date

                'Me.TxtCodigo.Text = GenerarNuevoCodigo()
                TxtFecha.Text = Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechainicioactividad)
                TxtFecha.Text = "dd/mm/yyyy"
            Else
                ' EDITAR → mantener el código existente
                Me.TxtCodigo.Text = CajaChicaCodigo
                'Me.TxtFecha.Text = modelo.SENCARGOINTERNOFechaInicio
                'BtnGrabar.Enabled = False
            End If
            Me.DDLCentroCosto.Text = modelo.CENTROCOSTOCodigo
            Me.DDLUnidad.Text = modelo.UNIDADCodigo
            'Me.TxtConcepto.Text = modelo.SENCARGOINTERNOConcepto
            'Me.TxtMonto.Text = modelo.SENCARGOINTERNOMonto


            'Me.DDLEstadoRendicion.Text = modelo.ESTADORENDICIONCodigo
            'DDL PARA CENTRO COSTO
            If c = "ELESCANO" Then
                Dim sq As String = "select CENTROCOSTOCodigo as CODIGO,CENTROCOSTONombre as NOMBRE from CENTROCOSTO where CENTROCOSTOEstado='A'"
                Dim ql As New NpgsqlDataAdapter(sq, cn)
                Dim pd As New DataTable
                ql.Fill(pd)
                Me.DDLCentroCosto.DataSource = pd
                DDLCentroCosto.DataValueField = "CODIGO"
                DDLCentroCosto.DataTextField = "NOMBRE"
                DDLCentroCosto.DataBind()
                Dim item As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
                DDLCentroCosto.Items.Insert(0, item)
            Else
                Dim sq As String = "select CENTROCOSTOCodigo as CODIGO,CENTROCOSTONombre as NOMBRE from CENTROCOSTO where CENTROCOSTOEstado='A' and usuariocodigo='" + c + "'"
                Dim ql As New NpgsqlDataAdapter(sq, cn)
                Dim pd As New DataTable
                ql.Fill(pd)
                Me.DDLCentroCosto.DataSource = pd
                DDLCentroCosto.DataValueField = "CODIGO"
                DDLCentroCosto.DataTextField = "NOMBRE"
                DDLCentroCosto.DataBind()
                Dim item As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
                DDLCentroCosto.Items.Insert(0, item)
            End If
            'DDL PARA UNIDAD
            Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD order by UnidadNombre asc"
            Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
            Dim pd1 As New DataTable
            ql1.Fill(pd1)
            Me.DDLUnidad.DataSource = pd1
            DDLUnidad.DataValueField = "CODIGO"
            DDLUnidad.DataTextField = "NOMBRE"
            DDLUnidad.DataBind()

            'DDL PARA TIPO DE COMPROBANTE
            Dim sq3 As String = "select tipocomprobantecodigo as CODIGO,tipocomprobantenombre as NOMBRE from tipocomprobante"
            Dim ql3 As New NpgsqlDataAdapter(sq3, cn)
            Dim pd3 As New DataTable
            ql3.Fill(pd3)
            Me.DDLTipoComprobante.DataSource = pd3
            DDLTipoComprobante.DataValueField = "CODIGO"
            DDLTipoComprobante.DataTextField = "NOMBRE"
            DDLTipoComprobante.DataBind()
        End If
    End Sub

    Protected Sub BtnGrabar_Click(sender As Object, e As EventArgs) Handles BtnGrabar.Click
        Try
            If TxtCodigo.Text <> "" Or TxtConcepto.Text <> "" Or TxtMonto.Text <> "" Then
                cn.Open()
                Dim Sql As String = "INSERT INTO encargointerno (encargointernocodigo,centrocostocodigo,unidadcodigo,encargointernoconcepto,encargointernomonto,encargointernofecha,encargointernodocumento,encargointernorazonsocial,encargointernoruc,tipocomprobantecodigo,encargointernoestado) 
                                    VALUES (@encargointernocodigo,@centrocostocodigo,@unidadcodigo,@encargointernoconcepto,@encargointernomonto,@encargointernofecha,@encargointernodocumento,@encargointernorazonsocial,@encargointernoruc,@tipocomprobantecodigo,'A')"
                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@encargointernocodigo", TxtCodigo.Text)
                    cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                    cmd.Parameters.AddWithValue("@unidadcodigo", DDLUnidad.SelectedValue)
                    cmd.Parameters.AddWithValue("@encargointernoconcepto", TxtConcepto.Text)
                    cmd.Parameters.AddWithValue("@encargointernomonto", Val(TxtMonto.Text))

                    Dim fechaCajaChica As Date
                    If Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechaCajaChica) Then
                        cmd.Parameters.AddWithValue("@encargointernofecha", fechaCajaChica)
                    Else
                        Throw New Exception("Formato de fecha inválido. Use dd/MM/yyyy.")
                    End If

                    'cmd.Parameters.AddWithValue("@cajachicafecha", FormatDateTime(TxtFecha.Text))
                    cmd.Parameters.AddWithValue("@encargointernodocumento", TxtRendicionDocumento.Text)
                    cmd.Parameters.AddWithValue("@encargointernorazonsocial", TxtRazonSocial.Text)
                    cmd.Parameters.AddWithValue("@encargointernoruc", TxtRuc.Text)
                    cmd.Parameters.AddWithValue("@tipocomprobantecodigo", DDLTipoComprobante.SelectedValue)
                    cmd.ExecuteNonQuery()

                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Encargo Interno registrado correctamente.');", True)
                    'MsgBox("Caja Chica registrado correctamente.")
                End Using
                cn.Close()
                'Dim negocio As New CajaChicaNegocio
                'negocio.CAJACHICA_INSERTAR(Me.TxtCodigo.Text, DDLCentroCosto.SelectedValue, DDLUnidad.SelectedValue, UCase(Me.TxtConcepto.Text), TxtMonto.Text, TxtFecha.Text, TxtResponsable.Text, DDLCategoria.SelectedValue, DDLEstadoRendicion.SelectedValue)
                'MsgBox("REGISTRO INGRESADO")
                'GuardarPDFSimple()

                Response.Redirect("RegistroEncargoInterno.ASPX")
            Else
                MsgBox("Falta Ingresar datos")
            End If
        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Ocurrió un error al registrar: " & ex.Message & "');", True)
        End Try
    End Sub

    Protected Sub DDLCentroCosto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLCentroCosto.SelectedIndexChanged
        Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD where centrocostocodigo='" + DDLCentroCosto.SelectedValue + "'"
        Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
        Dim pd1 As New DataTable
        ql1.Fill(pd1)
        Me.DDLUnidad.DataSource = pd1
        DDLUnidad.DataValueField = "CODIGO"
        DDLUnidad.DataTextField = "NOMBRE"
        DDLUnidad.DataBind()
        Dim item As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
        DDLUnidad.Items.Insert(0, item)
    End Sub
End Class