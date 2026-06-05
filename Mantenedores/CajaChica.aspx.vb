Imports Npgsql

Public Class MantCamales
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Private dap As New NpgsqlDataAdapter("select * from Users", cn)
    'Private ds As New DataSet
    'Public c As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("Uname") <> "ELESCANO" Then
            Dim dap As New NpgsqlDataAdapter("select CAJACHICACodigo as CODIGO,CCO.CENTROCOSTONombre as CENTRO_COSTO,U.UNIDADNombre AS NOMBRE_UNIDAD,CC.CAJACHICAConcepto AS CONCEPTO,
            CC.CAJACHICAMonto AS MONTO,CC.CAJACHICAFecha as FECHA,CC.CAJACHICAResponsable as RESPONSABLE,CAT.CATEGORIANombre as NOMBRE_CATEGORIA, 
            ER.ESTADORENDICIONNombre as ESTADO_RENDICION,CC.cajachicaestado as ESTADO from CAJACHICA CC 
            INNER JOIN CENTROCOSTO CCO ON CC.CENTROCOSTOCodigo=CCO.CENTROCOSTOCodigo  
            INNER JOIN UNIDAD U on CC.UNIDADCodigo=U.UNIDADCodigo 
            INNER JOIN CATEGORIA CAT on CC.CATEGORIACodigo=CAT.CATEGORIACodigo 
            INNER JOIN ESTADORENDICION ER on CC.ESTADORENDICIONCodigo=ER.ESTADORENDICIONCodigo WHERE EXTRACT(MONTH FROM cc.cajachicafecha)=2 and CCO.usuariocodigo='" + Session("Uname") + "' order by CAJACHICACodigo asc", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        Else
            Dim dap As New NpgsqlDataAdapter("select CAJACHICACodigo as CODIGO,CCO.CENTROCOSTONombre as CENTRO_COSTO,U.UNIDADNombre AS NOMBRE_UNIDAD,CC.CAJACHICAConcepto AS CONCEPTO,
            CC.CAJACHICAMonto AS MONTO,CC.CAJACHICAFecha as FECHA,CC.CAJACHICAResponsable as RESPONSABLE,CAT.CATEGORIANombre as NOMBRE_CATEGORIA, 
            ER.ESTADORENDICIONNombre as ESTADO_RENDICION,CC.cajachicaestado as ESTADO from CAJACHICA CC 
            INNER JOIN CENTROCOSTO CCO ON CC.CENTROCOSTOCodigo=CCO.CENTROCOSTOCodigo  
            INNER JOIN UNIDAD U on CC.UNIDADCodigo=U.UNIDADCodigo 
            INNER JOIN CATEGORIA CAT on CC.CATEGORIACodigo=CAT.CATEGORIACodigo 
            INNER JOIN ESTADORENDICION ER on CC.ESTADORENDICIONCodigo=ER.ESTADORENDICIONCodigo order by CAJACHICACodigo asc", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
            'If Session("Uname") = "" Then
            'Response.Redirect("LOGINUSUARIO.aspx")
        End If

        'c = Session("Uname")


    End Sub

    Protected Sub BtnAgregar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnAgregar.Click
        Dim c As Integer
        c = GVCamales.Rows.Count
        'Response.Redirect("MantCajaChica.aspx")
        Response.Redirect("MantCajaChica.aspx")

    End Sub

    Protected Sub BtnBuscar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnBuscar.Click
        If Session("Uname") <> "ELESCANO" Then
            Dim dap As New NpgsqlDataAdapter("SELECT cc.cajachicacodigo AS Codigo, cco.centrocostonombre, u.unidadnombre, cc.cajachicaconcepto AS CONCEPTO,cc.cajachicamonto as MONTO, cc.cajachicafecha as FECHA, 
            cc.cajachicaresponsable as RESPONSABLE, cc.cajachicaestado as ESTADO, cc.cajachicarendiciondocumento, cc.cajachicarazonsocial 
            From cajachica cc 
            inner join centrocosto cco on cc.centrocostocodigo=cco.centrocostocodigo
            inner join unidad u on cc.unidadcodigo=u.unidadcodigo
            where cco.usuariocodigo='" + Session("Uname") + "' and cc.cajachicaresponsable ILIKE '%" + TxtNombreCamal.Text + "%' OR cc.cajachicarendiciondocumento ILIKE '%" + TxtNombreCamal.Text + "%' OR u.unidadnombre ILIKE '%" + TxtNombreCamal.Text + "%'", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
        Else
            Dim dap As New NpgsqlDataAdapter("SELECT cajachicacodigo AS Codigo, centrocostocodigo, unidadcodigo, cajachicaconcepto," &
            "cajachicamonto, cajachicafecha as FECHA, cajachicaresponsable, categoriacodigo," &
            "estadorendicioncodigo as ESTADO, cajachicaestado, tipofinanciamientocodigo," &
            "financiamientocodigo, cajachicarendiciondocumento, cajachicarazonsocial From cajachica where cajachicaresponsable ILIKE '%' || '" + TxtNombreCamal.Text + "' || '%' ", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
        End If
    End Sub

    Protected Sub GVCamales_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVCamales.SelectedIndexChanged

    End Sub
    Protected Sub GVCamales_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GVCamales.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim fechaRegistro As DateTime = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "FECHA"))
            Dim estado As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESTADO"))
            Dim antiguedad As Integer
            antiguedad = Day(Now) - Day(fechaRegistro)
            If antiguedad >= 2 And estado = "SIN RENDIR" Then
                e.Row.BackColor = Drawing.Color.Red
                e.Row.ForeColor = Drawing.Color.White
            End If

        End If
    End Sub
End Class