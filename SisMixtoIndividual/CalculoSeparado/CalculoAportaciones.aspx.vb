Imports DataAccess
Imports System.Data

Partial Class CalculoAportaciones
    Inherits System.Web.UI.Page


#Region "Variables"
    Dim DsTemp As DataSet
    Dim DsIntereses As DataSet
    Dim daIntereses As New DataAccess.PorcentajeAhorro
    Dim daTemp As New DataAccess.AportacionesTemp

    Dim dsPatronoNoAporta As DataSet
    Dim daPatronoNoAporta As New DataAccess.PatronosNoAportan
    Dim daValorCuotaCalculo As New DataAccess.ValorCuotaCalculo

    Dim dsAcumuladorCuotas As DataSet
    Dim daAcumuladorCutoas As New DataAccess.AcumuladorCuotas


    Dim DsValorCuotaCalculo As DataSet
    Dim DsValorCuotaCalculoDiaAnterior As DataSet
    Dim DsValorCuotaCalculoTodos As DataSet
    Dim DsValorCuotaFondoGeneral As DataSet
    Dim DsFichas As DataSet

    Dim daValorCuotaFondoGeneral As New DataAccess.ValorCuotaFondoGeneral
    Dim daFichas As New DataAccess.Fichas

    Dim dsAportaciones As DataSet
    Dim daAportaciones As New DataAccess.Aportaciones

    Dim DsFichasBatch As DataSet

    Dim dsPagosExonerados As DataSet
    Dim daPagosExonerados As New DataAccess.PagosExonerados

    Dim dsControlProceso As DataSet
    Dim daControlProceso As New DataAccess.ControlProceso

#End Region

#Region "Command Button"

    Protected Sub btnCargarEjemplo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCargarEjemplo.Click
        lblMensaje.Text = ""
        Try
            daTemp.CargarAportacionesEjemplo()
            txtAño.Text = 2008
            txtMes.Text = 8
            txtIdentificador.Text = "08  00346000852"
            gvAportacionesTemp.DataBind()
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnCargarFichas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCargarFichas.Click
        lblMensaje.Text = ""

        gvFichas.DataBind()
    End Sub
    Protected Sub btnCalcularAportaciones_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularAportaciones.Click
        lblMensaje.Text = ""
        Try
            Dim inicio As Date = Now

            gvAportacionesEjemplo.DataBind()
            CalcularAportaciones(txtIdentificador.Text, txtMes.Text, txtAño.Text, True)
            daTemp.DeleteAportacionesTemp(txtIdentificador.Text, txtAño.Text, txtMes.Text)
            daControlProceso.Insert(inicio, Now, DateDiff(DateInterval.Minute, inicio, Now), txtMes.Text, txtAño.Text, "")

            gvCuotasCalculadas.DataBind()
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnCargarFichasAportacionesTemp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCargarFichasAportacionesTemp.Click
        lblMensaje.Text = ""
        Try
            daTemp.DeleteAportacionesTemp(txtIdentificador.Text, txtAño.Text, txtMes.Text)
            daTemp.CargarFichas(txtIdentificador.Text, txtAño.Text, txtMes.Text)
            gvAportacionesTemp.DataBind()

        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub


    Protected Sub btnCargarAportacionesCalculadora_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCargarAportacionesCalculadora.Click
        lblMensaje.Text = ""
        Try
            CargarAportacionesCalculadora(txtIdentificador.Text)
            gvCuotasCalculadas.DataBind()
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub


    Protected Sub btnInicializarCalcCuotas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInicializarCalcCuotas.Click
        lblMensaje.Text = ""
        Try
            InicializaCalcCuotas(txtMes.Text, txtAño.Text)
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnCalcularValorCuota_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularValorCuota.Click
        lblMensaje.Text = ""
        Try
            CalculoValorCuota()
            gvCuotasCalculadas.DataBind()
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub
#End Region


#Region "Aportaciones"

