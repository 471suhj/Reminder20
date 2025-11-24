Public Class Opt
    Inherits System.Windows.Forms.RadioButton

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'Opt
        '
        Me.Appearance = System.Windows.Forms.Appearance.Button
        Me.Font = frmMain.Font
        Me.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.UseVisualStyleBackColor = True
        Me.ResumeLayout(False)

    End Sub

    Private Sub Opt_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Click
        Call frmMain.Input()
        Call frmMain.OptChanged()
        frmMain.OptIdx = Val(Tag)
        frmMain.RTB.Text = TxtDat(frmMain.OptIdx - 1)
        'frmMain.Straightuprtbfont()
        frmMain.RTB.Focus()
    End Sub
End Class
