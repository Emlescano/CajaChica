Imports System.IO
Imports System.Net.WebRequestMethods
'Imports Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel
Imports System.Web.UI.WebControls
Imports System.Windows.Forms
'Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports Microsoft.ReportingServices.Rendering.WordRenderer.WordOpenXmlRenderer.Parser
Imports Npgsql
Imports SaveFileDialog = Microsoft.Win32.SaveFileDialog

Public Class MantEncargoInterno
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public c As String
    Private Function GenerarNuevoCodigo() As Integer
        Dim ultimoCodigo As Integer = 0
        cn.Open()
        Dim cmd As New NpgsqlCommand("SELECT MAX(sencargointernoCodigo) FROM sencargoInterno", cn)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is DBNull.Value Then
            ultimoCodigo = 0 ' Si no hay registros, empieza desde 0
        Else
            ultimoCodigo = Convert.ToInt32(result)
        End If
        cn.Close()
        Return ultimoCodigo + 1
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        c = Session("Uname")
        If Not Page.IsPostBack Then
            Label17.Visible = True
            Dim negocio As New SEncargoInternoNegocio
            Dim CajaChicaCodigo As String = Request.Params.Get("idc")
            'TxtCodigo.Text = CajaChicaCodigo

            Dim modelo = negocio.SENCARGOINTERNO_OBTENERNOMBRE(CajaChicaCodigo)
            If String.IsNullOrEmpty(CajaChicaCodigo) Then
                ' AGREGAR → generar nuevo código
                Dim fechainicioactividad As Date
                Dim fechafinactividad As Date
                Me.TxtCodigo.Text = GenerarNuevoCodigo()
                TxtFecha.Text = Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechainicioactividad)
                TxtFecha.Text = "dd/mm/yyyy"
                TxtFechaFin.Text = Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechafinactividad)
                TxtFechaFin.Text = "dd/mm/yyyy"
            Else
                ' EDITAR → mantener el código existente
                Me.TxtCodigo.Text = CajaChicaCodigo
                Me.TxtFecha.Text = modelo.SENCARGOINTERNOFechaInicio
                Me.TxtFechaFin.Text = modelo.SENCARGOINTERNOFechaFin
                BtnGrabar.Enabled = False
            End If
            Me.DDLCentroCosto.Text = modelo.CENTROCOSTOCodigo
            Me.DDLUnidad.Text = modelo.UNIDADCodigo
            Me.TxtConcepto.Text = modelo.SENCARGOINTERNOConcepto
            Me.TxtMonto.Text = modelo.SENCARGOINTERNOMonto

            Me.DDLResponsable.Text = modelo.RESPONSABLECodigo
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

            'DDL PARA EL TIPO DE PERSONAL
            Dim sq2 As String = "SELECT tipopersonalcodigo as CODIGO, tipopersonaldescripcion AS NOMBRE FROM tipopersonal"
            Dim ql2 As New NpgsqlDataAdapter(sq2, cn)
            Dim pd2 As New DataTable
            ql2.Fill(pd2)
            Me.DDLTipoPersonal.DataSource = pd2
            DDLTipoPersonal.DataValueField = "CODIGO"
            DDLTipoPersonal.DataTextField = "NOMBRE"
            DDLTipoPersonal.DataBind()

            'DDL PARA EL RESPONSABLE
            Dim sq4 As String = "SELECT responsablecodigo as CODIGO, responsablenombrecompleto as NOMBRE FROM responsable"
            Dim ql4 As New NpgsqlDataAdapter(sq4, cn)
            Dim pd4 As New DataTable
            ql4.Fill(pd4)
            Me.DDLResponsable.DataSource = pd4
            DDLResponsable.DataValueField = "CODIGO"
            DDLResponsable.DataTextField = "NOMBRE"
            DDLResponsable.DataBind()

            'DDL PARA ESTADO RENDICION
            Dim sq3 As String = "select estadosolicitudCodigo as CODIGO,estadosolicitudNombre as NOMBRE from estadosolicitud"
            Dim ql3 As New NpgsqlDataAdapter(sq3, cn)
            Dim pd3 As New DataTable
            ql3.Fill(pd3)
            Me.DDLEstadoRendicion.DataSource = pd3
            DDLEstadoRendicion.DataValueField = "CODIGO"
            DDLEstadoRendicion.DataTextField = "NOMBRE"
            DDLEstadoRendicion.DataBind()
        End If
    End Sub
    Private Sub GuardarPDFSimple()

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "PDF Files|*.pdf"
        saveDialog.FileName = "D:/Registro" + TxtCodigo.Text + ".pdf"
        Dim doc As New Document(PageSize.A4, 15, 15, 15, 15)
        Dim writer As PdfWriter = PdfWriter.GetInstance(doc, New FileStream(saveDialog.FileName, FileMode.Create))

        doc.Open()
        Dim imagen As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance("D:Emilio\06-02\Emilio_Admision\Proyectos\Simulacro_Web\SimulacroWeb\AbrillNegocios\imgen\Sin título.jpg")
        imagen.Alignment = Element.ALIGN_CENTER
        imagen.ScaleToFit(600.0F, 600.0F)
        ' Título
        doc.Add(imagen)
        Dim p As New Paragraph("FORMATO Nº 01")
        p.Alignment = Element.ALIGN_CENTER
        doc.Add(p)

        Dim p1 As New Paragraph("SOLICITO ENCARGO INTERNO")
        p1.Alignment = Element.ALIGN_CENTER
        doc.Add(p1)

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Señor(a): DIRECTOR(A) GENERAL DE ADMINISTRACIÓN"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Solicito un ENCARGO INTERNO para los siguientes gastos, por el monto de:" & TxtMonto.Text))
        doc.Add(New Paragraph(NumeroALetras(Val(TxtMonto.Text))))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Para realizar los gastos en las siguientes actividades:"))
        doc.Add(New Paragraph(TxtConcepto.Text))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Por un total de:" & TxtMonto.Text))
        doc.Add(New Paragraph(TxtMonto.Text))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("A nombre de: " & DDLResponsable.SelectedItem.Text))
        doc.Add(New Paragraph("Con cargo en la unidad operativa: " & DDLUnidad.SelectedItem.Text))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Fecha de Inicio de Actividad: " & TxtFecha.Text))
        doc.Add(New Paragraph("Fecha de fin de actividad: " & TxtFechaFin.Text))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("NOTA:"))
        'doc.Add(New Paragraph("Anexar a dicha solicitud un informe justificando el pedido, los coneptos del gasto y las condiciones a que debe sujetarse las adquisiciones y contrataciones; el mismo que será evaluado por la Unidad Dirección de Abastecimiento de acuerdo al Artículo Nº 40 de la Directiva de Teso´rería Nº 001-2007-EF/77.15, asímismo, deberá rendir cuenta documentada en el término de tres días, después de concluir la actividad materia del Encaego. Salvo cuando se trate de activisades desarrolladas en el exterior del país, en cuyo caso puede ser de hasta quince (15) días calendario, de no ser así, astorizo la retención de mis haberes, hasta la rendición de la suma solicitada."))
        Dim p2 As New Paragraph("Anexar a dicha solicitud un informe justificando el pedido, los coneptos del gasto y las condiciones a que debe sujetarse las adquisiciones y contrataciones; el mismo que será evaluado por la Unidad Dirección de Abastecimiento de acuerdo al Artículo Nº 40 de la Directiva de Teso´rería Nº 001-2007-EF/77.15, asímismo, deberá rendir cuenta documentada en el término de tres días, después de concluir la actividad materia del Encaego. Salvo cuando se trate de activisades desarrolladas en el exterior del país, en cuyo caso puede ser de hasta quince (15) días calendario, de no ser así, astorizo la retención de mis haberes, hasta la rendición de la suma solicitada.")
        p2.Alignment = Element.ALIGN_JUSTIFIED
        p2.Font.Size = 9
        doc.Add(p2)

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(Date.Now))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("________________________                 _____________________________"))
        doc.Add(New Paragraph(" Firma de Jefe Directo                     Firma del Responsable del"))
        doc.Add(New Paragraph("                                             Recojo del Efectivo"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))

        doc.NewPage()
        Dim imagen1 As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance("D:Emilio\06-02\Emilio_Admision\Proyectos\Simulacro_Web\SimulacroWeb\AbrillNegocios\imgen\Sin título.jpg")
        imagen1.Alignment = Element.ALIGN_CENTER
        imagen1.ScaleToFit(600.0F, 600.0F)
        ' Título
        doc.Add(imagen)
        Dim x As New Paragraph("FORMATO Nº 02")
        x.Alignment = Element.ALIGN_CENTER
        doc.Add(x)

        Dim x1 As New Paragraph("AUTORIZACIÓN PARA DESCUENTO POR PLANILLA DE REMUNERACIÓN U OTROS INGRESOS")
        x1.Alignment = Element.ALIGN_CENTER
        doc.Add(x1)
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))

        Dim x2 As New Paragraph(TxtFecha.Text)
        x2.Alignment = Element.ALIGN_RIGHT
        doc.Add(x2)

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Yo " & DDLResponsable.SelectedItem.Text & "Personal: " & DDLUnidad.SelectedItem.Text))
        doc.Add(New Paragraph("Declaro tener conocimiento, lo dispuesto por la Directiva de Otorgamiento de Encargo Interno asignado a mi persona, por rl monto de S/" & TxtMonto.Text & ". En tal sentido, si no efectuo la rendición de gastos documentadamente en el plazo establecido de tres (03 días hábiles autorizo a la Oficina General de Administración el descuento en la Planilla de Remuneraciones u Otros Ingresos, por la suma no rendida"))
        doc.Add(New Paragraph("En señal de conformidad y de aceptación firmo la presente autorización"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("________________________"))
        doc.Add(New Paragraph(" Responsable"))
        doc.Add(New Paragraph(" DNI No.: "))
        doc.Close()
        MessageBox.Show("PDF guardado correctamente.", "Éxito")
        Process.Start(saveDialog.FileName)
    End Sub
    Public Function NumeroALetras(ByVal numero As Decimal) As String
        Dim entero As Long = Math.Truncate(numero)
        Dim decimales As Integer = (numero - entero) * 100

        Dim resultado As String = ConvertirEnteroALetras(entero)

        If decimales > 0 Then
            resultado &= " con " & ConvertirEnteroALetras(decimales) & " centavos"
        End If

        Return resultado
    End Function
    Private Function ConvertirEnteroALetras(ByVal valor As Long) As String
        Dim unidades() As String = {"", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve"}
        Dim especiales() As String = {"diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve"}
        Dim decenas() As String = {"", "", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"}
        Dim centenas() As String = {"", "cien", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos"}

        If valor = 0 Then Return "cero"
        If valor < 10 Then Return unidades(valor)
        If valor < 20 Then Return especiales(valor - 10)
        If valor < 100 Then
            Dim d As Integer = valor \ 10
            Dim u As Integer = valor Mod 10
            If u = 0 Then
                Return decenas(d)
            Else
                Return decenas(d) & " y " & unidades(u)
            End If
        End If
        If valor < 1000 Then
            Dim c As Integer = valor \ 100
            Dim resto As Integer = valor Mod 100
            If resto = 0 Then
                Return centenas(c)
            Else
                Return centenas(c) & " " & ConvertirEnteroALetras(resto)
            End If
        End If

        ' Para valores mayores puedes expandir con miles, millones, etc.
        Return valor.ToString()
    End Function
    Protected Sub BtnGrabar_Click(sender As Object, e As EventArgs) Handles BtnGrabar.Click
        Try
            If TxtCodigo.Text <> "" Or TxtConcepto.Text <> "" Or TxtMonto.Text <> "" Then
                cn.Open()
                Dim Sql As String = "INSERT INTO sencargointerno (sencargointernocodigo,sencargointernofechainicio,sencargointernofechafin,centrocostocodigo,unidadcodigo,sencargointernoconcepto,tipopersonalcodigo,responsablecodigo,sencargointernomonto,sencargointernofecharegistro,sencargointernoestado) 
                                    VALUES (@sencargointernocodigo,@sencargointernofechainicio,@sencargointernofechafin,@centrocostocodigo,@unidadcodigo,@sencargointernoconcepto,@tipopersonalcodigo,@responsablecodigo,@sencargointernomonto,@sencargointernofecharegistro,@sencargointernoestado)"
                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@sencargointernocodigo", TxtCodigo.Text)
                    Dim fechainicioactividad As Date
                    Dim fechafinactividad As Date
                    If Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechainicioactividad) Then
                        cmd.Parameters.AddWithValue("@sencargointernofechainicio", fechainicioactividad)
                    Else
                        Throw New Exception("Formato de fecha inválido. Use dd/MM/yyyy.")
                    End If

                    If Date.TryParseExact(TxtFechaFin.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechafinactividad) Then
                        cmd.Parameters.AddWithValue("@sencargointernofechafin", fechafinactividad)
                    Else
                        Throw New Exception("Formato de fecha inválido. Use dd/MM/yyyy.")
                    End If
                    cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                    cmd.Parameters.AddWithValue("@unidadcodigo", DDLUnidad.SelectedValue)
                    cmd.Parameters.AddWithValue("@sencargointernoconcepto", TxtConcepto.Text)
                    cmd.Parameters.AddWithValue("@tipopersonalcodigo", DDLTipoPersonal.SelectedValue)
                    cmd.Parameters.AddWithValue("@responsablecodigo", DDLResponsable.SelectedValue)
                    cmd.Parameters.AddWithValue("@sencargointernomonto", Val(TxtMonto.Text))
                    cmd.Parameters.AddWithValue("@sencargointernofecharegistro", Date.Now)
                    cmd.Parameters.AddWithValue("@sencargointernoestado", DDLEstadoRendicion.SelectedItem.Text)
                    cmd.ExecuteNonQuery()
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Solicitud registrado correctamente.');", True)
                    'MsgBox("Caja Chica registrado correctamente.")
                End Using
                cn.Close()
                GuardarPDFSimple()
            End If

            Response.Redirect("SolicitudEncargoInterno.ASPX")

        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Ocurrió un error al registrar: " & ex.Message & "');", True)
        End Try
    End Sub

    Protected Sub BtnModificar_Click(sender As Object, e As EventArgs) Handles BtnModificar.Click
        Dim fechaInicio As Date = Date.Parse(TxtFecha.Text)
        Dim fechaFin As Date = Date.Parse(TxtFechaFin.Text)
        Try
            cn.Open()
            Dim Sql As String = "UPDATE sencargointerno 
                                set 
                                sencargointernofechainicio=@sencargointernofechainicio,
                                centrocostocodigo=@centrocostocodigo,
                                unidadcodigo=@unidadcodigo,
                                sencargointernoconcepto=@sencargointernoconcepto,
                                tipopersonalcodigo=@tipopersonalcodigo,
                                responsablecodigo=@responsablecodigo,
                                sencargointernomonto=@sencargointernomonto,
                                sencargointernofechafin=@sencargointernofechafin,
                                estadosolicitudcodigo=@estadosolicitudcodigo
                                where sencargointernocodigo=@sencargointernocodigo;"
            Using cmd As New NpgsqlCommand(Sql, cn)
                cmd.Parameters.AddWithValue("@sencargointernocodigo", TxtCodigo.Text)
                cmd.Parameters.AddWithValue("@sencargointernofechainicio", NpgsqlTypes.NpgsqlDbType.Date, fechaInicio)
                cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                cmd.Parameters.AddWithValue("@unidadcodigo", DDLUnidad.SelectedValue)
                cmd.Parameters.AddWithValue("@sencargointernoconcepto", TxtConcepto.Text)
                cmd.Parameters.AddWithValue("@tipopersonalcodigo", DDLTipoPersonal.SelectedValue)
                cmd.Parameters.AddWithValue("@responsablecodigo", DDLResponsable.SelectedValue)
                cmd.Parameters.AddWithValue("@sencargointernomonto", Val(TxtMonto.Text))
                cmd.Parameters.AddWithValue("@sencargointernofechafin", NpgsqlTypes.NpgsqlDbType.Date, fechaFin)
                cmd.Parameters.AddWithValue("@estadosolicitudcodigo", DDLEstadoRendicion.SelectedValue)
                cmd.ExecuteNonQuery()
                MsgBox("Solicitud actualizado correctamente.")
                GuardarPDFSimple()
            End Using
            cn.Close()
            Response.Redirect("SolicitudEncargoInterno.ASPX")
        Catch ex As Exception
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

    Protected Sub DDLTipoPersonal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLTipoPersonal.SelectedIndexChanged
        Dim sq1 As String = "select ResponsableCodigo as CODIGO,Responsablenombrecompleto as NOMBRE from RESPONSABLE where tipopersonalcodigo='" + DDLTipoPersonal.SelectedValue + "'"
        Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
        Dim pd1 As New DataTable
        ql1.Fill(pd1)
        Me.DDLResponsable.DataSource = pd1
        DDLResponsable.DataValueField = "CODIGO"
        DDLResponsable.DataTextField = "NOMBRE"
        DDLResponsable.DataBind()
        Dim item As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
        DDLResponsable.Items.Insert(0, item)
    End Sub
End Class