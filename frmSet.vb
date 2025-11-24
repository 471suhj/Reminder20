Imports System.ComponentModel

Public Class FrmSet

   Private Sub CmdOK_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdOK.Click
      If optSndInternal.Checked = True Then
         Module1.SoundSource = 0
      Else
         Module1.SoundSource = 1
      End If
      Module1.SoundLocation = txtSoundLoc.Text

      If optAsv0.Checked = True Then
         Module1.AutoSaveInterval = -1
         frmMain.tAsv.Enabled = False
      ElseIf optAsv1.Checked = True Then
         Module1.AutoSaveInterval = Int(udAsvInterval.Value)
         frmMain.tAsv.Enabled = True
      Else
         Module1.AutoSaveInterval = 0
         frmMain.tAsv.Enabled = False
         MsgBox("실제 파일에 자동 저장은 지원되지 않습니다.", , My.Application.Info.Title)
      End If

      Module1.VisualStyle = cmbVisualStyle.SelectedIndex
      Select Case chkStartupSound.Checked
         Case True
            Module1.PlayStartupSound = 1
         Case False
            Module1.PlayStartupSound = 0
      End Select
      Select Case cmbVisualStyle.SelectedIndex
         Case 0
            Application.VisualStyleState = VisualStyles.VisualStyleState.ClientAndNonClientAreasEnabled
         Case 1
            Application.VisualStyleState = VisualStyles.VisualStyleState.NonClientAreaEnabled
         Case 2
            Application.VisualStyleState = VisualStyles.VisualStyleState.NoneEnabled
      End Select
      Call SaveSettings()
      Me.Close()
   End Sub

   Private Sub FrmSet_Load(sender As Object, e As EventArgs) Handles Me.Load
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      'Module1.SetDlgOpen = 1

      If Module1.SoundSource = 1 Then
         optSndExternal.Checked = True
      Else
         optSndInternal.Checked = True
      End If
      txtSoundLoc.Text = SoundLocation

      If Module1.AutoSaveInterval = -1 Then
         optAsv0.Checked = True
      ElseIf Module1.AutoSaveInterval = 0 Then
         optAsv2.Checked = True
      ElseIf Module1.AutoSaveInterval >= 1 Then
         optAsv1.Checked = True
         udAsvInterval.Value = Int(Module1.AutoSaveInterval)
      End If
      txtAsvLoc.Text = Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv"

      cmbVisualStyle.SelectedIndex = Module1.VisualStyle
      Select Case PlayStartupSound
         Case 1
            chkStartupSound.Checked = True
         Case Else
            chkStartupSound.Checked = False
      End Select
   End Sub

   Private Sub cmdSoundLoc_Click(sender As System.Object, e As System.EventArgs) Handles cmdSoundLoc.Click
      dlgSnd.Reset()
      dlgSnd.Title = "효과음 찾아보기"
      dlgSnd.Filter = "WAVE음성 파일(*.wav)|*.wav"
      dlgSnd.DefaultExt = "wav"
      dlgSnd.FileName = txtSoundLoc.Text
      dlgSnd.ShowDialog()
      If dlgSnd.FileName <> "" Then
         txtSoundLoc.Text = dlgSnd.FileName
         optSndExternal.Checked = True
      End If
   End Sub

   Private Sub cmdCancel_Click(sender As System.Object, e As System.EventArgs) Handles cmdCancel.Click
      'Module1.SetDlgOpen = 0
   End Sub

   Private Sub cmdAsvView_Click(sender As System.Object, e As System.EventArgs) Handles cmdAsvView.Click
      My.Computer.FileSystem.CreateDirectory(Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv")
      Shell("explorer " & Chr(34) & Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv" & Chr(34), AppWinStyle.NormalFocus)
   End Sub

   Private Sub dlgSnd_HelpRequest(sender As Object, e As EventArgs) Handles dlgSnd.HelpRequest
      MsgBox("창이 표시될 때 날 효과음을 설정합니다. 설정된 파일을 재생할 수 없으면 내장 효과음이 사용됩니다.", , My.Application.Info.Title)
   End Sub

   Private Sub udAsvInterval_ValueChanged(sender As Object, e As EventArgs) Handles udAsvInterval.ValueChanged
      optAsv1.Checked = 1
   End Sub

   Private Sub cmdSndPlay_Click(sender As Object, e As EventArgs) Handles cmdSndPlay.Click
      Try
         My.Computer.Audio.Play(txtSoundLoc.Text, AudioPlayMode.Background)
      Catch
         MsgBox("지정된 파일을 재생할 수 없었습니다.", vbCritical, My.Application.Info.Title)
      End Try
      cmdSndPlay.Image = My.Resources.play
   End Sub

   Private Sub cmdSndStop_Click(sender As Object, e As EventArgs) Handles cmdSndStop.Click
      My.Computer.Audio.Stop()
   End Sub

End Class