<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="ControlProceso2.aspx.vb" Inherits="SisMixtoIndividual.ControlProceso2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
    .style5
    {
        width: 80%;
    }
    .style6
    {
        width: 172px;
    }
    .style8
    {
        width: 152px;
    }
    .style9
    {
        width: 322px;
    }
    .style10
    {
        width: 220px;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <table class="style5">
        <tr>
            <td class="style6">Loop</td>
            <td class="style10">
            <asp:TextBox ID="txtLoop" runat="server"></asp:TextBox>
            </td>
            <td>
            <asp:Button ID="cmdFiltrarLoop" runat="server" Text="Filtrar por loop/Fecha">
            </asp:Button>
            </td>
            <td class="style8">&nbsp;</td>
            <td>&nbsp;</td>
            <td class="style9">
            <asp:SqlDataSource ID="SqlDSLoopFecha" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                SelectCommand="SELECT * FROM [View_ControlProceso2] WHERE (([Loop] = @Loop) AND ([FechaInicio] &gt;= @FechaInicio))">
                <SelectParameters>
                    <asp:ControlParameter ControlID="txtLoop" Name="Loop" PropertyName="Text" 
                        Type="String">
                    </asp:ControlParameter>
                    <asp:ControlParameter ControlID="txtFecha" Name="FechaInicio" 
                        PropertyName="Text" Type="DateTime">
                    </asp:ControlParameter>
                </SelectParameters>
            </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td class="style6">Fecha de inicio</td>
            <td class="style10">
            <asp:TextBox ID="txtFecha" runat="server"></asp:TextBox>
            </td>
            <td>
            <asp:Button ID="cmdFiltrarFecha" runat="server" Text="Filtrar solo Por Fecha">
            </asp:Button>
            </td>
            <td class="style8">&nbsp;</td>
            <td>&nbsp;</td>
            <td class="style9">
            <asp:SqlDataSource ID="SqlDSFecha" runat="server" 
                ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
                SelectCommand="SELECT * FROM [View_ControlProceso2] WHERE ([FechaInicio] &gt;= @FechaInicio) ORDER BY [IdProceso] DESC">
                <SelectParameters>
                    <asp:ControlParameter ControlID="txtFecha" Name="FechaInicio" 
                        PropertyName="Text" Type="DateTime">
                    </asp:ControlParameter>
                </SelectParameters>
            </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td class="style6">&nbsp;</td>
            <td class="style10">&nbsp;</td>
            <td>&nbsp;</td>
            <td class="style8">Filtro activo:</td>
            <td>
            <asp:Label ID="lblFiltroActivo" runat="server"></asp:Label>
            </td>
            <td class="style9">
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionString %>" 
        SelectCommand="SELECT * FROM [View_ControlProceso2] ORDER BY [IdProceso] DESC">
    </asp:SqlDataSource>
            </td>
        </tr>
    </table>
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
        DataKeyNames="IdProceso" DataSourceID="SqlDSFecha" ForeColor="#333333" 
        GridLines="None" PageSize="30">
        <AlternatingRowStyle BackColor="White"></AlternatingRowStyle>
        <Columns>
            <asp:BoundField DataField="IdProceso" HeaderText="IdProceso" ReadOnly="True" 
                SortExpression="IdProceso">
            </asp:BoundField>
            <asp:BoundField DataField="Loop" HeaderText="Loop" ReadOnly="True" 
                SortExpression="Loop">
            </asp:BoundField>
            <asp:BoundField DataField="Comentario" HeaderText="Comentario" 
                SortExpression="Comentario">
            </asp:BoundField>
            <asp:BoundField DataField="TotalRegistros" HeaderText="TotalRegistros" 
                SortExpression="TotalRegistros">
            </asp:BoundField>
            <asp:BoundField DataField="ValorX" HeaderText="ValorX" SortExpression="ValorX">
            </asp:BoundField>
            <asp:BoundField DataField="pendiente" HeaderText="pendiente" ReadOnly="True" 
                SortExpression="pendiente">
            </asp:BoundField>
            <asp:BoundField DataField="Porcentaje faltante" 
                HeaderText="Porcentaje faltante" ReadOnly="True" 
                SortExpression="Porcentaje faltante">
            </asp:BoundField>
            <asp:BoundField DataField="FechaInicio" HeaderText="FechaInicio" 
                SortExpression="FechaInicio">
            </asp:BoundField>
            <asp:BoundField DataField="FechaFinal" HeaderText="FechaFinal" 
                SortExpression="FechaFinal">
            </asp:BoundField>
            <asp:BoundField DataField="intervelo en minutos" 
                HeaderText="intervelo en minutos" ReadOnly="True" 
                SortExpression="intervelo en minutos">
            </asp:BoundField>
        </Columns>
        <EditRowStyle BackColor="#2461BF"></EditRowStyle>
        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White">
        </FooterStyle>
        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White">
        </HeaderStyle>
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center">
        </PagerStyle>
        <RowStyle BackColor="#EFF3FB"></RowStyle>
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333">
        </SelectedRowStyle>
        <SortedAscendingCellStyle BackColor="#F5F7FB">
        </SortedAscendingCellStyle>
        <SortedAscendingHeaderStyle BackColor="#6D95E1">
        </SortedAscendingHeaderStyle>
        <SortedDescendingCellStyle BackColor="#E9EBEF">
        </SortedDescendingCellStyle>
        <SortedDescendingHeaderStyle BackColor="#4870BE">
        </SortedDescendingHeaderStyle>
    </asp:GridView>
</asp:Content>