#Region "Calcular aportaciones"
    Sub CalcularAportaciones(ByVal Identificador As String, ByVal mes As Integer, ByVal Año As Integer, ByVal ActualizandoGView As Boolean)
        Try
            Dim fechax As Date = CType(1 & "/" & mes & "/" & Año, Date)
            Dim diaMes As Integer = Date.DaysInMonth(fechax.Year, fechax.Month)

            Dim ContadorPagos As Integer
            Dim x As Integer
            Dim y As Integer = 1
            Dim NewDS As New DataSet

            NewDS.Tables.Add()
            With NewDS.Tables(0).Columns
                .Add("Dia")
                .Add("FechaPago")
                .Add("Salario")
                .Add("MesCuota")
                .Add("AñoCuota")
                .Add("NPatrono")
                .Add("AporteRegular")
                .Add("AporteMoroso")
                .Add("AportePagado")
            End With

            For x = 0 To diaMes - 1
                Dim MontoPago As Double = 0
                Dim Aporte As Double = 0
                Dim AporteMoroso As Double = 0
                Dim AporteRegular As Double = 0
                Dim AñoCuota As String
                Dim MesCuota As String
                Dim Patrono As String
                Dim FlagPagoMoroso As Boolean
                Dim flagPatronoAporta As Boolean
                Dim flagPagoExonerado As Boolean
                Dim flagExcede500 As Boolean
                Dim flagAcumuladoExcede500 As Boolean
                Dim FechaCalc As Date


                NewDS.Tables(0).Rows.Add()
                With NewDS.Tables(0).Rows(x)
                    .Item("Dia") = y
                    FechaCalc = y & "/" & fechax.Month & "/" & fechax.Year
                    .Item("FechaPago") = FechaCalc

                    'FichasTemporales Archivo de trabajo
                    DsTemp = daTemp.SelectByFecha(FechaCalc, Identificador)
                    ContadorPagos = DsTemp.Tables(0).Rows.Count

                    If ContadorPagos <> 0 Then
                        MontoPago = 0
                        For rx = 0 To ContadorPagos - 1

                            MontoPago = DsTemp.Tables(0).Rows(rx).Item("MontoPago")
                            .Item("Salario") = MontoPago

                            MesCuota = DsTemp.Tables(0).Rows(rx).Item("MesCuota")
                            .Item("MesCuota") = MesCuota

                            AñoCuota = DsTemp.Tables(0).Rows(rx).Item("AñoCuota")
                            .Item("AñoCuota") = AñoCuota

                            Patrono = DsTemp.Tables(0).Rows(rx).Item("NPatronal")
                            .Item("NPatrono") = Patrono

                            '*****************************************************************************************************************
                            '   validaciones
                            flagPatronoAporta = daPatronoNoAporta.PatronoAporta(Patrono)
                            FlagPagoMoroso = CalcPagoMoroso(FechaCalc, MesCuota, AñoCuota)
                            flagPagoExonerado = PagoExonerado(Patrono, y, mes, Año, AñoCuota, MesCuota)
                            '*****************************************************************************************************************
                            If flagPatronoAporta Then
                                Dim xPagoTotalAcumulado As Double = 0
                                Dim xPagoTotalAcumuladoNuevo As Double = 0
                                Dim ContadorDeAcumulado As Integer = 0
                                Dim Porcentaje As Double

                                '*************************************************************************************
                                '   Acumulador de pagos para determinar si excede de los 500
                                dsAcumuladorCuotas = daAcumuladorCutoas.SelectByIdentificadorMesAño(Identificador, AñoCuota, MesCuota)
                                ContadorDeAcumulado = dsAcumuladorCuotas.Tables(0).Rows.Count

                                If ContadorDeAcumulado > 0 Then
                                    xPagoTotalAcumulado = dsAcumuladorCuotas.Tables(0).Rows(0).Item("PagoTotal")
                                Else
                                    xPagoTotalAcumulado = 0
                                End If

                                If xPagoTotalAcumulado > 500 Then
                                    flagAcumuladoExcede500 = True
                                Else
                                    flagAcumuladoExcede500 = False
                                End If

                                xPagoTotalAcumuladoNuevo = MontoPago + xPagoTotalAcumulado

                                If ContadorDeAcumulado > 0 Then
                                    daAcumuladorCutoas.Update(Identificador, AñoCuota, MesCuota, xPagoTotalAcumuladoNuevo)
                                Else
                                    daAcumuladorCutoas.Insertar(Identificador, AñoCuota, MesCuota, xPagoTotalAcumuladoNuevo)
                                End If

                                If xPagoTotalAcumuladoNuevo > 500 Then
                                    flagExcede500 = True
                                Else
                                    flagExcede500 = False
                                End If

                                '*********************************************************************************************************
                                '   Porcentaje de ahorro vigente para la fecha
                                Dim AñoCuotax As Integer = "20" & AñoCuota
                                Dim mescuotax As Integer = MesCuota
                                DsIntereses = daIntereses.SelectByAñoMes(AñoCuotax, mescuotax)
                                Porcentaje = DsIntereses.Tables(0).Rows(0).Item("PorcentajeAhorro") / 100

                                '*********************************************************************************************************
                                '   Calculo de la aportacion
                                Aporte = 0
                                If flagAcumuladoExcede500 Then
                                    Aporte = MontoPago * Porcentaje
                                Else
                                    If flagExcede500 Then
                                        Aporte = (xPagoTotalAcumuladoNuevo - 500) * Porcentaje
                                    End If
                                End If

                                '*********************************************************************************************************
                                '   Determina si el aporte esta moroso o no
                                If flagPagoExonerado Then
                                    AporteRegular = Aporte
                                Else
                                    If FlagPagoMoroso Then
                                        AporteMoroso = Aporte
                                    Else
                                        AporteRegular = Aporte
                                    End If
                                End If
                                .Item("AporteRegular") = AporteRegular
                                .Item("AporteMoroso") = AporteMoroso
                                .Item("AportePagado") = Aporte

                                '*************************************************************************************
                                '   Si existe un aporte se inserta el registro en la base de datos
                                If Aporte <> 0 Then
                                    'daAportaciones.Insertar(Identificador, FechaCalc, fechax.Month, fechax.Year, AporteRegular, AporteMoroso, Aporte, MesCuota, AñoCuota, Patrono, xPagoTotalAcumuladoNuevo, Porcentaje)
                                End If
                                '*************************************************************************************
                            End If
                        Next
                    End If
                End With
                y = y + 1
            Next
            If ActualizandoGView Then
                gvAportacionesCalculadas.DataSource = NewDS.Tables(0)
                gvAportacionesCalculadas.DataBind()
            End If

        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub
