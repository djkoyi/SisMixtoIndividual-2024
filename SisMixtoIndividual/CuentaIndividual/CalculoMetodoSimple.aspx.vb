Imports DataAccess
Imports System.Data

Partial Class CalculoMetodoSimple
    Inherits System.Web.UI.Page

#Region "Variables"


    Dim dsAportaciones As DataSet
    Dim daAportaciones As New DataAccess.Aportaciones

    Dim dsRendimiento As DataSet
    Dim daRendimiento As New DataAccess.RendimientoNominalEtapa1
#End Region

    Protected Sub cmdCargarAportaciones_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCargarAportaciones.Click

        CalculoRendimientoEtapa1(txtIdentificador.Text, True)

    End Sub

    Sub CalculoRendimientoEtapa1(ByVal Identificador As String, ByVal ActualizarGrid As Boolean)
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
                'If Date.DaysInMonth(AñoAporte, 2) = 29 Then
                '    DiasEnElAño = 366
                'Else
                '    DiasEnElAño = 365
                'End If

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
        If ActualizarGrid Then
            gvAportaciones.DataSource = NewDS
            gvAportaciones.DataBind()

        End If
    End Sub

    Protected Sub cmdCalcularBatch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdCalcularBatch.Click
        Dim ds As New DataSet
        Dim contador As Integer
        Dim identificador As String
        lblInicio.Text = Now
        Try
            ds = daAportaciones.SelectIdentificadorUnico

            contador = ds.Tables(0).Rows.Count

            For x = 0 To contador - 1
                identificador = ds.Tables(0).Rows(x).Item("Identificador")
                CalculoRendimientoEtapa1(identificador, False)

            Next
            lblMensaje.Text = "Fin del calculo"
        Catch ex As Exception
            lblMensaje.Text = ex.Message
        End Try
        lblFin.Text = Now

    End Sub


End Class
