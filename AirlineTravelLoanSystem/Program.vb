' =====================================================================
' AirlineTravelLoanSystem
' INFT 365 - Programming with VB.NET
' Individual Assignment - Question 8
' Student: Agyeman David Oti (UEB3219224) - Level 300
' Lecturer: Dr. Kwabena Adu
'
' Program.vb - application entry point. The Login form is shown first,
' so no module can be reached without signing in.
' =====================================================================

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
