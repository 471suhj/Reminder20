Public Class frmNotify1
    Dim Loading As Byte = 1
    Private Sub Command1_Click(sender As Object, e As EventArgs) Handles Command1.Click
        Me.Close()
    End Sub

    Private Sub frmNotify_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      TextBox.Font = frmMain.RTB.Font
        Panel3.Height = Label1.Height + 5
        Me.Width = Module1.NotifySize.Width
        Me.Height = Module1.NotifySize.Height
        Me.Location = NotifyLocation
        If Me.Left > My.Computer.Screen.WorkingArea.Width Then Me.Left = 0
        If Me.Top > My.Computer.Screen.WorkingArea.Height Then Me.Height = 0
        If TopT = 1 Then
            ChkTop.Checked = True
            Me.TopMost = True
        Else
            ChkTop.Checked = False
            Me.TopMost = False
        End If
        Command1.Select()
        Loading = 0
    End Sub

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Call frmMain.Input()
        TextBox.Text = TxtDat(ItemShowNum - 1)
        Label1.Text = "번호: " & ItemShowNum
        ItemShowNum += 1
        If ItemShowNum = Val(frmMain.Range.Text) + 1 Then
            ItemShowNum = Val(frmMain.Range2.Text)
        End If
      frmMain.tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
   End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call frmMain.Input()
        ItemShowNum -= 2
        Select Case ItemShowNum
            Case Val(frmMain.Range2.Text) - 1
                ItemShowNum = Val(frmMain.Range.Text)
            Case Val(Trim(frmMain.Range2.Text)) - 2
                ItemShowNum = Val(frmMain.Range.Text) - 1
        End Select
        TextBox.Text = TxtDat(ItemShowNum - 1)
        Label1.Text = "번호: " & ItemShowNum
        ItemShowNum += 1
        If ItemShowNum = Val(frmMain.Range.Text) + 1 Then
            ItemShowNum = Val(frmMain.Range2.Text)
        End If
      frmMain.tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
   End Sub

    Private Sub Form2_SizeChanged(sender As Object, e As EventArgs) Handles Me.SizeChanged
        If Loading = 0 Then
            Module1.NotifySize.Width = Me.Width
            Module1.NotifySize.Height = Me.Height
        End If
    End Sub

    Private Sub Form2_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged
        NotifyLocation = Me.Location
    End Sub

    Private Sub CheckBox1_Click(sender As Object, e As EventArgs) Handles ChkTop.Click
        If ChkTop.Checked = False Then
            TopT = 0
            Me.TopMost = False
        Else
            TopT = 1
            Me.TopMost = True
        End If
    End Sub

    Private Sub TextBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox.Click

    End Sub
End Class