#End Region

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

#Region "Cargar Aportaciones a la calculadora"
    Sub CargarAportacionesCalculadora(ByVal Identificador As String)
        DsValorCuotaCalculo = daValorCuotaCalculo.SelectTodos
        Dim fechax As Date
        Dim contador As Integer = DsValorCuotaCalculo.Tables(0).Rows.Count - 1

        For x = 0 To contador
            fechax = DsValorCuotaCalculo.Tables(0).Rows(x).Item("Fecha")
            dsAportaciones = daAportaciones.SelectByIdentificadorFecha(Identificador, fechax)
            If dsAportaciones.Tables(0).Rows.Count <> 0 Then
                daValorCuotaCalculo.Update(fechax, dsAportaciones.Tables(0).Rows(0).Item("MontoAporte"))
            End If
        Next
    End Sub
#End Region

#End Region


#Region "Calculo de cuotas"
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
            lblMensaje.Text = ex.Message
        End Try
    End Sub
#End Region

#Region "Calculo del valor de cuota"
    Sub CalculoValorCuota()
        Dim valorx As Integer ' = TextBox1.Text
        DsValorCuotaCalculoTodos = daValorCuotaCalculo.SelectTodos

        Dim x As Integer
        For x = 1 To DsValorCuotaCalculoTodos.Tables(0).Rows.Count - 1

            DsValorCuotaCalculo = daValorCuotaCalculo.SelectByID(x)
            DsValorCuotaCalculoDiaAnterior = daValorCuotaCalculo.SelectByID(x - 1)

            Dim SaldoInicial As Decimal
            Dim InteresNeto As Decimal
            Dim SaldoFinal As Decimal
            Dim NumeroCuotasIniciales As Decimal
            Dim CuotasDelMes As Decimal
            Dim NumeroCuotasFinales As Decimal
            Dim ValorCuotaInicial As Decimal
            Dim ValorCuotaFinal As Decimal
            Dim AportePagado As Decimal

            Dim SaldoFinalDiaAnterior As Decimal
            Dim ValorCuotaFinalDiaAnterior As Decimal
            Dim NumeroCuotasfinalesDiaAnterior As Decimal

            With DsValorCuotaCalculoDiaAnterior.Tables(0).Rows(0)
                SaldoFinalDiaAnterior = IIf(IsDBNull(.Item("SaldoFinal")), 0, .Item("SaldoFinal"))
                ValorCuotaFinalDiaAnterior = .Item("ValorCuotaFinal")
                SaldoInicial = IIf(IsDBNull(.Item("SaldoFinal")), 0, .Item("SaldoFinal"))
                NumeroCuotasfinalesDiaAnterior = .Item("NumeroCuotasFinales")
            End With

            With DsValorCuotaCalculo.Tables(0).Rows(0)
                ValorCuotaInicial = ValorCuotaFinalDiaAnterior
                AportePagado = IIf(IsDBNull(.Item("AportePagado")), 0, .Item("AportePagado"))
                CuotasDelMes = CalcCuotaDelMes(AportePagado, ValorCuotaInicial)
                NumeroCuotasIniciales = NumeroCuotasfinalesDiaAnterior
                NumeroCuotasFinales = NumeroCuotasIniciales + CuotasDelMes
                InteresNeto = CalcInteresNeto(.Item("FGIngresosNetoPorInteres"), .Item("FGNumeroCuotasFinalMes"), NumeroCuotasFinales)
                SaldoFinal = CalcSaldoFinal(SaldoInicial, AportePagado, InteresNeto)
                SaldoInicial = SaldoFinalDiaAnterior
                ValorCuotaFinal = CalcValorCuotaFinal(SaldoFinal, NumeroCuotasFinales)
            End With
            valorx = x
            daValorCuotaCalculo.Update(valorx, SaldoInicial, AportePagado, InteresNeto, SaldoFinal, NumeroCuotasIniciales, CuotasDelMes, NumeroCuotasFinales, ValorCuotaInicial, ValorCuotaFinal, 0, 0)

        Next x
    End Sub
