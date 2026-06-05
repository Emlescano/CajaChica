<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SolicitudEncargoInterno.aspx.vb" Inherits="AbrillNegocios.SolicitudEncargoInterno" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <fieldset class="login">
    <legend><h2 class="form__titulo">SOLICITUD DE ENCARGO INTERNO</h2>
    </legend>
    <div class="conternedor-inputs">

       <asp:TextBox ID="TxtNombreCamal" runat="server" class="input-30" Width="302px">Nombre</asp:TextBox>
        <br />

        <asp:Button ID="BtnAgregar" runat="server" Text="AGREGAR" class="btn-enviar"/> 
        <asp:Button ID="BtnBuscar" runat="server" Text="BUSCAR" class="btn-enviar"/>       
        <br />
    <asp:GridView ID="GVCamales" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" HorizontalAlign="Center">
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
                    <a href='MantEncargoInterno.aspx?idc=<%# DataBinder.Eval(Container.DataItem, "Codigo") %>'><img class="" src="\imgen\editar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
                <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
            </asp:Templatefield>
            <asp:Templatefield headertext="Eliminar">
                <itemtemplate>
                    <a href='MantEncargoInterno.aspx?idc=<%# DataBinder.Eval(Container.DataItem, "Codigo") %>'><img class="" src="\imgen\eliminar.jpg" alt="" width="15" height="15" /></a>
                </itemtemplate>
            </asp:Templatefield>
            <asp:Templatefield headertext="Registar Rendición">
    <itemtemplate>
        <a href='MantRegistroEncargoInterno.aspx?idc=<%# DataBinder.Eval(Container.DataItem, "Codigo") %>'><img class="" src="\imgen\eliminar.jpg" alt="" width="15" height="15" /></a>
    </itemtemplate>
</asp:Templatefield>
        </Columns>
    </asp:GridView>

    </div>
</fieldset> 
    
</asp:Content>

