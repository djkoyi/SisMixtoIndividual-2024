<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="consultaRendimientos.aspx.vb" Inherits="SisMixtoIndividual.consultaRendimientos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">

        .style5
        {
            width: 100%;
        }
        .style6
        {
            width: 320px;
        }
        .style1
        {
            width: 97%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <p>
    <table class="style3" style="border-style: groove">
        <tr>
            <td>
                <asp:DetailsView ID="dviewMaestro" runat="server" AutoGenerateRows="False" 
                    CellPadding="4" ForeColor="#333333" 
                    GridLines="None" Height="50px" Width="431px">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <CommandRowStyle BackColor="#E2DED6" Font-Bold="True" />
                    <EditRowStyle BackColor="#999999" />
                    <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" />
                    <Fields>
                        <asp:BoundField DataField="Identificador" HeaderText="Identificador" 
                            SortExpression="Identificador" />
                        <asp:BoundField DataField="SSocial" HeaderText="SSocial" 
                            SortExpression="SSocial" />
                        <asp:BoundField DataField="Cedula" HeaderText="Cedula" 
                            SortExpression="Cedula" />
                        <asp:BoundField DataField="Nombre1" HeaderText="Nombre1" 
                            SortExpression="Nombre1" />
                        <asp:BoundField DataField="Nombre2" HeaderText="Nombre2" 
                            SortExpression="Nombre2" />
                        <asp:BoundField DataField="ApellidoP" HeaderText="ApellidoP" 
                            SortExpression="ApellidoP" />
                        <asp:BoundField DataField="ApellidoM" HeaderText="ApellidoM" 
                            SortExpression="ApellidoM" />
                        <asp:BoundField DataField="ApellidoC" HeaderText="ApellidoC" 
                            SortExpression="ApellidoC" />
                        <asp:BoundField DataField="Sexo" HeaderText="Sexo" SortExpression="Sexo" />
                        <asp:BoundField DataField="FechaNac" HeaderText="FechaNac" 
                            SortExpression="FechaNac" />
                    </Fields>
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                </asp:DetailsView>
            </td>
            <td>
                <table class="style5">
                    <tr>
                        <td style="border-style: groove">
                            <table class="style5">
                                <tr>
                                    <td class="style6">
                                        <table class="style5">
                                            <tr>
                                                <td>
                            Cédula</td>
                                                <td>
                                                    <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>
                <asp:TextBox ID="txtIdentificador" runat="server" Visible="False"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style6">
                            <table class="style1">
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtTomo" runat="server" Width="35px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtLetras" runat="server" Width="37px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFolio" runat="server" Width="51px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAsiento" runat="server" Width="52px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center">
                                        Tomo</td>
                                    <td style="text-align: center">
                                        Letras</td>
                                    <td style="text-align: center">
                                        Folio</td>
                                    <td style="text-align: center">
                                        Asiento</td>
                                </tr>
                            </table>
                                    </td>
                                    <td>
                            <asp:Button ID="cmdBuscarCedula" runat="server" Text="Buscar por cédula" 
                                Width="186px" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style="border-style: groove">
                            <table class="style5">
                                <tr>
                                    <td>
                                        <table class="style5">
                                            <tr>
                                                <td>
                                        Seguro social</td>
                                                <td>
                                        <asp:TextBox ID="txtSeguro" runat="server"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>
                            <asp:Button ID="cmdBuscarSeguro" runat="server" Text="Buscar por Seguro Social" 
                                Width="188px" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
</table>
    </p>
<p>
    RENDIMIENTOS CALCULADOS PARA LA ETAPA 1<asp:GridView ID="gvRendimientosEtapa1" 
        runat="server" AutoGenerateColumns="False" CellPadding="4" 
        DataSourceID="SqlDSRendimientosEtapa1" ForeColor="#333333" GridLines="None">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <Columns>
            <asp:BoundField DataField="MesAporte" HeaderText="MesAporte" 
                SortExpression="MesAporte" />
            <asp:BoundField DataField="AñoAporte" HeaderText="AñoAporte" 
                SortExpression="AñoAporte" />
            <asp:BoundField DataField="MontoAporte" HeaderText="MontoAporte" 
                SortExpression="MontoAporte" />
            <asp:BoundField DataField="ReservaInicial" HeaderText="ReservaInicial" 
                SortExpression="ReservaInicial" />
            <asp:BoundField DataField="RendimientoNominal" HeaderText="RendimientoNominal" 
                SortExpression="RendimientoNominal" />
            <asp:BoundField DataField="InteresGenerado" HeaderText="InteresGenerado" 
                SortExpression="InteresGenerado" />
            <asp:BoundField DataField="ReservaFinal" HeaderText="ReservaFinal" 
                SortExpression="ReservaFinal" />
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
</p>
    <p>
        RENDIMIENTOS CALCULADOS PARA LA ETAPA 2</p>
    <p>
        <asp:GridView ID="gvRendimientosEtapa2" runat="server" 
            AutoGenerateColumns="False" CellPadding="4" 
            DataSourceID="SqlDSRendimientosEtapa2" ForeColor="#333333" GridLines="None">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:BoundField DataField="Fecha" DataFormatString="{0:d}" HeaderText="Fecha" 
                    SortExpression="Fecha" />
                <asp:BoundField DataField="SaldoFinal" DataFormatString="{0:c}" 
                    HeaderText="SaldoFinal" SortExpression="SaldoFinal" />
                <asp:BoundField DataField="NumeroCuotasFinales" 
                    HeaderText="NumeroCuotasFinales" SortExpression="NumeroCuotasFinales" />
                <asp:BoundField DataField="AcumuladoAportesDelMes" 
                    HeaderText="AcumuladoAportesDelMes" SortExpression="AcumuladoAportesDelMes" />
                <asp:BoundField DataField="AcumuladoCuotasDelMes" 
                    HeaderText="AcumuladoCuotasDelMes" SortExpression="AcumuladoCuotasDelMes" />
                <asp:BoundField DataField="AcumuladoInteresDelMes" 
                    HeaderText="AcumuladoInteresDelMes" SortExpression="AcumuladoInteresDelMes" />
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
</p>
<p>
    <asp:SqlDataSource ID="SqlDSRendimientosEtapa1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT [MesAporte], [AñoAporte], [MontoAporte], [ReservaInicial], [RendimientoNominal], [InteresGenerado], [ReservaFinal] FROM [RendimientosEtapa1] WHERE ([Identificador] = @Identificador) ORDER BY [AñoAporte], [MesAporte]">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSMaestroSeguro" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    
        SelectCommand="SELECT Identificador, SSocial, Cedula, Nombre1, Nombre2, ApellidoP, ApellidoM, ApellidoC, Sexo, FechaNac FROM Maestro WHERE (SSocial = @SSocial)">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSeguro" Name="SSocial" 
                PropertyName="Text" />
        </SelectParameters>
</asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSMaestroCedula" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    
        SelectCommand="SELECT [Identificador], [SSocial], [Cedula], [Nombre1], [Nombre2], [ApellidoP], [ApellidoM], [ApellidoC], [Sexo], [FechaNac] FROM [Maestro] WHERE ([Cedula] = @Cedula)">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtCedula" Name="Cedula" 
                PropertyName="Text" Type="String" />
        </SelectParameters>
</asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSRendimientosEtapa2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT [Fecha], [SaldoFinal], [NumeroCuotasFinales], [AcumuladoAportesDelMes], [AcumuladoCuotasDelMes], [AcumuladoInteresDelMes] FROM [RendimientosEtapa2] WHERE ([Identificador] = @Identificador) ORDER BY [Fecha]">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>
    </p>
</asp:Content>

