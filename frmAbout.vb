Public NotInheritable Class frmAbout
    Private Sub Command1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Command1.Click
        Me.Close()
    End Sub

    Private Sub FrmInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
        lblPName.Text = My.Application.Info.Title
        lblVersion.Text = My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor & "." & My.Application.Info.Version.Build & "." & My.Application.Info.Version.Revision
        lblVersion.Text &= $"{vbCrLf}(12/23/2025, Online 웹 배포 대응 업데이트)"
    End Sub
End Class
