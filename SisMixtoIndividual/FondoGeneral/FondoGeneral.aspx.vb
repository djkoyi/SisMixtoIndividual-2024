
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Reflection.Emit
Imports DataAccess

Partial Class FondoGeneral
    Inherits System.Web.UI.Page

    Dim strXmlFilName As String = "..\xml\xmlDefinicion2.xml"
    Dim daFondoGeneral As New DataAccess.ValorCuotaFondoGeneral

    Protected Sub cmdCargaArchivo_Click(sender As Object, e As EventArgs) Handles cmdCargaArchivo.Click
        LimpiarMensajes()
        Label1.Text = ""
        Label2.Text = ""
        lblTotalRegistros.Text = ""
        MultiView1.SetActiveView(View2)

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
                ImportCSV()
            Catch ex As Exception
                lblError.Text = "ERROR: " & ex.Message.ToString()
            End Try
        Else
            lblError.Text = "No ha especificado un archivo."
        End If
    End Sub

    Sub LimpiarMensajes()

        Label1.Text = ""
        Label2.Text = ""
        lblError.Text = ""

    End Sub

    Sub ImportCSV()
        cmdAgregarFondo.Visible = False
        cmdActualizarFondo.Visible = False
        Try
            'Upload and save the file  
            Dim csvPath As String = Server.MapPath("..\UploadsTxt\") + Path.GetFileName(FileUpload1.PostedFile.FileName)
            FileUpload1.SaveAs(csvPath)

            'Create a DataTable.  
            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(11) {New DataColumn("Fecha", GetType(Date)),
                                                    New DataColumn("Valor del Portafolio", GetType(Double)),
                                                    New DataColumn("Valor de la Reserva al inicio del mes", GetType(Double)),
                                                    New DataColumn("Ingreso Neto por intereses", GetType(Double)),
                                                    New DataColumn("Valor de la Reserva al cierre del mes", GetType(Double)),
                                                    New DataColumn("Numero de Cuotas al inicio del mes", GetType(Double)),
                                                    New DataColumn("Numero de Cuotas al final de mes", GetType(Double)),
                                                    New DataColumn("Valor Cuota inicial", GetType(Double)),
                                                    New DataColumn("Valor Cuota final", GetType(Double)),
                                                    New DataColumn("Rentabilidad diaria", GetType(Double)),
                                                    New DataColumn("Rentabilidad Anual", GetType(Double)),
                                                    New DataColumn("Rentabilidad Acumulada", GetType(Double))
                                                })

            'Read the contents of CSV file.  
            Dim csvData As String = File.ReadAllText(csvPath)
            Dim Cell0 As String

            'Execute a loop over the rows.  
            For Each row As String In csvData.Split(ControlChars.Lf)
                If Not String.IsNullOrEmpty(row) Then
                    dt.Rows.Add()

                    Dim i As Integer = 0
                    'Execute a loop over the columns.  
                    For Each cell As String In row.Split(";"c)

                        'Evalua si la primera celda es un valor de fecha
                        If i = 0 Then
                            Cell0 = cell

                            Dim DateValue As Date
                            If Date.TryParse(cell, DateValue) Then
                                lblMesFondo.Text = DatePart(DateInterval.Month, DateValue).ToString
                                lblAñoFondo.Text = DatePart(DateInterval.Year, DateValue).ToString
                            End If
                        End If

                        dt.Rows(dt.Rows.Count - 1)(i) = cell
                        i += 1
                    Next
                End If
            Next

            Dim Registros As Int16 = daFondoGeneral.CountByMesAño(lblMesFondo.Text, lblAñoFondo.Text)
            If Registros <> 0 Then
                lblMensaje3.Text = "Ya existen registros en el Fondo General para el período que viene en el archivo, desea reemplazarlos?"
                cmdActualizarFondo.Visible = True

            Else
                lblMensaje3.Text = "Desea agregar los registros cargados al fondo General?"
                cmdAgregarFondo.Visible = True

            End If

            'Bind the DataTable.  
            GridView3.DataSource = dt
            GridView3.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString()
        End Try

    End Sub




    Private Sub FondoGeneral_FondoGeneral_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.SetActiveView(View1)
    End Sub
    Protected Sub cmdCargarArchivo_Click(sender As Object, e As EventArgs) Handles cmdCargarArchivo.Click
        MultiView1.SetActiveView(View2)
        cmdActualizarFondo.Visible = False
        cmdAgregarFondo.Visible = False
    End Sub
    Protected Sub cmdVolverFondoGeneral_Click(sender As Object, e As EventArgs) Handles cmdVolverFondoGeneral.Click
        MultiView1.SetActiveView(View1)
    End Sub
End Class
