Public Class frmRng
    Private Sub Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      Dim i As Integer
            List1.Items.Clear
        For i = Val(frmMain.Range2.Text) To Val(frmMain.Range.TExt)
            List1.Items.Add(i)
        Next i
        List1.SelectedItem = ItemShowNum
    End Sub

    Private Sub Command1_Click(sender As Object, e As EventArgs) Handles Command1.Click
      ItemShowNum = List1.SelectedItem
      frmMain.tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
      Me.Close()
    End Sub

    Private Sub List1_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles List1.KeyUp
        If e.KeyData = Keys.Enter Then
            ItemShowNum = List1.SelectedItem
         frmMain.tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
         Me.Close()
        End If
    End Sub

    Private Sub List1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles List1.MouseDoubleClick
        ItemShowNum = List1.SelectedItem
      frmMain.tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
      Me.Close()
    End Sub
End Class