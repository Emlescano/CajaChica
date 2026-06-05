Imports Npgsql

Public Class ReporteCajaChica
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim sq As String = "select U.UNIDADCodigo as CODIGO,U.UNIDADNombre as NOMBRE from UNIDAD U inner join CENTROCOSTO C  on u.centrocostocodigo=c.centrocostocodigo
            where U.UNIDADEstado='A' and C.usuariocodigo='" + Session("Uname") + "' order by U.UNIDADNombre asc"
            Dim ql As New NpgsqlDataAdapter(sq, cn)
            Dim pd As New DataTable
            ql.Fill(pd)
            Me.DDLReporteCajaChica.DataSource = pd
            DDLReporteCajaChica.DataValueField = "CODIGO"
            DDLReporteCajaChica.DataTextField = "NOMBRE"
            DDLReporteCajaChica.DataBind()
            Dim item As New System.Web.UI.WebControls.ListItem("--Seleccione--", "")
            DDLReporteCajaChica.Items.Insert(0, item)
        End If
    End Sub
    Protected Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim dap As New NpgsqlDataAdapter("
        -- ============================================================
--  ESTADO DE CUENTA — 
--  Debe · Haber · Saldo Acumulado
--  Tablas : UNIDAD · CAJACHICA · REPOSICIONCAJACHICA
--  SQL Server 2016+
--
--  LÓGICA CONTABLE:
--    UNIDAD.UNIDADMonto        → Saldo Inicial de la unidad
--    CAJACHICA                 → DEBE   (gasto / salida de fondos)
--    REPOSICIONCAJACHICA       → HABER  (reposición / entrada de fondos)
--    Saldo Acumulado = SaldoInicial + Σ(Haber) − Σ(Debe)
-- ============================================================
 
-- ─────────────────────────────────────────────────────────────
--  PARÁMETROS  ← solo cambia estos valores
-- ─────────────────────────────────────────────────────────────
--DECLARE @FechaInicio  DATE        = '2026-01-01';
--DECLARE @FechaFin     DATE        = '2026-12-31';
--DECLARE @UNIDADNombre VARCHAR(50) = ' + TxtNombreCamal.Text + ';  -- NULL = todas las unidades
                                           -- Ej: 'UND-001' = una sola unidad
 
 
-- ============================================================
--  QUERY 1 — ESTADO DE CUENTA DETALLADO
--  Una fila por movimiento con Debe, Haber y Saldo Acumulado
--  El SaldoInicial (UNIDADMonto) aparece como primera línea
--  de cada unidad antes de los movimientos del período.
-- ============================================================
WITH
SaldosIniciales AS (
    SELECT
        u.UNIDADCodigo,
        u.UNIDADNombre,
        u.CENTROCOSTOCodigo,
        DATE '1900-01-01' AS Fecha,
        'SALDO INICIAL'::TEXT AS TipoDocumento,
        ''::TEXT AS DocumentoCodigo,
        'Saldo inicial de la unidad'::TEXT AS Concepto,
        0.00 AS Debe,
        CAST(u.UNIDADMonto AS DECIMAL(18,2)) AS Haber,
        0 AS Orden
    FROM UNIDAD u
    WHERE u.UNIDADNombre = '" + DDLReporteCajaChica.SelectedItem.Text + "'
),
MovimientosDebe AS (
    SELECT
        u.UNIDADCodigo,
        u.UNIDADNombre,
        u.CENTROCOSTOCodigo,
        cc.CAJACHICAFecha AS Fecha,
        'CAJA CHICA'::TEXT AS TipoDocumento,
        cc.CAJACHICACodigo::TEXT AS DocumentoCodigo,
        cc.CAJACHICAConcepto::TEXT AS Concepto,
        CAST(cc.CAJACHICAMonto AS DECIMAL(18,2)) AS Debe,
        0.00 AS Haber,
        1 AS Orden
    FROM CAJACHICA cc
    JOIN UNIDAD u ON u.UNIDADCodigo = cc.UNIDADCodigo
    WHERE cc.CAJACHICAFecha BETWEEN DATE '2026-01-01' AND DATE '2026-12-31'
      AND u.UNIDADNombre = '" + DDLReporteCajaChica.SelectedItem.Text + "'
),
MovimientosHaber AS (
    SELECT
        u.UNIDADCodigo,
        u.UNIDADNombre,
        u.CENTROCOSTOCodigo,
        r.REPOSICIONCAJACHICAFecha AS Fecha,
        'REPOSICION'::TEXT AS TipoDocumento,
        r.REPOSICIONCAJACHICACodigo::TEXT AS DocumentoCodigo,
        r.REPOSICIONCAJACHICAConcepto::TEXT AS Concepto,
        0.00 AS Debe,
        r.REPOSICIONCAJACHICAMonto AS Haber,
        2 AS Orden
    FROM REPOSICIONCAJACHICA r
    JOIN UNIDAD u ON u.UNIDADCodigo = r.UNIDADCodigo
    WHERE r.REPOSICIONCAJACHICAFecha BETWEEN DATE '2026-01-01' AND DATE '2026-12-31'
      AND u.UNIDADNombre = '" + DDLReporteCajaChica.SelectedItem.Text + "'
),
TodosLosMovimientos AS (
    SELECT * FROM SaldosIniciales
    UNION ALL
    SELECT * FROM MovimientosDebe
    UNION ALL
    SELECT * FROM MovimientosHaber
)
SELECT
    m.UNIDADCodigo AS Cod_Unidad,
    m.UNIDADNombre AS Unidad,
    m.CENTROCOSTOCodigo AS Centro_de_Costo,
    CASE WHEN m.Fecha = DATE '1900-01-01' THEN NULL ELSE m.Fecha END AS Fecha,
    m.TipoDocumento AS Tipo,
    m.DocumentoCodigo AS Nro_Documento,
    m.Concepto,
    CASE WHEN m.Haber > 0 THEN m.Haber ELSE NULL END AS Debe,
    CASE WHEN m.Debe  > 0 THEN m.Debe  ELSE NULL END AS Haber,
    SUM(m.Haber - m.Debe) OVER (
        PARTITION BY m.UNIDADCodigo
        ORDER BY m.Fecha, m.Orden, m.DocumentoCodigo
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS SaldoAcumulado
FROM TodosLosMovimientos m
ORDER BY m.UNIDADNombre, m.Fecha, m.Orden, m.DocumentoCodigo;", cn)
        Dim dtp As New DataTable
        dap.Fill(dtp)
        GVCamales.DataSource = dtp
        Me.GVCamales.DataBind()
    End Sub
End Class