<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="RendimientosEtapa1.aspx.vb" Inherits="SisMixtoIndividual.RendimientosEtapa1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style9
        {
            color: #000000;
        }
    .style13
{
        width: 169px;
    }
        .style7
        {
            width: 288px;
        }
        .style18
    {
        width: 100%;
    }
    .style17
    {
        width: 169px;
        color: #0000FF;
    }
    .style20
    {
        color: #660033;
    }
    .style21
    {
        color: #660033;
        width: 540px;
    }
    .style22
    {
        width: 540px;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <p>CALCULAR RENDIMIENTOS ETAPA 1</p>
                <table class="style2">
                    <tr class="style9">
                        <td>
                        <asp:Label ID="lblInicio" runat="server" style="color: #000099"></asp:Label>
                        </td>
                        <td class="style13">
                        <asp:Label ID="lblFin" runat="server" style="color: #000099"></asp:Label>
                        </td>
                        <td class="style7">
                        &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                <asp:Label ID="lblMensaje" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                        <td class="style7">
                        &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                        &nbsp;</td>
                        <td class="style17">
                        &nbsp;</td>
                        <td class="style7">
                        &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style20" colspan="3">
                        &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        <table class="style18">
                            <tr>
                                <td class="style21">
                        <strong>Loop para calculo de rendimientos de la etapa1 <br>La etapa 1 esta vigente desde 
                                2006 hasta 31 de julio de 2008</strong></td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td class="style22">
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatColumns="3" 
                                    RepeatDirection="Horizontal" style="color: #000099" Width="426px">
                                    <asp:ListItem Value="01">Id 01</asp:ListItem>
                                    <asp:ListItem Value="02">Id 02</asp:ListItem>
                                    <asp:ListItem Value="03">Id 03</asp:ListItem>
                                    <asp:ListItem Value="04">Id 04</asp:ListItem>
                                    <asp:ListItem Value="05">Id 05</asp:ListItem>
                                    <asp:ListItem Value="06">Id 06</asp:ListItem>
                                    <asp:ListItem Value="07">Id 07</asp:ListItem>
                                    <asp:ListItem Value="08">Id 08</asp:ListItem>
                                    <asp:ListItem Value="09">Id 09</asp:ListItem>
                                    <asp:ListItem Value="99">Letras</asp:ListItem>
                                    <asp:ListItem Value="P">Pasaportes</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td>
                                <asp:Button ID="cmdEjecutarLoop" runat="server" Text="Ejecutar Loop">
                                </asp:Button>
                                </td>
                            </tr>
                        </table>
                        </td>
                    </tr>
                </table>
                </asp:Content>

