<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReporteCajaChica.aspx.vb" Inherits="AbrillNegocios.ReporteCajaChica" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <fieldset class="login">
    <legend><h2 class="form__titulo">REPORTE CAJA CHICA</h2>
    </legend>
    <div class="conternedor-inputs">

        <asp:DropDownList ID="DDLReporteCajaChica" runat="server" Height="39px" Width="577px">
        </asp:DropDownList>
        <br />

        <asp:Button ID="BtnBuscar" runat="server" Text="BUSCAR" class="btn-enviar"/>       
    </div>
</fieldset> 
    <asp:GridView ID="GVCamales" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" style="margin-right: 0px; margin-left: 0px;" Width="271px">
        <AlternatingRowStyle BackColor="White" />
        <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
        <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
        <SortedAscendingCellStyle BackColor="#FDF5AC" />
        <SortedAscendingHeaderStyle BackColor="#4D0000" />
        <SortedDescendingCellStyle BackColor="#FCF6C0" />
        <SortedDescendingHeaderStyle BackColor="#820000" HorizontalAlign="Center" VerticalAlign="Top" />
        
    </asp:GridView>

</asp:Content>
