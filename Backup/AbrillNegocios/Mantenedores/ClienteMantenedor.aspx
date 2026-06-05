
<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ClienteMantenedor.aspx.vb" Inherits="AbrillNegocios.ClienteMantenedor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       <fieldset class="login">
       <legend><h2 class="form__titulo">CLIENTES-PERSONA</h2></legend>

       <div class="conternedor-inputs">


           <asp:Label ID="Label1" runat="server" Text=" DNI: " Width="49%"></asp:Label>
           <asp:Label ID="Label2" runat="server" Text=" APELLIDO PATERNO: " width="49%"></asp:Label>

       <asp:TextBox ID="TextDNI" runat="server" Width= "47%">  </asp:TextBox>
       <asp:TextBox ID="TextAPaterno" runat="server" Width="47%">   </asp:TextBox>

       <asp:Label ID="Label3" runat="server" Text=" APELLIDO MATERNO: " Width="49%"></asp:Label>
       <asp:Label ID="Label4" runat="server" Text=" NOMBRES: " Width="49%"></asp:Label>

       <asp:TextBox ID="TextAMaterno" runat="server" Width="47%">   </asp:TextBox>
       <asp:TextBox ID="TextNombres" runat="server" Width="47%">  </asp:TextBox>

       <asp:Label ID="Label5" runat="server" Text=" Dirección: " Width="90%"></asp:Label>
       <asp:TextBox ID="Textdireccion" runat="server" Width="96%">  </asp:TextBox>

       <asp:Label ID="Label6" runat="server" Text=" Telefono Fijo: " Width="49%"></asp:Label>
       <asp:Label ID="Label7" runat="server" Text=" Fecha Nacimiento: " Width="49%"></asp:Label>

       <asp:TextBox ID="TextFijo" runat="server" Width="47%"> </asp:TextBox>
       <asp:TextBox ID="TextFNaci" runat="server" Width="47%" type="date"></asp:TextBox>

       <asp:Label ID="Label8" runat="server" Text="  Departamento: " Width="32%"></asp:Label>
       <asp:Label ID="Label9" runat="server" Text=" Provincia: " Width="31%"></asp:Label>
       <asp:Label ID="Label10" runat="server" Text=" Distrito: " Width="31%"></asp:Label>

       <asp:TextBox ID="TextDepa" runat="server" Width="30%"> </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <asp:TextBox ID="TextProv" runat="server" Width="30%"> </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>
       <asp:TextBox ID="TextDistr" runat="server" Width="32%"> </asp:TextBox> <%--DEBE CARGAR DE LA BASE DE DATOS--%>

       <asp:Label ID="Label11" runat="server" Text=" Correo @Electronico: " Width="49%"></asp:Label>
       <asp:Label ID="Label12" runat="server" Text=" Selecciona tipo Persona: " Width="49%"></asp:Label>

       <asp:TextBox ID="TextCorreo" runat="server" type="email" Width="47%">  </asp:TextBox>
       
       <asp:DropDownList ID="DropDownList1" runat="server" Width="48%" 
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