#End Region

#Region "Formulas de calculo para cuotas"
    Function CalcInteresNeto(ByVal IngresoNetoPorIntereses As Decimal, ByVal NumeroCuotasFinalMes As Decimal, ByVal NumeroCuotasFinales As Decimal) As Decimal
        CalcInteresNeto = (IngresoNetoPorIntereses / NumeroCuotasFinalMes) * NumeroCuotasFinales
    End Function

    Function CalcSaldoFinal(ByVal SaldoInicial As Double, ByVal AportePagado As Double, ByVal InteresNeto As Double) As Double
        CalcSaldoFinal = SaldoInicial + AportePagado + InteresNeto
    End Function

    Function CalcNumeroCuotasIniciales(ByVal SaldoInicial As Decimal, ByVal ValorCuotaInicial As Decimal) As Decimal
        CalcNumeroCuotasIniciales = SaldoInicial / ValorCuotaInicial
    End Function

    Function CalcCuotaDelMes(ByVal AportePagado As Decimal, ByVal ValorCuotaInicial As Decimal) As Decimal
        If AportePagado = 0 Then
            CalcCuotaDelMes = 0
        Else
            CalcCuotaDelMes = AportePagado / ValorCuotaInicial
        End If
    End Function

    Function CalcNumeroCuotasFinales(ByVal NumeroCuotasIniciales As Double, ByVal CuotasDelMes As Double) As Decimal
        CalcNumeroCuotasFinales = NumeroCuotasIniciales + CuotasDelMes
    End Function

    Function CalcValorCuotaFinal(ByVal SaldoFinal As Decimal, ByVal NumeroCuotasFinales As Decimal) As Decimal
        CalcValorCuotaFinal = SaldoFinal / NumeroCuotasFinales
    End Function
#End Region

