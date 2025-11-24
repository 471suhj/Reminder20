<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSet
    Inherits System.Windows.Forms.Form

    'Form은 Dispose를 재정의하여 구성 요소 목록을 정리합니다.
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

    'Windows Form 디자이너에 필요합니다.
    Private components As System.ComponentModel.IContainer

    '참고: 다음 프로시저는 Windows Form 디자이너에 필요합니다.
    '수정하려면 Windows Form 디자이너를 사용하십시오.  
    '코드 편집기에서는 수정하지 마세요.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.cmdOK = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdSndStop = New System.Windows.Forms.Button()
        Me.optSndExternal = New System.Windows.Forms.RadioButton()
        Me.optSndInternal = New System.Windows.Forms.RadioButton()
        Me.cmdSndPlay = New System.Windows.Forms.Button()
        Me.txtSoundLoc = New System.Windows.Forms.TextBox()
        Me.cmdSoundLoc = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.optAsv2 = New System.Windows.Forms.RadioButton()
        Me.optAsv1 = New System.Windows.Forms.RadioButton()
        Me.optAsv0 = New System.Windows.Forms.RadioButton()
        Me.udAsvInterval = New System.Windows.Forms.NumericUpDown()
        Me.cmdAsvView = New System.Windows.Forms.Button()
        Me.txtAsvLoc = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.cmbVisualStyle = New System.Windows.Forms.ComboBox()
        Me.chkStartupSound = New System.Windows.Forms.CheckBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dlgSnd = New System.Windows.Forms.OpenFileDialog()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.udAsvInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmdOK
        '
        Me.cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.cmdOK.Location = New System.Drawing.Point(228, 292)
        Me.cmdOK.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.Size = New System.Drawing.Size(101, 26)
        Me.cmdOK.TabIndex = 0
        Me.cmdOK.Text = "확인"
        Me.cmdOK.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdSndStop)
        Me.GroupBox2.Controls.Add(Me.optSndExternal)
        Me.GroupBox2.Controls.Add(Me.optSndInternal)
        Me.GroupBox2.Controls.Add(Me.cmdSndPlay)
        Me.GroupBox2.Controls.Add(Me.txtSoundLoc)
        Me.GroupBox2.Controls.Add(Me.cmdSoundLoc)
        Me.GroupBox2.Location = New System.Drawing.Point(7, 8)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Size = New System.Drawing.Size(429, 84)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "창 표시 효과음"
        '
        'cmdSndStop
        '
        Me.cmdSndStop.Image = Global.Reminder20.My.Resources.Resources._stop
        Me.cmdSndStop.Location = New System.Drawing.Point(324, 52)
        Me.cmdSndStop.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdSndStop.Name = "cmdSndStop"
        Me.cmdSndStop.Size = New System.Drawing.Size(32, 32)
        Me.cmdSndStop.TabIndex = 13
        Me.cmdSndStop.UseVisualStyleBackColor = True
        '
        'optSndExternal
        '
        Me.optSndExternal.AutoSize = True
        Me.optSndExternal.Location = New System.Drawing.Point(4, 40)
        Me.optSndExternal.Name = "optSndExternal"
        Me.optSndExternal.Size = New System.Drawing.Size(145, 15)
        Me.optSndExternal.TabIndex = 12
        Me.optSndExternal.Text = "사용자 정의 효과음 사용"
        Me.optSndExternal.UseVisualStyleBackColor = True
        '
        'optSndInternal
        '
        Me.optSndInternal.AutoSize = True
        Me.optSndInternal.Checked = True
        Me.optSndInternal.Location = New System.Drawing.Point(4, 24)
        Me.optSndInternal.Name = "optSndInternal"
        Me.optSndInternal.Size = New System.Drawing.Size(108, 15)
        Me.optSndInternal.TabIndex = 11
        Me.optSndInternal.TabStop = True
        Me.optSndInternal.Text = "내장 효과음 사용"
        Me.optSndInternal.UseVisualStyleBackColor = True
        '
        'cmdSndPlay
        '
        Me.cmdSndPlay.Image = Global.Reminder20.My.Resources.Resources.play
        Me.cmdSndPlay.Location = New System.Drawing.Point(356, 52)
        Me.cmdSndPlay.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdSndPlay.Name = "cmdSndPlay"
        Me.cmdSndPlay.Size = New System.Drawing.Size(32, 32)
        Me.cmdSndPlay.TabIndex = 10
        Me.cmdSndPlay.UseVisualStyleBackColor = True
        '
        'txtSoundLoc
        '
        Me.txtSoundLoc.BackColor = System.Drawing.SystemColors.Control
        Me.txtSoundLoc.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSoundLoc.Location = New System.Drawing.Point(0, 60)
        Me.txtSoundLoc.Name = "txtSoundLoc"
        Me.txtSoundLoc.ReadOnly = True
        Me.txtSoundLoc.Size = New System.Drawing.Size(356, 13)
        Me.txtSoundLoc.TabIndex = 8
        '
        'cmdSoundLoc
        '
        Me.cmdSoundLoc.Image = Global.Reminder20.My.Resources.Resources.EXPLORER.ToBitmap
        Me.cmdSoundLoc.Location = New System.Drawing.Point(388, 52)
        Me.cmdSoundLoc.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdSoundLoc.Name = "cmdSoundLoc"
        Me.cmdSoundLoc.Size = New System.Drawing.Size(32, 32)
        Me.cmdSoundLoc.TabIndex = 2
        Me.cmdSoundLoc.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.optAsv2)
        Me.GroupBox3.Controls.Add(Me.optAsv1)
        Me.GroupBox3.Controls.Add(Me.optAsv0)
        Me.GroupBox3.Controls.Add(Me.udAsvInterval)
        Me.GroupBox3.Controls.Add(Me.cmdAsvView)
        Me.GroupBox3.Controls.Add(Me.txtAsvLoc)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 96)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox3.Size = New System.Drawing.Size(428, 124)
        Me.GroupBox3.TabIndex = 4
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "자동 저장"
        '
        'optAsv2
        '
        Me.optAsv2.AutoSize = True
        Me.optAsv2.Location = New System.Drawing.Point(4, 96)
        Me.optAsv2.Name = "optAsv2"
        Me.optAsv2.Size = New System.Drawing.Size(149, 15)
        Me.optAsv2.TabIndex = 14
        Me.optAsv2.Text = "실제 파일에 저장(미지원)"
        Me.optAsv2.UseVisualStyleBackColor = True
        '
        'optAsv1
        '
        Me.optAsv1.AutoSize = True
        Me.optAsv1.Checked = True
        Me.optAsv1.Location = New System.Drawing.Point(4, 36)
        Me.optAsv1.Name = "optAsv1"
        Me.optAsv1.Size = New System.Drawing.Size(71, 15)
        Me.optAsv1.TabIndex = 13
        Me.optAsv1.TabStop = True
        Me.optAsv1.Text = "임시 저장"
        Me.optAsv1.UseVisualStyleBackColor = True
        '
        'optAsv0
        '
        Me.optAsv0.AutoSize = True
        Me.optAsv0.Location = New System.Drawing.Point(4, 20)
        Me.optAsv0.Name = "optAsv0"
        Me.optAsv0.Size = New System.Drawing.Size(93, 15)
        Me.optAsv0.TabIndex = 12
        Me.optAsv0.Text = "사용하지 않음"
        Me.optAsv0.UseVisualStyleBackColor = True
        '
        'udAsvInterval
        '
        Me.udAsvInterval.Location = New System.Drawing.Point(20, 52)
        Me.udAsvInterval.Maximum = New Decimal(New Integer() {30000, 0, 0, 0})
        Me.udAsvInterval.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.udAsvInterval.Name = "udAsvInterval"
        Me.udAsvInterval.Size = New System.Drawing.Size(48, 20)
        Me.udAsvInterval.TabIndex = 11
        Me.udAsvInterval.Value = New Decimal(New Integer() {5, 0, 0, 0})
        '
        'cmdAsvView
        '
        Me.cmdAsvView.Image = Global.Reminder20.My.Resources.Resources.OPENFOLD.ToBitmap
        Me.cmdAsvView.Location = New System.Drawing.Point(360, 68)
        Me.cmdAsvView.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdAsvView.Name = "cmdAsvView"
        Me.cmdAsvView.Size = New System.Drawing.Size(32, 32)
        Me.cmdAsvView.TabIndex = 9
        Me.cmdAsvView.UseVisualStyleBackColor = True
        '
        'txtAsvLoc
        '
        Me.txtAsvLoc.BackColor = System.Drawing.SystemColors.Control
        Me.txtAsvLoc.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtAsvLoc.Location = New System.Drawing.Point(16, 76)
        Me.txtAsvLoc.Name = "txtAsvLoc"
        Me.txtAsvLoc.ReadOnly = True
        Me.txtAsvLoc.Size = New System.Drawing.Size(341, 13)
        Me.txtAsvLoc.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(68, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 11)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "분(자연수)"
        '
        'cmdCancel
        '
        Me.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancel.Location = New System.Drawing.Point(328, 292)
        Me.cmdCancel.Margin = New System.Windows.Forms.Padding(4)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(105, 26)
        Me.cmdCancel.TabIndex = 5
        Me.cmdCancel.Text = "취소"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'cmbVisualStyle
        '
        Me.cmbVisualStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVisualStyle.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmbVisualStyle.FormattingEnabled = True
        Me.cmbVisualStyle.Items.AddRange(New Object() {"시각 효과 적용", "일부만 시각 효과 적용", "시각 효과를 적용하지 않음"})
        Me.cmbVisualStyle.Location = New System.Drawing.Point(92, 16)
        Me.cmbVisualStyle.Name = "cmbVisualStyle"
        Me.cmbVisualStyle.Size = New System.Drawing.Size(216, 19)
        Me.cmbVisualStyle.TabIndex = 6
        '
        'chkStartupSound
        '
        Me.chkStartupSound.AutoSize = True
        Me.chkStartupSound.Location = New System.Drawing.Point(8, 40)
        Me.chkStartupSound.Name = "chkStartupSound"
        Me.chkStartupSound.Size = New System.Drawing.Size(83, 15)
        Me.chkStartupSound.TabIndex = 7
        Me.chkStartupSound.Text = "시작음 재생"
        Me.chkStartupSound.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.chkStartupSound)
        Me.GroupBox1.Controls.Add(Me.cmbVisualStyle)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 224)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(428, 64)
        Me.GroupBox1.TabIndex = 8
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "맵시"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 11)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "시각 효과"
        '
        'dlgSnd
        '
        Me.dlgSnd.ShowHelp = True
        '
        'FrmSet
        '
        Me.AcceptButton = Me.cmdOK
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.CancelButton = Me.cmdCancel
        Me.ClientSize = New System.Drawing.Size(443, 324)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdOK)
        Me.Font = New System.Drawing.Font("Gulim", 8.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSet"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "환경 설정"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.udAsvInterval, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cmdOK As Button
    Friend WithEvents cmdSoundLoc As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtAsvLoc As System.Windows.Forms.TextBox
    Friend WithEvents txtSoundLoc As System.Windows.Forms.TextBox
    Friend WithEvents cmdAsvView As System.Windows.Forms.Button
    Friend WithEvents cmbVisualStyle As System.Windows.Forms.ComboBox
    Friend WithEvents chkStartupSound As System.Windows.Forms.CheckBox
    Friend WithEvents udAsvInterval As NumericUpDown
    Friend WithEvents cmdSndPlay As Button
    Friend WithEvents optSndExternal As RadioButton
    Friend WithEvents optSndInternal As RadioButton
    Friend WithEvents optAsv2 As RadioButton
    Friend WithEvents optAsv1 As RadioButton
    Friend WithEvents optAsv0 As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dlgSnd As OpenFileDialog
    Friend WithEvents cmdSndStop As Button
End Class
