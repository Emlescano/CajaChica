<%@ Page Title="Tipo Proveedores" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" 
CodeBehind="TipoProveedores.aspx.vb" Inherits="AbrillNegocios.TipoProveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Formulario de Registro</h1>
    <h2 class="form__titulo">TIPO PROVEEDOR</h2>
    
    <asp:Label ID="Label1" runat="server" Text="Label"  Width="90%"></asp:Label>
    <asp:TextBox ID="TextDesc" runat="server"  Width="96%">Descripcion</asp:TextBox>
    <asp:Button ID="ButtonEnviar" runat="server" Text="Enviar" class="btn-enviar"/>
    
</asp:Content>
