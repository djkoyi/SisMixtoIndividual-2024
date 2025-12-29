<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="ConsultaFichasAportaciones.aspx.vb" Inherits="SisMixtoIndividual.ConsultaFichasAportaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .style1
        {
            width: 97%;
        }
    .style2
    {
        width: 176px;
    }
    .style3
    {
        width: 94%;
    }
        .style5
        {
            width: 100%;
        }
        .style6
        {
            width: 320px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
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
    <br />
    <table class="style1">
        <tr>
            <td>
                FICHAS</td>
            <td>
                ACUMULADOR DE CUOTAS</td>
            <td>
                APORTACIONES RESULTANTES</td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <asp:GridView ID="gvFichas" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="SqlDSFichas" CellPadding="4" ForeColor="#333333" 
                    GridLines="None" Width="457px">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="AñoCuota" HeaderText="Año Cuota" 
                            SortExpression="Año Cuota" >
                        <HeaderStyle Width="2px" />
                        <ItemStyle Width="2px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="MesCuota" HeaderText="Mes Cuota" 
                            SortExpression="MesCuota" >
                        <HeaderStyle Width="2px" />
                        <ItemStyle Width="2px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NPatronal" HeaderText="NPatronal" 
                            SortExpression="NPatronal" >
                        <ItemStyle Width="5px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="RazonSocial" HeaderText="Razon Social" 
                            SortExpression="RazonSocial" >
                        <ItemStyle Width="20px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="FechaPago" HeaderText="FechaPago" 
                            SortExpression="FechaPago" DataFormatString="{0:d}" >
                        <ItemStyle Width="5px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Salario" HeaderText="Salario" 
                            SortExpression="Salario" DataFormatString="{0:c}" >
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
            </td>
            <td style="vertical-align: top">
                <asp:GridView ID="gvAcumulador" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="SqlDSAcumulador" BackColor="White" BorderColor="#E7E7FF" 
                    BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Horizontal">
                    <AlternatingRowStyle BackColor="#F7F7F7" />
                    <Columns>
                        <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                            SortExpression="AñoCuota" />
                        <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                            SortExpression="MesCuota" />
                        <asp:BoundField DataField="PagoTotal" HeaderText="PagoTotal" 
                            SortExpression="PagoTotal" DataFormatString="{0:c}" />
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
                    DataSourceID="SqlDSAportaciones" BackColor="White" BorderColor="#DEDFDE" 
                    BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" 
                    GridLines="Vertical">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField DataField="AñoCuota" HeaderText="AñoCuota" 
                            SortExpression="AñoCuota" />
                        <asp:BoundField DataField="MesCuota" HeaderText="MesCuota" 
                            SortExpression="MesCuota" />
                        <asp:BoundField DataField="FechaAporte" HeaderText="FechaAporte" 
                            SortExpression="FechaAporte" DataFormatString="{0:d}" />
                        <asp:BoundField DataField="AporteRegular" HeaderText="AporteRegular" 
                            SortExpression="AporteRegular" DataFormatString="{0:c}" />
                        <asp:BoundField DataField="AporteMoroso" HeaderText="AporteMoroso" 
                            SortExpression="AporteMoroso" DataFormatString="{0:c}" />
                        <asp:BoundField DataField="MontoAporte" HeaderText="MontoAporte" 
                            SortExpression="MontoAporte" DataFormatString="{0:c}" />
                        <asp:BoundField DataField="npatrono" HeaderText="Patrono">
                        </asp:BoundField>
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
    <br />
    <br />
    <br />
    <asp:SqlDataSource ID="SqlDSFichas" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    SelectCommand="SELECT Fichasx.AñoCuota, Fichasx.MesCuota, Fichasx.NPatronal, Patronos.RazonSocial, Fichasx.FechaPago, Fichasx.Salario FROM Fichasx INNER JOIN Patronos ON Fichasx.NPatronal = Patronos.NPatronal WHERE (Fichasx.Identificador = @Identificador) ORDER BY Fichasx.AñoCuota, Fichasx.MesCuota">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" />
        </SelectParameters>
</asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSAcumulador" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    SelectCommand="SELECT AñoCuota, MesCuota, PagoTotal FROM AcumuladorCuotas WHERE (Identificador = @Identificador) ORDER BY AñoCuota, MesCuota">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
                PropertyName="Text" />
        </SelectParameters>
</asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDSAportaciones" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    
        SelectCommand="SELECT AñoCuota, MesCuota, FechaAporte, AporteRegular, AporteMoroso, MontoAporte, NPatrono FROM Aportaciones WHERE (Identificador = @Identificador) ORDER BY AñoCuota, MesCuota">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtIdentificador" Name="Identificador" 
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
    <asp:SqlDataSource ID="SqlDSMaestroSeguro" runat="server" 
    ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
    
        SelectCommand="SELECT Identificador, SSocial, Cedula, Nombre1, Nombre2, ApellidoP, ApellidoM, ApellidoC, Sexo, FechaNac FROM Maestro WHERE (SSocial = @SSocial)">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtSeguro" Name="SSocial" 
                PropertyName="Text" />
        </SelectParameters>
</asp:SqlDataSource>
    <br />
    <br />
</asp:Content>

