
<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Clientes.aspx.vb" Inherits="AbrillNegocios.Clientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset class="login">
       <legend><h2 class="form__titulo">PERSONAS</h2></legend>

       <div class="conternedor-inputss">
       <asp:Button ID="ButtoEviar" runat="server" Text="Agregar" class="btn-enviar" OnClientClick='redirect()'/> 
       <asp:Button ID="Button1" runat="server" Text="Modificar" class="btn-enviar"/>
       <asp:Button ID="Button2" runat="server" Text="Enviar" class="btn-enviar"/>
       <asp:Button ID="ButtoBuscar" runat="server" Text="Buscar" class="btn-enviar"/>       
           </div>

        <div class="conternedor-inputs">
        <asp:GridView ID="GridClientes" runat="server" 
           BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" 
           CellPadding="2" ForeColor="Black" GridLines="None" HorizontalAlign="Center">
               <AlternatingRowStyle BackColor="PaleGoldenrod" />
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
           </div>
       </fieldset> 
   
  

</asp:Content>
