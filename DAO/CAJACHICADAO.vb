Imports Npgsql

Public Class CAJACHICADAO
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function CAJACHICA_OBTENERNOMBRE(ByVal CajaChicaCodigo As String) As V_CAJACHICA
        Dim modelo As New V_CAJACHICA
        Try
            cn.Open()
            Dim sql As String = "select cajachicacodigo,centrocostocodigo,unidadcodigo,cajachicaconcepto,cajachicamonto,cajachicafecha,cajachicaresponsable,categoriacodigo,estadorendicioncodigo,cajachicarendiciondocumento,cajachicarazonsocial,tipofinanciamientocodigo,financiamientocodigo from CAJACHICA where cajachicacodigo=@cajachicacodigo"
            Dim cmd As New NpgsqlCommand(sql, cn)
            'Dim cmd As New SqlCommand("CAJACHICABUSQUEDAREGISTROPARAMODIFICAR", cn)
            'cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@cajachicacodigo", CajaChicaCodigo)
            Dim dr As NpgsqlDataReader
            dr = cmd.ExecuteReader()
            While dr.Read
                modelo.CAJACHICACodigo = dr(0).ToString
                modelo.CENTROCOSTOCodigo = dr(1).ToString
                modelo.UNIDADCodigo = dr(2).ToString
                modelo.CAJACHICAConcepto = dr(3).ToString
                modelo.CAJACHICAMonto = dr(4).ToString
                modelo.CAJACHICAFecha = dr(5).ToString
                modelo.CAJACHICAResponsable = dr(6).ToString
                modelo.CATEGORIACodigo = dr(7).ToString
                modelo.ESTADORENDICIONCodigo = dr(8).ToString
                modelo.RendicionDocumento = dr(9).ToString
                modelo.RazonSocial = dr(10).ToString
                modelo.TIPOFINANCIAMIENTOCodigo = dr(11).ToString
                modelo.FINANCIAMIENTOCodigo = dr(12).ToString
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
