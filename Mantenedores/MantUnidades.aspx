<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MantUnidades.aspx.vb" Inherits="AbrillNegocios.Compras" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <fieldset class="login">
    <legend><h2 class="form__titulo">UNIDADES</h2></legend>
    <div class="conternedor-inputs">

        <asp:Label ID="LabelPro" runat="server" Text="CODIGO" Width="14%"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
        <asp:TextBox ID="TxtCodigo" runat="server" CssClass="input-45" Width="154px"></asp:TextBox>
        <br />
        NOMBRE<br />
        <asp:TextBox ID="TxtNombre" runat="server" CssClass="input-45"></asp:TextBox>

        <br />

        <asp:Label ID="Label7" runat="server" Text="MONTO" Width="33%"></asp:Label>
        <br />

        <asp:TextBox ID="TxtMonto" runat="server" Cssclass="input-30" Width="205px"></asp:TextBox>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
        <asp:Label ID="Label8" runat="server" Text="CENTRO DE COSTO" Width="32%"></asp:Label>
        <br />
        <asp:DropDownList ID="DDLCentroCosto" runat="server" Height="28px" Width="242px" DataTextField="CENTROCOSTONombre" DataValueField="CENTROCOSTONombre">
        </asp:DropDownList>
        
        <br />
        <br />
           
       <asp:Button ID="BtnGrabar" runat="server" Text="GRABAR" class="btn-enviar"/> 
       <asp:Button ID="BtnRegresar" runat="server" Text="REGRESAR" class="btn-enviar"/>
       <asp:Button ID="BtnModificar" runat="server" Text="MODIFICAR" class="btn-enviar"/>
       <asp:Button ID="BtnEliminar" runat="server" Text="ELIMINAR" class="btn-enviar"/>

    </div>
    </fieldset>

    <asp:GridView ID="GVPersonal" runat="server" CellPadding="4" ForeColor="#333333" 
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
        <Columns>              
            <asp:Templatefield headertext="Editar">
                <itemtemplate>
                    <a href="Personal.aspx?idc=<%# DataBinder.Eval(Container.DataItem,"Codigo") %>"><img class="" src="\imgen\editar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
                <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
            </asp:Templatefield>
            <asp:Templatefield headertext="Eliminar">
                <itemtemplate>
                    <a href="Personal.aspx?idc=<%# DataBinder.Eval(Container.DataItem,"Codigo") %>"><img class="" src="\imgen\eliminar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
            </asp:Templatefield>
        </Columns>
    </asp:GridView>       

</asp:Content>
