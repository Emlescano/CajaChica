<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Vehiculos.aspx.vb" Inherits="AbrillNegocios.Vehiculos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h1>Formulario de Registro</h1>
    <fieldset class="login">
       <legend><h2 class="form__titulo">VEHICULOS</h2></legend>

       <div class="conternedor-inputs">
           <asp:Label ID="Label1" runat="server" Text="Label"  Width="49%"> Placa:</asp:Label>
           <asp:Label ID="Label2" runat="server" Text="Label" Width="49%"> Marca:</asp:Label>
       <asp:TextBox ID="TextPlaca" runat="server"  Width="47%"></asp:TextBox>
       <asp:TextBox ID="TextMarca" runat="server"  Width="47%"> </asp:TextBox>

           <asp:Label ID="Label3" runat="server" Text="Label"  Width="49%">Modelo</asp:Label>
           <asp:Label ID="Label4" runat="server" Text="Label"  Width="49%">Certificado de Inscripción </asp:Label>
       <asp:TextBox ID="TextModelo" runat="server"  Width="47%"> </asp:TextBox>
       <asp:TextBox ID="TextCIncri" runat="server"  Width="47%"> </asp:TextBox>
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
