Imports System.ComponentModel

Public Class frmExport

   Private Sub frmExport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
   End Sub

   Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
      If RadioButton1.Checked = False Then
         RadioButton1.BackColor = Color.WhiteSmoke
      Else
         RadioButton1.BackColor = Color.Yellow
         rtbMain.Clear()

         Dim i As Integer
         For i = 0 To TxtDat.GetLength(0) - 1
            rtbMain.Text &= Module1.TxtDat(i)
            If i <> TxtDat.GetLength(0) - 1 Then rtbMain.Text &= Chr(13)
         Next i
      End If
   End Sub

   Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
      If RadioButton2.Checked = False Then
         RadioButton2.BackColor = Color.WhiteSmoke
      Else
         RadioButton2.BackColor = Color.Yellow
         rtbMain.Clear()

         Dim i As Integer
         For i = 0 To TxtDat.GetLength(0) - 1
            rtbMain.Text &= Module1.TxtDat(i)
            If i <> TxtDat.GetLength(0) - 1 Then rtbMain.Text &= Chr(13) & Chr(13)
         Next i

      End If

   End Sub

   Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
      If RadioButton3.Checked = False Then
         RadioButton3.BackColor = Color.WhiteSmoke
      Else
         RadioButton3.BackColor = Color.Yellow
         rtbMain.Clear()
         Dim i As Integer
         For i = 0 To TxtDat.GetLength(0) - 1
            rtbMain.Text &= Module1.TxtDat(i)
            If i <> TxtDat.GetLength(0) - 1 Then rtbMain.Text &= Chr(13) & "-----" & Chr(13)
         Next i

      End If

   End Sub

   Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
      rtbMain.SelectAll()
   End Sub

   Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
      If rtbMain.SelectedRtf <> Nothing Then Clipboard.SetText(rtbMain.SelectedText, TextDataFormat.Text)
   End Sub

   Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
      dlgSave.Reset()
      dlgSave.Filter = "서식 있는 텍스트(*.rtf)|*.rtf"
      dlgSave.Title = "문서로 내보내기"
      dlgSave.InitialDirectory = Module1.LastExportDir
      dlgSave.ShowDialog()
      dlgSave.FileName = frmMain.CoreFilename
   End Sub

   Private Sub frmExport_Activated(sender As Object, e As EventArgs) Handles Me.Activated
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      RadioButton1.PerformClick()

   End Sub

   Private Sub dlgSave_FileOk(sender As Object, e As CancelEventArgs) Handles dlgSave.FileOk
      rtbMain.SaveFile(dlgSave.FileName)
      Module1.LastExportDir = Microsoft.VisualBasic.Left(dlgSave.FileName, Len(dlgSave.FileName) - Len(Split(dlgSave.FileName, "\")(Split(dlgSave.FileName, "\").GetLength(0) - 1)) - 1)

   End Sub
End Class