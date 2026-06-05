Imports System.Data.SqlClient
Public Class C_UNIDAD
    Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function INSERTAR_UNIDAD(ByVal logica As V_UNIDAD) As V_UNIDAD
        Try
            cn.Open()
            Dim cmd As New SqlCommand("UNIDADINSERTAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@UNIDADCodigo", logica.UnidadCodigo)
            cmd.Parameters.AddWithValue("@UNIDADNombre", logica.UnidadNombre)
            cmd.Parameters.AddWithValue("@UNIDADMonto", logica.UnidadMonto)
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", logica.CentroCostoCodigo)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception

        End Try
        Return logica
    End Function
End Class
