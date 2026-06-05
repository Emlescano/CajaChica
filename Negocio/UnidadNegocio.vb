Public Class UnidadNegocio
    Public Function INSERTAR_UNIDAD(ByVal UnidadCodigo As String, ByVal UnidadNombre As String, ByVal UnidadMonto As String, ByVal CentroCostoCodigo As String)
        Dim modelo As New V_UNIDAD
        modelo.UnidadCodigo = UnidadCodigo
        modelo.UnidadNombre = UnidadNombre
        modelo.UnidadMonto = UnidadMonto
        modelo.CentroCostoCodigo = CentroCostoCodigo

        Dim datos As New C_UNIDAD
        Return datos.INSERTAR_UNIDAD(modelo)
    End Function
    Public Function OBTENER_NOMBREUNIDAD(ByVal NombreGranja As String) As V_UNIDAD
        Dim dao As New UNIDADDAO
        Return dao.OBTENER_NOMBREUNIDAD(NombreGranja)
    End Function
    Public Sub UNIDAD_ACTUALIZAR(ByVal UnidadCodigo As String, ByVal UnidadNombre As String, ByVal UnidadMonto As String, ByVal CentroCostoCodigo As String)
        Dim modelo As New V_UNIDAD
        modelo.UnidadCodigo = UnidadCodigo
        modelo.UnidadNombre = UnidadNombre
        modelo.UnidadMonto = UnidadMonto
        modelo.CentroCostoCodigo = CentroCostoCodigo
        Dim dao As New UNIDADDAO
        dao.ACTUALIZAR_UNIDAD(modelo)
    End Sub
    Public Sub ELIMINAR_UNIDAD(ByVal UnidadCodigo As String)
        Dim modelo As New V_UNIDAD
        modelo.UnidadCodigo = UnidadCodigo
        Dim dao As New UNIDADDAO
        dao.ELIMINAR_UNIDAD(modelo)
    End Sub
End Class
