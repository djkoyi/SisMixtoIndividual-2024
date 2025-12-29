Imports DataAccess
Imports System.Data



Partial Class ValorCuentaIndividual2
    Inherits System.Web.UI.Page

#Region "Variables"
    Dim DsValorCuotaCalculo As DataSet
    Dim DsValorCuotaCalculoDiaAnterior As DataSet
    Dim DsValorCuotaCalculoTodos As DataSet
    Dim DsValorCuotaFondoGeneral As DataSet
    Dim DsFichas As DataSet

    Dim daValorCuotaCalculo As New DataAccess.ValorCuotaCalculo
    Dim daValorCuotaFondoGeneral As New DataAccess.ValorCuotaFondoGeneral
    Dim daFichas As New DataAccess.Fichas

    Dim dsAportaciones As DataSet
    Dim daAportaciones As New DataAccess.Aportaciones

    Dim daControlProceso As New DataAccess.ControlProceso

    Dim DaRendimineto As New DataAccess.RendimientoNominalEtapa1
    Dim dsUniverso As New DataSet

    Dim dsAportesMorosos As DataSet
    Dim dsValoresFondoGeneral As DataSet
#End Region


#Region "Formulas de calculo"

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

    Sub CalcularRendimiento(ByVal Identificador As String, ByVal MostrarGrid As Boolean)
        Dim fechax As Date
        Dim FGIngresosNetoPorInteres As Decimal
        Dim FGNumeroCuotasFinalMes As Decimal
        Dim FGValorCuotaFinal As Decimal

        Dim SaldoInicial As Decimal = 0
        Dim NumeroCuotasIniciales As Decimal = 0
        Dim NumeroCuotasFinales As Decimal = 0

        Dim SaldoFinalEtapa1 As Decimal = 0
        Dim SaldoFinal As Decimal = 0
        Dim AcumuladoAportesDelMes As Decimal = 0
        Dim AcumuladoCuotasDelMes As Decimal = 0
        Dim AcumuladoInteresDelMes As Decimal = 0

        Dim SaldoFinalDiaAnterior As Decimal = 0
        Dim ValorCuotaFinalDiaAnterior As Decimal = 0

        Dim ultimoDiaDelMes As Date
        Dim contador As Integer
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
        '   Inicializacion del NewDS con los valores del fondo General
        DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectAll
        SaldoFinalEtapa1 = DaRendimineto.SaldoFinalEtapa1(Identificador)
        Dim y As Integer = 0
        contador = DsValorCuotaFondoGeneral.Tables(0).Rows.Count
        For x = 1 To contador - 1

            Dim InteresNeto As Decimal = 0
            Dim ValorCuotaInicial As Decimal = 0
            Dim AportePagado As Decimal = 0
            Dim MontoAporte As Decimal = 0
            Dim CuotasDelMes As Decimal = 0


            NewDS.Tables(0).Rows.Add()
            With NewDS.Tables(0).Rows(y)
                .Item("Id") = x
                fechax = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("Fecha")
                .Item("Fecha") = fechax
                FGIngresosNetoPorInteres = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGIngresoNetoPorInteres")
                .Item("FGIngresoNetoPorInteres") = FGIngresosNetoPorInteres
                FGNumeroCuotasFinalMes = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGNumeroCuotasFinalMes")
                .Item("FGNumeroCuotasFinalMes") = FGNumeroCuotasFinalMes
                FGValorCuotaFinal = DsValorCuotaFondoGeneral.Tables(0).Rows(x).Item("FGValorCuotaFinal")
                .Item("FGValorCuotaFinal") = FGValorCuotaFinal

                If x = 1 Then
                    .Item("SaldoInicial") = SaldoFinalEtapa1
                    SaldoInicial = SaldoFinalEtapa1
                    ValorCuotaFinalDiaAnterior = 1

                End If
                '***********************************************************************************************************************************
                dsAportaciones = daAportaciones.SelectByIdentificadorFecha(Identificador, fechax)
                .Item("SaldoInicial") = SaldoInicial
                If dsAportaciones.Tables(0).Rows.Count <> 0 Then

                    MontoAporte = dsAportaciones.Tables(0).Rows(0).Item("MontoAporte")
                    .Item("AportePagado") = MontoAporte
                End If

                ValorCuotaInicial = ValorCuotaFinalDiaAnterior

                AportePagado = MontoAporte
                CuotasDelMes = CalcCuotaDelMes(AportePagado, ValorCuotaInicial)
                .Item("CuotasDelMes") = CuotasDelMes

                NumeroCuotasIniciales = SaldoInicial / ValorCuotaInicial
                .Item("NumeroCuotasIniciales") = NumeroCuotasIniciales

                NumeroCuotasFinales = CalcNumeroCuotasFinales(NumeroCuotasIniciales, CuotasDelMes)
                .Item("NumeroCuotasFinales") = NumeroCuotasFinales

                InteresNeto = CalcInteresNeto(FGIngresosNetoPorInteres, FGNumeroCuotasFinalMes, NumeroCuotasFinales)
                .Item("InteresNeto") = InteresNeto

                SaldoFinal = CalcSaldoFinal(SaldoInicial, AportePagado, InteresNeto)
                .Item("SaldoFinal") = SaldoFinal

                SaldoFinalDiaAnterior = SaldoFinal

                SaldoInicial = SaldoFinalDiaAnterior

                ValorCuotaFinalDiaAnterior = FGValorCuotaFinal

                AcumuladoAportesDelMes = AcumuladoAportesDelMes + MontoAporte
                .Item("AcumuladoAportesDelMes") = AcumuladoAportesDelMes
                AcumuladoCuotasDelMes = AcumuladoCuotasDelMes + CuotasDelMes
                .Item("AcumuladoCuotasDelMes") = AcumuladoCuotasDelMes
                AcumuladoInteresDelMes = AcumuladoInteresDelMes + InteresNeto
                .Item("AcumuladoInteresDelMes") = AcumuladoInteresDelMes

                Dim FechaCalc As Date = "1/" & fechax.Month & "/" & fechax.Year
                ultimoDiaDelMes = FechaCalc.AddMonths(1).AddDays(-1)
                'If fechax = ultimoDiaDelMes Then
                '    DaRendimineto.InsertEtapa2(Identificador, fechax, SaldoFinal, NumeroCuotasFinales, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes)
                '    AcumuladoAportesDelMes = 0
                '    AcumuladoCuotasDelMes = 0
                '    AcumuladoInteresDelMes = 0
                'End If

            End With
            y = y + 1

        Next x
        If MostrarGrid Then
            GridView1.DataSource = NewDS
            GridView1.DataBind()
        End If

    End Sub

    Protected Sub cmdCalcularRendimiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularRendimiento.Click
        CalcularRendimiento(txtIdentificador.Text, True)
    End Sub



    Sub CalcularRendimientoMoroso(ByVal Identificador As String, ByVal MostrarGrid As Boolean)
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

        If MostrarGrid Then

            gvCalculo.DataBind()
        End If

    End Sub

    Protected Sub cmdProcesarBatch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdProcesarBatch.Click
        dsUniverso = daAportaciones.View_AportacionesMayorAgosto2008GroupBy
        Dim contador As Integer
        Dim identificador As String
        contador = dsUniverso.Tables(0).Rows.Count
        For x = 0 To contador - 1
            identificador = dsUniverso.Tables(0).Rows(x).Item("Identificador")
            CalcularRendimiento(identificador, False)
        Next
    End Sub

    Protected Sub cmdCalcularInteresMoroso_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularInteresMoroso.Click
        CalcularRendimientoMoroso(txtIdentificador.Text, True)
        gvCalculo.DataBind()
    End Sub

    Protected Sub cmdCalcularIdentificadoresNoExistentes2008_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularIdentificadoresNoExistentes2008.Click
        dsUniverso = daAportaciones.IndentificadoresSinAportesAgosto2008
        Dim contador As Integer
        Dim identificador As String
        contador = dsUniverso.Tables(0).Rows.Count
        For x = 0 To contador - 1
            identificador = dsUniverso.Tables(0).Rows(x).Item("Identificador")
            CalcularRendimiento(identificador, False)
        Next
    End Sub


    Protected Sub cmdCalcularRendimientosMorososLoop_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularRendimientosMorososLoop.Click
        dsUniverso = daAportaciones.AportesMorososGroupBy
        Dim contador As Integer
        Dim identificador As String
        contador = dsUniverso.Tables(0).Rows.Count
        For x = 0 To contador - 1
            identificador = dsUniverso.Tables(0).Rows(x).Item("Identificador")
            CalcularRendimientoMoroso(identificador, False)
        Next
    End Sub
End Class
