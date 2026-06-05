Imports System.Data.SqlClient
Public Class C_CAJACHICA
    Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function Insertar_CajaChica(ByVal logica As V_CAJACHICA) As V_CAJACHICA
        Try
            cn.Open()
            Dim cmd As New SqlCommand("CAJACHICAINSERTAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@CAJACHICACodigo", logica.CAJACHICACodigo)
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", logica.CENTROCOSTOCodigo)
            cmd.Parameters.AddWithValue("@UNIDADCodigo", logica.UNIDADCodigo)
            cmd.Parameters.AddWithValue("@CAJACHICAConcepto", logica.CAJACHICAConcepto)
            cmd.Parameters.AddWithValue("@CAJACHICAMonto", logica.CAJACHICAMonto)
            cmd.Parameters.AddWithValue("@CAJACHICAFecha", logica.CAJACHICAFecha)
            cmd.Parameters.AddWithValue("@CAJACHICAResponsable", logica.CAJACHICAResponsable)
            cmd.Parameters.AddWithValue("@CATEGORIACodigo", logica.CATEGORIACodigo)
            cmd.Parameters.AddWithValue("@ESTADORENDICIONCodigo", logica.ESTADORENDICIONCodigo)
            cmd.Parameters.AddWithValue("@TIPOFINANCIAMIENTOCodigo", logica.TIPOFINANCIAMIENTOCodigo)
            cmd.Parameters.AddWithValue("@FINANCIAMIENTOCodigo", logica.FINANCIAMIENTOCodigo)
            cmd.Parameters.AddWithValue("@CAJACHICARendicionDocumento", logica.RendicionDocumento)
            cmd.Parameters.AddWithValue("@CAJACHICARazonSOcial", logica.RazonSocial)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception

        End Try
        Return logica
    End Function
End Class
