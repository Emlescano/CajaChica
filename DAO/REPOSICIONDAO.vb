Imports System.Data.SqlClient

Public Class REPOSICIONDAO
    Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Public Function REPOSICION_OBTENERNOMBRE(ByVal ReposicionCodigo As String) As V_REPOSICION
        Dim modelo As New V_REPOSICION
        Try
            cn.Open()
            Dim cmd As New SqlCommand("REPOSICIONBUSQUEDAREGISTROPARAMODIFICAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@REPOSICIONCAJACHICACodigo", ReposicionCodigo)
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader()
            While dr.Read
                modelo.REPOSICIONCodigo = dr(0).ToString
                modelo.REPOSICIONConcepto = dr(1).ToString
                modelo.REPOSICIONFecha = dr(2).ToString
                modelo.REPOSICIONMonto = dr(3).ToString
                'modelo.CAJACHICACodigo = dr(4).ToString
                modelo.UNIDADCodigo = dr(5).ToString

            End While
            dr.Close()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function REPOSICION_ACTUALIZAR(ByVal modelo As V_REPOSICION)
        Try
            cn.Open()
            Dim cmd As New SqlCommand("REPOSICIONACTUALIZAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = cn
            cmd.Parameters.AddWithValue("@REPOSICIONCodigo", modelo.REPOSICIONCodigo)
            cmd.Parameters.AddWithValue("@REPOSICIONConcepto", modelo.REPOSICIONConcepto)
            cmd.Parameters.AddWithValue("@REPOSICIONFecha", modelo.REPOSICIONFecha)
            cmd.Parameters.AddWithValue("@REPOSICIONMonto", modelo.REPOSICIONMonto)
            'cmd.Parameters.AddWithValue("@CAJACHICACodigo", modelo.CAJACHICACodigo)
            cmd.Parameters.AddWithValue("@UNIDADCodigo", modelo.UNIDADCodigo)
            cmd.ExecuteNonQuery()
            cn.Close()
        Catch ex As Exception
        End Try
        Return modelo
    End Function
    Public Function CAJACHICA_ELIMINAR(ByVal modelo As V_REPOSICION) As V_REPOSICION
        Try
            cn.Open()
            Dim cmd As New SqlCommand("REPOSICIONELIMINAR", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@REPOSICIONCodigo", modelo.REPOSICIONCodigo)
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
