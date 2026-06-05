'' ============================================================
'' MODELOS DE DATOS - Rendición Fondo Caja Chica
'' Usar en el proyecto VB.NET junto al .rdlc
'' ============================================================

Public Class CajaChicaEncabezado
    Public Property MesDe As String
    Public Property FacultadOficina As String
    Public Property ConCPN As String
    Public Property UNAS_De As String
    Public Property UNAS_Del As String
    Public Property AnioFiscal As String

    ' Resumen financiero
    Public Property SaldoAnterior As Decimal
    Public Property Reposicion As Decimal
    Public Property TotalFPPE_FFCCH As Decimal
    Public Property ImporteRendicion As Decimal
    Public Property SaldoActual As Decimal

    ' Genéricas del gasto
    Public Property ImporteOtrosBienes As Decimal
    Public Property ImporteServiciosDiversos As Decimal
    Public Property TotalBienesServicios As Decimal
End Class

Public Class CajaChicaDetalle
    Public Property Fecha As String
    Public Property ComprobanteClase As String
    Public Property ComprobanteSerie As String
    Public Property ComprobanteNumero As String
    Public Property Proveedor As String
    Public Property RUC As String
    Public Property DetalleGasto As String
    Public Property Importe As Decimal
End Class
