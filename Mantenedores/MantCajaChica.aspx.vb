Imports System.IO
Imports System.Windows.Forms
'Imports Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel
Imports System.Web.UI.WebControls
'Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports Microsoft.ReportingServices.Rendering.WordRenderer.WordOpenXmlRenderer.Parser
Imports Npgsql
Imports SaveFileDialog = Microsoft.Win32.SaveFileDialog
Public Class Camales
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public c As String
    'Public nombreusuario As String
    Private Function GenerarNuevoCodigo() As Integer
        Dim ultimoCodigo As Integer = 0

        'Using cn As New NpgsqlConnection("Host=localhost;Port=5432;Username=postgres;Password= ;Database=cajachicaunas")
        Using cn As New NpgsqlConnection("Host=192.168.10.4;Port=5432;Username=user_cajachica;Password=C@jaChicaUNA$;Database=caja_chica_unas")
            cn.Open()
            Dim cmd As New NpgsqlCommand("SELECT MAX(CajaChicaCodigo) FROM CajaChica", cn)
            ultimoCodigo = Convert.ToInt32(cmd.ExecuteScalar())
            cn.Close()
        End Using

        Return ultimoCodigo + 1
    End Function
    Private Function FB_Duplicados() As String
        Dim NroDocumento As String
        Dim contador As Integer = 0
        'Using cn As New NpgsqlConnection("Host=localhost;Port=5432;Username=postgres;Password= ;Database=cajachicaunas")
        Using cn As New NpgsqlConnection("Host=192.168.10.4;Port=5432;Username=user_cajachica;Password=C@jaChicaUNA$;Database=caja_chica_unas")
                cn.Open()
                NroDocumento = TxtRendicionDocumento.Text
                Dim cmd As New NpgsqlCommand("SELECT count(cajachicarendiciondocumento) FROM CajaChica where cajachicarendiciondocumento='" + NroDocumento + "'", cn)
                contador = Convert.ToInt32(cmd.ExecuteScalar())
                cn.Close()
           End Using
            Return contador
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        c = Session("Uname")
        If Not Page.IsPostBack Then
            Label17.Visible = True
            Label18.Visible = True
            Label19.Visible = True
            Label20.Visible = True
            DDLTipoFinanciamiento.Visible = True
            DDLFinanciamiento.Visible = True
            TxtRendicionDocumento.Visible = True
            TxtRazonSocial.Visible = True
            Dim negocio As New CajaChicaNegocio
            Dim CajaChicaCodigo As String = Request.Params.Get("idc")
            'TxtCodigo.Text = CajaChicaCodigo
            If String.IsNullOrEmpty(CajaChicaCodigo) Then
                ' AGREGAR → generar nuevo código
                Me.TxtCodigo.Text = GenerarNuevoCodigo()
            Else
                ' EDITAR → mantener el código existente
                Me.TxtCodigo.Text = CajaChicaCodigo
                BtnGrabar.Enabled = False
                If DDLEstadoRendicion.Text = "RENDIDO" Then
                    TxtRazonSocial.Enabled = True
                    TxtRazonSocial.Enabled = True
                    DDLTipoFinanciamiento.Enabled = True
                    DDLFinanciamiento.Enabled = True
                End If
            End If
            Dim modelo = negocio.CAJACHICA_OBTENERNOMBRE(CajaChicaCodigo)

            'Me.TxtCodigo.Text = modelo.CAJACHICACodigo
            Me.DDLCentroCosto.Text = modelo.CENTROCOSTOCodigo
            Me.DDLUnidad.Text = modelo.UNIDADCodigo
            Me.TxtConcepto.Text = modelo.CAJACHICAConcepto
            Me.TxtMonto.Text = modelo.CAJACHICAMonto
            Me.TxtFecha.Text = modelo.CAJACHICAFecha
            Me.TxtResponsable.Text = modelo.CAJACHICAResponsable
            Me.DDLCategoria.Text = modelo.CATEGORIACodigo
            Me.DDLEstadoRendicion.Text = modelo.ESTADORENDICIONCodigo
            Me.DDLTipoFinanciamiento.Text = modelo.TIPOFINANCIAMIENTOCodigo
            Me.DDLFinanciamiento.Text = modelo.FINANCIAMIENTOCodigo
            Me.TxtRendicionDocumento.Text = modelo.RendicionDocumento
            Me.TxtRazonSocial.Text = modelo.RazonSocial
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
            'Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD order by UnidadNombre asc"
            'Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
            'Dim pd1 As New DataTable
            'ql1.Fill(pd1)
            'Me.DDLUnidad.DataSource = pd1
            'DDLUnidad.DataValueField = "CODIGO"
            'DDLUnidad.DataTextField = "NOMBRE"
            'DDLUnidad.DataBind()
            Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD where centrocostocodigo='" + DDLCentroCosto.SelectedValue + "'"
            Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
            Dim pd1 As New DataTable
            ql1.Fill(pd1)
            Me.DDLUnidad.DataSource = pd1
            DDLUnidad.DataValueField = "CODIGO"
            DDLUnidad.DataTextField = "NOMBRE"
            DDLUnidad.DataBind()
            Dim item1 As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
            DDLUnidad.Items.Insert(0, item1)
            'DDL PARA CATEGORIA
            Dim sq2 As String = "select CATEGORIACodigo as CODIGO,CATEGORIANombre as NOMBRE from CATEGORIA"
            Dim ql2 As New NpgsqlDataAdapter(sq2, cn)
            Dim pd2 As New DataTable
            ql2.Fill(pd2)
            Me.DDLCategoria.DataSource = pd2
            DDLCategoria.DataValueField = "CODIGO"
            DDLCategoria.DataTextField = "NOMBRE"
            DDLCategoria.DataBind()

            'DDL PARA ESTADO RENDICION
            Dim sq3 As String = "select ESTADORENDICIONCodigo as CODIGO,ESTADORENDICIONNombre as NOMBRE from ESTADORENDICION"
            Dim ql3 As New NpgsqlDataAdapter(sq3, cn)
            Dim pd3 As New DataTable
            ql3.Fill(pd3)
            Me.DDLEstadoRendicion.DataSource = pd3
            DDLEstadoRendicion.DataValueField = "CODIGO"
            DDLEstadoRendicion.DataTextField = "NOMBRE"
            DDLEstadoRendicion.DataBind()

            'DDL PARA ESTADO TIPO DE FINANCIAMIENTO ORDINARIO O RECURSOS DIRECTAMENTE RECAUDADOS
            Dim sq4 As String = "select TIPOFINANCIAMIENTOCodigo as CODIGO,TIPOFINANCIAMIENTONombre as NOMBRE from TIPOFINANCIAMIENTO"
            Dim ql4 As New NpgsqlDataAdapter(sq4, cn)
            Dim pd4 As New DataTable
            ql4.Fill(pd4)
            Me.DDLTipoFinanciamiento.DataSource = pd4
            DDLTipoFinanciamiento.DataValueField = "CODIGO"
            DDLTipoFinanciamiento.DataTextField = "NOMBRE"
            DDLTipoFinanciamiento.DataBind()

            Dim sq5 As String = "select F.FINANCIAMIENTOCodigo AS CODIGO, F.FINANCIAMIENTONombre as NOMBRE from FINANCIAMIENTO F"
            Dim ql5 As New NpgsqlDataAdapter(sq5, cn)
            Dim pd5 As New DataTable
            ql5.Fill(pd5)
            Me.DDLFinanciamiento.DataSource = pd5
            DDLFinanciamiento.DataValueField = "CODIGO"
            DDLFinanciamiento.DataTextField = "NOMBRE"
            DDLFinanciamiento.DataBind()
        End If
    End Sub
    Protected Sub BtnModificar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnModificar.Click
        Try
            'Dim x As Integer = FB_Duplicados()
            'If x = 0 Then
            cn.Open()
                Dim Sql As String = "UPDATE cajachica 
                                set centrocostocodigo=@centrocostocodigo,unidadcodigo=@unidadcodigo,cajachicaconcepto=@cajachicaconcepto,
                                cajachicamonto=@cajachicamonto,cajachicaresponsable=@cajachicaresponsable,categoriacodigo=@categoriacodigo,
                                estadorendicioncodigo=@estadorendicioncodigo,tipofinanciamientocodigo=@tipofinanciamientocodigo,
                                financiamientocodigo=@financiamientocodigo,cajachicarendiciondocumento=@cajachicarendiciondocumento,
                                cajachicarazonsocial=@cajachicarazonsocial where cajachicacodigo=@cajachicacodigo"

                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@cajachicacodigo", TxtCodigo.Text)
                    cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                    cmd.Parameters.AddWithValue("@unidadcodigo", DDLUnidad.SelectedValue)
                    cmd.Parameters.AddWithValue("@cajachicaconcepto", TxtConcepto.Text)
                    cmd.Parameters.AddWithValue("@cajachicamonto", Val(TxtMonto.Text))
                    cmd.Parameters.AddWithValue("@cajachicaresponsable", TxtResponsable.Text)
                    cmd.Parameters.AddWithValue("@categoriacodigo", DDLCategoria.SelectedValue)
                    cmd.Parameters.AddWithValue("@estadorendicioncodigo", DDLEstadoRendicion.SelectedValue)
                    cmd.Parameters.AddWithValue("@tipofinanciamientocodigo", DDLTipoFinanciamiento.SelectedValue)
                    cmd.Parameters.AddWithValue("@financiamientocodigo", DDLFinanciamiento.SelectedValue)
                    cmd.Parameters.AddWithValue("@cajachicarendiciondocumento", TxtRendicionDocumento.Text)
                cmd.Parameters.AddWithValue("@cajachicarazonsocial", TxtRazonSocial.Text)
                cmd.ExecuteNonQuery()
                    MsgBox("Caja Chica actualizado correctamente.")
                End Using
                cn.Close()
                Response.Redirect("CajaChica.ASPX")
            'End If
        Catch ex As Exception

        End Try


    End Sub
    Protected Sub BtnEliminar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnEliminar.Click
        Try
            cn.Open()
            Dim Sql As String = "UPDATE cajachica set cajachicaestado=@cajachicaestado where cajachicacodigo=@cajachicacodigo"
            Using cmd As New NpgsqlCommand(Sql, cn)
                cmd.Parameters.AddWithValue("@cajachicacodigo", SqlDbType.VarChar).Value = TxtCodigo.Text
                cmd.Parameters.AddWithValue("@cajachicaestado", SqlDbType.VarChar).Value = "I"
                cmd.ExecuteNonQuery()
                MsgBox("Registro eliminado correctamente.")
            End Using
            cn.Close()
        Catch ex As Exception
        End Try
        Response.Redirect("CajaChica.ASPX")
    End Sub
    Protected Sub BtnGrabar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnGrabar.Click
        Try
            If TxtCodigo.Text <> "" Or TxtConcepto.Text <> "" Or TxtMonto.Text <> "" Or TxtResponsable.Text <> "" Then
                cn.Open()
                Dim Sql As String = "INSERT INTO cajachica (cajachicacodigo,centrocostocodigo,unidadcodigo,cajachicaconcepto,cajachicamonto,cajachicafecha,cajachicaresponsable,categoriacodigo,estadorendicioncodigo,tipofinanciamientocodigo,financiamientocodigo,cajachicarendiciondocumento,cajachicarazonsocial) 
                                    VALUES (@cajachicacodigo,@centrocostocodigo,@unidadcodigo,@cajachicaconcepto,@cajachicamonto,@cajachicafecha,@cajachicaresponsable,@categoriacodigo,@estadorendicioncodigo,@tipofinanciamientocodigo,@financiamientocodigo,@cajachicarendiciondocumento,@cajachicarazonsocial)"
                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@cajachicacodigo", TxtCodigo.Text)
                    cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                    cmd.Parameters.AddWithValue("@unidadcodigo", DDLUnidad.SelectedValue)
                    cmd.Parameters.AddWithValue("@cajachicaconcepto", TxtConcepto.Text)
                    cmd.Parameters.AddWithValue("@cajachicamonto", Val(TxtMonto.Text))

                    Dim fechaCajaChica As Date
                    If Date.TryParseExact(TxtFecha.Text, "dd/MM/yyyy",
                          Globalization.CultureInfo.InvariantCulture,
                          Globalization.DateTimeStyles.None,
                          fechaCajaChica) Then
                        cmd.Parameters.AddWithValue("@cajachicafecha", fechaCajaChica)
                    Else
                        Throw New Exception("Formato de fecha inválido. Use dd/MM/yyyy.")
                    End If

                    'cmd.Parameters.AddWithValue("@cajachicafecha", FormatDateTime(TxtFecha.Text))
                    cmd.Parameters.AddWithValue("@cajachicaresponsable", TxtResponsable.Text)
                    cmd.Parameters.AddWithValue("@categoriacodigo", DDLCategoria.SelectedValue)
                    cmd.Parameters.AddWithValue("@estadorendicioncodigo", DDLEstadoRendicion.SelectedValue)
                    cmd.Parameters.AddWithValue("@tipofinanciamientocodigo", DDLTipoFinanciamiento.SelectedValue)
                    cmd.Parameters.AddWithValue("@financiamientocodigo", DDLFinanciamiento.SelectedValue)
                    cmd.Parameters.AddWithValue("@cajachicarendiciondocumento", TxtRendicionDocumento.Text)
                    cmd.Parameters.AddWithValue("@cajachicarazonsocial", TxtRazonSocial.Text)
                    cmd.ExecuteNonQuery()

                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Caja Chica registrado correctamente.');", True)
                    'MsgBox("Caja Chica registrado correctamente.")
                End Using
                cn.Close()
                'Dim negocio As New CajaChicaNegocio
                'negocio.CAJACHICA_INSERTAR(Me.TxtCodigo.Text, DDLCentroCosto.SelectedValue, DDLUnidad.SelectedValue, UCase(Me.TxtConcepto.Text), TxtMonto.Text, TxtFecha.Text, TxtResponsable.Text, DDLCategoria.SelectedValue, DDLEstadoRendicion.SelectedValue)
                'MsgBox("REGISTRO INGRESADO")
                'GuardarPDFSimple()
                If DDLCategoria.SelectedItem.Text = "DECLARACION JURADA" Then
                    GuardarPDFSimpleDeclaracionJurada()
                ElseIf DDLCategoria.SelectedItem.Text = "VALE PROVISIONAL" Then
                    GuardarPDFSimple()
                End If

                Response.Redirect("CajaChica.ASPX")
            Else
                MsgBox("Falta Ingresar datos")
            End If
        Catch ex As Exception
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Ocurrió un error al registrar: " & ex.Message & "');", True)
        End Try
    End Sub
    Protected Sub BtnRegresar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnRegresar.Click
        Response.Redirect("CajaChica.aspx")
    End Sub
    Protected Sub DDLEstadoRendicion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLEstadoRendicion.SelectedIndexChanged
        If DDLEstadoRendicion.Text = "RENDIDO" Then
            Label17.Visible = True
            Label18.Visible = True
            Label19.Visible = True
            Label20.Visible = True
            DDLTipoFinanciamiento.Visible = True
            DDLFinanciamiento.Visible = True
            TxtRendicionDocumento.Visible = True
            TxtRazonSocial.Visible = True
        End If
    End Sub
    Private Sub GuardarPDFSimpleDeclaracionJurada()

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "PDF Files|*.pdf"
        saveDialog.FileName = "D:/Registro" + TxtCodigo.Text + ".pdf"

        'If saveDialog.ShowDialog() = DialogResult.OK Then

        Dim doc As New Document(PageSize.A4, 15, 15, 15, 15)
        Dim writer As PdfWriter = PdfWriter.GetInstance(doc, New FileStream(saveDialog.FileName, FileMode.Create))

        doc.Open()
        Dim imagen As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance("D:Emilio\06-02\Emilio_Admision\Proyectos\Simulacro_Web\SimulacroWeb\AbrillNegocios\imgen\Sin título.jpg")
        imagen.Alignment = Element.ALIGN_CENTER
        imagen.ScaleToFit(600.0F, 600.0F)
        ' Título
        doc.Add(imagen)
        Dim p As New Paragraph("FORMATO Nº 02")
        p.Alignment = Element.ALIGN_CENTER
        doc.Add(p)

        Dim p1 As New Paragraph("DECLARACION JURADA")
        p1.Alignment = Element.ALIGN_CENTER
        doc.Add(p1)

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        Dim pq As New Paragraph("FECHA DE RENDICIÓN")
        pq.Alignment = Element.ALIGN_RIGHT
        pq.Font.Size = 9
        Dim p2 As New Paragraph(Date.Now)
        p2.Alignment = Element.ALIGN_RIGHT
        p2.Font.Size = 9
        'p2.Font.Color = BaseColor.RED
        'p2.Font.IsBold()
        doc.Add(p2)
        'doc.Add(New Paragraph("RECIBO PROVISIONAL"))
        'doc.Add(New Paragraph(TxtMonto.Text))

        ' Datos del registro
        'Dim p3 As New Paragraph("DATOS DE QUIEN RECIBE EL DINERO")
        'p.Alignment = Element.ALIGN_CENTER
        'doc.Add(p3)
        doc.Add(New Paragraph(" "))
        Dim p3 As New Paragraph("DATOS GENERALES")
        p3.Font.IsBold()
        p3.Font.Size = 9
        doc.Add(p3)
        'doc.Add(New Paragraph("DATOS GENERALES"))
        Dim p4 As New Paragraph("Nombre: " & TxtResponsable.Text)
        p4.Font.Size = 9
        doc.Add(p4)
        'doc.Add(New Paragraph("NOMBRE: " & TxtResponsable.Text))
        Dim p5 As New Paragraph("Dependencia: " & DDLUnidad.SelectedItem.Text)
        p5.Font.Size = 10
        doc.Add(p5)
        'doc.Add(New Paragraph("UNIDAD: " & DDLUnidad.SelectedItem.Text))
        'doc.Add(New Paragraph("OBJETIVO: " & TxtConcepto.Text))
        doc.Add(New Paragraph(" "))
        Dim p6 As New Paragraph("De conformidad con lo dispuesto en el Artículo 71 de la Directiva Nº 001-2007-EF/77.15 - Directiva de Tesorería, aprobada con Resolución Directoral Nº 002-2007-EF/77.15. DECLARO BAJO JURAMENTO haber realizado los gastos que no exceden del 30% (treinta por ciento) por rendicíón y fuente de financiamiento por los cuales no ha sido posible obtener comprobante de pago de acuerdo a lo establecido en el Reglamento dwe Comprobantes de Pago, aprobado por Resolución de Superintendendica Nacional de Administración Tributaria Nº 007-99/SUNAT")
        p6.Font.Size = 9
        p6.Alignment=Element.ALIGN_JUSTIFIED
        doc.Add(p6)
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        ' Crear tabla con 3 columnas
        Dim table As New PdfPTable(3)
        Dim widths As Single() = {2.0F, 5.0F, 3.0F} ' proporciones
        table.SetWidths(widths)
        table.AddCell("FECHA")
        table.AddCell("CONCEPTO")
        table.AddCell("IMPORTE")

        ' Segunda fila
        table.AddCell("Del 05-01-2026 AL 30-01-2026")
        table.AddCell(TxtConcepto.Text)
        table.AddCell(TxtMonto.Text)

        ' Agregar la tabla al documento
        doc.Add(Table)
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("En fe de los cual firmo la presente DECLARACION JURADA"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        ' Crear tabla con 2 columnas
        Dim tableFirmas As New PdfPTable(2)
        tableFirmas.WidthPercentage = 100
        ' Columna izquierda: Jefe de la Dependencia
        Dim cellIzq As New PdfPCell()
        cellIzq.Border = Rectangle.NO_BORDER
        cellIzq.AddElement(New Paragraph("__________________________"))
        cellIzq.AddElement(New Paragraph("Vº Bº Jefe de la Dependencia"))
        cellIzq.HorizontalAlignment = Element.ALIGN_CENTER
        ' Columna derecha: Responsable
        Dim cellDer As New PdfPCell()
        cellDer.Border = Rectangle.NO_BORDER
        cellDer.AddElement(New Paragraph("__________________________"))
        cellDer.AddElement(New Paragraph("Firma del Responsable"))
        cellDer.AddElement(New Paragraph("DNI N°: 23010034"))
        cellDer.HorizontalAlignment = Element.ALIGN_CENTER
        ' Agregar las dos celdas a la tabla
        tableFirmas.AddCell(cellIzq)
        tableFirmas.AddCell(cellDer)
        ' Insertar la tabla en el documento
        doc.Add(tableFirmas)
        doc.Close()
        MessageBox.Show("PDF guardado correctamente.", "Éxito")
        Process.Start(saveDialog.FileName)
        'End If
    End Sub
    Private Sub GuardarPDFSimple()

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "PDF Files|*.pdf"
        saveDialog.FileName = "D:/Registro" + TxtCodigo.Text + ".pdf"

        'If saveDialog.ShowDialog() = DialogResult.OK Then

        Dim doc As New Document(PageSize.A4, 15, 15, 15, 15)
        Dim writer As PdfWriter = PdfWriter.GetInstance(doc, New FileStream(saveDialog.FileName, FileMode.Create))

        doc.Open()
        Dim imagen As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance("D:Emilio\06-02\Emilio_Admision\Proyectos\Simulacro_Web\SimulacroWeb\AbrillNegocios\imgen\Sin título.jpg")
        imagen.Alignment = Element.ALIGN_CENTER
        imagen.ScaleToFit(600.0F, 600.0F)
        ' Título
        doc.Add(imagen)
        Dim p As New Paragraph("FORMATO Nº 03")
        p.Alignment = Element.ALIGN_CENTER
        doc.Add(p)

        Dim p1 As New Paragraph("RECIBO PROVISIONAL")
        p1.Alignment = Element.ALIGN_CENTER
        doc.Add(p1)

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        Dim p2 As New Paragraph("S/.: " + TxtMonto.Text)
        p2.Alignment = Element.ALIGN_RIGHT
        p2.Font.Size = 16
        p2.Font.Color = BaseColor.RED
        p2.Font.IsBold()
        doc.Add(p2)
        'doc.Add(New Paragraph("RECIBO PROVISIONAL"))
        'doc.Add(New Paragraph(TxtMonto.Text))

        ' Datos del registro
        'Dim p3 As New Paragraph("DATOS DE QUIEN RECIBE EL DINERO")
        'p.Alignment = Element.ALIGN_CENTER
        'doc.Add(p3)
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("Por concepto de: " & TxtConcepto.Text))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("La rendición de cuenta documentada del presente recibo debe efectuarse dentro de las"))
        doc.Add(New Paragraph("cuarenta y ocho (48) horas siguientes de haber recibido el efectivo del encargado de la Caja Chica"))
        doc.Add(New Paragraph(" "))

        doc.Add(New Paragraph("DATOS DE QUIEN RECIBE EL DINERO"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))

        doc.Add(New Paragraph("Nombre: " & TxtResponsable.Text))
        doc.Add(New Paragraph("Unidad: " & DDLUnidad.Text))

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))

        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph("________________________                 _____________________________"))
        doc.Add(New Paragraph(" Firma de Jefe Directo                     Firma del Responsable del"))
        doc.Add(New Paragraph("                                             Recojo del Efectivo"))
        doc.Add(New Paragraph(" "))
        doc.Add(New Paragraph(" "))
        'doc.Add(New Paragraph("Fecha: " & TxtFecha.Text))
        'doc.Add(New Paragraph(" "))
        'doc.Add(New Paragraph("OFICINA: " & CboOficina.Text & "    Area: " & CboArea.Text & "   SubArea: " & CboSubArea.Text))
        'doc.Add(New Paragraph(" "))
        'doc.Add(New Paragraph("Descripcion:  " & TxtDescripcion1.Text))
        'If Len(TxtDescripcion2.Text) <> 0 Then
        'doc.Add(New Paragraph("Descripcion:  " & TxtDescripcion2.Text))
        'End If
        'If Len(TxtDescripcion3.Text) <> 0 Then
        'doc.Add(New Paragraph("Descripcion:  " & TxtDescripcion3.Text))
        'End If

        ' Fecha
        'doc.Add(New Paragraph(" "))
        'doc.Add(New Paragraph("Fecha: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")))

        doc.Close()

        MessageBox.Show("PDF guardado correctamente.", "Éxito")
        Process.Start(saveDialog.FileName)

        'End If

    End Sub

    Protected Sub DDLUnidad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLUnidad.SelectedIndexChanged
        If Not Page.IsPostBack Then
            Dim sq1 As String = "select UnidadCodigo as CODIGO,UnidadNombre as NOMBRE from UNIDAD where centrocostocodigo='" + DDLCentroCosto.SelectedValue + "'"
            Dim ql1 As New NpgsqlDataAdapter(sq1, cn)
            Dim pd1 As New DataTable
            ql1.Fill(pd1)
            Me.DDLUnidad.DataSource = pd1
            DDLUnidad.DataValueField = "CODIGO"
            DDLUnidad.DataTextField = "NOMBRE"
            DDLUnidad.DataBind()
        End If
    End Sub

    Protected Sub DDLCentroCosto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLCentroCosto.SelectedIndexChanged
        'If Not Page.IsPostBack Then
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
        'End If
    End Sub
End Class