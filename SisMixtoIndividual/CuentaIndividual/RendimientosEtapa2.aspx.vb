Imports DataAccess
Imports System.Data
Partial Class RendimientosEtapa2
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

    Dim dsControlProceso As DataSet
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

#Region "Calculo de Rendimiento Etapa2"
    Sub CalcularRendimientoEtapa2(ByVal Identificador As String, ByVal MesInicio As Int16, ByVal MesFin As Int16, ByVal año As Int16)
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

        Dim MaxFechaRendimiento2 As Date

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
        '   DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectAll
        '   Cambie el select all por limitado a fechas para que no calcule todos los rendimientos
        '   26-8-2013
        DsValorCuotaFondoGeneral = daValorCuotaFondoGeneral.SelectByMesInicioFinAño(MesInicio, MesFin, año)

        '***********************************************************************************************************************************
        '   El procedimiento anterior estimaba que el calculo se hacia para todo el periodo de años
        '   Pero al subdividirlo esto traia como consecuencia que siempre se inicializaba el valor con el rendimiento de la etapa 1
        '   cambiado por nuevo procedimiento el 26-8-2013
        If año = 2008 And MesInicio = 8 Then
            SaldoFinalEtapa1 = DaRendimineto.SaldoFinalEtapa1(Identificador)

        Else
            MaxFechaRendimiento2 = DaRendimineto.Etapa2FechaMaxConRendimiento(Identificador)
            SaldoFinalEtapa1 = DaRendimineto.SaldoFinalMaxFechaFechaRendimiento2(Identificador, MaxFechaRendimiento2)
        End If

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
                If fechax = ultimoDiaDelMes Then
                    ' DaRendimineto.InsertEtapa2(Identificador, fechax, SaldoFinal, NumeroCuotasFinales, AcumuladoAportesDelMes, AcumuladoCuotasDelMes, AcumuladoInteresDelMes)
                    AcumuladoAportesDelMes = 0
                    AcumuladoCuotasDelMes = 0
                    AcumuladoInteresDelMes = 0
                End If
            End With
            y = y + 1

        Next x

    End Sub
#End Region

