<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="Aportaciones.aspx.vb" Inherits="SisMixtoIndividual.Aportaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
    .style5
    {
        width: 93%;
    }
    .style18
    {
        width: 38%;
    }
    .style19
    {
        color: #009900;
    }
    .style12
{
    width: 102%;
}
.style11
{
    color: #0066FF;
}
    .style21
    {
        width: 76px;
    }
    .style10
{
    color: #0000FF;
}
    .style22
    {
        width: 663px;
    }
    .style23
    {
        width: 100%;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <table class="style5">
        <tr>
            <td class="style22">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="style22">
                        <table class="style18">
                            <tr class="style19">
                                <td>Mes de pago</td>
                                <td>Año de pago</td>
                                <td>Identificador</td>
                            </tr>
                            <tr>
                                <td>
    <asp:TextBox ID="txtMes" runat="server" Width="94px"></asp:TextBox>
                                </td>
                                <td>
                <asp:TextBox ID="txtAño" runat="server" Width="95px"></asp:TextBox>
                                </td>
                                <td>
                <asp:TextBox ID="txtIdentificador" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                            <asp:Button ID="cmdCalcularAportacionesIdentificador" runat="server" 
                                Text="Calcular aportaciones loop Identificador" Width="260px" />
                                </td>
                            </tr>
                        </table>
                        </td>
            <td>
                <asp:Label ID="lblMensaje" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
        </tr>
        <tr>
            <td class="style22">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="style22">
            <table class="style5">
                <tr>
                    <td>
                        <span class="style10">Rango de años</td>
                    <td>Rango de meses</span></td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <table class="style12">
                            <tr class="style11">
                                <td>Año de incio</td>
                                <td>año final</td>
                            </tr>
                            <tr>
                                <td>
                                <asp:TextBox ID="txtAñoInicio" runat="server" Width="50px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                    ControlToValidate="txtAñoInicio" ErrorMessage="Indique año de inicio" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                                <td>
                                <asp:TextBox ID="txtAñoFin" runat="server" Width="50px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="txtAñoFin" ErrorMessage="Indique año de fin" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                        </td>
                    <td>
                        <table class="style12">
                            <tr class="style11">
                                <td>Mes inicio</td>
                                <td class="style21">Mes final</td>
                            </tr>
                            <tr>
                                <td>
                                <asp:TextBox ID="txtMesInicio" runat="server" Width="52px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                    ControlToValidate="txtMesInicio" ErrorMessage="Indique mes de inicio" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                                <td class="style21">
                                <asp:TextBox ID="txtMesFin" runat="server" Width="55px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                    ControlToValidate="txtMesFin" ErrorMessage="Indique mes de fin" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                        </td>
                    <td>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" 
                        ForeColor="#CC0000" ValidationGroup="loop" Width="251px"></asp:ValidationSummary>
                        </td>
                </tr>
            </table>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="style22">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="style22">
            <table class="style23">
                <tr>
                    <td>
                        <strong>Loop para calculo de aportaciones debe indicar los rangos de año y meses</strong></td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatColumns="3" 
                                    RepeatDirection="Horizontal" style="color: #000099" Width="426px">
                                    <asp:ListItem Value="01">Id 01</asp:ListItem>
                                    <asp:ListItem Value="02">Id 02</asp:ListItem>
                                    <asp:ListItem Value="03">Id 03</asp:ListItem>
                                    <asp:ListItem Value="04">Id 04</asp:ListItem>
                                    <asp:ListItem Value="05">Id 05</asp:ListItem>
                                    <asp:ListItem Value="06">Id 06</asp:ListItem>
                                    <asp:ListItem Value="07">Id 07</asp:ListItem>
                                    <asp:ListItem Value="09">Id 09</asp:ListItem>
                                    <asp:ListItem Value="99">Letras</asp:ListItem>
                                    <asp:ListItem Value="88">Error</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                    <td>
                                <asp:Button ID="cmdEjecutarLoop" runat="server" 
                    Text="Ejecutar Loop" Width="149px">
                                </asp:Button>
                                </td>
                </tr>
                <tr>
                    <td>
                    <asp:RadioButtonList ID="RadioButtonList2" runat="server" 
                        style="color: #000099">
                        <asp:ListItem Value="08_1">CED 08 00000-00199</asp:ListItem>
                        <asp:ListItem Value="08_2">CED 08 00200-00399</asp:ListItem>
                        <asp:ListItem Value="08_3">CED 08 00400-00599</asp:ListItem>
                        <asp:ListItem Value="08_4">CED 08 00600-00799</asp:ListItem>
                        <asp:ListItem Value="08_5">CED 08 00800-00999</asp:ListItem>
                        <asp:ListItem Value="08_6">CED 08 &gt;1000</asp:ListItem>
                    </asp:RadioButtonList>
                    </td>
                    <td>
                    <asp:Button ID="cmdLoop08" runat="server" Text="Ejecutar Loop 08"></asp:Button>
                    </td>
                </tr>
            </table>
            </td>
            <td>
            <table class="style23">
                <tr>
                    <td>
                        <asp:Label ID="lblIniciox" runat="server"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblFinx" runat="server"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
                            <asp:Label ID="lblInicio" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
                            <asp:Label ID="lblFin" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
                            <asp:Label ID="lblComentario" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
    <asp:Label ID="lblDiasMes" runat="server" ForeColor="#0000CC"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
            </table>
            </td>
        </tr>
        <tr>
            <td class="style22">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>

