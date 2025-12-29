Imports SisMixtoIndividual.TestTextToDataSet

Partial Class CalculoIndividual
    Inherits System.Web.UI.Page

#Region "Variables"
    Dim strXmlFilName As String = "..\xml\xmlDefinicion.xml"

    Dim DsTemp As DataSet
    Dim DsIntereses As DataSet
    Dim daIntereses As New DataAccess.PorcentajeAhorro
    Dim daTemp As New DataAccess.AportacionesTemp

    Dim dsPatronoNoAporta As DataSet
    Dim daPatronoNoAporta As New DataAccess.PatronosNoAportan
    Dim daValorCuotaCalculo As New DataAccess.ValorCuotaCalculo

    Dim dsAcumuladorCuotas As DataSet
    Dim daAcumuladorCuotas As New DataAccess.AcumuladorCuotas

    Dim dsAportaciones As DataSet
    Dim daAportaciones As New DataAccess.Aportaciones

    Dim dsRendimiento As DataSet
    Dim daRendimiento As New DataAccess.RendimientoNominalEtapa1

    Dim DsValorCuotaCalculo As DataSet
    Dim DsValorCuotaCalculoDiaAnterior As DataSet
    Dim DsValorCuotaCalculoTodos As DataSet
    Dim DsValorCuotaFondoGeneral As DataSet
    Dim DsFichas As DataSet

    Dim DsCertificaciones As DataSet
    Dim daCertificaciones As New DataAccess.Certificaciones

    Dim daValorCuotaFondoGeneral As New DataAccess.ValorCuotaFondoGeneral
    Dim daFichas As New DataAccess.Fichas
    Dim daFichasImport As New DataAccess.FichasImport

    Dim DsFichasBatch As DataSet

    Dim dsPagosExonerados As DataSet
    Dim daPagosExonerados As New DataAccess.PagosExonerados

    Dim dsControlProceso As DataSet
    Dim daControlProceso As New DataAccess.ControlProceso

    Dim DaRendimineto As New DataAccess.RendimientoNominalEtapa1
    Dim dsUniverso As New DataSet

    Dim dsAportesMorosos As DataSet
    Dim dsValoresFondoGeneral As DataSet


#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            Panel1.Visible = False
            lblFechaTope.Text = "Fecha final de cálculo"
            txtMesAporteInicio.Text = 1
            txtMesAporteFin.Text = 12
            txtAñoAporte.Text = 2008
            ddlAñoFin.SelectedValue = 2015
            ddlMesFin.SelectedValue = 12
        End If

    End Sub

    Sub LimpiarMensajes()

        Label1.Text = String.Empty
        Label2.Text = String.Empty
        lblError.Text = String.Empty
        lblIdReporte.Text = String.Empty

        lblInicioAportaciones.Text = String.Empty
        lblFinAportaciones.Text = String.Empty
        lblMensajeAportaciones.Text = String.Empty
        lblErrorAportaciones.Text = String.Empty

        lblInicioRendinientos.Text = String.Empty
        lblFinRendimientos.Text = String.Empty
        lblMensajeRendimientos.Text = String.Empty
        lblErrorRendimientos.Text = String.Empty

        lblTotalAportes.Text = String.Empty
        lblTotalRegistros.Text = String.Empty
        lblTotalSalarios.Text = String.Empty
    End Sub

    Sub limpiarMensajesAportaciones()
        lblErrorAportaciones.Text = String.Empty
        lblMensajeAportaciones.Text = String.Empty
        lblInicioAportaciones.Text = String.Empty
        lblFinAportaciones.Text = String.Empty
    End Sub

    Sub limpiarMensajesRendimientos()
        lblErrorRendimientos.Text = String.Empty
        lblMensajeRendimientos.Text = String.Empty
        lblInicioRendinientos.Text = String.Empty
        lblFinRendimientos.Text = String.Empty
    End Sub

#Region "Captura de ficha Estos métodos ya no están activos"

    'Protected Sub cmdRegistrarFicha_Click(sender As Object, e As System.EventArgs) Handles cmdRegistrarFicha.Click
    '    'txtId.Text = ""
    '    'txtIdentificador0.Text = ""
    '    'txtNPatronal.Text = ""
    '    'txtSalario.Text = ""
    '    'txtFechaCuota.Text = ""
    '    'txtMesCuota.Text = ""
    '    'txtAñoCuota.Text = ""
    '    'txtFechaPago.Text = ""
    '    'txtMesPago.Text = ""
    '    'txtAñoPago.Text = ""
    '    'lblPatrono.Text = ""

    '    'lblMensaje2.Text = ""

    '    'If dviewMaestro.Rows.Count = 0 Then
    '    '    lblMensaje2.Text = "No se ha encontrado a nadie, por lo que no puede crearle fichas"
    '    '    Exit Sub
    '    'End If
    '    'If txtIdentificador.Text = "" Then
    '    '    lblMensaje2.Text = "Debe buscar por Cédula o Seguro Social"
    '    '    Exit Sub
    '    'End If
    '    'MultiView1.Visible = True
    '    'MultiView1.SetActiveView(View1)
    '    'lblMensaje.Text = ""

    '    'Dim daFichasx As New DataAccess.Fichas
    '    'Dim MaxID As String
    '    'Dim ID As Int32
    '    'MaxID = daFichasx.SelectFichasxMaxId_ZZ
    '    'ID = Right(MaxID, 4)
    '    'ID = ID + 1
    '    'MaxID = "ZZ" & Right("0000" & ID, 4)
    '    'txtIdentificador0.Text = txtIdentificador.Text
    '    'txtId.Text = MaxID

    'End Sub

    'Protected Sub txtAñoCuota_TextChanged(sender As Object, e As System.EventArgs) Handles txtAñoCuota.TextChanged
    '    'txtFechaCuota.Text = "01/" & txtMesCuota.Text & "/" & txtAñoCuota.Text
    'End Sub


    'Protected Sub txtAñoPago_TextChanged(sender As Object, e As System.EventArgs) Handles txtAñoPago.TextChanged
    '    '  txtFechaPago.Text = "01/" & txtMesPago.Text & "/" & txtAñoPago.Text
    'End Sub

    'Protected Sub txtNPatronal_TextChanged(sender As Object, e As System.EventArgs) Handles txtNPatronal.TextChanged
    '    'Dim daPatronos As New DataAccess.Patronos
    '    'Dim ds As New DataSet
    '    'Try
    '    '    ds = daPatronos.SelectByNoPatronal(txtNPatronal.Text)
    '    '    Dim RazonSocial As String
    '    '    If ds.Tables(0).Rows.Count = 0 Then
    '    '        RazonSocial = "No se encontro al patrono"
    '    '    Else
    '    '        RazonSocial = ds.Tables(0).Rows(0).Item("RazonSocial")
    '    '    End If
    '    '    lblPatrono.Text = RazonSocial
    '    'Catch ex As Exception
    '    '    lblPatrono.Text = "Error"
    '    'End Try

    'End Sub
