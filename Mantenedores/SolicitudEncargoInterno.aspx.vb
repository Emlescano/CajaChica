Imports Npgsql

Public Class SolicitudEncargoInterno

    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("Uname") <> "ELESCANO" Then
            Dim dap As New NpgsqlDataAdapter("select 
            sei.sencargointernocodigo as Codigo,
            TO_CHAR(sei.sencargointernofechainicio, 'DD/MM/YYYY') as FECHA_INICIO,
            TO_CHAR(sei.sencargointernofechafin, 'DD/MM/YYYY') as FECHA_FIN,
            cc.centrocostonombre AS CENTRO_COSTO,
            u.unidadnombre as UNIDAD_NOMBRE,
            sei.sencargointernoconcepto AS CONCEPTO,
            sei.sencargointernomonto
            from sencargointerno sei
            inner join centrocosto cc on sei.centrocostocodigo = cc.centrocostocodigo
            inner join unidad u on sei.unidadcodigo = u.unidadcodigo
            inner join tipopersonal tp on sei.tipopersonalcodigo = tp.tipopersonalcodigo
            inner join responsable r on sei.responsablecodigo = r.responsablecodigo 
            WHERE cc.usuariocodigo='" + Session("Uname") + "' 
            order by sei.sencargointernocodigo asc", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        Else
            Dim dap As New NpgsqlDataAdapter("select 
            sei.sencargointernocodigo as Codigo,
            TO_CHAR(sei.sencargointernofechainicio, 'DD/MM/YYYY') as FECHA_INICIO,
            TO_CHAR(sei.sencargointernofechafin, 'DD/MM/YYYY') as FECHA_FIN,
            cc.centrocostonombre AS CENTRO_COSTO,
            u.unidadnombre as UNIDAD_NOMBRE,
            sei.sencargointernoconcepto AS CONCEPTO,
            sei.sencargointernomonto,
            es.estadosolicitudnombre as ESTADO
            from sencargointerno sei
            inner join centrocosto cc on sei.centrocostocodigo = cc.centrocostocodigo
            inner join unidad u on sei.unidadcodigo = u.unidadcodigo
            inner join tipopersonal tp on sei.tipopersonalcodigo = tp.tipopersonalcodigo
            inner join responsable r on sei.responsablecodigo = r.responsablecodigo
            inner join estadosolicitud es on sei.estadosolicitudcodigo=es.estadosolicitudcodigo
            order by sei.sencargointernocodigo asc;", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        End If
    End Sub

    Protected Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        Response.Redirect("MantEncargoInterno.aspx")
    End Sub
End Class