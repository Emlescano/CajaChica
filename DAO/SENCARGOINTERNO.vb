Imports Npgsql

Public Class SENCARGOINTERNO
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function SENCARGOINTERNO_OBTENERNOMBRE(ByVal CajaChicaCodigo As String) As V_SENCARGOINTERNO
        Dim modelo As New V_SENCARGOINTERNO
        Try
            cn.Open()
            Dim sql As String = "select sencargointernocodigo,sencargointernofechainicio,centrocostocodigo,unidadcodigo,sencargointernoconcepto,tipopersonalcodigo,responsablecodigo,sencargointernomonto,sencargointernofechafin,sencargointernofecharegistro from SENCARGOINTERNO where sencargointernocodigo=@sencargointernocodigo"
            Dim cmd As New NpgsqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@sencargointernocodigo", CajaChicaCodigo)
            Dim dr As NpgsqlDataReader
            dr = cmd.ExecuteReader()
            While dr.Read
                modelo.SENCARGOINTERNOCodigo = dr(0).ToString
                modelo.SENCARGOINTERNOFechaInicio = dr(1).ToString
                modelo.CENTROCOSTOCodigo = dr(2).ToString
                modelo.UNIDADCodigo = dr(3).ToString
                modelo.SENCARGOINTERNOConcepto = dr(4).ToString
                modelo.TIPOPERSONALCodigo = dr(5).ToString
                modelo.RESPONSABLECodigo = dr(6).ToString
                modelo.SENCARGOINTERNOMonto = dr(7).ToString
                modelo.SENCARGOINTERNOFechaFin = dr(8).ToString
                modelo.SENCARGOINTERNOFechaRegistro = dr(9).ToString
            End While
            dr.Close()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function CAJACHICA_ACTUALIZAR(ByVal modelo As V_CAJACHICA)
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("CAJACHICAACTUALIZAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@CAJACHICACodigo", modelo.CAJACHICACodigo)
            cmd.Parameters.AddWithValue("@CENTROCOSTOCodigo", modelo.CENTROCOSTOCodigo)
            cmd.Parameters.AddWithValue("@UNIDADCodigo", modelo.UNIDADCodigo)
            cmd.Parameters.AddWithValue("@CAJACHICAConcepto", modelo.CAJACHICAConcepto)
            cmd.Parameters.AddWithValue("@CAJACHICAMonto", modelo.CAJACHICAMonto)
            cmd.Parameters.AddWithValue("@CAJACHICAFecha", modelo.CAJACHICAFecha)
            cmd.Parameters.AddWithValue("@CAJACHICAResponsable", modelo.CAJACHICAResponsable)
            cmd.Parameters.AddWithValue("@CATEGORIACodigo", modelo.CATEGORIACodigo)
            cmd.Parameters.AddWithValue("@ESTADORENDICIONCodigo", modelo.ESTADORENDICIONCodigo)
            cmd.Parameters.AddWithValue("@TIPOFINANCIAMIENTOCodigo", modelo.TIPOFINANCIAMIENTOCodigo)
            cmd.Parameters.AddWithValue("@FINANCIAMIENTOCodigo", modelo.FINANCIAMIENTOCodigo)
            cmd.Parameters.AddWithValue("@CAJACHICARendicionDocumento", modelo.RendicionDocumento)
            cmd.Parameters.AddWithValue("@CAJACHICARazonSOcial", modelo.RazonSocial)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function CAJACHICA_ELIMINAR(ByVal modelo As V_CAJACHICA) As V_CAJACHICA
        Try
            cn.Open()
            Dim cmd As New NpgsqlCommand("CAJACHICAELIMINAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@CAJACHICACodigo", modelo.CAJACHICACodigo)
            Dim registroafectado = cmd.ExecuteNonQuery
            If registroafectado <> 1 Then
                Throw New DAOExcepcion("Registro Eliminado")
            End If
            cn.Close()
        Catch ex As Exception

        End Try
        Return modelo
    End Function
End Class