#End Region

    Sub CargaFichasAportacionesTemp()
        Try
            daTemp.DeleteAportacionesTempAll()
            daTemp.CargarFichasxImportTodas(txtIdentificador.Text)
            gvAportacionesTemp.DataBind()

        Catch ex As Exception
            lblErrorAportaciones.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnCargarFichasAportacionesTemp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCargarFichasAportacionesTemp.Click
        LimpiarMensajes()
        CargaFichasAportacionesTemp()
    End Sub

    Protected Sub btnCalcularAportaciones_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularAportaciones.Click
        LimpiarMensajes()
        Dim identificador As String = txtIdentificador.Text
        CalcularAportaciones(identificador)
    End Sub

    Protected Sub cmdCargaArchivo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCargaArchivo.Click
        LimpiarMensajes()
        gvFichasxImport.DataSourceID = String.Empty
        gvFichasxImport.DataBind()
        Label1.Text = String.Empty
        Label2.Text = String.Empty
        txtIdentificador.Text = String.Empty
        lblNombre.Text = String.Empty
        lblTotalRegistros.Text = String.Empty

        If FileUpload1.HasFile Then
            Try
                Dim path As String = Server.MapPath("..\UploadsTxt\")
                FileUpload1.SaveAs(path &
                   FileUpload1.FileName)
                Label1.Text = "Nombre del archivo: " &
                   FileUpload1.PostedFile.FileName & "<br>" &
                   "File Size: " &
                   FileUpload1.PostedFile.ContentLength & " kb<br>" &
                   "Content type: " &
                   FileUpload1.PostedFile.ContentType
                Label2.Text = FileUpload1.FileName
            Catch ex As Exception
                lblError.Text = "ERROR: " & ex.Message.ToString()
            End Try
        Else
            lblError.Text = "No ha especificado un archivo."
        End If
    End Sub

    Protected Sub cmdLeerAnchoFijo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLeerAnchoFijo.Click
        Try
            Dim ds As DataSet
            Dim filename As String = Server.MapPath("..\UploadsTxt\" & Label2.Text)

            Dim oDs As DataSet = ReadSubjectDataset()
            If oDs IsNot Nothing AndAlso oDs.Tables.Count > 0 AndAlso oDs.Tables(0).Rows.Count > 0 Then
                ds = TextToDataSet.ConvertFixed(filename, "Test", oDs)
                ProcesaFichas(ds)
            End If
            gvFichasxImport.DataSourceID = "SqlDSFichasxImport"
            MultiView1.SetActiveView(ViewFichas)
            gvFichasxImport.DataBind()

        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub

    Sub CargarXML()
        Dim oDs As DataSet = ReadSubjectDataset()
    End Sub

    Function ReadSubjectDataset() As DataSet
        Dim oDs As New DataSet
        oDs.ReadXml(Server.MapPath(strXmlFilName))
        Return oDs
    End Function

#Region "Procesa las cuotas importadas"
    'Sub ProcesaFichas(ByVal ds As DataSet)
    '    Try
    '        Dim daFichasImport As New DataAccess.FichasImport
    '        Dim oDs As New DataSet
    '        Dim dt As DataTable = oDs.Tables.Add("Registros")

    '        dt.Columns.Add("Seguro", Type.GetType("System.String"))
    '        dt.Columns.Add("Cedula", Type.GetType("System.String"))
    '        dt.Columns.Add("NPatronal", Type.GetType("System.String"))
    '        dt.Columns.Add("TipoSeguro", Type.GetType("System.String"))
    '        dt.Columns.Add("Nombre", Type.GetType("System.String"))
    '        dt.Columns.Add("AñoCuota", Type.GetType("System.String"))
    '        dt.Columns.Add("MesCuota", Type.GetType("System.String"))
    '        dt.Columns.Add("FechaPago", Type.GetType("System.DateTime"))
    '        dt.Columns.Add("Salario", Type.GetType("System.Double"))
    '        dt.Columns.Add("FechaCuota", Type.GetType("System.DateTime"))

    '        Dim Seguro As String
    '        Dim Cedula As String
    '        Dim Patrono As String
    '        Dim ClaseSeg As String
    '        Dim Nombre As String
    '        Dim AñoCuota As String
    '        Dim MesCuota As String
    '        Dim FechaPago As String
    '        Dim Salario As String

    '        Dim añoPago As String
    '        Dim mesPago As String
    '        Dim diaPago As String
    '        Dim FechaPagox As Date
    '        Dim FechaCuota As Date
    '        Dim identificador As String

    '        Dim counterDS As Integer = ds.Tables(0).Rows.Count
    '        daFichasImport.DeleteFichasImport()
    '        For x = 0 To counterDS - 1
    '            Seguro = ds.Tables(0).Rows(x).Item("Seguro")
    '            Cedula = ds.Tables(0).Rows(x).Item("Cedula")
    '            Patrono = ds.Tables(0).Rows(x).Item("NPatronal")
    '            ClaseSeg = ds.Tables(0).Rows(x).Item("TipoSeguro")
    '            Nombre = ds.Tables(0).Rows(x).Item("Nombre")
    '            AñoCuota = ds.Tables(0).Rows(x).Item("AñoCuota")
    '            MesCuota = ds.Tables(0).Rows(x).Item("MesCuota")
    '            FechaPago = ds.Tables(0).Rows(x).Item("FechaPago")
    '            Salario = ds.Tables(0).Rows(x).Item("Salario")

    '            Dim oDr As DataRow
    '            oDr = oDs.Tables(0).NewRow
    '            oDr("Seguro") = Seguro
    '            oDr("Cedula") = Cedula
    '            oDr("NPatronal") = Patrono
    '            oDr("TipoSeguro") = ClaseSeg
    '            oDr("Nombre") = Nombre
    '            oDr("AñoCuota") = AñoCuota
    '            oDr("MesCuota") = MesCuota

    '            añoPago = FechaPago.Substring(0, 4)
    '            mesPago = FechaPago.Substring(4, 2)
    '            diaPago = FechaPago.Substring(6, 2)
    '            FechaPagox = Date.Parse(añoPago & "-" & mesPago & "-" & diaPago)
    '            FechaCuota = Date.Parse(AñoCuota & "-" & MesCuota & "-" & 1)
    '            Dim salariox As Double = Salario.Substring(0, 9) / 100
    '            oDr("Salario") = salariox
    '            oDr("FechaPago") = FechaPagox
    '            oDr("FechaCuota") = FechaCuota
    '            oDs.Tables(0).Rows.Add(oDr)
    '            oDs.AcceptChanges()

    '            Dim idFichasImport As Integer = daFichasImport.SelectFichasxMaxId_ZZ() + 1
    '            Select Case rblIdentificador.SelectedValue
    '                Case 1
    '                    identificador = Cedula
    '                Case 2
    '                    identificador = Seguro
    '            End Select

    '            'Select Case Seguro
    '            '    Case "9999999"
    '            '        identificador = Cedula
    '            '    Case "0000000"
    '            '        identificador = Cedula
    '            '    Case Else
    '            '        identificador = Seguro
    '            'End Select

    '            txtIdentificador.Text = identificador
    '            'txtIdentificador.Text = Cedula
    '            lblNombre.Text = Nombre
    '            lblTotalRegistros.Text = counterDS

    '            daFichasImport.InsertFichasImport(idFichasImport, identificador, FechaPagox, Patrono, MesCuota, AñoCuota, salariox, mesPago, añoPago, FechaCuota, Nombre, Cedula, Seguro, ClaseSeg, FechaPago)
    '        Next
    '        gvFichasxImport.DataBind()

    '    Catch ex As Exception
    '        lblError.Visible = True
    '        lblError.Text = ex.Message
    '    End Try
    'End Sub


    Sub ProcesaFichas(ByVal ds As DataSet)
        Try
            Dim daFichasImport As New DataAccess.FichasImport
            Dim oDs As New DataSet
            Dim dt As DataTable = oDs.Tables.Add("Registros")

            dt.Columns.Add("Seguro", Type.GetType("System.String"))
            dt.Columns.Add("Cedula", Type.GetType("System.String"))
            dt.Columns.Add("NPatronal", Type.GetType("System.String"))
            dt.Columns.Add("TipoSeguro", Type.GetType("System.String"))
            dt.Columns.Add("Nombre", Type.GetType("System.String"))
            dt.Columns.Add("AñoCuota", Type.GetType("System.String"))
            dt.Columns.Add("MesCuota", Type.GetType("System.String"))
            dt.Columns.Add("FechaPago", Type.GetType("System.DateTime"))
            dt.Columns.Add("Salario", Type.GetType("System.Double"))
            dt.Columns.Add("FechaCuota", Type.GetType("System.DateTime"))

            Dim counterDS As Integer = ds.Tables(0).Rows.Count
            daFichasImport.DeleteFichasImport()
            For x = 0 To counterDS - 1
                Dim Seguro = ds.Tables(0).Rows(x).Item("Seguro").ToString()
                Dim Cedula = ds.Tables(0).Rows(x).Item("Cedula").ToString()
                Dim Patrono = ds.Tables(0).Rows(x).Item("NPatronal").ToString()
                Dim ClaseSeg = ds.Tables(0).Rows(x).Item("TipoSeguro").ToString()
                Dim Nombre = ds.Tables(0).Rows(x).Item("Nombre").ToString()
                Dim AñoCuota = ds.Tables(0).Rows(x).Item("AñoCuota").ToString()
                Dim MesCuota = ds.Tables(0).Rows(x).Item("MesCuota").ToString()
                Dim FechaPago = ds.Tables(0).Rows(x).Item("FechaPago").ToString()
                Dim Salario = ds.Tables(0).Rows(x).Item("Salario").ToString()

                Dim oDr As DataRow = oDs.Tables(0).NewRow
                oDr("Seguro") = Seguro
                oDr("Cedula") = Cedula
                oDr("NPatronal") = Patrono
                oDr("TipoSeguro") = ClaseSeg
                oDr("Nombre") = Nombre
                oDr("AñoCuota") = AñoCuota
                oDr("MesCuota") = MesCuota

                ' Utilizando la función auxiliar para parsear y formatear la fecha
                Dim fechaPagox As Date
                Try
                    ' Asumiendo que rblFormatoFecha es tu RadioButtonList con los formatos de fecha

                    ' Cuando llames a TryParseAndFormatDateCorrectly, incluye este valor
                    fechaPagox = TryParseAndFormatDateCorrectly(FechaPago, "1")

                Catch ex As Exception
                    lblError.Visible = True
                    lblError.Text = "Error al parsear la fecha: " & ex.Message
                    Exit Sub
                End Try

                Dim FechaCuota As Date = Date.Parse(AñoCuota & "-" & MesCuota & "-" & "01")
                Dim salariox As Double = Double.Parse(Salario) / 100
                oDr("Salario") = salariox
                oDr("FechaPago") = fechaPagox
                oDr("FechaCuota") = FechaCuota
                oDs.Tables(0).Rows.Add(oDr)
                oDs.AcceptChanges()

                Dim idFichasImport As Integer = daFichasImport.SelectFichasxMaxId_ZZ() + 1
                Dim identificador As String
                Select Case rblIdentificador.SelectedValue
                    Case 1
                        identificador = Cedula
                    Case 2
                        identificador = Seguro
                End Select

                txtIdentificador.Text = identificador
                lblNombre.Text = Nombre
                lblTotalRegistros.Text = counterDS.ToString()

                daFichasImport.InsertFichasImport(idFichasImport, identificador, fechaPagox, Patrono, MesCuota, AñoCuota, salariox, fechaPagox.Month.ToString(), fechaPagox.Year.ToString(), FechaCuota, Nombre, Cedula, Seguro, ClaseSeg, FechaPago)
            Next
            gvFichasxImport.DataBind()

        Catch ex As Exception
            lblError.Visible = True
            lblError.Text = ex.Message
        End Try
    End Sub
    Function TryParseAndFormatDateCorrectly(inputDate As String, dateFormatSelection As String) As Date
        Dim parsedDate As Date
        Dim yearPrefix As String = If(inputDate.Length = 6, "20", "") ' Prefijo para fechas cortas

        ' Intenta parsear fechas en formato YYYYMMDD o YYMMDD
        Dim formats() As String = {"yyyyMMdd", "yyMMdd"}
        For Each Formato In formats
            If DateTime.TryParseExact(yearPrefix & inputDate, Formato, System.Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, parsedDate) Then
                ' Fecha parseada correctamente, sale del bucle
                Exit For
            End If
        Next

        ' Ajusta el formato de salida basado en la selección del RadioButtonList
        Dim outputFormat As String = If(dateFormatSelection = "1", "MM-dd-yyyy", "dd-MM-yyyy")
        Return parsedDate.ToString(outputFormat)
    End Function



#End Region

    Protected Sub cmdVerFichas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdVerFichas.Click
        MultiView1.SetActiveView(ViewFichas)
        ' gvFichasxImport.DataSourceID = "SqlDSFichasxImport"
        gvFichasxImport.DataBind()
    End Sub

    Protected Sub cmdVerCuotas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdVerRendimientos.Click
        MultiView1.SetActiveView(ViewRendimientos)
        gvRendimientosEtapa1.DataBind()
        gvRendimientosEtapa2.DataBind()

    End Sub

    Protected Sub cmdVerAportaciones_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdVerAportaciones.Click
        MultiView1.SetActiveView(ViewAportacionesTemp)
    End Sub


#Region "Calculo de cuotas según fondo general"
#Region "Inicializa el Calculo de cuotas"
    Sub InicializaCalcCuotas(ByVal mes As Integer, ByVal año As Integer)
        Try

            Dim fechax As Date
            Dim FGIngresosNetoPorInteres As Double
            Dim FGNumeroCuotasFinalMes As Double
            Dim UltimoDiaVigente As Date
            Dim FechaZ As Date = CType(1 & "/" & mes & "/" & año, Date)
            UltimoDiaVigente = DateAdd(DateInterval.Day, -1, FechaZ)

            daValorCuotaCalculo.Delete()

            DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectByFecha(UltimoDiaVigente)
            With DsValorCuotaFondoGeneral.Tables(0).Rows(0)
                fechax = .Item("Fecha")
                FGIngresosNetoPorInteres = .Item("InteresesDevengados")
                FGNumeroCuotasFinalMes = .Item("NumeroCuotasFinalMes")
                daValorCuotaCalculo.Insertar(0, fechax, FGIngresosNetoPorInteres, FGNumeroCuotasFinalMes)
            End With

            DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectByMesAño(mes, año)
            Dim x As Integer
            For x = 0 To DsValorCuotaFondoGeneral.Tables(0).Rows.Count - 1
                With DsValorCuotaFondoGeneral.Tables(0).Rows(x)
                    fechax = .Item("Fecha")
                    FGIngresosNetoPorInteres = .Item("InteresesDevengados")
                    FGNumeroCuotasFinalMes = .Item("NumeroCuotasFinalMes")
                    daValorCuotaCalculo.Insertar(x + 1, fechax, FGIngresosNetoPorInteres, FGNumeroCuotasFinalMes)
                End With
            Next x
            daValorCuotaCalculo.Inicializacion()
            gvCuotasCalculadas.DataBind()

        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub
#End Region

#End Region

#Region "Aportaciones"

    Protected Sub cmdCalcularAportaciones_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularAportaciones.Click
        Try
            limpiarMensajesAportaciones()
            Dim identificador As String
            lblInicioAportaciones.Text = "Inicio: " & Now
            If txtIdentificador.Text = String.Empty Then
                lblErrorAportaciones.Text = "No ha cargado cuotas de cuenta individual"

            Else
                identificador = txtIdentificador.Text
                CargaFichasAportacionesTemp()
                CalcularAportaciones(txtIdentificador.Text)
                'CargaFichasAportacionesTemp()
                daRendimiento.DeleteRendimientosEtapa1(identificador)
                daRendimiento.DeleteRendimientosEtapa2(identificador)

                lblMensajeAportaciones.Text = "Fin del calculo de aportaciones"
                lblFinAportaciones.Text = "Fin: " & Now
                lblTotalAportes.Text = String.Format("{0:c}", daAportaciones.SelectSumTotalByIdentificador(identificador))
                lblTotalSalarios.Text = String.Format("{0:c}", daAportaciones.SelectSumTotalSalariosByIdentificador(identificador))
            End If
            MultiView1.SetActiveView(ViewAportacionesResultantes)
            gvFichas.DataBind()
            gvAcumulador.DataBind()
            gvAportaciones.DataBind()

        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdVerAportacionesResultantes_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdVerAportacionesResultantes.Click
        MultiView1.SetActiveView(ViewAportacionesResultantes)
        gvFichas.DataBind()
        gvAcumulador.DataBind()
        gvAportaciones.DataBind()
    End Sub

    Protected Sub gvAportaciones_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAportaciones.RowCommand
        Try
            Dim status As String
            Dim identi As String = txtIdentificador.Text
            Dim id As Integer
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Select Case e.CommandName
                Case "Marcar"
                    status = gvAportaciones.Rows(rowIndex).Cells(8).Text
                    id = gvAportaciones.Rows(rowIndex).Cells(0).Text

                    If status = "&nbsp;" Then
                        daAportaciones.Marcar(identi, id)
                    Else
                        daAportaciones.DesMarcar(identi, id)
                    End If
                    gvAportaciones.DataBind()
            End Select

        Catch ex As Exception

        End Try
    End Sub

#Region "Calcular aportaciones metodo viejo"
    Sub CalcularAportaciones(ByVal Identificador As String, ByVal MesCuota As String, ByVal AñoCuota As String)
        Try
            'Dim fechax As Date
            'Select Case rblFormatoFecha.SelectedValue
            '    Case "DDMMYY"
            '        fechax = CType(1 & "/" & mes & "/" & Año, Date)
            '    Case "MMDDYY"
            '        fechax = CType(mes & "/" & 1 & "/" & Año, Date)
            'End Select

            'Dim diaMes As Integer = Date.DaysInMonth(fechax.Year, fechax.Month)
            Dim x As Integer
            Dim y As Integer = 1
            Dim año As Integer = AñoCuota
            Dim mes As Integer = MesCuota
            Dim MontoPago As Double = 0
            Dim Aporte As Double = 0
            Dim AporteMoroso As Double = 0
            Dim AporteRegular As Double = 0
            Dim Patrono As String
            Dim FlagPagoMoroso As Boolean
            'Dim flagPatronoAporta As Boolean
            Dim flagPagoExonerado As Boolean
            Dim FechaPago As Date
            Dim PorcentajeAhorro As Double
            Dim PagoAcumulado As Double = 0
            Dim SalarioAcumulado As Double
            Dim CantidadPagos As Integer
            Dim dsCuotas As New DataSet
            Dim Cuota As Double
            Dim Excedente As Double
            Dim PorcentajeExcedente As Double
            Dim PorcentajeExcedenteCalculado As Double

            If AñoCuota = 2019 Then
                Dim rt As String = "parada de prueba"
            End If

            '*********************************************************************************************************
            '   Porcentaje de ahorro vigente para la fecha
            DsIntereses = daIntereses.SelectByAñoMes(año, mes)
            PorcentajeAhorro = DsIntereses.Tables(0).Rows(0).Item("PorcentajeAhorro") / 100

            '*********************************************************************************************************
            dsAcumuladorCuotas = daFichasImport.Select_FichasxImportAcumaladoSalarios(Identificador, AñoCuota, MesCuota)

            If dsAcumuladorCuotas.Tables(0).Rows.Count <> 0 Then
                SalarioAcumulado = dsAcumuladorCuotas.Tables(0).Rows(0).Item("SalarioAcumulado")
                CantidadPagos = dsAcumuladorCuotas.Tables(0).Rows(0).Item("CantidadPagos")
                Excedente = SalarioAcumulado - 500
                daAcumuladorCuotas.Insertar(Identificador, AñoCuota, MesCuota, SalarioAcumulado)

                If SalarioAcumulado > 500 Then
                    dsCuotas = daFichasImport.Select_FichasxImportSelectByIdentificador(Identificador, MesCuota, AñoCuota)

                    If CantidadPagos > 1 Then
                        For d = 0 To CantidadPagos - 1
                            'calculo del porcetaje que representa el la cuota de la totalidad acumulada
                            Cuota = dsCuotas.Tables(0).Rows(d).Item("Salario")
                            Patrono = dsCuotas.Tables(0).Rows(d).Item("NPatronal")
                            FechaPago = dsCuotas.Tables(0).Rows(d).Item("FechaPago")

                            ''*******************************************************************************
                            ''Subsidios - Serán tomados encuenta
                            'flagPatronoAporta = daPatronoNoAporta.PatronoAporta(Patrono)

                            flagPagoExonerado = PagoExonerado(Patrono, y, mes, año, AñoCuota, MesCuota)
                            FlagPagoMoroso = CalcPagoMoroso(FechaPago, MesCuota, AñoCuota)

                            PorcentajeExcedente = (Cuota * 100) / SalarioAcumulado
                            PorcentajeExcedenteCalculado = Excedente * (PorcentajeExcedente / 100)
                            Aporte = PorcentajeAhorro * PorcentajeExcedenteCalculado

                            ''*********************************************************************************************************
                            ''   Determina si el aporte esta moroso o no
                            'If flagPagoExonerado Then
                            '   AporteRegular = Aporte
                            'Else
                            If FlagPagoMoroso Then
                                AporteMoroso = Aporte
                            Else
                                AporteRegular = Aporte
                            End If
                            'End If
                            '*************************************************************************************
                            If Aporte <> 0 Then
                                daAportaciones.Insertar(Identificador, FechaPago, FechaPago.Month, FechaPago.Year, AporteRegular, AporteMoroso, Aporte, MesCuota, AñoCuota, Patrono, SalarioAcumulado, PorcentajeAhorro, Excedente, PorcentajeExcedente, PorcentajeExcedenteCalculado)
                            End If
                        Next
                    Else
                        'calculo del porcetaje que representa el la cuota de la totalidad acumulada
                        Cuota = dsCuotas.Tables(0).Rows(0).Item("Salario")
                        Patrono = dsCuotas.Tables(0).Rows(0).Item("NPatronal")
                        FechaPago = dsCuotas.Tables(0).Rows(0).Item("FechaPago")

                        ''*******************************************************************************
                        ''Subsidios - Serán tomados encuenta
                        ''flagPatronoAporta = daPatronoNoAporta.PatronoAporta(Patrono)

                        flagPagoExonerado = PagoExonerado(Patrono, y, mes, año, AñoCuota, MesCuota)
                        FlagPagoMoroso = CalcPagoMoroso(FechaPago, MesCuota, AñoCuota)

                        PorcentajeExcedente = (Cuota * 100) / SalarioAcumulado
                        PorcentajeExcedenteCalculado = Excedente * (PorcentajeExcedente / 100)
                        Aporte = PorcentajeAhorro * PorcentajeExcedenteCalculado

                        ''*********************************************************************************************************
                        ''   Determina si el aporte esta moroso o no
                        'If flagPagoExonerado Then
                        '   AporteRegular = Aporte
                        'Else
                        If FlagPagoMoroso Then
                            AporteMoroso = Aporte
                        Else
                            AporteRegular = Aporte
                        End If
                        'End If
                        '*************************************************************************************
                        If Aporte <> 0 Then
                            daAportaciones.Insertar(Identificador, FechaPago, FechaPago.Month, FechaPago.Year, AporteRegular, AporteMoroso, Aporte, MesCuota, AñoCuota, Patrono, SalarioAcumulado, PorcentajeAhorro, Excedente, PorcentajeExcedente, PorcentajeExcedenteCalculado)
                        End If

                    End If
                End If
            End If

        Catch ex As Exception
            lblErrorAportaciones.Text = ex.Message
        End Try
    End Sub
#End Region

#Region "Calculo de Aportaciones"
    Sub CalcularAportaciones(ByVal identificador As String)
        Try
            'Dim identificador As String
            Dim AñoInicio As Int16 = ddlAñoInicio.SelectedValue
            Dim añoFin As Int16 = ddlAñoFin.SelectedValue
            Dim MesInicio As Int16 = ddlMesInicio.Text
            Dim mesFin As Int16 = ddlMesFin.Text
            Dim MesCuotax As String
            Dim dsIdentificador As DataSet = daFichasImport.SelectBySPFichasxImportSelectAll(identificador)
            'prueba
            'identificador = dsIdentificador.Tables(0).Rows(0).Item("Cedula")
            daAportaciones.DeleteAportaciones(identificador)

            For añox = AñoInicio To añoFin
                For x = MesInicio To mesFin
                    MesCuotax = Right("0" & x, 2)
                    If añox = 2019 Then
                        Dim btn As Int32 = 2019
                    End If
                    daTemp.CargarFichasxImport(identificador, añox, MesCuotax)
                    CalcularAportaciones(identificador, MesCuotax, añox)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next
            Next
        Catch ex As Exception
            lblErrorAportaciones.Text = ex.Message
        End Try
    End Sub


#Region "Funcion PagoExonerado"
    Function PagoExonerado(ByVal xPatrono As String, ByVal xDiaPago As String, ByVal xMesPago As String, ByVal xAñoPago As String, ByVal xAñoCuota As String, ByVal xMesCuota As String) As Boolean
        '*************************************************************************************
        ' Primero determina si el pago ha sido exonerado basado en un archivo suministrado por el sr. Parada
        ' de no estar exonerado evalua si es moroso o es regular (los pagos podrían haber sido exonerados por problemas
        ' en la agencia ya sea fenomenos naturales u otra indole.)
        '*************************************************************************************
        xDiaPago = xDiaPago
        xMesPago = Right("0" & xMesPago, 2)
        dsPagosExonerados = daPagosExonerados.SelectBy(xPatrono, xDiaPago, xMesPago, xAñoPago, xAñoCuota, xMesCuota)

        If dsPagosExonerados.Tables(0).Rows.Count <> 0 Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region

#Region "Funcion Inspeccion determina si el monto es superior a 500"
    Function Inspeccion(ByVal Monto As Double) As Boolean
        If Monto < 500 Then
            Return False
        Else
            Return True
        End If
    End Function
#End Region

#Region "Funcion CalcInteresVigente devuelve el interes vigente segun la fecha"
    Function CalcInteresVigente(ByVal Año As Int16, ByVal Mes As Int16) As Double
        Dim interes As Double
        Try
            DsIntereses = daIntereses.SelectByAñoMes(Año, Mes)
            interes = DsIntereses.Tables(0).Rows(0).Item(0)
            interes = interes / 100
            Return interes
        Catch ex As Exception
            Return 0
        End Try
    End Function
#End Region

#Region "Funcion CalcPagoMoroso, evalua la fecha de pago con respecto a la fecha cuota para determinar si es moroso"
    Function CalcPagoMoroso(ByVal fechaPago As Date, ByVal MesCuota As String, ByVal AñoCuota As String) As Boolean
        Dim UltimoDiaVigente As Date
        Dim FechaZ As Date = CType(1 & "/" & MesCuota & "/" & AñoCuota, Date)
        UltimoDiaVigente = DateAdd(DateInterval.Day, -1, DateAdd(DateInterval.Month, 2, FechaZ))
        If fechaPago > UltimoDiaVigente Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region
#End Region

#End Region

#Region "Rendimientos"

    Protected Sub cmdCalcularRendimientos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularRendimientos.Click
        Dim etapa1 As Date
        Dim etapa2 As Date

        limpiarMensajesRendimientos()
        lblError.Text = String.Empty

        If txtIdentificador.Text = String.Empty Then
            lblError.Text = "No ha cargado cuotas de cuenta individual"
        Else
            Try
                daRendimiento.DeleteRendimientosEtapa1(txtIdentificador.Text)
                daRendimiento.DeleteRendimientosEtapa2(txtIdentificador.Text)

                CalculaEtapa1(txtIdentificador.Text)
                etapa1 = Now

                CalcularRendimientoEtapa2(txtIdentificador.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text, txtFechaTope.Text)
                etapa2 = Now


                lblFinCalculoEtapa1.Text = "Etapa1: " & etapa1
                lblFinRendimientos.Text = "Etapa2: " & etapa2
                lblMensajeRendimientos.Text = "Fin del calculo de rendimientos"
            Catch ex As Exception
                lblError.Text = ex.Message
            End Try

        End If
        MultiView1.SetActiveView(ViewRendimientos)
        gvRendimientosEtapa1.DataBind()
        gvRendimientosEtapa2.DataBind()
    End Sub


#Region "Calculo de rendimientos Etapa1"
    Sub CalculaEtapa1(identificador As String)
        Dim ds As New DataSet
        ' Dim contador As Integer
        ' Dim identificador As String

        lblInicioRendinientos.Text = "Inicio:" & Now
        Try
            ' ds = daAportaciones.SelectIdentificadorUnico
            ' contador = ds.Tables(0).Rows.Count
            'For x = 0 To contador - 1
            'identificador = ds.Tables(0).Rows(x).Item("Identificador")
            CalculoRendimientoEtapa1(identificador)
            ' Next
        Catch ex As Exception
            lblError.Text = ex.Message
        End Try

    End Sub

    Sub CalculoRendimientoEtapa1(ByVal Identificador As String)
        Dim NewDS As New DataSet
        Dim contador As Integer
        Dim MesAporte As Integer
        Dim AñoAporte As Integer
        Dim MontoAporte As Double
        Dim ReservaInicial As Double = 0
        Dim InteresesGenerados As Double = 0
        Dim ReservaFinal As Double = 0
        Dim ReservaFinalAnterior As Double = 0
        Dim RendimientoNominal As Double
        Dim DiasEnElMes As Integer
        'Dim DiasEnElAño As Integer
        Dim AportesIngresados As Double = 0

        'solo trae los aportes calculados hasta el 1-8-2008
        dsAportaciones = daAportaciones.AcumuladoSelectByIdentificador(Identificador)
        contador = dsAportaciones.Tables(0).Rows.Count

        NewDS.Tables.Add()
        With NewDS.Tables(0).Columns
            .Add("AñoAporte")
            .Add("MesAporte")
            .Add("MontoAporte")
            .Add("ReservaInicial")
            .Add("RendimientoNominal")
            .Add("InteresesGenerados")
            .Add("ReservaFinal")
        End With

        For x = 0 To contador - 1
            '**************************************************************************************
            '   Busqueda del valor de reservaFinal del mes anterior
            Dim y As Integer = x - 1
            If y < 0 Then
                ReservaFinalAnterior = 0
            Else
                ReservaFinalAnterior = NewDS.Tables(0).Rows(y).Item("ReservaFinal")
                MontoAporte = dsAportaciones.Tables(0).Rows(x).Item("MontoAporte")
            End If
            '************************************************************************************
            MesAporte = dsAportaciones.Tables(0).Rows(x).Item("MesAporte")
            AñoAporte = dsAportaciones.Tables(0).Rows(x).Item("AñoAporte")
            MontoAporte = dsAportaciones.Tables(0).Rows(x).Item("MontoAporte")

            NewDS.Tables(0).Rows.Add()
            With NewDS.Tables(0).Rows(x)
                DiasEnElMes = Date.DaysInMonth(AñoAporte, MesAporte)
                .Item("MesAporte") = MesAporte
                .Item("AñoAporte") = AñoAporte
                .Item("MontoAporte") = Math.Round(MontoAporte, 2)
                ReservaInicial = ReservaFinalAnterior
                .Item("ReservaInicial") = Math.Round(ReservaInicial, 2)
                dsRendimiento = daRendimiento.SelectByMesAño(MesAporte, AñoAporte)

                If dsRendimiento.Tables(0).Rows.Count <> 0 Then
                    RendimientoNominal = dsRendimiento.Tables(0).Rows(0).Item("RendimientoNominal")
                    .Item("RendimientoNominal") = RendimientoNominal
                    RendimientoNominal = RendimientoNominal / 100
                End If

                InteresesGenerados = ((ReservaInicial + MontoAporte) * RendimientoNominal) * (DiasEnElMes / 360)
                .Item("InteresesGenerados") = Math.Round(InteresesGenerados, 2)
                ReservaFinal = ReservaInicial + InteresesGenerados + MontoAporte
                .Item("ReservaFinal") = Math.Round(ReservaFinal, 2)
            End With
            daRendimiento.InsertEtapa1(Identificador, MesAporte, AñoAporte, MontoAporte, ReservaInicial, RendimientoNominal, InteresesGenerados, ReservaFinal)
        Next
    End Sub

#End Region

#Region "Calculo de Rendimientos Etapa2"
    Sub CalcularRendimientoEtapa2(ByVal Identificador As String, ByVal MesInicio As Int16, ByVal MesFin As Int16, ByVal año As Int16, ByVal FechaTopeCalculo As Date)
        Dim FechaFondo As Date
        Dim FechaCalc As Date
        Dim FGIngresosNetoPorInteres As Decimal
        Dim FGNumeroCuotasFinalMes As Decimal
        Dim FGValorCuotaFinal As Decimal
        Dim SaldoInicial As Decimal = 0
        Dim NumeroCuotasIniciales As Decimal = 0
        Dim NumeroCuotasFinales As Decimal = 0
        Dim SaldoFinalEtapa1 As Decimal = 0
        Dim SaldoFinal As Decimal = 0
        Dim AcumuladoAportesDelMes As Decimal = 0
        Dim ValorCuotaFinal As Decimal = 0
        Dim AcumuladoCuotasDelMes As Decimal = 0
        Dim AcumuladoInteresDelMes As Decimal = 0
        Dim SaldoFinalDiaAnterior As Decimal = 0
        Dim ValorCuotaFinalDiaAnterior As Decimal = 0
        Dim RentabilidadMensual As Decimal = 0
        Dim RentabilidadAcumulada As Decimal = 0
        Dim ultimoDiaDelMes As Date
        Dim TotalRegFondo As Integer
        Dim NewDS As New DataSet

        NewDS.Tables.Add()
        With NewDS.Tables(0).Columns
            .Add("Id")
            .Add("Fecha")
            .Add("SaldoInicial")
            .Add("AportePagado")
            .Add("InteresNeto")
            .Add("SaldoFinal")
            .Add("NumeroCuotasIniciales")
            .Add("CuotasDelMes")
            .Add("NumeroCuotasFinales")
            .Add("FGIngresoNetoPorInteres")
            .Add("FGNumeroCuotasFinalMes")
            .Add("FGValorCuotaFinal")
            .Add("AcumuladoAportesDelMes")
            .Add("AcumuladoCuotasDelMes")
            .Add("AcumuladoInteresDelMes")
        End With

        '***********************************************************************************************************************************
        DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectAll
        'If año = 2008 And MesInicio = 8 Then
        '    SaldoFinalEtapa1 = DaRendimineto.SaldoFinalEtapa1(Identificador)
        'Else
        '    MaxFechaRendimiento2 = DaRendimineto.Etapa2FechaMaxConRendimiento(Identificador)
        '    SaldoFinalEtapa1 = DaRendimineto.SaldoFinalMaxFechaFechaRendimiento2(Identificador, MaxFechaRendimiento2)
        'End If
        SaldoFinalEtapa1 = DaRendimineto.SaldoFinalEtapa1(Identificador)
        '*********************************************************************************
        ' Este ciclo se recorrera por tantos días existan en la tabla del fondo general
        TotalRegFondo = DsValorCuotaFondoGeneral.Tables(0).Rows.Count
        Dim y As Integer = 0
        For x = 1 To TotalRegFondo - 1
            Dim InteresNeto As Decimal = 0
            Dim ValorCuotaInicial As Decimal = 0
            Dim AportePagado As Decimal = 0
            Dim MontoAporte As Decimal = 0
            Dim CuotasDelMes As Decimal = 0
            Dim NoAplicar As String = String.Empty

            NewDS.Tables(0).Rows.Add()
            With NewDS.Tables(0).Rows(y)
                '********************
                FechaFondo = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("Fecha")
                Select Case rblFormatoFecha.SelectedValue
                    Case 2 '"DDMMYY"
                        FechaCalc = 1 & "/" & FechaFondo.Month & "/" & FechaFondo.Year
                    Case 1 '"MMDDYY"
                        FechaCalc = FechaFondo.Month & "/" & 1 & "/" & FechaFondo.Year
                End Select
                ultimoDiaDelMes = FechaCalc.AddMonths(1).AddDays(-1)

                FGIngresosNetoPorInteres = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGIngresoNetoPorInteres")
                FGNumeroCuotasFinalMes = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGNumeroCuotasFinalMes")
                FGValorCuotaFinal = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGValorCuotaFinal")
                ValorCuotaFinalDiaAnterior = FGValorCuotaFinal
                ValorCuotaInicial = ValorCuotaFinalDiaAnterior

                '***********************************************************************************************************************************
                '   SALDO INICIAL
                '***********************************************************************************************************************************
                If x = 1 Then ' si es el primer dia del Ciclo se inicializa el Valor
                    SaldoInicial = SaldoFinalEtapa1
                    ValorCuotaFinalDiaAnterior = 1
                Else
                    SaldoInicial = SaldoFinalDiaAnterior
                End If
                .Item("SaldoInicial") = SaldoInicial
                '***********************************************************************************************************************************
                '   APORTE PAGADO
                ' Carga los aportes según un determinado identificador para una Fecha 
                '***********************************************************************************************************************************
                dsAportaciones = daAportaciones.SelectByIdentificadorFecha(Identificador, FechaFondo)
                If dsAportaciones.Tables(0).Rows.Count <> 0 Then

                    '5-10-2018  modificación al programa debido a que no acumulaba mas de un aporte para el mismo día
                    Dim cantidadAportes As Int16                                                            '5-10-2018
                    cantidadAportes = dsAportaciones.Tables(0).Rows.Count()                                 '5-10-2018
                    For r = 0 To cantidadAportes - 1                                                        '5-10-2018
                        MontoAporte = MontoAporte + dsAportaciones.Tables(0).Rows(r).Item("MontoAporte")    '5-10-2018
                    Next r                                                                                  '5-10-2018
                    'MontoAporte = dsAportaciones.Tables(0).Rows(0).Item("MontoAporte")                      5-10-2018

                    .Item("AportePagado") = MontoAporte
                    '********************************************************************************************************************************
                    ' Esta evaluación fue introducida el 31-7-2015 por peticion de prestaciones economicas y el equipo de madrid
                    ' para poder excluir aportes del cálculo
                    If IsDBNull(dsAportaciones.Tables(0).Rows(0).Item("NoAplicar")) = False Then
                        NoAplicar = dsAportaciones.Tables(0).Rows(0).Item("NoAplicar")
                    End If
                End If
                AportePagado = MontoAporte

                InteresNeto = (FGIngresosNetoPorInteres / FGNumeroCuotasFinalMes) * NumeroCuotasFinales
                SaldoFinal = SaldoInicial + AportePagado + InteresNeto
                NumeroCuotasIniciales = SaldoInicial / ValorCuotaInicial

                '***********************************************************************************************************************************
                '   CUOTAS DEL MES
                If AportePagado = 0 Then
                    CuotasDelMes = 0
                Else
                    CuotasDelMes = AportePagado / ValorCuotaInicial
                End If
                '***********************************************************************************************************************************
                NumeroCuotasFinales = NumeroCuotasIniciales + CuotasDelMes

                If NumeroCuotasFinales = 0 Then
                    ValorCuotaFinal = 0
                Else
                    ValorCuotaFinal = SaldoFinal / NumeroCuotasFinales
                    RentabilidadMensual = Math.Pow(ValorCuotaFinal / ValorCuotaInicial, (360 / 31)) - 1
                End If

                AcumuladoAportesDelMes = AcumuladoAportesDelMes + MontoAporte
                AcumuladoCuotasDelMes = AcumuladoCuotasDelMes + CuotasDelMes
                AcumuladoInteresDelMes = AcumuladoInteresDelMes + InteresNeto

                .Item("Id") = x
                .Item("Fecha") = FechaFondo
                .Item("FGIngresoNetoPorInteres") = FGIngresosNetoPorInteres
                .Item("FGNumeroCuotasFinalMes") = FGNumeroCuotasFinalMes
                .Item("FGValorCuotaFinal") = FGValorCuotaFinal
                .Item("CuotasDelMes") = CuotasDelMes
                .Item("NumeroCuotasIniciales") = NumeroCuotasIniciales
                .Item("NumeroCuotasFinales") = NumeroCuotasFinales
                .Item("InteresNeto") = InteresNeto
                .Item("SaldoFinal") = SaldoFinalDiaAnterior
                .Item("AcumuladoAportesDelMes") = AcumuladoAportesDelMes
                .Item("AcumuladoCuotasDelMes") = AcumuladoCuotasDelMes
                .Item("AcumuladoInteresDelMes") = AcumuladoInteresDelMes

                Select Case rblMetodoCalculo.SelectedValue
                    Case 1 'Mensual
                        '***************************************************************************************
                        ' guarda el valor cuando existe un aporte
                        If MontoAporte <> 0 And ValorCuotaFinal <> 0 Then
                            DaRendimineto.InsertEtapa2(Identificador, FechaFondo, SaldoInicial, InteresNeto, SaldoFinal, NumeroCuotasIniciales, CuotasDelMes, NumeroCuotasFinales, ValorCuotaInicial, ValorCuotaFinal, RentabilidadMensual, RentabilidadAcumulada, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes, InteresNeto)
                        End If

                        '' si es el ultimo dia del mes se guarda el rendimiento calculado
                        If FechaFondo = ultimoDiaDelMes And ValorCuotaFinal <> 0 Then
                            'If MontoAporte <> 0 And NoAplicar <> "N" Then
                            DaRendimineto.InsertEtapa2(Identificador, FechaFondo, SaldoInicial, InteresNeto, SaldoFinal, NumeroCuotasIniciales, CuotasDelMes, NumeroCuotasFinales, ValorCuotaInicial, ValorCuotaFinal, RentabilidadMensual, RentabilidadAcumulada, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes, InteresNeto)
                        End If

                        '' guarda el valor en la fecha tope de calculo y sale del ciclo
                        If FechaFondo = FechaTopeCalculo And ValorCuotaFinal <> 0 Then
                            DaRendimineto.InsertEtapa2(Identificador, FechaFondo, SaldoInicial, InteresNeto, SaldoFinal, NumeroCuotasIniciales, CuotasDelMes, NumeroCuotasFinales, ValorCuotaInicial, ValorCuotaFinal, RentabilidadMensual, RentabilidadAcumulada, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes, InteresNeto)
                            Exit For
                        End If
                '***************************************************************************************

                    Case 2 'Diario
                        'Esta linea solo la ejecuto para pruebas donde quiero guardar dia a dia
                        If ValorCuotaFinal <> 0 Then
                            DaRendimineto.InsertEtapa2(Identificador, FechaFondo, SaldoInicial, InteresNeto, SaldoFinal, NumeroCuotasIniciales, CuotasDelMes, NumeroCuotasFinales, ValorCuotaInicial, ValorCuotaFinal, RentabilidadMensual, RentabilidadAcumulada, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes, InteresNeto)
                        End If
                End Select

                SaldoFinalDiaAnterior = SaldoFinal
                AcumuladoAportesDelMes = 0
                AcumuladoCuotasDelMes = 0

            End With
            y = y + 1
        Next x

    End Sub
#End Region

#Region "Calculo de Rendimientos Moroso"
    Sub CalcularRendimientoMoroso(ByVal Identificador As String)
        Dim FGIngresosNetoPorInteres As Decimal
        Dim FGNumeroCuotasFinalMes As Decimal
        Dim FGValorCuotaFinal As Decimal

        Dim SaldoInicial As Decimal = 0
        Dim NumeroCuotasIniciales As Decimal = 0
        Dim NumeroCuotasFinales As Decimal = 0

        Dim SaldoFinalDiaAnterior As Decimal = 0
        Dim ValorCuotaFinalDiaAnterior As Decimal = 0

        Dim NewDS As New DataSet
        Dim FechaCuota As Date
        Dim contadorAportes As Integer

        Dim MesCuota As String
        Dim AñoCuota As String
        Dim PrimerDiaMoroso As Date
        Dim FechaAporte As Date
        Dim NPatrono As String
        Dim contadorDias As Integer
        Dim AporteMoroso As Decimal = 0
        Dim ValorCuota As Decimal = 0
        Dim InteresNeto As Decimal = 0
        Dim ValorCuotaInicial As Decimal = 0
        Dim CuotasDelMes As Decimal = 0
        Dim AcumuladorInteresNeto As Decimal = 0
        Dim PrimerDiaMorosox As Date

        NewDS.Tables.Add()
        With NewDS.Tables(0).Columns
            .Add("Id")
            .Add("Fecha")
            .Add("AporteMoroso")
            .Add("FechaAporte")
            .Add("PrimerDiaMoroso")
            .Add("FGIngresoNetoPorInteres")
            .Add("FGValorCuotaFinal")
            .Add("ValorCuota")
            .Add("AcumuladorInteresNeto")
            .Add("FGNumeroCuotasFinalMes")
        End With

        dsAportesMorosos = daAportaciones.AportesMorososByIdentificador(Identificador)
        contadorAportes = dsAportesMorosos.Tables(0).Rows.Count

        For rz = 0 To contadorAportes - 1
            NPatrono = dsAportesMorosos.Tables(0).Rows(rz).Item("NPatrono")
            MesCuota = dsAportesMorosos.Tables(0).Rows(rz).Item("MesCuota")
            AñoCuota = dsAportesMorosos.Tables(0).Rows(rz).Item("AñoCuota")
            FechaAporte = dsAportesMorosos.Tables(0).Rows(rz).Item("FechaAporte")
            AporteMoroso = dsAportesMorosos.Tables(0).Rows(rz).Item("AporteMoroso")

            FechaCuota = "1/" & MesCuota & "/20" & AñoCuota
            PrimerDiaMoroso = FechaCuota.AddMonths(2)
            PrimerDiaMorosox = PrimerDiaMoroso

            contadorDias = DateDiff(DateInterval.Day, PrimerDiaMoroso, FechaAporte)

            'Trae el valor de la cuota del fondo general del día anterior
            Dim ds As DataSet
            ds = daValorCuotaFondoGeneral.SelectByFecha(DateAdd(DateInterval.Day, -1, PrimerDiaMoroso))

            If ds.Tables(0).Rows.Count = 0 Then
                ValorCuota = 0
            Else
                FGValorCuotaFinal = ds.Tables(0).Rows(0).Item("FGValorCuotaFinal")
                ValorCuota = AporteMoroso / FGValorCuotaFinal
            End If

            AcumuladorInteresNeto = 0

            For tz = 0 To contadorDias - 1
                NewDS.Tables(0).Rows.Add()
                With NewDS.Tables(0).Rows(tz)
                    .Item("ID") = tz
                    If tz = 0 Then
                        .Item("AporteMoroso") = AporteMoroso
                        .Item("PrimerDiaMoroso") = PrimerDiaMorosox
                        .Item("ValorCuota") = ValorCuota
                        .Item("FechaAporte") = FechaAporte
                    End If
                    dsValoresFondoGeneral = daValorCuotaFondoGeneral.SelectByFecha(PrimerDiaMoroso)
                    If dsValoresFondoGeneral.Tables(0).Rows.Count <> 0 Then
                        FGIngresosNetoPorInteres = dsValoresFondoGeneral.Tables(0).Rows(0).Item("FGIngresoNetoPorInteres")
                        .Item("FGIngresoNetoPorInteres") = FGIngresosNetoPorInteres
                        FGNumeroCuotasFinalMes = dsValoresFondoGeneral.Tables(0).Rows(0).Item("FGNumeroCuotasFinalMes")
                        .Item("FGNumeroCuotasFinalMes") = FGNumeroCuotasFinalMes
                        .Item("FGValorCuotaFinal") = FGValorCuotaFinal
                        InteresNeto = (FGIngresosNetoPorInteres / FGNumeroCuotasFinalMes) * ValorCuota
                        AcumuladorInteresNeto = AcumuladorInteresNeto + InteresNeto
                        .Item("AcumuladorInteresNeto") = AcumuladorInteresNeto
                    End If
                    .Item("Fecha") = PrimerDiaMoroso
                    PrimerDiaMoroso = DateAdd(DateInterval.Day, 1, PrimerDiaMoroso)
                End With
            Next
            DaRendimineto.InsertRendimientoMoroso(Identificador, FechaAporte, AporteMoroso, MesCuota, AñoCuota, NPatrono, AcumuladorInteresNeto)
        Next
    End Sub
#End Region

#End Region

    Protected Sub cmdInicializar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdInicializar.Click
        LimpiarMensajes()

        daTemp.DeleteAportacionesTempAll()
        gvAportacionesTemp.DataBind()
        daTemp.DeleteAportacionesTempAll()
        Dim dsIdentificador As DataSet = daFichasImport.SelectBySPFichasxImportSelectAll(txtIdentificador.Text)
        Dim identificador As String = dsIdentificador.Tables(0).Rows(0).Item("Cedula")
        daAcumuladorCuotas.DeleteAcumuladorCuotas(identificador)
        gvAcumulador.DataBind()
        daAportaciones.DeleteAportaciones(identificador)
        daRendimiento.DeleteRendimientosEtapa1(identificador)
        daRendimiento.DeleteRendimientosEtapa2(identificador)
        gvRendimientosEtapa1.DataBind()
        gvRendimientosEtapa2.DataBind()
    End Sub

    Protected Sub cmdGenerarCertificacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdGenerarCertificacion.Click
        Try

            DsCertificaciones = daCertificaciones.SelectMontoCertificar(txtIdentificador.Text, txtFechaTope.Text)
            Dim Monto As Double = DsCertificaciones.Tables(0).Rows(0).Item("MontoCertificar")

            daCertificaciones.Insertar(txtPreparadoPor.Text, txtAprobadoPor.Text, txtIdentificador.Text, lblNombre.Text, Monto, txtFechaTope.Text, ddlTipoPrestaciones.SelectedValue)
            lblIdReporte.Text = daCertificaciones.SelectMaxIdReporte(txtIdentificador.Text)
            gvCertificaciones.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub ddlTipoPrestaciones_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoPrestaciones.SelectedIndexChanged
        If ddlTipoPrestaciones.SelectedValue = "SOBREVIVIENTE" Then
            lblFechaTope.Text = "Fecha de defunción"
        Else
            lblFechaTope.Text = "Fecha final de cálculo"
        End If
    End Sub

    Protected Sub gvCertificaciones_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvCertificaciones.RowCommand
        Try
            Dim identi As String = txtIdentificador.Text
            Dim idReporte As String = "&IdReporte="
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim path As String
            Dim url As String
            Dim render As String = "&rs:Command=Render&rs:Format=PDF&rc:Toolbar=true"
            Select Case e.CommandName
                Case "Certificacion"
                    idReporte = idReporte & gvCertificaciones.Rows(rowIndex).Cells(0).Text
                    'path = "http://pmed13ap28/Reports/Pages/Report.aspx?ItemPath=%2fSistema+Mixto%2fCertificacionRendimientos"
                    path = "http://10.11.21.185/ReportServer/Pages/ReportViewer.aspx?%2fSistema+Mixto%2fCertificacionRendimientos" '&rs%3aCommand=Render"
                    url = path & idReporte & "&rc:Parameters=false" & render
                    Response.Redirect(url)
            End Select

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cmdImprimirCertificacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdImprimirCertificacion.Click
        Try
            Dim identi As String = txtIdentificador.Text
            Dim idReporte As String = "&IdReporte=" & lblIdReporte.Text
            Dim path As String
            Dim url As String
            Dim render As String = "&rs:Command=Render&rs:Format=PDF&rc:Toolbar=true"

            'path = "http://pmed13ap28/ReportServer/Pages/ReportViewer.aspx?%2fSistema+Mixto%2fCertificacionRendimientos"
            path = "http://10.11.21.185:8090/ReportServer/Pages/ReportViewer.aspx?%2fSistema+Mixto%2fCertificacionRendimientos"
            url = path & idReporte & "&rc:Parameters=false" & render
            Response.Redirect(url)


        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdImprimirAportes_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdImprimirAportes.Click
        Try


            Dim Identificador As String = "&Identificador=" & txtIdentificador.Text
            Dim idReporte As String = "&IdReporte=" & lblIdReporte.Text
            Dim FechaCalculo As String = "&FechaCalculo=" & txtFechaTope.Text

            'Dim path As String = "http://pmed13ap28/ReportServer/Pages/ReportViewer.aspx?%2fSistema+Mixto%2fCertificacionAportes"
            Dim path As String = "http://10.11.21.185:8090/ReportServer/Pages/ReportViewer.aspx?%2fSistema+Mixto%2fCertificacionAportes"
            Dim url As String
            Dim render As String = "&rs:Command=Render&rs:Format=PDF&rc:Toolbar=true"


            url = path & idReporte & FechaCalculo & Identificador & "&rc:Parameters=false" & render
            Response.Redirect(url)


        Catch ex As Exception
            lblError.Text = ex.Message
        End Try
    End Sub

    Protected Sub ddlAñoFin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAñoFin.SelectedIndexChanged

    End Sub

    Private Sub ddlAñoFin_Load(sender As Object, e As EventArgs) Handles ddlAñoFin.Load

    End Sub

    Private Sub ddlAñoFin_DataBinding(sender As Object, e As EventArgs) Handles ddlAñoFin.DataBinding

    End Sub
End Class
