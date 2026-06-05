<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Bancosaspx.aspx.vb" Inherits="AbrillNegocios.Bancosaspx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h1>Formulario de Registro</h1> 

<fieldset class="login">
    <legend>
        <h2 class="form__titulo">BANCOS</h2>
    </legend>
    <div class="conternedor-inputs">
        <asp:Label ID="Label1" runat="server" Text="Label">Nombre Banco</asp:Label><asp:TextBox ID="TextNombre" runat="server" Width="96%"></asp:TextBox>
        <asp:Label ID="Label2" runat="server" Text="Label">Dirección</asp:Label>
        <br />
        <asp:TextBox ID="TextDireccion" runat="server" Width="96%">  </asp:TextBox>
        <br />
        <asp:Label ID="Label3" runat="server" Text="Label">Telefono</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label4" runat="server" Text="Label">Numero de Cuenta</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label5" runat="server" Text="Label">Fecha</asp:Label>
        <br />
        <asp:TextBox ID="TextTelefono" runat="server"  Width="30%" Height="27px"></asp:TextBox>
        &nbsp; <asp:TextBox ID="TextNCuenta" runat="server"  Width="30%" Height="27px"></asp:TextBox>
        &nbsp; <asp:TextBox ID="TextFecha" runat="server"  Width="34%" type="date"></asp:TextBox>
        <asp:Label ID="Label6" runat="server" Text="Label">Representante</asp:Label><asp:TextBox ID="TextRepre" runat="server" Width="96%"></asp:TextBox>
        <asp:Label ID="Label7" runat="server" Text="Label">Pagina Web</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label8" runat="server" Text="Label">Celular</asp:Label>
        <br />
        <asp:TextBox ID="TextWeb" runat="server" Width="47%"></asp:TextBox>
        &nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="TextCel" runat="server" Width="46%"></asp:TextBox>    
    </div>
</fieldset> 
       <asp:Button ID="ButtoEviar" runat="server" Text="Enviar" class="btn-enviar"/> 
       <asp:Button ID="ButtoBuscar" runat="server" Text="Buscar" class="btn-enviar"/> 
              
       

    
    <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" 
        GridLines="None" HorizontalAlign="Center">
        <AlternatingRowStyle BackColor="White" />
        <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
        <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
        <SortedAscendingCellStyle BackColor="#FDF5AC" />
        <SortedAscendingHeaderStyle BackColor="#4D0000" />
        <SortedDescendingCellStyle BackColor="#FCF6C0" />
        <SortedDescendingHeaderStyle BackColor="#820000" />
    </asp:GridView>

</asp:Content>
