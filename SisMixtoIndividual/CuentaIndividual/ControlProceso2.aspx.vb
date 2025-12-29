
Partial Class ControlProceso2
    Inherits System.Web.UI.Page



    Protected Sub cmdFiltrarFecha_Click(sender As Object, e As System.EventArgs) Handles cmdFiltrarFecha.Click
        lblFiltroActivo.Text = "Fecha"
        GridView1.DataSourceID = ""
        GridView1.DataSource = SqlDSFecha
        GridView1.DataBind()
    End Sub

    Protected Sub cmdFiltrarLoop_Click(sender As Object, e As System.EventArgs) Handles cmdFiltrarLoop.Click
        lblFiltroActivo.Text = "loop"
        GridView1.DataSourceID = ""
        GridView1.DataSource = SqlDSLoopFecha
        GridView1.DataBind()
    End Sub


    Protected Sub GridView1_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging

        Select Case lblFiltroActivo.Text
            Case "loop"
                GridView1.DataSource = SqlDSLoopFecha
            Case "Fecha"
                GridView1.DataSource = SqlDSFecha
        End Select

        GridView1.PageIndex = e.NewPageIndex
        GridView1.DataBind()

    End Sub
End Class
