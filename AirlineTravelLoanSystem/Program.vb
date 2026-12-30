Imports System.Windows.Forms

' Entry point of the application.
' The program always starts at the Login form, as required by Question 8.
Public Module Program

    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm())
    End Sub

End Module
