Public Class V_REPOSICION
    Private _REPOSICIONCodigo As String
    Private _REPOSICIONConcepto As String
    Private _REPOSICIONFecha As Date
    Private _REPOSICIONMonto As Decimal
    'Private _CAJACHICACodigo As String
    Private _UNIDADCodigo As String
    Public Property REPOSICIONCodigo() As String
        Get
            Return _REPOSICIONCodigo
        End Get
        Set(ByVal value As String)
            _REPOSICIONCodigo = value
        End Set
    End Property
    Public Property REPOSICIONConcepto() As String
        Get
            Return _REPOSICIONConcepto
        End Get
        Set(ByVal value As String)
            _REPOSICIONConcepto = value
        End Set
    End Property
    Public Property REPOSICIONFecha() As Date
        Get
            Return _REPOSICIONFecha
        End Get
        Set(ByVal value As Date)
            _REPOSICIONFecha = value
        End Set
    End Property
    Public Property REPOSICIONMonto() As Integer
        Get
            Return _REPOSICIONMonto
        End Get
        Set(ByVal value As Integer)
            _REPOSICIONMonto = value
        End Set
    End Property
    Public Property UNIDADCodigo() As String
        Get
            Return _UNIDADCodigo
        End Get
        Set(ByVal value As String)
            _UNIDADCodigo = value
        End Set
    End Property

End Class
