Imports Microsoft.Reporting.WebForms
Imports Npgsql
Public Class Reporte
    Inherits System.Web.UI.Page
    'Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim mes As Integer = Convert.ToInt32(DropDownList1.SelectedValue)

        Dim dt As New DataTable()
        Dim connString As String = "Host=192.168.10.4;Port=5432;Username=user_cajachica;Password=C@jaChicaUNA$;Database=caja_chica_unas"
        'Dim connString As String = "Host=localhost;Port=5432;Username=postgres;Password= ;Database=cajachicaunas"
        Using conn As New NpgsqlConnection(connString)
            conn.Open()
            Dim sql As String = "
            SELECT u.unidadsecuenciafuncional, u.unidadnombre, SUM(c.cajachicamonto) AS monto_rendir, er.estadorendicionnombre
            FROM cajachica c 
            INNER JOIN unidad u ON c.unidadcodigo = u.unidadcodigo 
            INNER JOIN estadorendicion er ON c.estadorendicioncodigo = er.estadorendicioncodigo
            INNER JOIN centrocosto cc on c.centrocostocodigo=cc.centrocostocodigo
            WHERE  (er.estadorendicionnombre = 'RENDIDO') and EXTRACT(MONTH FROM c.cajachicafecha)=@mes and cc.usuariocodigo=@usuario and cajachicaestado='A'
            GROUP BY u.unidadnombre, er.estadorendicionnombre,u.unidadsecuenciafuncional
            ORDER BY u.unidadnombre asc"
            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@usuario", Session("Uname"))
            cmd.Parameters.AddWithValue("@mes", mes)
            Dim adapter As New NpgsqlDataAdapter(cmd)
            adapter.Fill(dt)
        End Using
        'MsgBox("Filas encontradas: " & dt.Rows.Count)
        Dim fuente As New ReportDataSource("DataSet1", dt) ' Asegúrate que "DataSet1" coincide con el RDLC
        ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report1.rdlc")
        ReportViewer1.LocalReport.DataSources.Clear()
        ReportViewer1.LocalReport.DataSources.Add(fuente)
            ReportViewer1.LocalReport.Refresh()

        'ReportViewer1.LocalReport.Refresh()
    End Sub
End Class