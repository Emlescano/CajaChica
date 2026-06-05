<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MantCentroCosto.aspx.vb" Inherits="AbrillNegocios.MantCentroCosto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Formulario de Registro</h1> 

<fieldset class="login">
    <legend><h2 class="form__titulo">CENTRO DE COSTO</h2>
        <p class="form__titulo">&nbsp;</p></legend>
        <div class="conternedor-inputs">
        <asp:Label ID="Label1" runat="server" Text="CODIGO CENTRO COSTO"></asp:Label>
            <br />
        <asp:TextBox ID="TxtCentroCostoCodigo" runat="server" Width="30%"></asp:TextBox>
            <br />
            <br />
            NOMBRE<br />
        <asp:TextBox ID="TxtNombre" runat="server" Width="96%"></asp:TextBox>
        
            MONTO&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <br />
            <asp:TextBox ID="TxtMonto" runat="server"></asp:TextBox>
            <br />
            <br />
            RESPONSABLE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
            <asp:TextBox ID="TxtResponsable" runat="server" Width="398px"></asp:TextBox>
    </div>
    <asp:Button ID="ButtonEnviar" runat="server" Text="GRABAR" class="btn-enviar"/> 
    <asp:Button ID="ButtonModificar" runat="server" Text="MODIFICAR" class="btn-enviar"/>       
    <asp:Button ID="BtnRegresar" runat="server" Text="REGRESAR" class="btn-enviar"/>       

    <asp:Button ID="BtnEliminar" runat="server" Text="ELIMINAR" 
        class="btn-enviar"/>       

</fieldset> 
    <asp:GridView ID="GVFacultad" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center">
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
        <Columns>              
            <asp:Templatefield headertext="Editar">
                <itemtemplate>
                    <a href="Bancosaspx.aspx?idc=<%# DataBinder.Eval(Container.DataItem,"Codigo") %>"><img class="" src="\imgen\editar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
                <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
            </asp:Templatefield>
            <asp:Templatefield headertext="Eliminar">
                <itemtemplate>
                    <a href="Bancosaspx.aspx?idc=<%# DataBinder.Eval(Container.DataItem,"Codigo") %>"><img class="" src="\imgen\eliminar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
            </asp:Templatefield>
        </Columns>
    </asp:GridView>

</asp:Content>
