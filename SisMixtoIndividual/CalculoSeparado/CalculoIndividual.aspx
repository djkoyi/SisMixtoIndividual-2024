<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="CalculoIndividual.aspx.vb" Inherits="SisMixtoIndividual.CalculoIndividual" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">

        .style1
        {
            width: 79%;
        }
    .style11
{
    color: #0066FF;
}
    .style10
{
    color: #0000FF;
}
    .style12
    {
        width: 94%;
    }
    .style21
    {
        width: 10px;
    }
        .style18
    {
        width: 99%;
            font-size: x-small;
        }
    .style23
    {
        color: #000099;
    }
        .style27
        {
            height: 25px;
            width: 5px;
        }
        .style28
        {
            width: 10px;
            height: 25px;
        }
        .style31
        {
            width: 142px;
            height: 25px;
            color: #000000;
        }
        .style32
        {
            width: 142px;
        }
        .style33
        {
            width: 5px;
        }
        .style34
        {
            width: 139px;
            height: 25px;
            color: #000000;
        }
        .style35
        {
            width: 139px;
        }
        .style39
        {
            height: 33px;
        }
        .style42
        {
            width: 56%;
        }
        .style44
        {
            width: 632px;
        }
        .style45
        {
            width: 125%;
        }
        .style46
        {
            width: 100%;
        }
        .style47
        {
            width: 391px;
        }
        .style48
        {
            width: 389px;
        }
        .style49
        {
            color: #000000;
        }
        .auto-style1 {
            height: 41px;
        }
        .auto-style2 {
            width: 6px;
        }
        .auto-style3 {
            width: 27%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <table class="style45">
        <tr>
            <td valign="top" class="style48">
                <table class="style12">
                    <tr>
                        <td>
                                        1)</td>
                        <td>
                                        Preparación de datos para calculo de los rendimientos. Para esta función deberá proporcionar el archivo txt proveniente de las cuotas registradas en el mainframe en la cuenta individual.</td>
                    </tr>
                    <tr>
                        <td>
                                        &nbsp;</td>
                        <td>
                                        <asp:FileUpload ID="FileUpload1" runat="server" Height="45px" Width="416px" />
                                        </td>
                    </tr>
                    <tr>
                        <td>
                                        2)</td>
                        <td>
                                        <asp:Button ID="cmdCargaArchivo" runat="server" Text="Carga Archivo" 
                                            Width="300px" />
                                        </td>
                    </tr>
                    <tr>
                        <td>
                                        &nbsp;</td>
                        <td>
                                        <asp:Label ID="Label1" runat="server" style="color: #006600"></asp:Label>
                                        <br />
                                        <asp:Label ID="Label2" runat="server" style="color: #006600"></asp:Label>
                                    </td>
                    </tr>
                    <tr>
                        <td>
                                    3)</td>
                        <td>
                                    Indique cual es el campo que será utilizado como identificador único.<asp:RadioButtonList ID="rblIdentificador" runat="server">
                                        <asp:ListItem Selected="True" Value="1">Cédula</asp:ListItem>
                                        <asp:ListItem Value="2">Seguro Social</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:Button ID="cmdLeerAnchoFijo" runat="server" 
                                    Text="Carga archivo de cta individual" Width="300px"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            Identificador:&nbsp; <asp:Label ID="txtIdentificador" runat="server" 
                                style="font-weight: 700; color: #339933"></asp:Label>
                            <br />
                            Nombre:&nbsp;&nbsp;
                            <asp:Label ID="lblNombre" runat="server" 
                                style="color: #339933; font-weight: 700; font-style: italic; background-color: #FFFFFF"></asp:Label>
                            <br />
                            Total de registros de cuota:
                            <asp:Label ID="lblTotalRegistros" runat="server" 
                                style="font-weight: 700; color: #339933"></asp:Label>
                        </td>
                    </tr>
                    </table>
                                    <asp:Label ID="lblError" runat="server" 
                    style="color: #FF0000"></asp:Label>
            </td>
            <td valign="top" class="style47">
                <table class="style12" __designer:mapid="120">
                    <tr __designer:mapid="121">
                        <td __designer:mapid="122">
                            &nbsp;</td>
                        <td __designer:mapid="122">
                            APORTACIONES</td>
                    </tr>
                    <tr __designer:mapid="121">
                        <td __designer:mapid="122">
                            &nbsp;</td>
                        <td __designer:mapid="122">
                        <span class="style49" __designer:mapid="123">Rango de años</td>
                    </tr>
                    <tr __designer:mapid="124">
                        <td __designer:mapid="125">
                            &nbsp;</td>
                        <td __designer:mapid="125">
                        <span class="style10" __designer:mapid="126">
                        <table class="style12" __designer:mapid="127">
                            <tr class="style11" __designer:mapid="128">
                                <td __designer:mapid="129" class="style49">Año incio</td>
                                <td __designer:mapid="12a">&nbsp;</td>
                                <td __designer:mapid="12b" class="style49">año final</td>
                                <td __designer:mapid="12c">&nbsp;</td>
                            </tr>
                            <tr __designer:mapid="12d">
                                <td __designer:mapid="12e">
                                    <asp:DropDownList ID="ddlAñoInicio" runat="server" 
                                        DataSourceID="SqlDSRangoAños" DataTextField="Año" DataValueField="Año">
                                    </asp:DropDownList>
                                </td>
                                <td __designer:mapid="130">
                        <span class="style10" __designer:mapid="131">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                                    ControlToValidate="ddlAñoInicio" ErrorMessage="Indique año de inicio" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                                <td __designer:mapid="133">
                                    <asp:DropDownList ID="ddlAñoFin" runat="server" DataSourceID="SqlDSRangoAños"
                                        DataTextField="Año" DataValueField="Año">
                                    </asp:DropDownList>
                                </td>
                                <td __designer:mapid="135">
                        <span class="style10" __designer:mapid="136">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                    ControlToValidate="ddlAñoFin" ErrorMessage="Indique año de fin" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                        </td>
                    </tr>
                    <tr __designer:mapid="138">
                        <td __designer:mapid="139">
                            &nbsp;</td>
                        <td __designer:mapid="139">
                        <span class="style49" __designer:mapid="13a">Rango de meses</td>
                    </tr>
                    <tr __designer:mapid="13b">
                        <td __designer:mapid="13c">
                            &nbsp;</td>
                        <td __designer:mapid="13c">
                        <table class="style12" __designer:mapid="13d">
                            <tr class="style11" __designer:mapid="13e">
                                <td class="style34" __designer:mapid="13f">Mes inicio</td>
                                <td class="style27" __designer:mapid="140"></td>
                                <td class="style31" __designer:mapid="141">Mes final</td>
                                <td class="style28" __designer:mapid="142"></td>
                            </tr>
                            <tr __designer:mapid="143">
                                <td class="style35" __designer:mapid="144">
                                    <asp:DropDownList ID="ddlMesInicio" runat="server" 
                                        DataSourceID="SqlDSRangoMeses" DataTextField="Meses" DataValueField="Meses">
                                    </asp:DropDownList>
                                </td>
                                <td class="style33" __designer:mapid="146">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                                    ControlToValidate="ddlMesInicio" ErrorMessage="Indique mes de inicio" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                                <td class="style32" __designer:mapid="148">
                                    <asp:DropDownList ID="ddlMesFin" runat="server" DataSourceID="SqlDSRangoMeses" 
                                        DataTextField="Meses" DataValueField="Meses">
                                    </asp:DropDownList>
                                </td>
                                <td class="style21" __designer:mapid="14a">
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" 
                                    ControlToValidate="ddlMesFin" ErrorMessage="Indique mes de fin" 
                                    ForeColor="#CC0000" ValidationGroup="loop">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                        </td>
                    </tr>
                    <tr __designer:mapid="14c">
                        <td __designer:mapid="14d">
                            &nbsp;</td>
                        <td __designer:mapid="14d">
                            &nbsp;</td>
                    </tr>
                    <tr __designer:mapid="14e">
                        <td __designer:mapid="14f">
                            &nbsp;</td>
                        <td __designer:mapid="14f">
                            <asp:Panel ID="Panel1" runat="server">
                                <table class="style18">
                                    <tr class="style23">
                                        <td class="style49">
                                            Mes Aporte Inicio</td>
                                        <td class="style49">
                                            Mes Aporte Fin</td>
                                        <td class="style49">
                                            Etapa 1</td>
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
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr __designer:mapid="14e">
                        <td __designer:mapid="14f">
                            4)</td>
                        <td __designer:mapid="14f">
                <asp:Button ID="cmdCalcularAportaciones" runat="server" Text="Calculo Aportaciones" 
                    ValidationGroup="loop" Width="267px" />
                        </td>
                    </tr>
                    <tr __designer:mapid="14e">
                        <td __designer:mapid="14f">
                            &nbsp;</td>
                        <td __designer:mapid="14f">
                            <asp:Label ID="lblInicioAportaciones" runat="server" style="color: #0000CC"></asp:Label>
                            <br />
                            <asp:Label ID="lblFinAportaciones" runat="server" style="color: #0000CC"></asp:Label>
                            <br />
                            <asp:Label ID="lblMensajeAportaciones" runat="server" style="color: #0000CC"></asp:Label>
                            <br />
                            <asp:Label ID="lblErrorAportaciones" runat="server" style="color: #FF0000"></asp:Label>
                        </td>
                    </tr>
                    <tr __designer:mapid="14e">
                        <td __designer:mapid="14f" class="auto-style1">
                            Total Aportes:</td>
                        <td __designer:mapid="14f" class="auto-style1">
                            <asp:Label ID="lblTotalAportes" runat="server" style="color: #0000CC"></asp:Label>
                        </td>
                    </tr>
                    <tr __designer:mapid="14e">
                        <td __designer:mapid="14f">
                            Total Salarios</td>
                        <td __designer:mapid="14f">
                            <asp:Label ID="lblTotalSalarios" runat="server" style="color: #0000FF"></asp:Label>
                        </td>
                    </tr>
                    </table>
            </td>
            <td valign="top">
                <table class="style46">
                    <tr>
                        <td class="auto-style2">
                            5)</td>
                        <td>
                            <asp:Label ID="lblFechaTope" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtFechaTope" runat="server" style="color: #0000CC"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" 
                                ControlToValidate="txtFechaTope" 
                                ErrorMessage="Debe indicar fecha tope de cálculo" ForeColor="Red" 
                                ValidationGroup="Rendimientos"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            <asp:RadioButtonList ID="rblFormatoFecha" runat="server">
                                <asp:ListItem Selected="True" Value="1">MM-DD-YYYY</asp:ListItem>
                                <asp:ListItem Value="2">DD-MM-YYYY</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <asp:Label ID="lblInicioRendinientos" runat="server" style="color: #0000CC"></asp:Label>
                            <br />
                            <asp:Label ID="lblFinCalculoEtapa1" runat="server" CssClass="style10"></asp:Label>
                            <br />
                            <asp:Label ID="lblFinRendimientos" runat="server" style="color: #0000CC" CssClass="style10"></asp:Label>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="lblMensajeRendimientos" runat="server" style="color: #0000CC" CssClass="style10"></asp:Label>
                            <br />
                            <asp:Label ID="lblErrorRendimientos" runat="server" style="color: #FF0000"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            <asp:RadioButtonList ID="rblMetodoCalculo" runat="server">
                                <asp:ListItem Selected="True" Value="1">Mensual</asp:ListItem>
                                <asp:ListItem Value="2">Diario</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <asp:Button ID="cmdCalcularRendimientos" runat="server" 
                                Text="Calcular Rendimientos" Width="300px" 
                                ValidationGroup="Rendimientos" />
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            Tipo de Prestación:</td>
                        <td>
                            <asp:DropDownList ID="ddlTipoPrestaciones" runat="server" 
                                DataSourceID="SqlDSTipoPrestaciones" DataTextField="TipoPrestacion" 
                                DataValueField="TipoPrestacion" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            Preparado por:</td>
                        <td>
                            <asp:TextBox ID="txtPreparadoPor" runat="server" style="color: #0000CC"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" 
                                ControlToValidate="txtPreparadoPor" 
                                ErrorMessage="debe indicar quien lo preparo" ForeColor="Red" 
                                ValidationGroup="certificacion"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            Aprobado por:</td>
                        <td>
                            <asp:TextBox ID="txtAprobadoPor" runat="server" style="color: #0000CC"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="lblVariable" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" 
                                ControlToValidate="txtAprobadoPor" ErrorMessage="debe indicar quien lo aprueba" 
                                ForeColor="Red" ValidationGroup="certificacion"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="lblIdReporte" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:LinkButton ID="cmdGenerarCertificacion" runat="server" 
                                ValidationGroup="certificacion">Generar certificación de ahorro</asp:LinkButton>
                            <br />
                            <asp:LinkButton ID="cmdImprimirCertificacion" runat="server">Imprimir certificacion</asp:LinkButton>
                            <br />
                            <asp:LinkButton ID="cmdImprimirAportes" runat="server">Imprimir aportes</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">
                            &nbsp;</td>
                        <td colspan="2">
                            <asp:GridView ID="gvCertificaciones" runat="server" AutoGenerateColumns="False" 
                                BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
                                CellPadding="3" DataKeyNames="IdReporte" DataSourceID="SqlDSCertificaciones" 
                                ForeColor="Black" GridLines="Vertical" style="font-size: x-small" 
                                AllowPaging="True" PageSize="4">
                                <AlternatingRowStyle BackColor="#CCCCCC" />
                                <Columns>
                                    <asp:BoundField DataField="IdReporte" HeaderText="Id Certificacion" 
                                        InsertVisible="False" ReadOnly="True" SortExpression="IdReporte" />
                                    <asp:BoundField DataField="FechaGeneracion" DataFormatString="{0:d}" 
                                        HeaderText="Fecha Generacion" SortExpression="FechaGeneracion" />
                                    <asp:BoundField DataField="PreparadoPor" HeaderText="Preparado Por" 
                                        SortExpression="PreparadoPor" />
                                    <asp:BoundField DataField="AprobadoPor" HeaderText="Aprobado Por" 
                                        SortExpression="AprobadoPor" />
                                    <asp:BoundField DataField="MontoCertificacion" DataFormatString="{0:c}" 
                                        HeaderText="Monto Certificacion" SortExpression="MontoCertificacion" />
                                    <asp:BoundField DataField="TipoPrestacion" HeaderText="Tipo Prestacion" 
                                        SortExpression="TipoPrestacion" />
                                </Columns>
                                <FooterStyle BackColor="#CCCCCC" />
                                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#808080" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#383838" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" class="style48">
            <asp:Button ID="cmdVerFichas" runat="server" Text="Ver cuotas cargadas" 
                    Width="325px">
            </asp:Button>
                        </td>
            <td valign="top" class="style47">
                <asp:Button ID="cmdVerAportacionesResultantes" runat="server" 
                    Text="Ver aportaciones resultantes" Width="325px" />
                        </td>
            <td valign="top">
            <asp:Button ID="cmdVerRendimientos" runat="server" Text="Ver Rendimientos" 
                    Width="325px"></asp:Button>
                        </td>
        </tr>
    </table>
    <p>
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="ViewFichas" runat="server">
            Datos cargados del archivo de texto suministrado<br />
            <asp:GridView ID="gvFichasxImport" runat="server" AutoGenerateColumns="False" 
                DataKeyNames="Id" DataSourceID="SqlDSFichasxImport" Width="1469px">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" 
                        SortExpression="Id">
                    </asp:BoundField>
                    <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                        SortExpression="Identificador">
                    </asp:BoundField>
                    <asp:BoundField DataField="FechaPagoTXT" HeaderText="FechaPagoTXT" 
                        SortExpression="FechaPagoTXT">
                    </asp:BoundField>
                    <asp:BoundField DataField="FechaPago" DataFormatString="{0:d}" 
                        HeaderText="FechaPago" SortExpression="FechaPago">
                    </asp:BoundField>
                    <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                        SortExpression="NPatronal">
                    </asp:BoundField>
                    <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                        SortExpression="MesCuota">
                    </asp:BoundField>
                    <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                        SortExpression="AñoCuota">
                    </asp:BoundField>
                    <asp:BoundField DataField="ClaseSeguro" HeaderText="ClaseSeguro" 
                        SortExpression="ClaseSeguro">
                    </asp:BoundField>
                    <asp:BoundField DataField="NSeguro" HeaderText="NSeguro" 
                        SortExpression="NSeguro">
                    </asp:BoundField>
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre">
                    </asp:BoundField>
                    <asp:BoundField DataField="Salario" DataFormatString="{0:c}" 
                        HeaderText="Salario" SortExpression="Salario">
                    </asp:BoundField>
                    <asp:BoundField DataField="Cedula" HeaderText="Cedula" SortExpression="Cedula">
                    </asp:BoundField>
                    <asp:BoundField DataField="MesPago" HeaderText="MesPago" 
                        SortExpression="MesPago">
                    </asp:BoundField>
                    <asp:BoundField DataField="AñoPago" HeaderText="AñoPago" 
                        SortExpression="AñoPago">
                    </asp:BoundField>
                    <asp:BoundField DataField="FechaCuota" DataFormatString="{0:d}" 
                        HeaderText="FechaCuota" SortExpression="FechaCuota">
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </asp:View>
        <asp:View ID="ViewCuotas" runat="server">
            <asp:GridView ID="gvCuotasCalculadas" runat="server" 
                AutoGenerateColumns="False" CellPadding="4" DataKeyNames="ID" 
                DataSourceID="SqlDSValorCuotaCalculo" ForeColor="#333333" GridLines="None" AllowPaging="True">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" 
                        SortExpression="ID" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
                    <asp:BoundField DataField="SaldoInicial" HeaderText="SaldoInicial" 
                        SortExpression="SaldoInicial" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="AportePagado" HeaderText="AportePagado" 
                        SortExpression="AportePagado" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="InteresNeto" HeaderText="InteresNeto" 
                        SortExpression="InteresNeto" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="SaldoFinal" HeaderText="SaldoFinal" 
                        SortExpression="SaldoFinal" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="NumeroCuotasIniciales" 
                        HeaderText="NumeroCuotasIniciales" SortExpression="NumeroCuotasIniciales" />
                    <asp:BoundField DataField="CuotasDelMes" HeaderText="CuotasDelMes" 
                        SortExpression="CuotasDelMes" />
                    <asp:BoundField DataField="NumeroCuotasFinales" 
                        HeaderText="NumeroCuotasFinales" SortExpression="NumeroCuotasFinales" />
                    <asp:BoundField DataField="ValorCuotaInicial" HeaderText="ValorCuotaInicial" 
                        SortExpression="ValorCuotaInicial" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="ValorCuotaFinal" HeaderText="ValorCuotaFinal" 
                        SortExpression="ValorCuotaFinal" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="RentabilidadMensual" 
                        HeaderText="RentabilidadMensual" SortExpression="RentabilidadMensual" />
                    <asp:BoundField DataField="RentabilidadAcumulada" 
                        HeaderText="RentabilidadAcumulada" SortExpression="RentabilidadAcumulada" />
                    <asp:BoundField DataField="FGIngresosNetoPorInteres" 
                        HeaderText="FGIngresosNetoPorInteres" 
                        SortExpression="FGIngresosNetoPorInteres" />
                    <asp:BoundField DataField="FGNumeroCuotasFinalMes" 
                        HeaderText="FGNumeroCuotasFinalMes" SortExpression="FGNumeroCuotasFinalMes" />
                </Columns>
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
        </asp:View>
        <asp:View ID="ViewAportacionesTemp" runat="server">
            <table class="style2">
                <tr>
                    <td class="style11">Aportaciones TEMP</td>
                    <td class="style10"></td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gvAportacionesTemp" runat="server" 
                        AutoGenerateColumns="False" CellPadding="4" DataKeyNames="ID" 
                        DataSourceID="SqlDSAportacionesTemp" ForeColor="#333333" GridLines="None">
                        <AlternatingRowStyle BackColor="White" />
                        <Columns>
                            <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" 
                                SortExpression="ID" />
                            <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                                SortExpression="Identificador" />
                            <asp:BoundField DataField="FechaPago" HeaderText="FechaPago" 
                                SortExpression="FechaPago" />
                            <asp:BoundField DataField="MontoPago" HeaderText="MontoPago" 
                                SortExpression="MontoPago" />
                            <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                                SortExpression="AñoCuota" />
                            <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                                SortExpression="MesCuota" />
                            <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                                SortExpression="NPatronal" />
                            <asp:BoundField DataField="AñoPago" HeaderText="AñoPago" 
                                SortExpression="AñoPago" />
                            <asp:BoundField DataField="MesPago" HeaderText="MesPago" 
                                SortExpression="MesPago" />
                        </Columns>
                        <EditRowStyle BackColor="#2461BF" />
                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle BackColor="#EFF3FB" />
                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                        <SortedAscendingCellStyle BackColor="#F5F7FB" />
                        <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                        <SortedDescendingCellStyle BackColor="#E9EBEF" />
                        <SortedDescendingHeaderStyle BackColor="#4870BE" />
                    </asp:GridView>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="ViewAportacionesResultantes" runat="server">
            <table class="style1">
                <tr>
                    <td>CUOTAS</td>
                    <td>ACUMULADOR DE CUOTAS</td>
                    <td>APORTACIONES RESULTANTES</td>
                </tr>
                <tr>
                    <td style="vertical-align: top">
                        <asp:Panel ID="PanelFichas" runat="server">
                            <asp:GridView ID="gvFichas" runat="server" AllowPaging="True" 
                                AutoGenerateColumns="False" CellPadding="4" DataSourceID="SqlDSFichas" 
                                ForeColor="#333333" GridLines="None" Width="457px">
                                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                <Columns>
                                    <asp:BoundField DataField="AñoCuota" HeaderText="Año Cuota" 
                                        SortExpression="Año Cuota">
                                    <HeaderStyle Width="2px" />
                                    <ItemStyle Width="2px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="MesCuota" HeaderText="Mes Cuota" 
                                        SortExpression="MesCuota">
                                    <HeaderStyle Width="2px" />
                                    <ItemStyle Width="2px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                                        SortExpression="NPatronal">
                                    <ItemStyle Width="5px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="RazonSocial" HeaderText="Razon Social" 
                                        SortExpression="RazonSocial">
                                    <ItemStyle Width="20px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="FechaPago" DataFormatString="{0:d}" 
                                        HeaderText="FechaPago" SortExpression="FechaPago">
                                    <ItemStyle Width="5px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Salario" DataFormatString="{0:c}" 
                                        HeaderText="Salario" SortExpression="Salario">
                                    <ItemStyle Width="5px" />
                                    </asp:BoundField>
                                </Columns>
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
                        </asp:Panel>
                    </td>
                    <td style="vertical-align: top">
                    <asp:GridView ID="gvAcumulador" runat="server" AutoGenerateColumns="False" 
                        BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" 
                        CellPadding="3" DataSourceID="SqlDSAcumulador" GridLines="Horizontal" 
                            AllowPaging="True" PageSize="20">
                        <AlternatingRowStyle BackColor="#F7F7F7" />
                        <Columns>
                            <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                                SortExpression="AñoCuota" />
                            <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                                SortExpression="MesCuota" />
                            <asp:BoundField DataField="PagoTotal" DataFormatString="{0:c}" 
                                HeaderText="PagoTotal" SortExpression="PagoTotal" />
                        </Columns>
                        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                        <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                        <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <SortedAscendingCellStyle BackColor="#F4F4FD" />
                        <SortedAscendingHeaderStyle BackColor="#5A4C9D" />
                        <SortedDescendingCellStyle BackColor="#D8D8F0" />
                        <SortedDescendingHeaderStyle BackColor="#3E3277" />
                    </asp:GridView>
                    </td>
                    <td style="vertical-align: top">
                    <asp:GridView ID="gvAportaciones" runat="server" AutoGenerateColumns="False" 
                        BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" 
                        CellPadding="4" DataSourceID="SqlDSAportaciones" ForeColor="Black" 
                        GridLines="Vertical" AllowPaging="True" PageSize="20">
                        <AlternatingRowStyle BackColor="White" />
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" />
                            <asp:BoundField DataField="AñoCuota" HeaderText="Año Cuota" 
                                SortExpression="AñoCuota" />
                            <asp:BoundField DataField="MesCuota" HeaderText="Mes Cuota" 
                                SortExpression="MesCuota" />
                            <asp:BoundField DataField="FechaAporte" DataFormatString="{0:d}" 
                                HeaderText="FechaAporte" SortExpression="FechaAporte" />
                            <asp:BoundField DataField="SalarioAcumulado" DataFormatString="{0:c}" 
                                HeaderText="SalarioAcumulado" SortExpression="SalarioAcumulado" />
                            <asp:BoundField DataField="Excedente" DataFormatString="{0:c}" 
                                HeaderText="Excedente" SortExpression="Excedente" />
                            <asp:BoundField DataField="PorcentajeExcedente" DataFormatString="{0:N}" 
                                HeaderText="Porcentaje Excedente" SortExpression="PorcentajeExcedente" />
                            <asp:BoundField DataField="PorcentajeExcedenteCalculado" 
                                DataFormatString="{0:c}" HeaderText="Porcentaje Excedente Calculado" 
                                SortExpression="PorcentajeExcedenteCalculado" />
                            <asp:BoundField DataField="PorcentajeAhorro" 
                                HeaderText="Porcentaje Ahorro" SortExpression="PorcentajeAhorro" 
                                DataFormatString="{0:N}" />
                            <asp:BoundField DataField="AporteRegular" DataFormatString="{0:c}" 
                                HeaderText="AporteRegular" SortExpression="AporteRegular" />
                            <asp:BoundField DataField="AporteMoroso" HeaderText="AporteMoroso" 
                                DataFormatString="{0:c}" SortExpression="AporteMoroso">
                            </asp:BoundField>
                            <asp:BoundField DataField="MontoAporte" HeaderText="MontoAporte" 
                                SortExpression="MontoAporte" DataFormatString="{0:c}" />
                        </Columns>
                        <FooterStyle BackColor="#CCCC99" />
                        <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                        <RowStyle BackColor="#F7F7DE" />
                        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#FBFBF2" />
                        <SortedAscendingHeaderStyle BackColor="#848384" />
                        <SortedDescendingCellStyle BackColor="#EAEAD3" />
                        <SortedDescendingHeaderStyle BackColor="#575357" />
                    </asp:GridView>
                    </td>
                </tr>
            </table>
        </asp:View>
        <asp:View ID="ViewRendimientos" runat="server">
            RENDIMIENTOS CALCULADOS PARA LA ETAPA 1<asp:GridView ID="gvRendimientosEtapa1" 
                runat="server" AutoGenerateColumns="False" CellPadding="4" 
                DataSourceID="SqlDSRendimientosEtapa1" ForeColor="#333333" GridLines="None">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:BoundField DataField="MesAporte" HeaderText="Mes Aporte" 
                        SortExpression="MesAporte" />
                    <asp:BoundField DataField="AñoAporte" HeaderText="Año Aporte" 
                        SortExpression="AñoAporte" />
                    <asp:BoundField DataField="MontoAporte" HeaderText="Monto Aporte" 
                        SortExpression="MontoAporte" DataFormatString="{0:c}" />
                    <asp:BoundField DataField="ReservaInicial" HeaderText="Reserva Inicial" 
                        SortExpression="ReservaInicial" DataFormatString="{0:c6}" />
                    <asp:BoundField DataField="RendimientoNominal" HeaderText="Rendimiento Nominal" 
                        SortExpression="RendimientoNominal" DataFormatString="{0:c6}" />
                    <asp:BoundField DataField="InteresGenerado" HeaderText="Interes Generado" 
                        SortExpression="InteresGenerado" DataFormatString="{0:c6}" />
                    <asp:BoundField DataField="ReservaFinal" HeaderText="Reserva Final" 
                        SortExpression="ReservaFinal" DataFormatString="{0:c6}" />
                </Columns>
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
            <br>RENDIMIENTOS CALCULADOS PARA LA ETAPA 2<asp:GridView 
                ID="gvRendimientosEtapa2" runat="server" AutoGenerateColumns="False" 
                CellPadding="4" DataSourceID="SqlDSRendimientosEtapa2" ForeColor="#333333" 
                GridLines="None" Width="1473px">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:BoundField DataField="Fecha" DataFormatString="{0:d}" HeaderText="Fecha" 
                        SortExpression="Fecha" />
                    <asp:BoundField DataField="SaldoInicial" 
                        HeaderText="Saldo Inicial" DataFormatString="{0:c4}" />
                    <asp:BoundField DataField="AcumuladoAportesDelMes" HeaderText="Aportes del Mes" SortExpression="AcumuladoAportesDelMes" DataFormatString="{0:c4}" />
                    <asp:BoundField DataField="AcumuladoInteresDelMes" DataFormatString="{0:c6}" HeaderText="Intereses Ganados" SortExpression="AcumuladoInteresDelMes" />
                    <asp:BoundField DataField="SaldoFinal" DataFormatString="{0:c4}" HeaderText="Saldo Final" SortExpression="SaldoFinal" />
                    <asp:BoundField DataField="NumeroCuotasIniciales" HeaderText="Numero Cuotas Iniciales" />
                    <asp:BoundField DataField="CuotasDelMes" HeaderText="Cuotas del Mes" />
                    <asp:BoundField DataField="NumeroCuotasFinales" HeaderText="Numero Cuotas Finales" SortExpression="NumeroCuotasFinales" />
                    <asp:BoundField DataField="ValorCuotaInicial" HeaderText="Valor Cuota Inicial" />
                    <asp:BoundField DataField="ValorCuotaFinal" HeaderText="Valor Cuota Final" />
                </Columns>
                <EditRowStyle BackColor="#7C6F57" />
                <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#E3EAEB" />
                <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#F8FAFA" />
                <SortedAscendingHeaderStyle BackColor="#246B61" />
                <SortedDescendingCellStyle BackColor="#D4DFE1" />
                <SortedDescendingHeaderStyle BackColor="#15524A" />
            </asp:GridView>
            <br>
            <br></br>
            <br></br>
            </br>
            </br>
        </asp:View>
        <asp:View ID="ViewDS" runat="server">
            <br />
            <table class="auto-style3">
                <tr>
                    <td class="style39">
                        <asp:Button ID="cmdInicializar" runat="server" Text="Inicializar" 
                            Width="249px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnCargarFichasAportacionesTemp" runat="server" 
                            Text="Cargar fichas a aportaciones TEMP" Width="250px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnCalcularAportaciones" runat="server" 
                            Text="Calcular aportaciones" ValidationGroup="loop" Width="250px" />
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server"></asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="cmdCalculoEtapa1" runat="server" Text="Calculo de la etapa 1" 
                            Width="250px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="cmdCalculoEtapa2" runat="server" Text="Calculo de la etapa 2" 
                            Width="250px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="cmdVerAportaciones" runat="server" Text="Ver Aportaciones" 
                            Width="250px" />
                    </td>
                </tr>
            </table>
            <br />
            <table class="style42">
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSAportacionesEjemplo" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT [ID], [Identificador], [FechaPago], [MontoPago], [MesCuota], [AñoCuota], [NPatronal] FROM [AportacionesEjemplo]">
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSValorCuotaCalculo" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [ValorCuotaCalculo]"></asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSFichasxImport" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [FichasxImport] ORDER BY [Id]">
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSAcumulador" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT AñoCuota, MesCuota, PagoTotal FROM AcumuladorCuotas WHERE (Identificador = @Identificador) ORDER BY AñoCuota, MesCuota">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSRendimientosEtapa1" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT [MesAporte], [AñoAporte], [MontoAporte], [ReservaInicial], [RendimientoNominal], [InteresGenerado], [ReservaFinal] FROM [RendimientosEtapa1] WHERE ([Identificador] = @Identificador) ORDER BY [AñoAporte], [MesAporte]">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" Type="String" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSAportaciones" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            
                            
                            SelectCommand="SELECT AñoCuota, MesCuota, FechaAporte, AporteRegular, AporteMoroso, MontoAporte, Id, NoAplicar, SalarioAcumulado, PorcentajeAhorro, Excedente, PorcentajeExcedente, PorcentajeExcedenteCalculado FROM Aportaciones WHERE (Identificador = @Identificador) ORDER BY AñoCuota, MesCuota">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSRendimientosEtapa2" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            
                            SelectCommand="SELECT Fecha, SaldoFinal, NumeroCuotasFinales, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes, NoAplicar, InteresesGanados, SaldoInicial, InteresNeto, NumeroCuotasIniciales, CuotasDelMes, ValorCuotaInicial, ValorCuotaFinal, RentabilidadMensual, RentabilidadAcumulada FROM RendimientosEtapa2 WHERE (Identificador = @Identificador) ORDER BY Fecha">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" 
                                    DefaultValue="" Name="Identificador" PropertyName="Text" 
                                    Type="String" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSFichas" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT FichasxImport.AñoCuota, FichasxImport.MesCuota, FichasxImport.NPatronal, Patronos.RazonSocial, FichasxImport.FechaPago, FichasxImport.Salario FROM Patronos RIGHT OUTER JOIN FichasxImport ON Patronos.NPatronal = FichasxImport.NPatronal WHERE (FichasxImport.Identificador = @Identificador) ORDER BY FichasxImport.AñoCuota, FichasxImport.MesCuota">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSFichasByIdentificador" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT [Identificador], [FechaPago], [Salario], [MesCuota], [AñoCuota], [NPatronal] FROM [Fichasx] WHERE (([Identificador] = @Identificador))">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" Type="String" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSRangoMeses" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [RangoHabilitado_Meses] ORDER BY [Meses]">
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSAportacionesTemp" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [AportacionesTemp] ORDER BY [AñoCuota], [MesCuota]">
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSRangoAños" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [RangoHabilitado_Años] ORDER BY [Año]">
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="style44">
                        <asp:SqlDataSource ID="SqlDSCertificaciones" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [Certificaciones] WHERE ([Identificador] = @Identificador) ORDER BY [IdReporte] DESC">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                                    PropertyName="Text" Type="String" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                    <td>
                        <asp:SqlDataSource ID="SqlDSTipoPrestaciones" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                            SelectCommand="SELECT * FROM [CatTipoPrestaciones] ORDER BY [TipoPrestacion]">
                        </asp:SqlDataSource>
                    </td>
                </tr>
            </table>
        </asp:View>
    </asp:MultiView>
    </p>
</asp:Content>