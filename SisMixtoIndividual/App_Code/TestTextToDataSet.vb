Imports System.Data
Imports System.IO

Friend Class TestTextToDataSet
    Public Class TextToDataSet

        Public Sub New()
        End Sub

        ''' <summary>
        ''' Converts a given delimited file into a dataset. 
        ''' Assumes that the first line    
        ''' of the text file contains the column names.
        ''' </summary>
        ''' <param name="File">The name of the file to open</param>    
        ''' <param name="TableName">The name of the 
        ''' Table to be made within the DataSet returned</param>
        ''' <param name="delimiter">The string to delimit by</param>
        ''' <returns></returns>  
        Public Shared Function Convert(File As String, TableName As String, delimiter As String) As DataSet
            'The DataSet to Return
            Dim result As New DataSet()

            'Open the file in a stream reader.
            Dim s As New StreamReader(File)

            'Split the first line into the columns       
            Dim columns As String() = s.ReadLine().Split(delimiter.ToCharArray())


            Try
                'Add the new DataTable to the RecordSet
                result.Tables.Add(TableName)

                'Cycle the colums, adding those that don't exist yet 
                'and sequencing the one that do.
                For Each col As String In columns
                    Dim added As Boolean = False
                    Dim [next] As String = ""
                    Dim i As Integer = 0
                    While Not added
                        'Build the column name and remove any unwanted characters.
                        Dim columnname As String = col & [next]
                        columnname = columnname.Replace("#", "")
                        columnname = columnname.Replace("'", "")
                        columnname = columnname.Replace("&", "")

                        'See if the column already exists
                        If Not result.Tables(TableName).Columns.Contains(columnname) Then
                            'if it doesn't then we add it here and mark it as added
                            result.Tables(TableName).Columns.Add(columnname)
                            added = True
                        Else
                            'if it did exist then we increment the sequencer and try again.
                            i += 1
                            [next] = "_" + i.ToString()
                        End If
                    End While
                Next

                'Read the rest of the data in the file.        
                Dim AllData As String = s.ReadToEnd()

                'Split off each row at the Carriage Return/Line Feed
                'Default line ending in most windows exports.  
                'You may have to edit this to match your particular file.
                'This will work for Excel, Access, etc. default exports.
                Dim rows As String() = AllData.Split(vbCr & vbLf.ToCharArray())

                'Now add each row to the DataSet        
                For Each r As String In rows
                    'Split the row at the delimiter.
                    Dim items As String() = r.Split(delimiter.ToCharArray())

                    'Add the item
                    result.Tables(TableName).Rows.Add(items)
                Next

                'Return the imported data.        
                Return result
            Catch ex As Exception

            Finally
                If Not Nothing Is s Then
                    s.Close()
                End If
            End Try

        End Function

        Public Shared Function ConvertFixed(File As String, TableName As String, Definicion As DataSet) As DataSet
            Dim result As New DataSet()
            Dim rdr As System.IO.StreamReader = Nothing
            Dim Header As String = DesconponeHeader(Definicion)
            Dim Delimiter As String = ","
            Dim columns As String() = Header.Split(Delimiter.ToCharArray())

            rdr = New System.IO.StreamReader(File)
            result.Tables.Add(TableName)

            Try

                For Each col As String In columns
                    Dim added As Boolean = False
                    Dim [next] As String = ""
                    Dim i As Integer = 0
                    While Not added
                        Dim columnname As String = col & [next]
                        columnname = columnname.Replace("#", "")
                        columnname = columnname.Replace("'", "")
                        columnname = columnname.Replace("&", "")

                        If Not result.Tables(TableName).Columns.Contains(columnname) Then
                            result.Tables(TableName).Columns.Add(columnname)
                            added = True
                        Else
                            i += 1
                            [next] = "_" + i.ToString()
                        End If
                    End While
                Next

                While Not rdr.EndOfStream
                    Dim str As String = rdr.ReadLine()
                    Dim LargoLinea As Integer = str.Length
                    Dim CantidadCampos As Integer = Definicion.Tables(0).Rows.Count
                    Dim val As String
                    Dim inicio As Integer
                    Dim largo As Integer
                    Dim lineax As String = ""
                    Dim i As Integer = 0

                    For Each drRow As DataRow In Definicion.Tables(0).Rows
                        inicio = drRow(1)
                        largo = drRow(2)
                        'determino si es la última columna
                        If i = CantidadCampos - 1 Then
                            val = str.Substring(inicio, LargoLinea - inicio)
                        Else
                            val = str.Substring(inicio, largo)
                        End If

                        If i = 0 Then
                            lineax = val
                        Else
                            lineax = lineax & "," & val
                        End If
                        i = i + 1
                    Next


                    Dim items As String() = lineax.Split(Delimiter.ToCharArray())
                    result.Tables(TableName).Rows.Add(items)
                End While

                Return result
            Catch ex As Exception
                Dim errorstr As String = ex.Message
            Finally
                If Not Nothing Is rdr Then
                    rdr.Close()
                End If
            End Try
        End Function


        Public Shared Function DesconponeHeader(oDs As DataSet) As String
            Dim value As String = Nothing
            Dim i As Integer = 0
            For Each drRow As DataRow In oDs.Tables(0).Rows
                If i = 0 Then
                    value = Trim(drRow(0))
                Else
                    value = value & "," & Trim(drRow(0))
                End If
                i = i + 1
            Next
            Return value
        End Function

    End Class
End Class
