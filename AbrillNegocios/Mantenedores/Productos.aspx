<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Productos.aspx.vb" Inherits="AbrillNegocios.Productos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h1>Formulario de Registro</h1>
    
  <fieldset class="login">
       <legend><h2 class="form__titulo">PROUCTOS</h2>
       </legend>
       <div class="conternedor-inputs">

           <asp:Label ID="Label1" runat="server" Text="Label" Width="49%">Nombre:</asp:Label>
           <asp:Label ID="Label2" runat="server" Text="Label" Width="49%">Unidad de Medida: </asp:Label>
       <asp:TextBox ID="TextNombre" runat="server" Width="47%"> </asp:TextBox>
       <asp:TextBox ID="TextUMedida" runat="server" Width="47%"> </asp:TextBox>

           <asp:Label ID="Label3" runat="server" Text="Label" Width="90%">Stock </asp:Label>
       <asp:TextBox ID="TextStock" runat="server" Width="96%"> </asp:TextBox>

           <asp:Label ID="Label4" runat="server" Text="Label" Width="49%">Descripción:</asp:Label>
           <asp:Label ID="Label5" runat="server" Text="Label" Width="49%">Fecha:</asp:Label>
       <asp:TextBox ID="TextDescripcion" runat="server" Width="47%">  </asp:TextBox>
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