#Region "Calculo de Rendimiento Moroso"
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

    Sub CalculoEtapa2Loop(ByVal loopx As String, ByVal AñoAporte As Int16, ByVal MesAporteInicio As Int16, ByVal MesAporteFin As Int16)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String

        lblMensaje.Text = "Calculando rendimientos Etapa2 loop " & loopx
        lblInicio.Text = Now

        Try
            ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro(loopx)
            contador = ds.Tables(0).Rows.Count
            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop: " & loopx & " Año: " & AñoAporte & " meses: " & MesAporteInicio & " al " & MesAporteFin)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoEtapa2(identificador, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
                daControlProceso.ControlProceso2Update(Maxid, x)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub

    Sub CalculoEtapa2Loop08(ByVal loopx As String, ByVal AñoAporte As Int16, ByVal MesAporteInicio As Int16, ByVal MesAporteFin As Int16, ByVal filtro08_A As Int16, ByVal filtro08_B As Int32)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String

        lblMensaje.Text = "Calculando rendimientos Etapa2 loop " & loopx
        lblInicio.Text = Now

        Try
            Select Case loopx
                Case "08_7A"
                    ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08_007(700, 749)
                Case "08_7B"
                    ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08_007(750, 799)
                Case "08_8A"
                    ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08_008(800, 849)
                Case "08_8B"
                    ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08_008(850, 899)
                Case Else
                    ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08(filtro08_A, filtro08_B)

            End Select

            contador = ds.Tables(0).Rows.Count
            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop: " & loopx & " Año: " & AñoAporte & " meses: " & MesAporteInicio & " al " & MesAporteFin)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoEtapa2(identificador, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
                daControlProceso.ControlProceso2Update(Maxid, x + 1)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub
    Sub CalculoEtapa2Loop08_A(ByVal loopx As String, ByVal AñoAporte As Int16, ByVal MesAporteInicio As Int16, ByVal MesAporteFin As Int16, ByVal filtro08_A As Int16, ByVal filtro08_B As Int32)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String

        lblMensaje.Text = "Calculando rendimientos Etapa2 loop " & loopx
        lblInicio.Text = Now

        Try

            ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro08_008(filtro08_A, filtro08_B)

            contador = ds.Tables(0).Rows.Count
            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop: " & loopx & " Año: " & AñoAporte & " meses: " & MesAporteInicio & " al " & MesAporteFin)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoEtapa2(identificador, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
                daControlProceso.ControlProceso2Update(Maxid, x + 1)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub

    Sub CalculoEtapa2Loop03(ByVal loopx As String, ByVal AñoAporte As Int16, ByVal MesAporteInicio As Int16, ByVal MesAporteFin As Int16, ByVal folioA As Int16, ByVal folioB As Int32)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String

        lblMensaje.Text = "Calculando rendimientos Etapa2 loop " & loopx
        lblInicio.Text = Now

        Try

            ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro03FolioAB(folioA, folioB)

            contador = ds.Tables(0).Rows.Count
            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop: " & loopx & " Año: " & AñoAporte & " meses: " & MesAporteInicio & " al " & MesAporteFin)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoEtapa2(identificador, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
                daControlProceso.ControlProceso2Update(Maxid, x + 1)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub

    Sub CalculoEtapa2Loop06(ByVal loopx As String, ByVal AñoAporte As Int16, ByVal MesAporteInicio As Int16, ByVal MesAporteFin As Int16, ByVal folioA As Int16, ByVal folioB As Int32)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String

        lblMensaje.Text = "Calculando rendimientos Etapa2 loop " & loopx
        lblInicio.Text = Now

        Try

            ds = daAportaciones.View_AportacionesMayorAgosto2008ByFiltro06FolioAB(folioA, folioB)

            contador = ds.Tables(0).Rows.Count
            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop: " & loopx & " Año: " & AñoAporte & " meses: " & MesAporteInicio & " al " & MesAporteFin)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoEtapa2(identificador, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
                daControlProceso.ControlProceso2Update(Maxid, x + 1)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub
    Protected Sub cmdEjecutarLoop_Click(sender As Object, e As System.EventArgs) Handles cmdEjecutarLoop.Click
        Dim value As String
        Dim loopx As String
        Try
            value = RadioButtonList1.SelectedValue
            Select Case value
                Case 99
                    loopx = "  "
                Case "P"
                    loopx = "P0"
                Case Else
                    loopx = value
            End Select

            'If value = "99" Then
            '    loopx = "  "
            'Else
            '    loopx = value
            'End If
            CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub

    Protected Sub cmdLoop08_Click(sender As Object, e As System.EventArgs) Handles cmdLoop08.Click
        Try
            Dim value As String
            value = RadioButtonList2.SelectedValue
            Dim loopx As String

            loopx = value
            Select Case loopx
                Case "08_0"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 0, 99)
                Case "08_1"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 100, 199)
                Case "08_2"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 200, 299)
                Case "08_3"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 300, 399)
                Case "08_4"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 400, 499)
                Case "08_5"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 500, 599)
                Case "08_6"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 600, 699)

                Case "08_7A"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 700, 799)
                Case "08_7B"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 700, 799)


                Case "08_8A"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 800, 899)
                Case "08_8B"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 800, 899)

                Case "08_9"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 900, 999)
                Case "08_N"
                    CalculoEtapa2Loop08(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 1000, 99999)
            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub


    Protected Sub cmdCalcularIndividual_Click(sender As Object, e As System.EventArgs) Handles cmdCalcularIndividual.Click
        CalcularRendimientoEtapa2(txtIdentificador.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, txtAñoAporte.Text)
    End Sub

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        txtMesAporteInicio.Text = 1
        txtMesAporteFin.Text = 12
    End Sub

    Protected Sub cmdLoop08A_Click(sender As Object, e As System.EventArgs) Handles cmdLoop08A.Click
        Try
            Dim value As String
            value = RadioButtonList3.SelectedValue
            Dim loopx As String

            loopx = value
            Select Case loopx
                Case "08_A1"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 800, 804)
                Case "08_A2"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 805, 809)
                Case "08_A3"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 810, 814)
                Case "08_A4"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 815, 819)
                Case "08_A5"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 820, 824)
                Case "08_A6"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 825, 829)
                Case "08_A7"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 830, 834)
                Case "08_A8"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 835, 839)
                Case "08_A9"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 840, 844)
                Case "08_A10"
                    CalculoEtapa2Loop08_A(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 845, 849)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdLoop03_Click(sender As Object, e As System.EventArgs) Handles cmdLoop03.Click
        Try
            Dim value As String
            value = RadioButtonList5.SelectedValue
            Dim loopx As String

            loopx = value
            Select Case loopx
                Case "03A"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 0, 250)
                Case "03B"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 251, 500)
                Case "03C"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 501, 710)
                Case "03D"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 711, 720)
                Case "03E"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 721, 725)
                Case "03F"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 726, 730)
                Case "03G"
                    CalculoEtapa2Loop03(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 731, 99999)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdEjecutar15_99_Click(sender As Object, e As System.EventArgs) Handles cmdEjecutar15_99.Click
        Dim value As String
        Dim loopx As String

        Try
            value = RadioButtonList4.SelectedValue
            Select Case value
                Case "Id 15 - 30"
                    For X = 15 To 30
                        loopx = X
                        CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
                    Next
                Case "Id 16 - 45"
                    For X = 16 To 45
                        loopx = X
                        CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
                    Next
                Case "Id 46 - 60"
                    For X = 46 To 60
                        loopx = X
                        CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
                    Next
                Case "Id 61 - 75"
                    For X = 61 To 75
                        loopx = X
                        CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
                    Next
                Case "Id 76 - 99"
                    For X = 76 To 99
                        loopx = X
                        CalculoEtapa2Loop(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text)
                    Next
            End Select
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdLoop06_Click(sender As Object, e As System.EventArgs) Handles cmdLoop06.Click
        Try
            Dim value As String
            value = RadioButtonList6.SelectedValue
            Dim loopx As String

            loopx = value
            Select Case loopx
                Case "06A"
                    CalculoEtapa2Loop06(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 0, 700)
                Case "06B"
                    CalculoEtapa2Loop06(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 701, 709)
                Case "06C"
                    CalculoEtapa2Loop06(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 710, 712)
                Case "06D"
                    CalculoEtapa2Loop06(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 713, 715)
                Case "06E"
                    CalculoEtapa2Loop06(loopx, txtAñoAporte.Text, txtMesAporteInicio.Text, txtMesAporteFin.Text, 716, 99999)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidadLoop_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidadLoop.Click
        Try
            Dim value As String
            value = RadioButtonList1.SelectedValue
            Dim loopx As String
            loopx = value

            dsUniverso = daAportaciones.AportesMorososGroupByFiltro(value)
            Dim contador As Integer
            Dim identificador As String

            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

            contador = dsUniverso.Tables(0).Rows.Count
            For x = 0 To contador - 1
                identificador = dsUniverso.Tables(0).Rows(x).Item("Identificador")
                CalcularRendimientoMoroso(identificador)
                daControlProceso.ControlProceso2Update(Maxid, x)
            Next
            daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidad15_99_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidad15_99.Click
        Try
            Dim value As String
            Dim loopx As String
            Dim contador As Integer
            Dim identificador As String

            value = RadioButtonList4.SelectedValue
            Select Case value
                Case "Id 15 - 30"

                    For X = 15 To 30
                        loopx = X
                        dsUniverso = daAportaciones.AportesMorososGroupByFiltro(loopx)
                        contador = dsUniverso.Tables(0).Rows.Count

                        Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                        daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                        For y = 0 To contador - 1
                            identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                            CalcularRendimientoMoroso(identificador)
                            daControlProceso.ControlProceso2Update(Maxid, X)
                        Next
                        daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
                    Next

                Case "Id 16 - 45"
                    For X = 16 To 45
                        loopx = X
                        dsUniverso = daAportaciones.AportesMorososGroupByFiltro(loopx)
                        contador = dsUniverso.Tables(0).Rows.Count

                        Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                        daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                        For y = 0 To contador - 1
                            identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                            CalcularRendimientoMoroso(identificador)
                            daControlProceso.ControlProceso2Update(Maxid, X)
                        Next
                        daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
                    Next

                Case "Id 46 - 60"
                    For X = 46 To 60
                        loopx = X
                        dsUniverso = daAportaciones.AportesMorososGroupByFiltro(loopx)
                        contador = dsUniverso.Tables(0).Rows.Count

                        Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                        daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                        For y = 0 To contador - 1
                            identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                            CalcularRendimientoMoroso(identificador)
                            daControlProceso.ControlProceso2Update(Maxid, X)

                        Next
                        daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)
                    Next
                Case "Id 61 - 75"
                    For X = 61 To 75
                        loopx = X
                        dsUniverso = daAportaciones.AportesMorososGroupByFiltro(loopx)
                        contador = dsUniverso.Tables(0).Rows.Count

                        Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                        daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                        For y = 0 To contador - 1
                            identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                            CalcularRendimientoMoroso(identificador)
                            daControlProceso.ControlProceso2Update(Maxid, X)

                        Next
                        daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                    Next
                Case "Id 76 - 99"
                    For X = 76 To 99
                        loopx = X
                        dsUniverso = daAportaciones.AportesMorososGroupByFiltro(loopx)
                        contador = dsUniverso.Tables(0).Rows.Count

                        Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                        daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                        For y = 0 To contador - 1
                            identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                            CalcularRendimientoMoroso(identificador)
                            daControlProceso.ControlProceso2Update(Maxid, X)

                        Next
                        daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                    Next
            End Select

        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidad08_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidad08.Click
        Try
            Dim value As String
            Dim loopx As String
            Dim contador As Integer
            Dim identificador As String

            value = RadioButtonList2.SelectedValue
            loopx = value

            Select Case loopx
                Case "08_0"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 0, 99)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)

                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_1"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 100, 199)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_2"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 200, 299)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_3"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 300, 399)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_4"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 400, 499)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_5"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 500, 599)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_6"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 600, 699)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_7A"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 700, 799)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_7B"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 700, 99)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_8A"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 800, 899)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_8B"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 800, 899)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_9"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 900, 999)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_N"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 1000, 99999)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidad08A_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidad08A.Click
        Try
            Dim value As String
            Dim loopx As String
            Dim contador As Integer
            Dim identificador As String

            value = RadioButtonList3.SelectedValue
            loopx = value

            Select Case loopx
                Case "08_A1"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 800, 804)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A2"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 805, 809)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A3"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 810, 814)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A4"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 815, 819)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A5"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 820, 824)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A6"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 825, 829)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A7"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 830, 834)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A8"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 835, 839)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A9"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 840, 844)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "08_A10"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("08", 845, 849)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidad03_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidad03.Click
        Try
            Dim value As String
            Dim loopx As String
            Dim contador As Integer
            Dim identificador As String

            value = RadioButtonList5.SelectedValue
            loopx = value

            Select Case loopx
                Case "03A"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 0, 250)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03B"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 251, 500)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03C"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 501, 710)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03D"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 711, 720)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03E"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 721, 725)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03F"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 726, 730)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "03G"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("03", 731, 99999)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub

    Protected Sub cmdMorosidad06_Click(sender As Object, e As System.EventArgs) Handles cmdMorosidad06.Click
        Try
            Dim value As String
            Dim loopx As String
            Dim contador As Integer
            Dim identificador As String

            value = RadioButtonList6.SelectedValue
            loopx = value

            Select Case loopx
                Case "06A"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("06", 0, 700)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "06B"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("06", 701, 709)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "06C"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("06", 710, 712)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "06D"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("06", 713, 715)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

                Case "06E"
                    dsUniverso = daAportaciones.AportesMorososGroupByFiltroFolio("06", 716, 99999)
                    contador = dsUniverso.Tables(0).Rows.Count

                    Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
                    daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Morosidad: " & loopx)

                    For y = 0 To contador - 1
                        identificador = dsUniverso.Tables(0).Rows(y).Item("Identificador")
                        CalcularRendimientoMoroso(identificador)
                        daControlProceso.ControlProceso2Update(Maxid, y)
                    Next
                    daControlProceso.ControlProceso2UpdateFechaFinal(Maxid, DateTime.Now)

            End Select


        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
    End Sub
End Class
