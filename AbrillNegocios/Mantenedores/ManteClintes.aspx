<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ManteClintes.aspx.vb" Inherits="AbrillNegocios.ManteClintes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Formulario de Registro</h1>
    <fieldset class="login">
       <legend><h2 class="form__titulo">CLIENTES-PERSONA</h2></legend>

       <div class="conternedor-inputs">
       <asp:TextBox ID="TextDNI" runat="server" class="input-45"> DNI </asp:TextBox>
       <asp:TextBox ID="TextAPaterno" runat="server" class="input-45"> APELLIDO PATERNO </asp:TextBox>
       <asp:TextBox ID="TextAMaterno" runat="server" class="input-45"> APELLIDO MATERNO </asp:TextBox>
       <asp:TextBox ID="TextNombres" runat="server" class="input-45"> NOMBRES </asp:TextBox>
       <asp:TextBox ID="Textdireccion" runat="server" class="input-96"> Dirección </asp:TextBox>
       <asp:TextBox ID="TextFijo" runat="server" class="input-45">Telefono Fijo</asp:TextBox>
       <asp:TextBox ID="TextFNaci" runat="server" class="input-45" type="date">Fecha Nacimiento</asp:TextBox>
       <asp:TextBox ID="TextDepa" runat="server" class="input-30">Departamento </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <asp:TextBox ID="TextProv" runat="server" class="input-30">Provincia </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <asp:TextBox ID="TextDistr" runat="server" class="input-30">Distrito </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <asp:TextBox ID="TextCorreo" runat="server" type="email" class="input-45"> Correo Electronico @</asp:TextBox>
       
       <asp:DropDownList ID="DropDownList1" runat="server" CssClass="input-45" 
               AutoPostBack="True">
           <asp:ListItem Selected="True" Value="01">Clientes</asp:ListItem>
           <asp:ListItem Value="02">SubClientes</asp:ListItem>
           <asp:ListItem Value="03">Conductor</asp:ListItem>
           <asp:ListItem Value="04">Personal</asp:ListItem>
           </asp:DropDownList>
           <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <%--<asp:DataList ID="DataList1" runat="server"> Seleccionar Categoria O Tipo Persona </asp:DataList>--%>
       <asp:Button ID="ButtoEviar" runat="server" Text="Agregar" class="btn-enviar"/> 
       <asp:Button ID="ButtoLimpiar" runat="server" Text="Limpiar" class="btn-enviar"/>       
       <asp:Button ID="ButtoRregresar" runat="server" Text="Rregresar" class="btn-enviar"/>

       </div>
       </fieldset> 
   

</asp:Content>