#End Region



    Protected Sub btnCalcularAportacionesGlobal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularAportacionesGlobal.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        lblInicio.Text = inicio
        CalcularAportacionesBatch(txtMes.Text, txtAño.Text)
        daControlProceso.Insert(inicio, Now, DateDiff(DateInterval.Minute, inicio, Now), txtMes.Text, txtAño.Text, "")
        lblComentario.Text = "Intervalo de tiempo: " & DateDiff("n", lblInicio.Text, lblFin.Text)
    End Sub

    Sub CalcularAportacionesBatch(ByVal mesPago As Integer, ByVal añoPago As Integer)
        Dim identificador As String

        Try
            DsFichasBatch = daFichas.SelectByMesAñoPago(mesPago, añoPago)
            Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
            lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

            For x = 0 To contador - 1
                identificador = DsFichasBatch.Tables(0).Rows(x).Item("Identificador")
                daTemp.DeleteAportacionesTemp(identificador, añoPago, mesPago)
                daTemp.CargarFichas(identificador, añoPago, mesPago)
                CalcularAportaciones(identificador, mesPago, añoPago, False)
                daTemp.DeleteAportacionesTemp(identificador, añoPago, mesPago)
            Next x

        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblMensaje.Text = "Registros procesados"
        lblFin.Text = Now


    End Sub
    Sub CalcularAportacionesBatchIdentificador(ByVal Identificador As String, ByVal mesPago As Integer, ByVal añoPago As Integer)

        Try


            daTemp.DeleteAportacionesTemp(Identificador, añoPago, mesPago)
            daTemp.CargarFichas(Identificador, añoPago, mesPago)
            CalcularAportaciones(Identificador, mesPago, añoPago, False)
            daTemp.DeleteAportacionesTemp(Identificador, añoPago, mesPago)


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblMensaje.Text = "Registros procesados"
        lblFin.Text = Now


    End Sub

    Protected Sub btnCalcularAportacionesBatchLoop_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularAportacionesBatchLoop.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatch(x, 2006)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), txtMes.Text, txtAño.Text, "")
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatch(x, 2007)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), txtMes.Text, txtAño.Text, "")
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatch(x, 2008)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), txtMes.Text, txtAño.Text, "")
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatch(x, 2009)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), txtMes.Text, txtAño.Text, "")
        Next x

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatch(x, 2010)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, 2010, "")
        Next x

        For x = 1 To 3
            iniciox = Now
            CalcularAportacionesBatch(x, 2011)
            daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, 2011, "")
        Next x

    End Sub


    Protected Sub cmdLoop02_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop02.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "02")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 02")
            Next
        Next

    End Sub


    Protected Sub cmdLoop0105_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop0105.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "01")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"


                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 01")
            Next
        Next

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "05")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 05")
            Next
        Next
    End Sub

    Protected Sub cmdLoop03_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop03.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "03")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 03")
            Next
        Next
    End Sub

    Protected Sub cmdLoop04_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop04.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "04")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 04")
            Next
        Next
    End Sub

    Protected Sub cmdLoop06_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop06.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "06")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 06")
            Next
        Next
    End Sub

    Protected Sub cmdLoop07_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop07.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "07")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 07")
            Next
        Next
    End Sub

    Protected Sub cmdLoop08_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop08.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "08")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 08")
            Next
        Next
    End Sub

    Protected Sub cmdLoop09_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoop09.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectBySPFichasSelectByFiltroIdentificador(x, añox, "09")
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "Identificador 09")
            Next
        Next
    End Sub

    Protected Sub cmdLoopDemas_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdLoopDemas.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectByFiltro2(x, añox)
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "filtro2")
            Next
        Next
    End Sub

    Protected Sub btnCalcularAportacionesError_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalcularAportacionesError.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio
        Dim identificador As String

        For añox = 2006 To 2011
            For x = 1 To 12
                iniciox = Now
                DsFichasBatch = daFichas.SelectError(añox, x)
                Dim contador As Integer = DsFichasBatch.Tables(0).Rows.Count
                lblDiasMes.Text = "Calculando aportaciones para " & contador & " Registros"

                For y = 0 To contador - 1
                    identificador = DsFichasBatch.Tables(0).Rows(y).Item("Identificador")
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                    daTemp.CargarFichas(identificador, añox, x)
                    CalcularAportaciones(identificador, x, añox, False)
                    daTemp.DeleteAportacionesTemp(identificador, añox, x)
                Next y
                daControlProceso.Insert(iniciox, Now, DateDiff(DateInterval.Minute, iniciox, Now), x, añox, "")
            Next
        Next
    End Sub

    Protected Sub cmdCalcularAportacionesIdentificador_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularAportacionesIdentificador.Click
        lblMensaje.Text = ""
        lblInicio.Text = ""
        lblFin.Text = ""
        lblComentario.Text = ""
        Dim inicio As Date = Now
        Dim iniciox As Date
        lblInicio.Text = inicio

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2006)
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2007)
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2008)
        Next

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2009)
        Next x

        For x = 1 To 12
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2010)
        Next x

        For x = 1 To 3
            iniciox = Now
            CalcularAportacionesBatchIdentificador(txtIdentificador.Text, x, 2011)
        Next x
    End Sub
End Class
