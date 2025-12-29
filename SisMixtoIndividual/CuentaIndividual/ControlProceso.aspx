<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.master" CodeBehind="ControlProceso.aspx.vb" Inherits="SisMixtoIndividual.ControlProceso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <asp:SqlDataSource ID="SqlDSControlProceso" runat="server" 
        ConnectionString="<%$ ConnectionStrings:SistemaMixtoConnectionStringx %>" 
        SelectCommand="SELECT * FROM [ControlProceso2] ORDER BY [IdProceso] DESC">
    </asp:SqlDataSource>
    <asp:Button ID="Button1" runat="server" Text="Actualizar"></asp:Button>
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" DataKeyNames="IdProceso" 
        DataSourceID="SqlDSControlProceso" PageSize="60" AllowSorting="True" 
        BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" 
        CellPadding="3" GridLines="Vertical">
        <AlternatingRowStyle BackColor="#DCDCDC"></AlternatingRowStyle>
        <Columns>
            <asp:BoundField DataField="IdProceso" HeaderText="IdProceso" ReadOnly="True" 
                SortExpression="IdProceso">
            </asp:BoundField>
            <asp:BoundField DataField="FechaInicio" HeaderText="FechaInicio" 
                SortExpression="FechaInicio">
            </asp:BoundField>
            <asp:BoundField DataField="FechaFinal" HeaderText="FechaFinal" 
                SortExpression="FechaFinal">
            </asp:BoundField>
            <asp:BoundField DataField="TotalRegistros" HeaderText="TotalRegistros" 
                SortExpression="TotalRegistros">
            </asp:BoundField>
            <asp:BoundField DataField="ValorX" HeaderText="ValorX" SortExpression="ValorX">
            </asp:BoundField>
            <asp:BoundField DataField="Comentario" HeaderText="Comentario" 
                SortExpression="Comentario">
            </asp:BoundField>
        </Columns>
        <FooterStyle BackColor="#CCCCCC" ForeColor="Black"></FooterStyle>
        <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White">
        </HeaderStyle>
        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center">
        </PagerStyle>
        <RowStyle BackColor="#EEEEEE" ForeColor="Black"></RowStyle>
        <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White">
        </SelectedRowStyle>
        <SortedAscendingCellStyle BackColor="#F1F1F1">
        </SortedAscendingCellStyle>
        <SortedAscendingHeaderStyle BackColor="#0000A9">
        </SortedAscendingHeaderStyle>
        <SortedDescendingCellStyle BackColor="#CAC9C9">
        </SortedDescendingCellStyle>
        <SortedDescendingHeaderStyle BackColor="#000065">
        </SortedDescendingHeaderStyle>
    </asp:GridView>
</asp:Content>

