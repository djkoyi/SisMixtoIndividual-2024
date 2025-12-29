<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="ValorCuentaIndividual.aspx.vb" Inherits="SisMixtoIndividual.ValorCuentaIndividual2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style1
        {
            width: 34%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <br />
    CALCULO DE RENDIMIENTOS ETAPA 2<br />
    <table class="style1">
        <tr>
            <td>
                Identificador</td>
            <td>
                <asp:TextBox ID="txtIdentificador" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="cmdCalcularRendimiento" runat="server" 
                    Text="Calcular rendimiento Etapa2" Width="351px" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
            <td>
                <asp:Button ID="cmdProcesarBatch" runat="server" Text="Procesar Batch" 
                    Width="352px" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                <asp:Button ID="cmdCalcularIdentificadoresNoExistentes2008" runat="server" 
                    Text="CalcularIdentificadoresNoExistentes2008" />
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                <asp:Button ID="cmdCalcularInteresMoroso" runat="server" 
                    Text="Calculo de intereses morosos" Width="353px" />
                <asp:Button ID="cmdCalcularRendimientosMorososLoop" runat="server" 
                    Text="Calcular rendimientos morosos loop" Width="353px" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="gvCalculo" runat="server" AutoGenerateColumns="False" 
        CellPadding="4" DataKeyNames="Id" 
        ForeColor="#333333" GridLines="None" 
        DataSourceID="SqlDSRendimientosMoroso">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="Id" InsertVisible="False" 
                ReadOnly="True" SortExpression="Id" />
            <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                SortExpression="Identificador" />
            <asp:BoundField DataField="FechaAporte" HeaderText="FechaAporte" 
                SortExpression="FechaAporte" />
            <asp:BoundField DataField="MesAporte" HeaderText="MesAporte" 
                SortExpression="MesAporte" />
            <asp:BoundField DataField="AñoAporte" HeaderText="AñoAporte" 
                SortExpression="AñoAporte" />
            <asp:BoundField DataField="AporteRegular" HeaderText="AporteRegular" 
                SortExpression="AporteRegular" />
            <asp:BoundField DataField="AporteMoroso" HeaderText="AporteMoroso" 
                SortExpression="AporteMoroso" />
            <asp:BoundField DataField="MontoAporte" HeaderText="MontoAporte" 
                SortExpression="MontoAporte" />
            <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                SortExpression="MesCuota" />
            <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                SortExpression="AñoCuota" />
            <asp:BoundField DataField="NPatrono" HeaderText="NPatrono" 
                SortExpression="NPatrono" />
            <asp:BoundField DataField="RendimientoMoroso" HeaderText="RendimientoMoroso" 
                SortExpression="RendimientoMoroso" />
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
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
        CellPadding="4" ForeColor="#333333" GridLines="None">
        <AlternatingRowStyle BackColor="White"></AlternatingRowStyle>
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="Id">
            </asp:BoundField>
            <asp:BoundField DataField="Fecha" DataFormatString="{0:d}" HeaderText="Fecha">
            </asp:BoundField>
            <asp:BoundField DataField="SaldoInicial" HeaderText="SaldoInicial">
            </asp:BoundField>
            <asp:BoundField DataField="AportePagado" HeaderText="AportePagado">
            </asp:BoundField>
            <asp:BoundField DataField="InteresNeto" HeaderText="InteresNeto">
            </asp:BoundField>
            <asp:BoundField DataField="SaldoFinal" HeaderText="SaldoFinal">
            </asp:BoundField>
            <asp:BoundField DataField="NumeroCuotasIniciales" 
                HeaderText="NumeroCuotasIniciales">
            </asp:BoundField>
            <asp:BoundField DataField="FGIngresoNetoPorInteres" 
                HeaderText="FGIngresoNetoPorInteres">
            </asp:BoundField>
            <asp:BoundField DataField="FGNumeroCuotasFinalMes" 
                HeaderText="FGNumeroCuotasFinalMes">
            </asp:BoundField>
            <asp:BoundField DataField="FGValorCuotaFinal" HeaderText="FGValorCuotaFinal">
            </asp:BoundField>
            <asp:BoundField DataField="AcumuladoAportesDelMes" 
                HeaderText="AcumuladoAportesDelMes">
            </asp:BoundField>
            <asp:BoundField DataField="AcumuladoCuotasDelMes" 
                HeaderText="AcumuladoCuotasDelMes">
            </asp:BoundField>
            <asp:BoundField DataField="AcumuladoInteresDelMes" 
                HeaderText="AcumuladoInteresDelMes">
            </asp:BoundField>
        </Columns>
        <EditRowStyle BackColor="#7C6F57"></EditRowStyle>
        <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White">
        </FooterStyle>
        <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White">
        </HeaderStyle>
        <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center">
        </PagerStyle>
        <RowStyle BackColor="#E3EAEB"></RowStyle>
        <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333">
        </SelectedRowStyle>
        <SortedAscendingCellStyle BackColor="#F8FAFA">
        </SortedAscendingCellStyle>
        <SortedAscendingHeaderStyle BackColor="#246B61">
        </SortedAscendingHeaderStyle>
        <SortedDescendingCellStyle BackColor="#D4DFE1">
        </SortedDescendingCellStyle>
        <SortedDescendingHeaderStyle BackColor="#15524A">
        </SortedDescendingHeaderStyle>
    </asp:GridView>
    <asp:SqlDataSource ID="SqlDSRendimientosMoroso" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT * FROM [RendimientosMorosos] WHERE ([Identificador] = @Identificador)">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>
    <br />
    <br />
    </asp:Content>

