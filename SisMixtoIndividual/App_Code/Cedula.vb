Friend Class Cedula
    Public Function CedulaArmar(ByVal Tomo As String, ByVal letras As String, ByVal folio As String, ByVal Asiento As String) As String
        Dim tomox As String
        Dim letrasx As String
        Dim foliox As String
        Dim asientox As String
        Dim cedula As String

        If IsDBNull(Tomo) Or Tomo = "" Then
            tomox = "  "
        Else
            tomox = Right("00" & Tomo, 2)
        End If


        If IsDBNull(letras) Then
            letrasx = "  "
        Else
            letrasx = Left(letras & "  ", 2)
        End If

        foliox = Right("00000" & folio, 5)
        asientox = Right("000000" & Asiento, 6)

        'cedula = IIf(IsDBNull(Tomo), "  ", Right("00" & Tomo, 2)) & _
        '                IIf(IsDBNull(letras), "  ", Left(letras & "  ", 2)) & _
        '                IIf(IsDBNull(folio), "", Right("00000" & folio, 5)) & _
        '                IIf(IsDBNull(Asiento), "", Right("000000" & Asiento, 6))

        cedula = tomox & letrasx & foliox & asientox

        Return cedula

    End Function
End Class
