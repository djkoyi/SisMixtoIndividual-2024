Imports DataAccess
Imports System.Data
Partial Class RendimientosEtapa1
    Inherits System.Web.UI.Page

#Region "Variables"
    Dim dsAportaciones As DataSet
    Dim daAportaciones As New DataAccess.Aportaciones

    Dim dsRendimiento As DataSet
    Dim daRendimiento As New DataAccess.RendimientoNominalEtapa1

    Dim dsControlProceso As DataSet
    Dim daControlProceso As New DataAccess.ControlProceso

#End Region

#Region "Calculo de rendimientos Etapa 1"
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
                MontoAporte = dsAportaciones.Tables(0).Rows(y).Item("MontoAporte")

            End If
            '************************************************************************************
            MesAporte = dsAportaciones.Tables(0).Rows(x).Item("MesAporte")
            AñoAporte = dsAportaciones.Tables(0).Rows(x).Item("AñoAporte")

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

    Sub CalculoEtapa1Loop(ByVal loopx As String)
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String
        lblMensaje.Text = "Calculando rendimientos Etapa1 loop " & loopx
        lblInicio.Text = Now
        Try
            ds = daAportaciones.SelectIdentificadorUnicoByFiltro(loopx)
            contador = ds.Tables(0).Rows.Count

            Dim Maxid As Int32 = daControlProceso.SelectMaxId + 1
            daControlProceso.ControlProceso2Insert(Maxid, Date.Now, contador, "Loop " & loopx)

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalculoRendimientoEtapa1(identificador)
                daControlProceso.ControlProceso2Update(Maxid, x)
            Next
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now
    End Sub



    Protected Sub cmdEjecutarLoop_Click(sender As Object, e As System.EventArgs) Handles cmdEjecutarLoop.Click
        Try
            Dim value As String
            value = RadioButtonList1.SelectedValue
            Dim loopx As String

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
            CalculoEtapa1Loop(loopx)
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try

    End Sub
End Class
