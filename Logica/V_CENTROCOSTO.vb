Public Class V_CENTROCOSTO
    Private _CentroCostoCodigo As String
    Private _CentroCostoNombre As String
    Private _CentroCostoMonto As Integer
    Private _CentroCostoResponsable As String
    Private _UsuarioCodigo As String
    Public Property CentroCostoCodigo() As String
        Get
            Return _CentroCostoCodigo
        End Get
        Set(ByVal value As String)
            _CentroCostoCodigo = value
        End Set
    End Property
    Public Property CentroCostoNombre() As String
        Get
            Return _CentroCostoNombre
        End Get
        Set(ByVal value As String)
            _CentroCostoNombre = value
        End Set
    End Property
    Public Property CentroCostoMonto() As Integer
        Get
            Return _CentroCostoMonto
        End Get
        Set(ByVal value As Integer)
            _CentroCostoMonto = value
        End Set
    End Property
    Public Property CentroCostoResponsable() As String
        Get
            Return _CentroCostoResponsable
        End Get
        Set(ByVal value As String)
            _CentroCostoResponsable = value
        End Set
    End Property
    Public Property UsuarioCodigo() As String
        Get
            Return _UsuarioCodigo
        End Get
        Set(ByVal value As String)
            _UsuarioCodigo = value
        End Set
    End Property
End Class
