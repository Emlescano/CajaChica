<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Granja.aspx.vb" Inherits="AbrillNegocios.Granja" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h1>Formulario de Registro</h1>
   
<fieldset class="login">
       <legend> <h2 class="form__titulo">GRANJAS</h2></legend>
       <div class="conternedor-inputs">

           <asp:Label ID="Label1" runat="server" Text="Label" Width="49%">Nombre</asp:Label>
           <asp:Label ID="Label2" runat="server" Text="Label" Width="49%">Dirección</asp:Label>
       <asp:TextBox ID="TextNombre" runat="server"  Width="47%"> </asp:TextBox>
       <asp:TextBox ID="TextDireccion" runat="server" Width="47%">  </asp:TextBox>

           <asp:Label ID="Label3" runat="server" Text="Label" Width="90%">Representante</asp:Label>
       <asp:TextBox ID="TextRepre" runat="server" Width="96%">  </asp:TextBox>
           
           <asp:Label ID="Label4" runat="server" Text="Label" Width="49%">Telefono</asp:Label>
           <asp:Label ID="Label5" runat="server" Text="Label" Width="49%">Fecha</asp:Label>
       <asp:TextBox ID="TextTelefono" runat="server" Width="47%">  </asp:TextBox>
       <asp:TextBox ID="TextFecha" type="date" runat="server" Width="47%">  </asp:TextBox>
       
       </fieldset> 
       <asp:Button ID="ButtoEviar" runat="server" Text="Enviar" class="btn-enviar"/> 
       <asp:Button ID="ButtoBuscar" runat="server" Text="Buscar" class="btn-enviar"/> 
              
       </div>

    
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
