<%@ Page Language="vb" Debug="true" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReporteRendicionCajaChica.aspx.vb" Inherits="AbrillNegocios.ReporteRendicionCajaChica" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <fieldset class="login">
    <legend><h2 class="form__titulo">RENDICIÓN DE CAJA CHICA</h2>
    </legend>
        <asp:Label ID="Label1" runat="server" Text="MES"></asp:Label>
        <br />
        <asp:DropDownList ID="DropDownList1" runat="server" Height="16px" Width="79px">
            <asp:ListItem Value="1">ENERO</asp:ListItem>
            <asp:ListItem Value="2">FEBRERO</asp:ListItem>
            <asp:ListItem Value="3">MARZO</asp:ListItem>
            <asp:ListItem Value="4">ABRIL</asp:ListItem>
            <asp:ListItem Value="5">MAYO</asp:ListItem>
            <asp:ListItem Value="6">JUNIO</asp:ListItem>
            <asp:ListItem Value="7">JULIO</asp:ListItem>
            <asp:ListItem Value="8">AGOSTO</asp:ListItem>
            <asp:ListItem Value="9">SETIEMBRE</asp:ListItem>
            <asp:ListItem Value="10">OCTUBRE</asp:ListItem>
            <asp:ListItem Value="11">NOVIEMBRE</asp:ListItem>
            <asp:ListItem Value="12">DICIEMBRE</asp:ListItem>
        </asp:DropDownList>
        <asp:Button ID="Button1" runat="server" Text="VER" />
        <div class="conternedor-inputs">

            MES:
            <br />

            <rsweb:ReportViewer ID="ReportViewer1" runat="server" BackColor="" ClientIDMode="AutoID" HighlightBackgroundColor="" InternalBorderColor="204, 204, 204" InternalBorderStyle="Solid" InternalBorderWidth="1px" LinkActiveColor="" LinkActiveHoverColor="" LinkDisabledColor="" PrimaryButtonBackgroundColor="" PrimaryButtonForegroundColor="" PrimaryButtonHoverBackgroundColor="" PrimaryButtonHoverForegroundColor="" SecondaryButtonBackgroundColor="" SecondaryButtonForegroundColor="" SecondaryButtonHoverBackgroundColor="" SecondaryButtonHoverForegroundColor="" SplitterBackColor="" ToolbarDividerColor="" ToolbarForegroundColor="" ToolbarForegroundDisabledColor="" ToolbarHoverBackgroundColor="" ToolbarHoverForegroundColor="" ToolBarItemBorderColor="" ToolBarItemBorderStyle="Solid" ToolBarItemBorderWidth="1px" ToolBarItemHoverBackColor="" ToolBarItemPressedBorderColor="51, 102, 153" ToolBarItemPressedBorderStyle="Solid" ToolBarItemPressedBorderWidth="1px" ToolBarItemPressedHoverBackColor="153, 187, 226" Width="1285px" style="margin-top: 0px">
                <LocalReport ReportPath="Mantenedores\Report1.rdlc">
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DSRendicion" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>

        <br />
        <br />
        <br />
        <br />

            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData" TypeName="AbrillNegocios.CAJACHICA_UNASDataSetTableAdapters.CAJACHICATableAdapter"></asp:ObjectDataSource>

    </div>
</fieldset> 
    
</asp:Content>