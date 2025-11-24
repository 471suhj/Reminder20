Public Class frmNotify2
    Dim MouseDN As Byte = 0
    Dim mouseX, mouseY As Integer

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property


    Private Sub cmdMag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdMag.Click
        frmNotify1.Show()
        frmNotify1.TextBox.Text = RichTextBox1.Text
        frmNotify1.Label1.Text = "번호: " & Me.Label2.Text
        frmNotify1.Text = Label1.Text
        Me.Close()
    End Sub

    Private Sub PictureBox1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseDown
        MouseDN = 1
        mouseX = e.X
        mouseY = e.Y
    End Sub

    Private Sub PictureBox1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseMove
        If MouseDN = 1 Then
            Me.Width = Me.Width + (mouseX - e.X)
            Me.Height = Me.Height + (mouseY - e.Y)
            Dim LocX, LocY As Integer
            LocX = Me.Location.X - (mouseX - e.X)
            If LocX > My.Computer.Screen.WorkingArea.Width Then LocX = My.Computer.Screen.WorkingArea.Width
            LocY = Me.Location.Y - (mouseY - e.Y)
            If LocY > My.Computer.Screen.WorkingArea.Height Then LocY = My.Computer.Screen.WorkingArea.Height
            Me.Location = New Point(LocX, LocY)
            cmdMag.Left = Me.Width - 69 - 5 ' 5는 단추간 간격
            cmdClose.Left = cmdMag.Left + 28 + 5
            RichTextBox1.Width = Me.Width - 28
            RichTextBox1.Height = Me.Height - 57
            NotifySize2 = Me.Size
        End If
    End Sub

    Private Sub PictureBox1_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseUp
        MouseDN = 0
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Me.Close()
    End Sub

    Private Sub cmdClose_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles cmdClose.MouseDown
        cmdClose.Image = My.Resources.x_p
    End Sub

    Private Sub cmdClose_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles cmdClose.MouseUp
        cmdClose.Image = My.Resources.x
    End Sub

    Private Sub cmdMag_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles cmdMag.MouseDown
        cmdMag.Image = My.Resources.mag_p
    End Sub

    Private Sub cmdMag_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles cmdMag.MouseUp
        cmdMag.Image = My.Resources.mag
    End Sub

    Private Sub frmNotify2_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Font = New Font(Me.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
        Label2.Font = New Font("GungSuh", Me.Font.Size, FontStyle.Bold)
    End Sub
End Class