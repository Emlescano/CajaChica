Imports System.Data.SqlClient

Public Class C_REPOSICION
    Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function Insertar_Reposicion(ByVal logica As V_REPOSICION) As V_REPOSICION
        Try
            cn.Open()
            Dim cmd As New SqlCommand("REPOSICIONINSERTAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@REPOSICIONCAJACHICACodigo", logica.REPOSICIONCodigo)
            cmd.Parameters.AddWithValue("@REPOSICIONCAJACHICAConcepto", logica.REPOSICIONConcepto)
            cmd.Parameters.AddWithValue("@REPOSICIONCAJACHICAFecha", logica.REPOSICIONFecha)
            cmd.Parameters.AddWithValue("@REPOSICIONCAJACHICAMonto", logica.REPOSICIONMonto)
            cmd.Parameters.AddWithValue("@UNIDADCodigo", logica.UNIDADCodigo)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception

        End Try
        Return logica
    End Function
End Class
