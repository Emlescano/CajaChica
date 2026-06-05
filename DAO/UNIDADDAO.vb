Imports Npgsql
Public Class UNIDADDAO
    Public cn As New npgSqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function OBTENER_NOMBREUNIDAD(ByVal UnidadCodigo As String) As V_UNIDAD
        Dim modelo As New V_UNIDAD
        Try
            cn.Open()
            Dim sql As String = "select unidadcodigo,unidadnombre,unidadmonto,centrocostocodigo from UNIDAD where unidadcodigo=@unidadcodigo"
            'Dim cmd As New NpgsqlCommand("UNIDADBUSQUEDAREGISTROPARAMODIFICAR", cn)
            'cmd.CommandType = CommandType.StoredProcedure
            Dim cmd As New NpgsqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@unidadCodigo", UnidadCodigo)
            Dim dr As NpgsqlDataReader
            dr = cmd.ExecuteReader()
            While dr.Read
                modelo.UnidadCodigo = dr(0).ToString
                modelo.UnidadNombre = dr(1).ToString
                modelo.UnidadMonto = dr(2).ToString
                modelo.CentroCostoCodigo = dr(3).ToString
            End While
            dr.Close()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function ACTUALIZAR_UNIDAD(ByVal modelo As V_UNIDAD)
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("UNIDADACTUALIZAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@UNIDADCodigo", modelo.UnidadCodigo)
            cmd.Parameters.AddWithValue("@UNIDADNombre", modelo.UnidadNombre)
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", modelo.CentroCostoCodigo)
            cmd.Parameters.AddWithValue("@UNIDADMonto", modelo.UnidadMonto)
            'cmd.Parameters.AddWithValue("@GranjaRepresentante", modelo.gran_RepresentanteGranja)
            'cmd.Parameters.AddWithValue("@GranjaTelefono", modelo.gran_TelefonoGranja)
            'cmd.Parameters.AddWithValue("@GranjaFecha", modelo.gran_FechaGranja)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function ELIMINAR_UNIDAD(ByVal modelo As V_UNIDAD) As V_UNIDAD
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("UNIDADELIMINAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@UNIDADCodigo", modelo.UnidadCodigo)
            Dim registroafectado = cmd.ExecuteNonQuery
            If registroafectado <> 1 Then
                Throw New DAOExcepcion("Unidad Eliminada")
            End If
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
End Class
