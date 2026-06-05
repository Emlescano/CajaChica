<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SubClientes.aspx.vb" Inherits="AbrillNegocios.SubClientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h1>Formulario de Registro</h1>
    <h2 class="form__titulo">SUB CLIENTE</h2>
    <asp:Label ID="Label1" runat="server" Text="Label"  Width="90%">Selecciona Cliente</asp:Label>
    <asp:DropDownList ID="DropDownList1" runat="server" Width="96%">
    </asp:DropDownList>
    <asp:Label ID="Label2" runat="server" Text="Label"  Width="90%">Selecciona Sub Cliente</asp:Label>
    <asp:DropDownList ID="DropDownList2" runat="server" Width="96%">
    </asp:DropDownList>

    <asp:Button ID="ButtoEviar" runat="server" Text="Asignar" class="btn-enviar"/> 
       <asp:Button ID="ButtoBuscar" runat="server" Text="Rregresar" class="btn-enviar"/> 

</asp:Content>
