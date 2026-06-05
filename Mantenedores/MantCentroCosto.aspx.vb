Imports Npgsql
Public Class MantCentroCosto
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Public cn As New SqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    'Private dap As New SqlDataAdapter("select * from Usuarios", cn)
    Private ds As New DataSet
    Public c As String
    Public nombreusuario As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim negocio As New CentroCostoNegocio
            Dim CentroCostoCodigo = Request.Params.Get("idc")
            TxtCentroCostoCodigo.Text = CentroCostoCodigo
            Dim modelo = negocio.CENTROCOSTO_OBTENERNOMBRE(CentroCostoCodigo)
            Me.TxtNombre.Text = modelo.CentroCostoNombre
            If Len(CentroCostoCodigo) > 0 Then
                Me.TxtMonto.Enabled = False
            End If

            Me.TxtMonto.Text = modelo.CentroCostoMonto
            Me.TxtResponsable.Text = modelo.CentroCostoResponsable
        End If
    End Sub
    Protected Sub ButtonEnviar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonEnviar.Click
        Try
            cn.Open()
            Dim Sql As String = "INSERT INTO centrocosto (centrocostocodigo,centrocostonombre,centrocostomonto,centrocostoestado,centrocostoresponsable) VALUES (@centrocostocodigo,@centrocostonombre,@centrocostomonto,@centrocostoestado,@centrocostoresponsable)"

            Using cmd As New NpgsqlCommand(Sql, cn)
                cmd.Parameters.AddWithValue("@centrocostocodigo", TxtCentroCostoCodigo.Text)
                cmd.Parameters.AddWithValue("@centrocostonombre", TxtNombre.Text)
                cmd.Parameters.AddWithValue("@centrocostomonto", Val(TxtMonto.Text))
                cmd.Parameters.AddWithValue("@centrocostoestado", "A")
                cmd.Parameters.AddWithValue("@centrocostoresponsable", TxtResponsable.Text)

                cmd.ExecuteNonQuery()

                MsgBox("Centro de costo registrado correctamente.")
            End Using
            cn.Close()
        Catch ex As Exception
        End Try

        Response.Redirect("CentroCosto.ASPX")
    End Sub
    Protected Sub BtnEliminar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnEliminar.Click
        Try
            'Dim negocio As New CentroCostoNegocio
            'negocio.CENTROCOSTO_ELIMINAR(TxtCentroCostoCodigo.Text)
            'MsgBox("Se elimino")
            'Response.Redirect("CentroCosto.ASPX")
            cn.Open()
            Dim Sql As String = "UPDATE centrocosto set centrocostoestado=@centrocostoestado where centrocostocodigo=@centrocostocodigo"

            Using cmd As New NpgsqlCommand(Sql, cn)
                cmd.Parameters.AddWithValue("@centrocostocodigo", SqlDbType.VarChar).Value = TxtCentroCostoCodigo.Text
                cmd.Parameters.AddWithValue("@centrocostoestado", SqlDbType.VarChar).Value = "I"
                cmd.ExecuteNonQuery()
                MsgBox("Centro de costo eliminado correctamente.")
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub ButtonModificar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonModificar.Click
        Try
            cn.Open()
            Dim Sql As String = "UPDATE centrocosto set centrocostonombre=@centrocostonombre,centrocostomonto=@centrocostomonto, centrocostoresponsable=@centrocostoresponsable 
                                where centrocostocodigo=@centrocostocodigo"
            Using cmd As New NpgsqlCommand(Sql, cn)
                cmd.Parameters.AddWithValue("@centrocostocodigo", SqlDbType.VarChar).Value = TxtCentroCostoCodigo.Text
                cmd.Parameters.AddWithValue("@centrocostonombre", SqlDbType.VarChar).Value = TxtNombre.Text
                Dim A As Integer
                A = CInt(TxtMonto.Text)
                cmd.Parameters.AddWithValue("@centrocostomonto", SqlDbType.Int).Value = A
                cmd.Parameters.AddWithValue("@centrocostoestado", SqlDbType.VarChar).Value = "A"
                cmd.Parameters.AddWithValue("@centrocostoresponsable", SqlDbType.VarChar).Value = TxtResponsable.Text
                cmd.ExecuteNonQuery()
                MsgBox("Centro de costo actualizado correctamente.")
            End Using
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub BtnRegresar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles BtnRegresar.Click
        Response.Redirect("CentroCosto.aspx")
    End Sub
End Class