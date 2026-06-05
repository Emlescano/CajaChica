Imports Npgsql

Public Class laptops
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        litPowerBI.Text = "<iframe width='800' height='600' src='https://app.powerbi.com/reportEmbed?reportId=d79319a8-e39c-4749-907d-d995e2d83556&autoAuth=true&ctid=e28f1285-672f-4894-9f4e-44273bbb676a' frameborder='0' allowFullScreen='true'></iframe>"
        Using cn As New NpgsqlConnection("Host=192.168.10.4;Port=5432;Username=user_patrimony_reports;Password=%&J374Nfso8qxq&%;Database=core_patrimony")
            cn.Open()
            Dim dap As New NpgsqlDataAdapter("SELECT id, register_date, users_id, active_code, 
       responsible_name, final_user,cost_center, physical_location,description,mark, model, series, color,year_acquisition,
       cost_center_name,responsible_name,final_user_dni, final_user_name, physical_location_name
  FROM inventory.inventoryyear
  WHERE DESCRIPTION='COMPUTADORA PERSONAL PORTATIL'", cn)
            Dim dtp As New DataTable
            dap.Fill(dtp)
            GVCamales.DataSource = dtp
            Me.GVCamales.DataBind()
            cn.Close()
        End Using

    End Sub

End Class