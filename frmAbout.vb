Public NotInheritable Class frmAbout
    Private Sub Command1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Command1.Click
        Me.Close()
    End Sub

    Private Sub FrmInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      lblPName.Text = My.Application.Info.CompanyName & " " & My.Application.Info.Title
      lblVersion.Text = My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor & "." & My.Application.Info.Version.Revision
      'lblTargetDotNet.Text = ".NET Framework 2.0 필요"
      lblWarning.Text = "본 저작물은 저작권법에 의해 보호받습니다."
    End Sub
End Class
