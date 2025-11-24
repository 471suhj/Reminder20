<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRng
    Inherits System.Windows.Forms.Form

    'Form은 Dispose를 재정의하여 구성 요소 목록을 정리합니다.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows Form 디자이너에 필요합니다.
    Private components As System.ComponentModel.IContainer

    '참고: 다음 프로시저는 Windows Form 디자이너에 필요합니다.
    '수정하려면 Windows Form 디자이너를 사용하십시오.  
    '코드 편집기에서는 수정하지 마세요.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Command1 = New System.Windows.Forms.Button()
        Me.List1 = New System.Windows.Forms.ListBox()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Command1
        '
        Me.Command1.BackColor = System.Drawing.SystemColors.Control
        Me.Command1.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Command1.Location = New System.Drawing.Point(8, 308)
        Me.Command1.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.Command1.Name = "Command1"
        Me.Command1.Size = New System.Drawing.Size(88, 30)
        Me.Command1.TabIndex = 0
        Me.Command1.Text = "확인"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'List1
        '
        Me.List1.FormattingEnabled = True
        Me.List1.Location = New System.Drawing.Point(9, 10)
        Me.List1.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.List1.Name = "List1"
        Me.List1.Size = New System.Drawing.Size(183, 290)
        Me.List1.TabIndex = 1
        '
        'cmdCancel
        '
        Me.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancel.Location = New System.Drawing.Point(99, 308)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(92, 29)
        Me.cmdCancel.TabIndex = 2
        Me.cmdCancel.Text = "취소"
        Me.cmdCancel.UseVisualStyleBackColor = False
        '
        'frmRng
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.CancelButton = Me.cmdCancel
        Me.ClientSize = New System.Drawing.Size(205, 342)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.List1)
        Me.Controls.Add(Me.Command1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmRng"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "표시할 항목 설정"
        Me.TopMost = True
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Command1 As Button
    Friend WithEvents List1 As ListBox
    Friend WithEvents cmdCancel As Button
End Class
