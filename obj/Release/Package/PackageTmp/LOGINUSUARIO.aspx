<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="LOGINUSUARIO.aspx.vb" Inherits="AbrillNegocios.LOGINUSUARIO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>INGRESO DE USUARIO</title>
    <style type="text/css">
        #form1 {
            height: 659px;
        }
    </style>
    </head>
<body>
    <form id="form1" runat="server"  enableviewstate="True" submitdisabledcontrols="False" style="background-image: url('imgen/Logo.jpg')">
        <asp:Login ID="Login1" runat="server" BackColor="#F7F7DE" BorderColor="#CCCC99" BorderStyle="Solid" BorderWidth="1px" Font-Names="Verdana" Font-Size="10pt" Height="246px" Width="430px">
            <TitleTextStyle BackColor="#6B696B" Font-Bold="True" ForeColor="#FFFFFF" />
        </asp:Login>
        <br />
    </form>
</body>
</html>
