' Small shared checks so every form validates input the same way
' and the program never crashes on bad input.
Public Module ValidationService

    Public Function IsBlank(text As String) As Boolean
        Return String.IsNullOrWhiteSpace(text)
    End Function

    ' Tries to read a whole number (for passengers and years employed).
    ' Returns False for empty text, letters, decimals or out-of-range values.
    Public Function TryReadWholeNumber(text As String, minimum As Integer,
                                       maximum As Integer, ByRef result As Integer) As Boolean
        result = 0
        Dim value As Integer
        If Not Integer.TryParse(text.Trim(), value) Then Return False
        If value < minimum OrElse value > maximum Then Return False
        result = value
        Return True
    End Function

    ' Tries to read a money amount greater than zero (income, loan amount).
    Public Function TryReadMoney(text As String, ByRef result As Decimal) As Boolean
        result = 0D
        Dim value As Decimal
        If Not Decimal.TryParse(text.Trim(), value) Then Return False
        If value <= 0D Then Return False
        result = value
        Return True
    End Function

End Module
