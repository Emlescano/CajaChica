Public Class CentroCostoNegocio
    Public Function CENTROCOSTO_INSERTAR(ByVal CentroCostoCodigo As String, ByVal CentroCostoNombre As String, ByVal CentroCostoMonto As Integer, ByVal CentroCostoResponsable As String, ByVal UsuarioCodigo As String)
        Dim modelo As New V_CENTROCOSTO
        modelo.CentroCostoCodigo = CentroCostoCodigo
        modelo.CentroCostoNombre = CentroCostoNombre
        modelo.CentroCostoMonto = CentroCostoMonto
        modelo.CentroCostoResponsable = CentroCostoResponsable
        modelo.UsuarioCodigo = UsuarioCodigo
        Dim datos As New C_CENTROCOSTO
        Return datos.CENTROCOSTO_INSERTAR(modelo)
    End Function
    Public Function CENTROCOSTO_OBTENERNOMBRE(ByVal NombreBanco As String) As V_CENTROCOSTO
        Dim dao As New CENTROCOSTOSDAO
        Return dao.CENTROCOSTO_OBTENERNOMBRE(NombreBanco)
    End Function
    Public Sub CENTROCOSTO_ACTUALIZAR(ByVal CentroCostoCodigo As String, ByVal CentroCostoNombre As String, ByVal CentroCostoMonto As Integer, ByVal CentroCostoResponsable As String)
        Dim modelo As New V_CENTROCOSTO
        modelo.CentroCostoCodigo = CentroCostoCodigo
        modelo.CentroCostoNombre = CentroCostoNombre
        modelo.CentroCostoMonto = CentroCostoMonto
        modelo.CentroCostoResponsable = CentroCostoResponsable
        Dim dao As New CENTROCOSTOSDAO
        dao.CENTROCOSTO_ACTUALIZAR(modelo)
    End Sub
    Public Sub CENTROCOSTO_ELIMINAR(ByVal CentroCostoCodigo As String)
        Dim modelo As New V_CENTROCOSTO
        modelo.CentroCostoCodigo = CentroCostoCodigo
        Dim dao As New CENTROCOSTOSDAO
        dao.CENTROCOSTO_ELIMINAR(modelo)
    End Sub
End Class
