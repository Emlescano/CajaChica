Public Class V_UNIDAD
    Private _UnidadCodigo As String
    Private _UnidadNombre As String
    Private _UnidadMonto As String
    Private _CentroCostoCodigo As String
    Public Property UnidadCodigo() As String
        Get
            Return _UnidadCodigo
        End Get
        Set(ByVal value As String)
            _UnidadCodigo = value
        End Set
    End Property
    Public Property UnidadNombre As String
        Get
            Return _UnidadNombre
        End Get
        Set(ByVal value As String)
            _UnidadNombre = value
        End Set
    End Property
    Public Property UnidadMonto() As String
        Get
            Return _UnidadMonto
        End Get
        Set(ByVal value As String)
            _UnidadMonto = value
        End Set
    End Property
    Public Property CentroCostoCodigo() As String
        Get
            Return _CentroCostoCodigo
        End Get
        Set(ByVal value As String)
            _CentroCostoCodigo = value
        End Set
    End Property
End Class
