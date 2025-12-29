<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="FondoGeneral.aspx.vb" Inherits="SisMixtoIndividual.FondoGeneral" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            color: #FF3300;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    </br>
    
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="View1" runat="server">

            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Fecha" DataSourceID="SqlDataSource1" ForeColor="#333333" GridLines="None" PageSize="30" Width="460px" AllowSorting="True">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="Fecha" DataFormatString=" {0:d}" HeaderText="Fecha" ReadOnly="True" SortExpression="Fecha" />
                                <asp:BoundField DataField="FGIngresoNetoPorInteres" DataFormatString="{0:c}" HeaderText="Ingreso Neto Por Interes" SortExpression="FGIngresoNetoPorInteres" />
                                <asp:BoundField DataField="FGNumeroCuotasFinalMes" HeaderText="Numero Cuotas Final Mes" SortExpression="FGNumeroCuotasFinalMes" />
                                <asp:BoundField DataField="FGValorCuotaFinal" DataFormatString="{0:c}" HeaderText="Valor Cuota Final" SortExpression="FGValorCuotaFinal" />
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
                    <td valign="top">
                        <asp:GridView ID="GridView2" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="4" DataSourceID="SqlDataSource2" ForeColor="#333333" GridLines="None" PageSize="20" Width="308px">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:BoundField DataField="Año" HeaderText="Año" ReadOnly="True" SortExpression="Año" />
                                <asp:BoundField DataField="Mes" HeaderText="Mes" ReadOnly="True" SortExpression="Mes" />
                                <asp:BoundField DataField="Registros" HeaderText="Registros" ReadOnly="True" SortExpression="Registros" />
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
                    <td valign="top">
                        <asp:Button ID="cmdCargarArchivo" runat="server" Text="Cargar archivo" />
                    </td>
                </tr>
            </table>

        </asp:View>
        <asp:View ID="View2" runat="server">

            <table class="auto-style1">
                <tr>
                    <td>&nbsp;</td>
                    <td>Procedimineto para la carga del archivo de rendimientos del Fondo General.<br />
                        <strong>
                        <asp:Label ID="lblError" runat="server" CssClass="auto-style2"></asp:Label>
                        </strong>
                    </td>
                    <td>
                        <asp:Button ID="cmdVolverFondoGeneral" runat="server" Text="Volver al Fondo General" />
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <asp:FileUpload ID="FileUpload1" runat="server" Height="45px" Width="416px" />
                        Seleccione el archivo que contiene los rendimientos diarios del fondo general. </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <br />
                        Proceda a cargar los datos en la tabla temporal<br /> <br />
                        <asp:Button ID="cmdCargaArchivo" runat="server" Text="Carga Archivo CSV" Width="300px" />
                        <br />
                        <asp:Label ID="Label1" runat="server" style="color: #006600"></asp:Label>
                        <br />
                        <asp:Label ID="Label2" runat="server" style="color: #006600"></asp:Label>
                        <br />
                        <asp:Label ID="lblTotalRegistros" runat="server" style="font-weight: 700; color: #339933"></asp:Label>
                        <br />
                        <asp:Label ID="lblAñoFondo" runat="server"></asp:Label>
                        <asp:Label ID="lblMesFondo" runat="server"></asp:Label>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <asp:Label ID="lblMensaje3" runat="server"></asp:Label>
                        <br/>
                        <asp:Button ID="cmdAgregarFondo" runat="server" Text="Agregar registro al fondo" Width="176px" />
                        <asp:Button ID="cmdActualizarFondo" runat="server" Text="Actualizar el fondo" />
                        <br />
                        </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <asp:GridView ID="GridView3" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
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
                    <td>&nbsp;</td>
                </tr>
            </table>

        </asp:View>
    </asp:MultiView>

    <br>

    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT * FROM [ValorCuotaFondoGeneral] ORDER BY [Fecha] DESC">
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>"
        SelectCommand="SELECT DATEPART(year, Fecha) AS Año, DATEPART(month, Fecha) AS Mes, COUNT(Fecha) AS Registros FROM ValorCuotaFondoGeneral GROUP BY DATEPART(month, Fecha), DATEPART(year, Fecha) ORDER BY Año DESC, Mes DESC">
    </asp:SqlDataSource>

</asp:Content>

