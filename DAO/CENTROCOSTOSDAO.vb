Imports Npgsql
Public Class CENTROCOSTOSDAO
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Public cn As New NSqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function CENTROCOSTO_OBTENERNOMBRE(ByVal CentroCostoCodigo As String) As V_CENTROCOSTO
        Dim modelo As New V_CENTROCOSTO
        Try
            cn.Open()
            Dim sql As String = "select centrocostocodigo,centrocostonombre,centrocostomonto,centrocostoresponsable from CENTROCOSTO where centrocostocodigo=@centrocostocodigo"
            Dim cmd As New NpgsqlCommand(sql, cn)
            'Dim cmd As New SqlCommand("CENTROCOSTOBUSQUEDAREGISTROPARAMODIFICAR", cn)
            'cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@centrocostocodigo", CentroCostoCodigo)
            'Dim dr As npsqldatareader()
            Dim dr As NpgsqlDataReader
            dr = cmd.ExecuteReader()
            'dr = cmd.ExecuteReader()
            While dr.Read
                modelo.CentroCostoCodigo = dr(0).ToString
                modelo.CentroCostoNombre = dr(1).ToString
                modelo.CentroCostoMonto = dr(2).ToString
                modelo.CentroCostoResponsable = dr(3).ToString
            End While
            dr.Close()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function CENTROCOSTO_ACTUALIZAR(ByVal modelo As V_CENTROCOSTO)
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("CENTROCOSTOACTUALIZAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", modelo.CentroCostoCodigo)
            cmd.Parameters.AddWithValue("@CENTROCOSTONombre", modelo.CentroCostoNombre)
            cmd.Parameters.AddWithValue("@CENTROCOSTOMonto", modelo.CentroCostoMonto)
            cmd.Parameters.AddWithValue("@CENTROCOSTOResponsable", modelo.CentroCostoResponsable)

            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function CENTROCOSTO_ELIMINAR(ByVal modelo As V_CENTROCOSTO) As V_CENTROCOSTO
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("CENTROCOSTOELIMINAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", modelo.CentroCostoCodigo)
            Dim registroafectado = cmd.ExecuteNonQuery
            If registroafectado <> 1 Then
                Throw New DAOExcepcion("Centro de Costo Eliminado")
            End If
            cn.Close()
        Catch ex As Exception

        End Try
        Return modelo
    End Function

End Class
