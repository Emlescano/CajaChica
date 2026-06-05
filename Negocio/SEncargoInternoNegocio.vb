Public Class SEncargoInternoNegocio
    Public Function CAJACHICA_INSERTAR(ByVal CajaChicaCodigo As String, ByVal CentroCostoCodigo As String, ByVal UnidadCodigo As String, ByVal CajaChicaConcepto As String, ByVal CajaChicaMonto As Integer, ByVal CajaChicaFecha As Date, ByVal CajaChicaResponsable As String, ByVal CategoriaCodigo As String, ByVal ESTADORENDICIONCOdigo As String)
        'Dim modelo As New V_SENCARGOINTERNO
        'modelo.CAJACHICACodigo = CajaChicaCodigo
        'modelo.CENTROCOSTOCodigo = CentroCostoCodigo
        'modelo.UNIDADCodigo = UnidadCodigo
        'modelo.CAJACHICAConcepto = CajaChicaConcepto
        'modelo.CAJACHICAMonto = CajaChicaMonto
        'modelo.CAJACHICAFecha = CajaChicaFecha
        'modelo.CAJACHICAResponsable = CajaChicaResponsable
        'modelo.CATEGORIACodigo = CategoriaCodigo
        'modelo.ESTADORENDICIONCodigo = ESTADORENDICIONCOdigo
        'Dim datos As New C_CAJACHICA
        'Return datos.Insertar_CajaChica(modelo)
    End Function
    Public Function SENCARGOINTERNO_OBTENERNOMBRE(ByVal CajaChicaCodigo As String) As V_SENCARGOINTERNO
        Dim dao As New SENCARGOINTERNO
        Return dao.SENCARGOINTERNO_OBTENERNOMBRE(CajaChicaCodigo)
    End Function
    Public Sub CAJACHICA_ACTUALIZAR(ByVal CajaChicaCodigo As String, ByVal CentroCostoCodigo As String, ByVal UnidadCodigo As String, ByVal CajaChicaConcepto As String, ByVal CajaChicaMonto As Integer, ByVal CajaChicaFecha As Date, ByVal CajaChicaResponsable As String, ByVal CategoriaCodigo As String, ByVal ESTADORENDICIONCOdigo As String, ByVal TIPOFINANCIAMIENTOCOdigo As String, ByVal FINANCIAMIENTOCOdigo As String, ByVal RendicionDocumento As String, ByVal RazonSocial As String)
        'Dim modelo As New V_CAJACHICA
        'modelo.CAJACHICACodigo = CajaChicaCodigo
        'modelo.CENTROCOSTOCodigo = CentroCostoCodigo
        'modelo.UNIDADCodigo = UnidadCodigo
        'modelo.CAJACHICAConcepto = CajaChicaConcepto
        'modelo.CAJACHICAMonto = CajaChicaMonto
        'modelo.CAJACHICAFecha = CajaChicaFecha
        'modelo.CAJACHICAResponsable = CajaChicaResponsable
        'modelo.CATEGORIACodigo = CategoriaCodigo
        'modelo.ESTADORENDICIONCodigo = ESTADORENDICIONCOdigo
        'modelo.TIPOFINANCIAMIENTOCodigo = TIPOFINANCIAMIENTOCOdigo
        'modelo.FINANCIAMIENTOCodigo = FINANCIAMIENTOCOdigo
        'modelo.RendicionDocumento = RendicionDocumento
        'modelo.RazonSocial = RazonSocial
        'Dim dao As New CAJACHICADAO
        'dao.CAJACHICA_ACTUALIZAR(modelo)
    End Sub
    Public Sub CAJACHICA_ELIMINAR(ByVal CajaChicaCodigo As String)
        'Dim modelo As New V_CAJACHICA
        'modelo.CAJACHICACodigo = CajaChicaCodigo
        'Dim dao As New CAJACHICADAO
        'dao.CAJACHICA_ELIMINAR(modelo)
    End Sub
End Class
