<%@ Page title="Proveedores" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" 
     CodeBehind="Proveedores.aspx.vb" Inherits="AbrillNegocios.WebForm1" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
       <h1>Formulario de Registro</h1>
  
  <fieldset class="login">
       <legend><h2 class="form__titulo">PROVEEDOR</h2></legend>
           
   <div class="conternedor-inputs">
       <asp:Label ID="Label1" runat="server" Text="Label" Width="32%">Razon Social</asp:Label>
       <asp:Label ID="Label2" runat="server" Text="Label" Width="31%">RUC</asp:Label>
       <asp:Label ID="Label3" runat="server" Text="Label" Width="30%">Correo</asp:Label>
       <asp:TextBox ID="TextRSocial" runat="server" Width="30%"> </asp:TextBox>
       <asp:TextBox ID="TextRuc" runat="server" Width="30%">  </asp:TextBox>
       <asp:TextBox ID="Textcorreo" runat="server" type="email" Width="32%">  </asp:TextBox>

       <asp:Label ID="Label4" runat="server" Text="Label"  Width="90%">Dirección</asp:Label>
       <asp:TextBox ID="Textdireccion" runat="server"  Width="96%"> </asp:TextBox>

       <asp:Label ID="Label5" runat="server" Text="Label"  Width="90%"> Nombre Comercial </asp:Label>       
       <asp:TextBox ID="TextNComercial" runat="server" Width="96%"></asp:TextBox>

       <asp:Label ID="Label6" runat="server" Text="Label"  Width="90%">Representante</asp:Label>       
       <asp:TextBox ID="TextRepre" runat="server"  Width="96%">  </asp:TextBox>

       <asp:Label ID="Label7" runat="server" Text="Label" Width="49%">Telefono Fijo</asp:Label>
       <asp:Label ID="Label8" runat="server" Text="Label" Width="49%">Celular</asp:Label> 
       <asp:TextBox ID="TextFijo" runat="server" Width="47%"></asp:TextBox>
       <asp:TextBox ID="TextCel" runat="server" Width="47%"> </asp:TextBox>    
       
       <asp:Label ID="Label9" runat="server" Text="Label" Width="32%">Departamento</asp:Label>
       <asp:Label ID="Label10" runat="server" Text="Label" Width="31%">Provincia</asp:Label>
       <asp:Label ID="Label11" runat="server" Text="Label" Width="30%">Distrito</asp:Label>
       <asp:TextBox ID="TextDepa" runat="server" Width="30%"> </asp:TextBox>
       <asp:TextBox ID="TextProv" runat="server" Width="30%"> </asp:TextBox>
       <asp:TextBox ID="TextDistr" runat="server" Width="32%"> </asp:TextBox>
       
       </fieldset> 
       <asp:Button ID="ButtoEviar" runat="server" Text="Enviar" class="btn-enviar"/> 
       <asp:Button ID="ButtoBuscar" runat="server" Text="Buscar" class="btn-enviar"/> 
              
   </div>
   
   <asp:GridView ID="GridProveedores" runat="server" 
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
   
</asp:Content>