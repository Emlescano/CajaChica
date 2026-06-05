Public Class ReposicionNegocio
    Public Function REPOSICION_INSERTAR(ByVal ReposicionCodigo As String, ByVal ReposicionConcepto As String, ByVal ReposicionFecha As Date, ByVal ReposicionMonto As Integer, ByVal CajaChicaCodigo As String, ByVal UnidadCodigo As String)
        Dim modelo As New V_REPOSICION
        modelo.REPOSICIONCodigo = ReposicionCodigo
        modelo.REPOSICIONConcepto = ReposicionConcepto
        modelo.REPOSICIONFecha = ReposicionFecha
        modelo.REPOSICIONMonto = ReposicionMonto
        'modelo.CAJACHICACodigo = CajaChicaCodigo
        modelo.UNIDADCodigo = UnidadCodigo
        Dim datos As New C_REPOSICION
        Return datos.Insertar_Reposicion(modelo)
    End Function
    Public Function REPOSICION_OBTENERNOMBRE(ByVal ReposicionCodigo As String) As V_REPOSICION
        Dim dao As New REPOSICIONDAO
        Return dao.REPOSICION_OBTENERNOMBRE(ReposicionCodigo)
    End Function
    Public Sub REPOSICION_ACTUALIZAR(ByVal CajaChicaCodigo As String, ByVal CentroCostoCodigo As String, ByVal UnidadCodigo As String, ByVal CajaChicaConcepto As String, ByVal CajaChicaMonto As Integer, ByVal CajaChicaFecha As Date, ByVal CajaChicaResponsable As String, ByVal CategoriaCodigo As String, ByVal ESTADORENDICIONCOdigo As String, ByVal TIPOFINANCIAMIENTOCOdigo As String, ByVal FINANCIAMIENTOCOdigo As String, ByVal RendicionDocumento As String, ByVal RazonSocial As String)
        Dim modelo As New V_REPOSICION
        modelo.REPOSICIONCodigo = CajaChicaCodigo
        modelo.REPOSICIONConcepto = CentroCostoCodigo
        modelo.REPOSICIONFecha = UnidadCodigo
        modelo.REPOSICIONMonto = CajaChicaConcepto
        'modelo.CAJACHICACodigo = CajaChicaMonto
        modelo.UNIDADCodigo = CajaChicaFecha
        Dim dao As New REPOSICIONDAO
        dao.REPOSICION_ACTUALIZAR(modelo)
    End Sub
    Public Sub REPOSICION_ELIMINAR(ByVal ReposicionCodigo As String)
        Dim modelo As New V_REPOSICION
        modelo.REPOSICIONCodigo = ReposicionCodigo
        Dim dao As New REPOSICIONDAO
        dao.CAJACHICA_ELIMINAR(modelo)
    End Sub
End Class
