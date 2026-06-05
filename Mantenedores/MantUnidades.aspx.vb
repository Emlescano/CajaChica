Imports Npgsql
Public Class Compras
    Inherits System.Web.UI.Page
    Public cn As New NpgsqlConnection(ConfigurationManager.ConnectionStrings("Cnx").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim sq As String = "select CentroCostoCodigo as CODIGO,CentroCostoNombre as NOMBRE from CENTROCOSTO"
            Dim ql As New NpgsqlDataAdapter(sq, cn)
            Dim pd As New DataTable
            ql.Fill(pd)
            Me.DDLCentroCosto.DataSource = pd
            DDLCentroCosto.DataValueField = "CODIGO"
            DDLCentroCosto.DataTextField = "NOMBRE"
            DDLCentroCosto.DataBind()


            Dim negocio As New UnidadNegocio
            Dim UnidadCodigo = Request.Params.Get("idc")
            TxtCodigo.Text = UnidadCodigo
            Dim modelo = negocio.OBTENER_NOMBREUNIDAD(UnidadCodigo)
            Me.TxtNombre.Text = modelo.UnidadNombre
            Me.TxtMonto.Text = modelo.UnidadMonto
            Me.DDLCentroCosto.Text = modelo.CentroCostoCodigo
        End If
    End Sub

    Protected Sub BtnGrabar_Click(sender As Object, e As EventArgs) Handles BtnGrabar.Click
        Try
            Try
                cn.Open()
                Dim Sql As String = "INSERT INTO unidad (unidadcodigo,unidadnombre,unidadestado,centrocostocodigo,unidadmonto) 
                                    VALUES (@unidadcodigo,@unidadnombre,@unidadestado,@centrocostocodigo,@unidadmonto)"

                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@unidadcodigo", TxtCodigo.Text)
                    cmd.Parameters.AddWithValue("@unidadnombre", TxtNombre.Text)
                    cmd.Parameters.AddWithValue("@unidadestado", "A")
                    cmd.Parameters.AddWithValue("@centrocostocodigo", DDLCentroCosto.SelectedValue)
                    cmd.Parameters.AddWithValue("@unidadmonto", Val(TxtMonto.Text))

                    cmd.ExecuteNonQuery()
                    MsgBox("Unidad registrado correctamente.")
                End Using

            Catch ex As Exception
            End Try
            'Dim negocio As New UnidadNegocio
            'negocio.INSERTAR_UNIDAD(Me.TxtCodigo.Text, UCase(Me.TxtNombre.Text), UCase(Me.TxtMonto.Text), Me.DDLCentroCosto.SelectedValue)
            'MsgBox("UNIDAD REGISTRADA")
            Response.Redirect("Unidades.ASPX")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BtnModificar_Click(sender As Object, e As EventArgs) Handles BtnModificar.Click
        Try
            Try
                cn.Open()
                Dim Sql As String = "UPDATE unidad set unidadnombre=@unidadnombre,centrocostocodigo=@centrocostocodigo,unidadmonto=@unidadmonto 
                                where unidadcodigo=@unidadcodigo"
                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@unidadcodigo", SqlDbType.VarChar).Value = TxtCodigo.Text
                    cmd.Parameters.AddWithValue("@unidadnombre", SqlDbType.VarChar).Value = TxtNombre.Text
                    cmd.Parameters.AddWithValue("@unidadestado", SqlDbType.VarChar).Value = "A"
                    cmd.Parameters.AddWithValue("@centrocostocodigo", SqlDbType.VarChar).Value = DDLCentroCosto.SelectedValue
                    Dim A As Integer
                    A = CInt(TxtMonto.Text)
                    cmd.Parameters.AddWithValue("@unidadmonto", SqlDbType.Int).Value = A
                    cmd.ExecuteNonQuery()
                    MsgBox("Unidad actualizada correctamente.")
                End Using
            Catch ex As Exception
            End Try
            'Dim negocio As New UnidadNegocio
            'negocio.UNIDAD_ACTUALIZAR(UCase(Me.TxtCodigo.Text), TxtNombre.Text, TxtMonto.Text, UCase(Me.DDLCentroCosto.SelectedValue))
            'MsgBox("se actualizo")
            Response.Redirect("Unidades.ASPX")
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Try
            'Dim negocio As New UnidadNegocio
            'negocio.ELIMINAR_UNIDAD(TxtCodigo.Text)
            'MsgBox("Se elimino")
            Try
                cn.Open()
                Dim Sql As String = "UPDATE centrocosto set centrocostoestado=@centrocostoestado where centrocostocodigo=@centrocostocodigo"

                Using cmd As New NpgsqlCommand(Sql, cn)
                    cmd.Parameters.AddWithValue("@unidadcodigo", SqlDbType.VarChar).Value = TxtCodigo.Text
                    cmd.Parameters.AddWithValue("@unidadestado", SqlDbType.VarChar).Value = "I"
                    cmd.ExecuteNonQuery()
                    MsgBox("Unidad eliminada correctamente.")
                End Using
            Catch ex As Exception
            End Try
            Response.Redirect("Unidades.ASPX")

        Catch ex As Exception
        End Try
    End Sub

    Protected Sub BtnRegresar_Click(sender As Object, e As EventArgs) Handles BtnRegresar.Click
        Response.Redirect("Unidades.aspx")
    End Sub
End Class