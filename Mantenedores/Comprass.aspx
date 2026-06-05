<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Comprass.aspx.vb" Inherits="AbrillNegocios.Comprass" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset class="login">
       <legend>COMPRAS</legend>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
            AllowSorting="True" AutoGenerateColumns="False" 
            BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" 
            CellPadding="2" DataSourceID="SqlDataSource1" ForeColor="Black" 
            GridLines="None">
            <AlternatingRowStyle BackColor="PaleGoldenrod" />
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="serie" HeaderText="serie" SortExpression="serie" />
                <asp:BoundField DataField="numero" HeaderText="numero" 
                    SortExpression="numero" />
                <asp:BoundField DataField="proveedor" HeaderText="proveedor" 
                    SortExpression="proveedor" />
                <asp:BoundField DataField="fechaE" HeaderText="fechaE" 
                    SortExpression="fechaE" />
                <asp:BoundField DataField="pollos" HeaderText="pollos" 
                    SortExpression="pollos" />
                <asp:BoundField DataField="peso" HeaderText="peso" SortExpression="peso" />
                <asp:BoundField DataField="precio" HeaderText="precio" 
                    SortExpression="precio" />
                <asp:BoundField DataField="Conductor" HeaderText="Conductor" 
                    SortExpression="Conductor" />
                <asp:BoundField DataField="Placa" HeaderText="Placa" SortExpression="Placa" />
                <asp:ButtonField ButtonType="Button" CommandName="Edit" Text="Editar" />
                <asp:ButtonField ButtonType="Button" CommandName="Update" Text="Aceptar" />
            </Columns>
            <FooterStyle BackColor="Tan" />
            <HeaderStyle BackColor="Tan" Font-Bold="True" />
            <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" 
                HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
            <SortedAscendingCellStyle BackColor="#FAFAE7" />
            <SortedAscendingHeaderStyle BackColor="#DAC09E" />
            <SortedDescendingCellStyle BackColor="#E1DB9C" />
            <SortedDescendingHeaderStyle BackColor="#C2A47B" />
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:DISTRIBUIDORAPOLLOSConnectionString %>" 
            SelectCommand="SELECT [serie], [numero], [proveedor], [fechaE], [pollos], [peso], [precio], [Conductor], [Placa] FROM [COMPRA]">
        </asp:SqlDataSource>
       </fieldset> 
</asp:Content>
