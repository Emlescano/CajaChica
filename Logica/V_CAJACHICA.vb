Public Class V_CAJACHICA
    Private _CAJACHICACodigo As String
    Private _CENTROCOSTOCodigo As String
    Private _UNIDADCodigo As String
    Private _CAJACHICAConcepto As String
    Private _CAJACHICAMonto As Integer
    Private _CAJACHICAFecha As Date
    Private _CAJACHICAResponsable As String
    Private _CATEGORIACodigo As String
    Private _ESTADORENDICIONCodigo As String
    Private _TIPOFINANCIAMIENTOCodigo As String
    Private _FINANCIAMIENTOCodigo As String
    Private _RendicionDocumento As String
    Private _RazonSocial As String
    Public Property CAJACHICACodigo() As String
        Get
            Return _CAJACHICACodigo
        End Get
        Set(ByVal value As String)
            _CAJACHICACodigo = value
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
    Public Property CAJACHICAConcepto() As String
        Get
            Return _CAJACHICAConcepto
        End Get
        Set(ByVal value As String)
            _CAJACHICAConcepto = value
        End Set
    End Property
    Public Property CAJACHICAMonto() As Integer
        Get
            Return _CAJACHICAMonto
        End Get
        Set(ByVal value As Integer)
            _CAJACHICAMonto = value
        End Set
    End Property
    Public Property CAJACHICAFecha() As Date
        Get
            Return _CAJACHICAFecha
        End Get
        Set(ByVal value As Date)
            _CAJACHICAFecha = value
        End Set
    End Property
    Public Property CAJACHICAResponsable() As String
        Get
            Return _CAJACHICAResponsable
        End Get
        Set(ByVal value As String)
            _CAJACHICAResponsable = value
        End Set
    End Property
    Public Property CATEGORIACodigo() As String
        Get
            Return _CATEGORIACodigo
        End Get
        Set(ByVal value As String)
            _CATEGORIACodigo = value
        End Set
    End Property
    Public Property ESTADORENDICIONCodigo() As String
        Get
            Return _ESTADORENDICIONCodigo
        End Get
        Set(ByVal value As String)
            _ESTADORENDICIONCodigo = value
        End Set
    End Property
    Public Property TIPOFINANCIAMIENTOCodigo() As String
        Get
            Return _TIPOFINANCIAMIENTOCodigo
        End Get
        Set(ByVal value As String)
            _TIPOFINANCIAMIENTOCodigo = value
        End Set
    End Property
    Public Property FINANCIAMIENTOCodigo() As String
        Get
            Return _FINANCIAMIENTOCodigo
        End Get
        Set(ByVal value As String)
            _FINANCIAMIENTOCodigo = value
        End Set
    End Property
    Public Property RendicionDocumento() As String
        Get
            Return _RendicionDocumento
        End Get
        Set(ByVal value As String)
            _RendicionDocumento = value
        End Set
    End Property
    Public Property RazonSocial() As String
        Get
            Return _RazonSocial
        End Get
        Set(ByVal value As String)
            _RazonSocial = value
        End Set
    End Property
End Class
