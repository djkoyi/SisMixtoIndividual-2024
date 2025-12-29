<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="CalculoAportaciones.aspx.vb" Inherits="SisMixtoIndividual.CalculoAportaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 100%;
        }
        .style7
        {
            width: 288px;
        }
        .style8
        {
            width: 662px;
        }
        .style9
        {
            color: #000000;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <table class="style2">
        <tr>
            <td class="style8">
                <table class="style2">
                    <tr class="style9">
                        <td>
                Mes de pago</td>
                        <td>
                Año de pago</td>
                        <td class="style7">
                Identificador</td>
                    </tr>
                    <tr>
                        <td>
    <asp:TextBox ID="txtMes" runat="server"></asp:TextBox>
                        </td>
                        <td>
                <asp:TextBox ID="txtAño" runat="server"></asp:TextBox>
                        </td>
                        <td class="style7">
                <asp:TextBox ID="txtIdentificador" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
            </td>
            <td rowspan="2">
                <table class="style2">
                    <tr>
                        <td>
                <asp:Button ID="btnCargarEjemplo" runat="server" 
                    Text="Cargar datos del ejemplo a aportaciones TEMP" Width="318px" />
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                <asp:Button ID="btnCargarFichas" runat="server" Text="Buscar fichas" 
                    Width="318px" />
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                <asp:Button ID="btnCargarFichasAportacionesTemp" runat="server" 
                    Text="Cargar fichas a aportaciones TEMP" Width="318px" />
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Button ID="cmdLoop0105" runat="server" Text="Loop CED 01 - 05" 
                                Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
    <asp:Button ID="btnCalcularAportaciones" runat="server" Text="Calcular aportaciones" Width="318px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdLoop02" runat="server" Text="Loop CED 02" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Button ID="cmdLoop03" runat="server" Text="Loop CED 03" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="cmdCalcularAportacionesIdentificador" runat="server" 
                                Text="Calcular aportaciones loop Identificador" Width="315px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdLoop04" runat="server" Text="Loop CED 04" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Button ID="cmdLoop06" runat="server" Text="Loop CED 06" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnCalcularAportacionesGlobal" runat="server" 
                                Text="Calcular aportaciones batch" Width="318px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdLoop07" runat="server" Text="Loop CED 07" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnCalcularAportacionesBatchLoop" runat="server" 
                                Text="Calcular aportaciones batch loop" Width="317px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdLoop08" runat="server" Text="Loop CED 08" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Button ID="cmdLoop09" runat="server" Text="Loop CED 09" Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                <asp:Button ID="btnInicializarCalcCuotas" runat="server" 
        Text="Inicializar calculo de cuotas" Width="318px" />
                        </td>
                        <td>
                            <asp:Button ID="cmdLoopDemas" runat="server" Text="Loop Todas las demas" 
                                Width="191px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Button ID="btnCargarAportacionesCalculadora" runat="server" 
                                Text="Cargar aportaciones a la calculadora" Width="318px" />
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
    <asp:Button ID="btnCalcularValorCuota" runat="server" 
        Text="Calcular Valor Cuota" Width="318px" />
                        </td>
                        <td>
                            <asp:Button ID="btnCalcularAportacionesError" runat="server" 
                                Text="Calcular aportaciones Error" Width="210px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
    <asp:Label ID="lblDiasMes" runat="server"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblInicio" runat="server"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblFin" runat="server"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblComentario" runat="server"></asp:Label>
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="style8">
                Datos de Ejemplo<asp:GridView 
                    ID="gvAportacionesEjemplo" runat="server" AutoGenerateColumns="False" 
        DataKeyNames="ID" DataSourceID="SqlDSAportacionesEjemplo" BackColor="White" 
                    BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="4" 
                    ForeColor="Black" GridLines="Horizontal">
        <Columns>
            <asp:BoundField DataField="ID" HeaderText="ID" 
                ReadOnly="True" SortExpression="ID" />
            <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                SortExpression="Identificador" />
            <asp:BoundField DataField="FechaPago" HeaderText="FechaPago" 
                SortExpression="FechaPago" />
            <asp:BoundField DataField="MontoPago" HeaderText="MontoPago" 
                SortExpression="MontoPago" />
            <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                SortExpression="MesCuota" />
            <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                SortExpression="AñoCuota" />
            <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                SortExpression="NPatronal" />
        </Columns>
                    <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                    <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F7F7F7" />
                    <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
                    <SortedDescendingCellStyle BackColor="#E5E5E5" />
                    <SortedDescendingHeaderStyle BackColor="#242121" />
    </asp:GridView>
            </td>
        </tr>
    </table>
    <table class="style2">
        <tr>
            <td>
                Aportaciones TEMP</td>
            <td>
                Datos provenientes de las fichas</td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gvAportacionesTemp" runat="server" 
                    AutoGenerateColumns="False" DataKeyNames="ID" 
                    DataSourceID="SqlDSAportacionesTemp" CellPadding="4" ForeColor="#333333" 
                    GridLines="None">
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
                        <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                            SortExpression="MesCuota" />
                        <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                            SortExpression="AñoCuota" />
                        <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                            SortExpression="NPatronal" />
                        <asp:BoundField DataField="MesPago" HeaderText="MesPago" 
                            SortExpression="MesPago" />
                        <asp:BoundField DataField="AñoPago" HeaderText="AñoPago" 
                            SortExpression="AñoPago" />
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
            <td>
                <asp:GridView ID="gvFichas" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="SqlDSFichasByIdentificador" CellPadding="4" 
                    ForeColor="#333333" GridLines="None">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                            SortExpression="Identificador" />
                        <asp:BoundField DataField="FechaPago" HeaderText="FechaPago" 
                            SortExpression="FechaPago" />
                        <asp:BoundField DataField="Salario" HeaderText="Salario" 
                            SortExpression="Salario" />
                        <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                            SortExpression="MesCuota" />
                        <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                            SortExpression="AñoCuota" />
                        <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                            SortExpression="NPatronal" />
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
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        </table>
    Aportaciones calculadas<br />
    <asp:GridView ID="gvAportacionesCalculadas" runat="server" CellPadding="4" 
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
    Calculo de cuotas Metodo 2<asp:GridView ID="gvCuotasCalculadas" runat="server" AutoGenerateColumns="False" 
        CellPadding="4" DataKeyNames="ID" DataSourceID="SqlDSValorCuotaCalculo" 
        ForeColor="#333333" GridLines="None">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <Columns>
            <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" 
                SortExpression="ID" />
            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
            <asp:BoundField DataField="SaldoInicial" HeaderText="SaldoInicial" 
                SortExpression="SaldoInicial" />
            <asp:BoundField DataField="AportePagado" HeaderText="AportePagado" 
                SortExpression="AportePagado" />
            <asp:BoundField DataField="InteresNeto" HeaderText="InteresNeto" 
                SortExpression="InteresNeto" />
            <asp:BoundField DataField="SaldoFinal" HeaderText="SaldoFinal" 
                SortExpression="SaldoFinal" />
            <asp:BoundField DataField="NumeroCuotasIniciales" 
                HeaderText="NumeroCuotasIniciales" SortExpression="NumeroCuotasIniciales" />
            <asp:BoundField DataField="CuotasDelMes" HeaderText="CuotasDelMes" 
                SortExpression="CuotasDelMes" />
            <asp:BoundField DataField="NumeroCuotasFinales" 
                HeaderText="NumeroCuotasFinales" SortExpression="NumeroCuotasFinales" />
            <asp:BoundField DataField="ValorCuotaInicial" HeaderText="ValorCuotaInicial" 
                SortExpression="ValorCuotaInicial" />
            <asp:BoundField DataField="ValorCuotaFinal" HeaderText="ValorCuotaFinal" 
                SortExpression="ValorCuotaFinal" />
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
    <br />
    <asp:SqlDataSource ID="SqlDSAportacionesEjemplo" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        
        SelectCommand="SELECT [ID], [Identificador], [FechaPago], [MontoPago], [MesCuota], [AñoCuota], [NPatronal] FROM [AportacionesEjemplo]"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSAportacionesTemp" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT * FROM [AportacionesTemp]"></asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSFichasByIdentificador" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT [Identificador], [FechaPago], [Salario], [MesCuota], [AñoCuota], [NPatronal] FROM [Fichasx] WHERE (([Identificador] = @Identificador) AND ([MesPago] = @MesPago) AND ([AñoPago] = @AñoPago))">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="txtMes" Name="MesPago" PropertyName="Text" 
                Type="Int32" />
            <asp:ControlParameter ControlID="txtAño" Name="AñoPago" PropertyName="Text" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSValorCuotaCalculo" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT * FROM [ValorCuotaCalculo]"></asp:SqlDataSource>
    </asp:Content>

