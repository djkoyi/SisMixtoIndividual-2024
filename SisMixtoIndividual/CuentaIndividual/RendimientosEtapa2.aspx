<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="RendimientosEtapa2.aspx.vb" Inherits="SisMixtoIndividual.RendimientosEtapa2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style7
        {
            width: 288px;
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
        .style18
    {
        width: 57%;
    }
    .style22
    {
        height: 21px;
    }
    .style23
    {
        color: #000099;
    }
    .style24
    {
        height: 21px;
        width: 292px;
    }
    .style25
    {
        width: 292px;
    }
    .style26
    {
        color: #0000CC;
    }
    .style27
    {
        width: 100%;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <p>CALCULAR RENDIMIENTOS ETAPA 2</p>
                <table class="style2" style="width: 678px">
                    <tr>
                        <td colspan="2">
                <asp:Label ID="lblMensaje" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                        <td class="style7">
                        <span class="style26">Identificador</span><asp:TextBox ID="txtIdentificador" 
                        runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        <asp:Label ID="lblInicio" runat="server" style="color: #000099"></asp:Label>
                        </td>
                        <td class="style17">
                        <asp:Label ID="lblFin" runat="server" style="color: #000099"></asp:Label>
                        </td>
                        <td class="style7">
                        <asp:Button ID="cmdCalcularIndividual" runat="server" 
                        Text="Calcular idindividual"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td class="style20" colspan="3">
                        <strong>Loop para calculo de rendimientos de la etapa2 debe indicar los rangos de año y meses<br>
                        La etapa 2 esta vigente desde 1 de agosto de 2008 hasta la fecha</strong></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        <table class="style18">
                            <tr class="style23">
                                <td>Mes Aporte Inicio</td>
                                <td>Mes Aporte Fin</td>
                                <td>Año Aporte</td>
                            </tr>
                            <tr>
                                <td>
                                <asp:TextBox ID="txtMesAporteInicio" runat="server" Width="58px"></asp:TextBox>
                                </td>
                                <td>
                                <asp:TextBox ID="txtMesAporteFin" runat="server" Width="61px"></asp:TextBox>
                                </td>
                                <td>
                                <asp:TextBox ID="txtAñoAporte" runat="server" Width="69px"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        &nbsp;</td>
                    </tr>
                </table>
                        <table class="style18">
                            <tr>
                                <td class="style24">
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatColumns="3" 
                                    RepeatDirection="Horizontal" Width="257px">
                                    <asp:ListItem Value="01">Id 01</asp:ListItem>
                                    <asp:ListItem Value="02">Id 02</asp:ListItem>
                                    <asp:ListItem Value="03" Enabled="False">Id 03</asp:ListItem>
                                    <asp:ListItem Value="04">Id 04</asp:ListItem>
                                    <asp:ListItem Value="05">Id 05</asp:ListItem>
                                    <asp:ListItem Value="06" Enabled="False">Id 06</asp:ListItem>
                                    <asp:ListItem Value="07">Id 07</asp:ListItem>
                                    <asp:ListItem Enabled="False" Value="08">Id 08</asp:ListItem>
                                    <asp:ListItem Value="09">Id 09</asp:ListItem>
                                    <asp:ListItem Value="99">Letras</asp:ListItem>
                                    <asp:ListItem Value="10">Id 10</asp:ListItem>
                                    <asp:ListItem Value="11">Id 11</asp:ListItem>
                                    <asp:ListItem Value="12">Id 12</asp:ListItem>
                                    <asp:ListItem Value="13">Id 13</asp:ListItem>
                                    <asp:ListItem Value="14">Id 14</asp:ListItem>
                                    <asp:ListItem Value="P">Pasaportes</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td class="style22">
                                <table class="style27">
                                    <tr>
                                        <td>
                                <asp:Button ID="cmdEjecutarLoop" runat="server" Text="Ejecutar Loop">
                                </asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidadLoop" runat="server" Text="Morosidad"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="style24">
                                <asp:RadioButtonList ID="RadioButtonList4" runat="server" RepeatColumns="3" 
                                    RepeatDirection="Horizontal" Width="257px">
                                    <asp:ListItem Value="Id 15 - 30">Id 15 - 30</asp:ListItem>
                                    <asp:ListItem Value="Id 31 - 45">Id 31 - 45</asp:ListItem>
                                    <asp:ListItem Value="Id 46 - 60">Id 46 - 60</asp:ListItem>
                                    <asp:ListItem>Id 61 - 75</asp:ListItem>
                                    <asp:ListItem Value="Id 76 - 99">Id 76 - 99</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td class="style22">
                                <table class="style27">
                                    <tr>
                                        <td>
                                        <asp:Button ID="cmdEjecutar15_99" runat="server" Text="Ejecutar Loop 15 - 99">
                                        </asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidad15_99" runat="server" Text="Morosidad 15-99">
                                        </asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="style25">
                    <asp:RadioButtonList ID="RadioButtonList2" runat="server" 
                        style="color: #000099">
                        <asp:ListItem Value="08_0">CED 08 00000-00099</asp:ListItem>
                        <asp:ListItem Value="08_1">CED 08 00100-00199</asp:ListItem>
                        <asp:ListItem Value="08_2">CED 08 00200-00299</asp:ListItem>
                        <asp:ListItem Value="08_3">CED 08 00300-00399</asp:ListItem>
                        <asp:ListItem Value="08_4">CED 08 00400-00499</asp:ListItem>
                        <asp:ListItem Value="08_5">CED 08 00500-00599</asp:ListItem>
                        <asp:ListItem Value="08_6">CED 08 00600-00699</asp:ListItem>
                        <asp:ListItem Value="08_7A">CED 08 00700-00749</asp:ListItem>
                        <asp:ListItem Value="08_7B">CED 08 00750-00799</asp:ListItem>
                        <asp:ListItem Value="08_8B">CED 08 00850-00899</asp:ListItem>
                        <asp:ListItem Value="08_9">CED 08 00900-00999</asp:ListItem>
                        <asp:ListItem Value="08_N">CED 08 01000- N</asp:ListItem>
                    </asp:RadioButtonList>
                                </td>
                                <td>
                                <table class="style27">
                                    <tr>
                                        <td>
                                <asp:Button ID="cmdLoop08" runat="server" Text="Ejecutar Loop 08"></asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidad08" runat="server" Text="Morosidad 08"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="style25">
                                <asp:RadioButtonList ID="RadioButtonList3" runat="server" 
                                    style="color: #006666">
                                    <asp:ListItem Value="08_A1">CED 08 00800-00804</asp:ListItem>
                                    <asp:ListItem Value="08_A2">CED 08 00805-00809</asp:ListItem>
                                    <asp:ListItem Value="08_A3">CED 08 00810-00814</asp:ListItem>
                                    <asp:ListItem Value="08_A4">CED 08 00815-00819</asp:ListItem>
                                    <asp:ListItem Value="08_A5">CED 08 00820-00824</asp:ListItem>
                                    <asp:ListItem Value="08_A6">CED 08 00825-00829</asp:ListItem>
                                    <asp:ListItem Value="08_A7">CED 08 00830-00834</asp:ListItem>
                                    <asp:ListItem Value="08_A8">CED 08 00835-00839</asp:ListItem>
                                    <asp:ListItem Value="08_A9">CED 08 00840-00844</asp:ListItem>
                                    <asp:ListItem Value="08_A10">CED 08 00845-00849</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td>
                                <table class="style27">
                                    <tr>
                                        <td>
                                        <asp:Button ID="cmdLoop08A" runat="server" Text="Loop 08A"></asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidad08A" runat="server" Text="Morosidad 08A">
                                        </asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="style25">
                                <asp:RadioButtonList ID="RadioButtonList5" runat="server">
                                    <asp:ListItem Value="03A">Id 03-00000 - 00250</asp:ListItem>
                                    <asp:ListItem Value="03B">Id 03-00251 - 00500</asp:ListItem>
                                    <asp:ListItem Value="03C">Id 03-00501 - 00710</asp:ListItem>
                                    <asp:ListItem Value="03D">Id 03-00711 - 00720</asp:ListItem>
                                    <asp:ListItem Value="03E">Id 03-00721 - 00725</asp:ListItem>
                                    <asp:ListItem Value="03F">Id 03-00726 - 00730</asp:ListItem>
                                    <asp:ListItem Value="03G">Id 03-00731 - 99999</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td>
                                <table class="style27">
                                    <tr>
                                        <td>
                                        <asp:Button ID="cmdLoop03" runat="server" Text="Loop 03"></asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidad03" runat="server" Text="Morosidad 03"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="style25">
                                <asp:RadioButtonList ID="RadioButtonList6" runat="server">
                                    <asp:ListItem Value="06A">ID06 000-700</asp:ListItem>
                                    <asp:ListItem Value="06B">ID06 701-709</asp:ListItem>
                                    <asp:ListItem Value="06C">ID06 710-712</asp:ListItem>
                                    <asp:ListItem Value="06D">ID06 713-715</asp:ListItem>
                                    <asp:ListItem Value="06E">ID06 716-99999</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                                <td>
                                <table class="style27">
                                    <tr>
                                        <td>
                                        <asp:Button ID="cmdLoop06" runat="server" Text="Loop06"></asp:Button>
                                        </td>
                                        <td>
                                        <asp:Button ID="cmdMorosidad06" runat="server" Text="Morosidad 06"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                                </td>
                            </tr>
                        </table>
                        </asp:Content>

