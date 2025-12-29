<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="CalculoMetodoSimple.aspx.vb" Inherits="SisMixtoIndividual.CalculoMetodoSimple" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style5
        {
            width: 46%;
        }
        .style6
        {
            width: 194px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <br />
    CALCULAR RENDIMIENTOS ETAPA 1<br />
    <br />
    <table class="style5">
        <tr>
            <td class="style6">
                Identificador</td>
            <td>
                <asp:Label ID="lblInicio" runat="server"></asp:Label>
                <asp:Label ID="lblFin" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Button ID="cmdCalcularBatch" runat="server" Text="cmdCalcularBatch" />
            </td>
        </tr>
        <tr>
            <td class="style6">
                <asp:TextBox ID="txtIdentificador" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </td>
            <td>
    <asp:Button ID="cmdCargarAportaciones" runat="server" Text="Calcular Rendimientos Etapa1" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="gvAportaciones" runat="server" CellPadding="4" 
        ForeColor="#333333" GridLines="None">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>
    <br />
</asp:Content>

