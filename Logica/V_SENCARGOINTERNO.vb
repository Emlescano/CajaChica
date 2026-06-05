Public Class V_SENCARGOINTERNO
    Private _SENCARGOINTERNOCodigo As String
    Private _SENCARGOINTERNOFechaInicio As Date
    Private _CENTROCOSTOCodigo As String
    Private _UNIDADCodigo As String
    Private _SENCARGOINTERNOConcepto As String
    Private _TIPOPERSONALCodigo As String
    Private _RESPONSABLECodigo As String
    Private _SENCARGOINTERNOMonto As Decimal
    Private _SENCARGOINTERNOFechaFin As Date
    Private _SENCARGOINTERNOFechaRegistro As Date
    Public Property SENCARGOINTERNOCodigo() As String
        Get
            Return _SENCARGOINTERNOCodigo
        End Get
        Set(ByVal value As String)
            _SENCARGOINTERNOCodigo = value
        End Set
    End Property
    Public Property SENCARGOINTERNOFechaInicio() As Date
        Get
            Return _SENCARGOINTERNOFechaInicio
        End Get
        Set(ByVal value As Date)
            _SENCARGOINTERNOFechaInicio = value
        End Set
    End Property
    Public Property CENTROCOSTOCodigo() As String
        Get
            Return _CENTROCOSTOCodigo
        End Get
        Set(ByVal value As String)
            _CENTROCOSTOCodigo = value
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
    Public Property SENCARGOINTERNOConcepto() As String
        Get
            Return _SENCARGOINTERNOConcepto
        End Get
        Set(ByVal value As String)
            _SENCARGOINTERNOConcepto = value
        End Set
    End Property
    Public Property TIPOPERSONALCodigo() As String
        Get
            Return _TIPOPERSONALCodigo
        End Get
        Set(ByVal value As String)
            _TIPOPERSONALCodigo = value
        End Set
    End Property
    Public Property RESPONSABLECodigo() As String
        Get
            Return _RESPONSABLECodigo
        End Get
        Set(ByVal value As String)
            _RESPONSABLECodigo = value
        End Set
    End Property
    Public Property SENCARGOINTERNOMonto() As Decimal
        Get
            Return _SENCARGOINTERNOMonto
        End Get
        Set(ByVal value As Decimal)
            _SENCARGOINTERNOMonto = value
        End Set
    End Property
    Public Property SENCARGOINTERNOFechaFin() As Date
        Get
            Return _SENCARGOINTERNOFechaFin
        End Get
        Set(ByVal value As Date)
            _SENCARGOINTERNOFechaFin = value
        End Set
    End Property
    Public Property SENCARGOINTERNOFechaRegistro() As Date
        Get
            Return _SENCARGOINTERNOFechaRegistro
        End Get
        Set(ByVal value As Date)
            _SENCARGOINTERNOFechaRegistro = value
        End Set
    End Property

End Class
