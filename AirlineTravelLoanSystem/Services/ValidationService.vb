' =====================================================================
' ValidationService - safe input checks shared by the forms.
' Every check returns True/False instead of throwing an exception,
' so invalid input shows a friendly message and never crashes.
' =====================================================================

Imports System.Windows.Forms

Public Class ValidationService

    Public Shared Function IsBlank(text As String) As Boolean
        Return String.IsNullOrWhiteSpace(text)
    End Function

    ' Whole number greater than zero, e.g. number of passengers.
    Public Shared Function TryPositiveWholeNumber(text As String,
                                                  ByRef value As Integer) As Boolean
        Return Integer.TryParse(text.Trim(), value) AndAlso value > 0
    End Function

    ' Whole number that may be zero, e.g. years employed.
    Public Shared Function TryNonNegativeWholeNumber(text As String,
                                                     ByRef value As Integer) As Boolean
        Return Integer.TryParse(text.Trim(), value) AndAlso value >= 0
    End Function

    ' Money amount greater than zero, e.g. income and loan amount.
    Public Shared Function TryPositiveAmount(text As String,
                                             ByRef value As Decimal) As Boolean
        Return Decimal.TryParse(text.Trim(), value) AndAlso value > 0D
    End Function

    ' Shows a standard warning message box.
    Public Shared Sub ShowWarning(message As String)
        MessageBox.Show(message, "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

End Class
