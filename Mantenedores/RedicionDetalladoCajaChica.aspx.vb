Imports System.Web.DynamicData
Imports AbrillNegocios.DataSet1TableAdapters
Imports Microsoft.Reporting.WebForms
Imports Npgsql
Public Class RedicionDetalladoCajaChica
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dt As New DataTable()
        Dim dt1 As New DataTable()
        Dim dt2 As New DataTable()
        Dim dt3 As New DataTable()
        Dim mes As Integer = Convert.ToInt32(DropDownList1.SelectedValue)
        Dim connString As String = "Host=192.168.10.4;Port=5432;Username=user_cajachica;Password=C@jaChicaUNA$;Database=caja_chica_unas"
        'Dim connString As String = "Host=localhost;Port=5432;Username=postgres;Password= ;Database=cajachicaunas"
        Using conn As New NpgsqlConnection(connString)
            conn.Open()
            Dim sql As String = "SELECT cajachicafecha,f.financiamientoclasificador,cajachicarendiciondocumento,cajachicarazonsocial,cajachicaconcepto, SUM(cajachicamonto) as cajachicamonto
                FROM cajachica cc inner join centrocosto cco on cc.centrocostocodigo=cco.centrocostocodigo inner join financiamiento f on cc.financiamientocodigo=f.financiamientocodigo
                where cco.usuariocodigo=@usuario and EXTRACT(MONTH FROM cc.cajachicafecha)=@mes 
                GROUP BY cajachicafecha,financiamientoclasificador,cajachicarendiciondocumento,cajachicarazonsocial,cajachicaconcepto"
            Dim cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@usuario", Session("Uname"))
            cmd.Parameters.AddWithValue("@mes", mes)
            Dim adapter As New NpgsqlDataAdapter(cmd)
            adapter.Fill(dt)

            Dim sql2 As String = "select sum(c.cajachicamonto) as cajachicamonto from cajachica c inner join unidad u on c.unidadcodigo =u.unidadcodigo
                inner join centrocosto cc on c.centrocostocodigo=cc.centrocostocodigo
                where cc.usuariocodigo=@usuario and EXTRACT(MONTH FROM c.cajachicafecha)=@mes
                GROUP BY U.UNIDADMONTO"
            Using cmd2 As New NpgsqlCommand(sql2, conn)
                cmd2.Parameters.AddWithValue("@usuario", Session("Uname"))
                cmd2.Parameters.AddWithValue("@mes", mes)
                Dim adapter2 As New NpgsqlDataAdapter(cmd2)
                adapter2.Fill(dt1)
            End Using

            Dim sql3 As String = "SELECT F.FINANCIAMIENTOCLASIFICADOR AS CLASIFICADOR,F.FINANCIAMIENTONOMBRE AS NOMBRE,SUM(CC.CAJACHICAMONTO) AS MONTO 
                FROM CAJACHICA CC INNER JOIN FINANCIAMIENTO F ON CC.FINANCIAMIENTOCODIGO=F.FINANCIAMIENTOCODIGO
                INNER JOIN CENTROCOSTO CCO ON CC.CENTROCOSTOCODIGO=CCO.CENTROCOSTOCODIGO
                WHERE CCO.USUARIOCODIGO=@usuario and EXTRACT(MONTH FROM cc.cajachicafecha)=@mes 
                GROUP BY F.FINANCIAMIENTOCLASIFICADOR,F.FINANCIAMIENTONOMBRE"
            Using cmd3 As New NpgsqlCommand(sql3, conn)
                cmd3.Parameters.AddWithValue("@usuario", Session("Uname"))
                cmd3.Parameters.AddWithValue("@mes", mes)
                Dim adapter3 As New NpgsqlDataAdapter(cmd3)
                adapter3.Fill(dt2)
            End Using
            Dim sql4 As String = "SELECT sum(u.unidadmonto) as unidadmonto FROM unidad u 
                INNER JOIN centrocosto c ON c.centrocostocodigo = u.centrocostocodigo 
                where c.usuariocodigo=@usuario"

            Using cmd4 As New NpgsqlCommand(sql4, conn)
                cmd4.Parameters.AddWithValue("@usuario", Session("Uname"))
                'cmd4.Parameters.AddWithValue("@mes", mes)
                Dim adapter3 As New NpgsqlDataAdapter(cmd4)
                adapter3.Fill(dt3)
            End Using
        End Using

        'MsgBox("Filas encontradas: " & dt.Rows.Count)
        ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report2.rdlc")
        ReportViewer1.LocalReport.DataSources.Clear()

        Dim fuente As New ReportDataSource("DataSet2", dt) ' Asegúrate que "DataSet1" coincide con el RDLC
        Dim fuente1 As New ReportDataSource("DataSet3", dt1) ' Asegúrate que "DataSet1" coincide con el RDLC
        Dim fuente2 As New ReportDataSource("DataSet4", dt2)
        Dim fuente3 As New ReportDataSource("Unidad", dt3)
        ReportViewer1.LocalReport.DataSources.Add(fuente)
        ReportViewer1.LocalReport.DataSources.Add(fuente1)
        ReportViewer1.LocalReport.DataSources.Add(fuente2)
        ReportViewer1.LocalReport.DataSources.Add(fuente3)
        ReportViewer1.LocalReport.Refresh()

    End Sub
End Class