' AirlineTravelLoanSystem - INFT 365 Question 8
' Agyeman David Oti (UEB3219224)
' Entry point: the Login form is shown first.

Imports System
Imports System.Windows.Forms

Module Program

    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm())
    End Sub

End Module
