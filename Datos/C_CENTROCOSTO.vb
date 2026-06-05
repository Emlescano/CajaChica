Imports Npgsql
Public Class C_CENTROCOSTO
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function CENTROCOSTO_INSERTAR(ByVal logica As V_CENTROCOSTO) As V_CENTROCOSTO
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("CENTROCOSTOINSERTAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", logica.CentroCostoCodigo)
            cmd.Parameters.AddWithValue("@CENTROCOSTONombre", logica.CentroCostoNombre)
            cmd.Parameters.AddWithValue("@CENTROCOSTOMonto", logica.CentroCostoMonto)
            cmd.Parameters.AddWithValue("@CENTROCOSTOResponsable", logica.CentroCostoResponsable)
            'cmd.Parameters.AddWithValue("@USUARIOCodigo", logica.UsuarioCodigo)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception

        End Try
        Return logica
    End Function
End Class


