
Partial Class consultaRendimientos
    Inherits System.Web.UI.Page


    Protected Sub cmdBuscarCedula_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdBuscarCedula.Click
        txtIdentificador.Text = ""
        Dim x As New Cedula
        txtIdentificador.Text = x.CedulaArmar(txtTomo.Text, txtLetras.Text, txtFolio.Text, txtAsiento.Text)
        txtCedula.Text = x.CedulaArmar(txtTomo.Text, txtLetras.Text, txtFolio.Text, txtAsiento.Text)
        txtSeguro.Text = ""

        gvRendimientosEtapa1.DataBind()

        dviewMaestro.DataSource = SqlDSMaestroCedula
        dviewMaestro.DataBind()

    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdBuscarSeguro.Click
        txtIdentificador.Text = txtSeguro.Text
        txtCedula.Text = ""

        gvRendimientosEtapa1.DataBind()
        dviewMaestro.DataSource = SqlDSMaestroSeguro
        dviewMaestro.DataBind()

        txtAsiento.Text = ""
        txtFolio.Text = ""
        txtLetras.Text = ""
        txtTomo.Text = ""
    End Sub
End Class
