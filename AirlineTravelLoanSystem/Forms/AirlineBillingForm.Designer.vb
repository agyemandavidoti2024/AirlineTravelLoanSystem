<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AirlineBillingForm
    Inherits System.Windows.Forms.Form

    ' Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    ' Required by the Windows Form Designer.
    Private components As System.ComponentModel.IContainer

    ' NOTE: The following procedure is required by the Windows Form Designer.
    ' It can be modified using the Windows Form Designer.
    ' Do not modify it using the code editor.
    ' The controls on this form are created in code in the BuildLayout
    ' procedure of AirlineBillingForm.vb, using the shared ThemeManager styles, so
    ' the designer canvas shows the empty form. Press F5 to run the
    ' program and see the finished layout.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'AirlineBillingForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(242, 245, 249)
        Me.ClientSize = New System.Drawing.Size(1120, 740)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "AirlineBillingForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Airline Ticket Billing"
        Me.ResumeLayout(False)
    End Sub

End Class
