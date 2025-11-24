<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.PopMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.MnCopy = New System.Windows.Forms.ToolStripMenuItem()
        Me.MnPut = New System.Windows.Forms.ToolStripMenuItem()
        Me.MnCut = New System.Windows.Forms.ToolStripMenuItem()
        Me.sep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnUndo = New System.Windows.Forms.ToolStripMenuItem()
        Me.tShow = New System.Windows.Forms.Timer(Me.components)
        Me.cmdNotify = New System.Windows.Forms.Button()
        Me.dlgSave = New System.Windows.Forms.SaveFileDialog()
        Me.dlgOpen = New System.Windows.Forms.OpenFileDialog()
        Me.RTB = New System.Windows.Forms.RichTextBox()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.cmdPlay = New System.Windows.Forms.CheckBox()
        Me.lblFontSize = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.tryNotifyIndex = New System.Windows.Forms.ToolStripStatusLabel()
        Me.trySave = New System.Windows.Forms.ToolStripStatusLabel()
        Me.trySound = New System.Windows.Forms.ToolStripStatusLabel()
        Me.trySecond = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ProgressBar1 = New System.Windows.Forms.ToolStripProgressBar()
        Me.lblPGBStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.picItemsL = New System.Windows.Forms.PictureBox()
        Me.picRangeR = New System.Windows.Forms.PictureBox()
        Me.picItemsR = New System.Windows.Forms.PictureBox()
        Me.pnlItems = New System.Windows.Forms.Panel()
        Me.pnlItemList = New System.Windows.Forms.Panel()
        Me.cmdBefore = New System.Windows.Forms.Button()
        Me.cmdNext = New System.Windows.Forms.Button()
        Me.pnlRange = New System.Windows.Forms.Panel()
        Me.udFontSize = New System.Windows.Forms.NumericUpDown()
        Me.lblInterval = New System.Windows.Forms.Label()
        Me.lblRangeTo = New System.Windows.Forms.Label()
        Me.lblRange = New System.Windows.Forms.Label()
        Me.Range2 = New System.Windows.Forms.ComboBox()
        Me.udInterval = New System.Windows.Forms.NumericUpDown()
        Me.Range = New System.Windows.Forms.ComboBox()
        Me.picRangeL = New System.Windows.Forms.PictureBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnWork = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnNWindow = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnSave = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnSaveAs = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnExport = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnClose = New System.Windows.Forms.ToolStripMenuItem()
        Me.Sep3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnItems = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnBefore = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnNext = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnSetDropDown = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnSndShow = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnRndShow = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnNotify2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Sep4 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnSet = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.tAsv = New System.Windows.Forms.Timer(Me.components)
        Me.tOpen = New System.Windows.Forms.Timer(Me.components)
        Me.tDrop = New System.Windows.Forms.Timer(Me.components)
        Me.tRangeMove = New System.Windows.Forms.Timer(Me.components)
        Me.tItemsMove = New System.Windows.Forms.Timer(Me.components)
        Me.PopMenu.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        CType(Me.picItemsL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRangeR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picItemsR, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlItems.SuspendLayout()
        Me.pnlRange.SuspendLayout()
        CType(Me.udFontSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.udInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picRangeL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PopMenu
        '
        Me.PopMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MnCopy, Me.MnPut, Me.MnCut, Me.sep1, Me.mnUndo})
        Me.PopMenu.Name = "PopMenu"
        Me.PopMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.PopMenu.Size = New System.Drawing.Size(194, 106)
        '
        'MnCopy
        '
        Me.MnCopy.Name = "MnCopy"
        Me.MnCopy.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.MnCopy.Size = New System.Drawing.Size(193, 24)
        Me.MnCopy.Text = "복사하기"
        '
        'MnPut
        '
        Me.MnPut.Name = "MnPut"
        Me.MnPut.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V), System.Windows.Forms.Keys)
        Me.MnPut.Size = New System.Drawing.Size(193, 24)
        Me.MnPut.Text = "붙여넣기"
        '
        'MnCut
        '
        Me.MnCut.Name = "MnCut"
        Me.MnCut.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.MnCut.Size = New System.Drawing.Size(193, 24)
        Me.MnCut.Text = "잘라내기"
        '
        'sep1
        '
        Me.sep1.Name = "sep1"
        Me.sep1.Size = New System.Drawing.Size(190, 6)
        '
        'mnUndo
        '
        Me.mnUndo.Name = "mnUndo"
        Me.mnUndo.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Z), System.Windows.Forms.Keys)
        Me.mnUndo.Size = New System.Drawing.Size(193, 24)
        Me.mnUndo.Text = "실행 취소"
        '
        'tShow
        '
        Me.tShow.Interval = 6000
        '
        'cmdNotify
        '
        Me.cmdNotify.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmdNotify.Location = New System.Drawing.Point(500, 4)
        Me.cmdNotify.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.cmdNotify.Name = "cmdNotify"
        Me.cmdNotify.Size = New System.Drawing.Size(109, 28)
        Me.cmdNotify.TabIndex = 20
        Me.cmdNotify.Text = "지금 표시"
        Me.ToolTip1.SetToolTip(Me.cmdNotify, "표시할 항목을 지금 표시합니다." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "측정되던 표시 간격이 초기화됩니다.")
        Me.cmdNotify.UseCompatibleTextRendering = True
        Me.cmdNotify.UseVisualStyleBackColor = False
        '
        'dlgSave
        '
        Me.dlgSave.Title = "새로 저장"
        '
        'dlgOpen
        '
        Me.dlgOpen.Multiselect = True
        Me.dlgOpen.Title = "기존 묶음 열기"
        '
        'RTB
        '
        Me.RTB.AcceptsTab = True
        Me.RTB.ContextMenuStrip = Me.PopMenu
        Me.RTB.DetectUrls = False
        Me.RTB.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RTB.EnableAutoDragDrop = True
        Me.RTB.Font = New System.Drawing.Font("Gulim", 21.0!)
        Me.RTB.HideSelection = False
        Me.RTB.Location = New System.Drawing.Point(0, 0)
        Me.RTB.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.RTB.Name = "RTB"
        Me.RTB.Size = New System.Drawing.Size(632, 194)
        Me.RTB.TabIndex = 21
        Me.RTB.Text = ""
        '
        'ToolTip1
        '
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.UseAnimation = False
        Me.ToolTip1.UseFading = False
        '
        'cmdPlay
        '
        Me.cmdPlay.Appearance = System.Windows.Forms.Appearance.Button
        Me.cmdPlay.BackColor = System.Drawing.SystemColors.Control
        Me.cmdPlay.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmdPlay.Location = New System.Drawing.Point(392, 4)
        Me.cmdPlay.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.cmdPlay.Name = "cmdPlay"
        Me.cmdPlay.Size = New System.Drawing.Size(109, 28)
        Me.cmdPlay.TabIndex = 37
        Me.cmdPlay.Text = "주기적 표시"
        Me.cmdPlay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ToolTip1.SetToolTip(Me.cmdPlay, "표시 간격마다 한 항목식 표시합니다.")
        Me.cmdPlay.UseVisualStyleBackColor = False
        '
        'lblFontSize
        '
        Me.lblFontSize.AutoSize = True
        Me.lblFontSize.Location = New System.Drawing.Point(340, 12)
        Me.lblFontSize.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFontSize.Name = "lblFontSize"
        Me.lblFontSize.Size = New System.Drawing.Size(53, 11)
        Me.lblFontSize.TabIndex = 24
        Me.lblFontSize.Text = "글자 크기"
        Me.ToolTip1.SetToolTip(Me.lblFontSize, "항목 내용 편집기의 글자 크기를 조정합니다.")
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.Controls.Add(Me.cmdNotify)
        Me.Panel1.Controls.Add(Me.cmdPlay)
        Me.Panel1.Controls.Add(Me.StatusStrip1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 301)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(632, 70)
        Me.Panel1.TabIndex = 28
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Font = New System.Drawing.Font("Gulim", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tryNotifyIndex, Me.trySave, Me.trySound, Me.trySecond, Me.ProgressBar1, Me.lblPGBStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 45)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Padding = New System.Windows.Forms.Padding(1, 0, 12, 0)
        Me.StatusStrip1.Size = New System.Drawing.Size(632, 25)
        Me.StatusStrip1.TabIndex = 18
        '
        'tryNotifyIndex
        '
        Me.tryNotifyIndex.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.tryNotifyIndex.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken
        Me.tryNotifyIndex.DoubleClickEnabled = True
        Me.tryNotifyIndex.Name = "tryNotifyIndex"
        Me.tryNotifyIndex.Size = New System.Drawing.Size(94, 20)
        Me.tryNotifyIndex.Text = "표시 예정: 1"
        Me.tryNotifyIndex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.tryNotifyIndex.ToolTipText = "더블클릭"
        '
        'trySave
        '
        Me.trySave.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.trySave.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.trySave.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken
        Me.trySave.Image = Global.Reminder20.My.Resources.Resources.SAVE
        Me.trySave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.trySave.ImageTransparentColor = System.Drawing.Color.Cyan
        Me.trySave.Name = "trySave"
        Me.trySave.Size = New System.Drawing.Size(20, 20)
        Me.trySave.ToolTipText = "저장 상태(완료/자동저장/안됨)"
        '
        'trySound
        '
        Me.trySound.AutoToolTip = True
        Me.trySound.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.trySound.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken
        Me.trySound.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.trySound.DoubleClickEnabled = True
        Me.trySound.Image = Global.Reminder20.My.Resources.Resources.sound
        Me.trySound.Name = "trySound"
        Me.trySound.Size = New System.Drawing.Size(20, 20)
        '
        'trySecond
        '
        Me.trySecond.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.trySecond.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken
        Me.trySecond.DoubleClickEnabled = True
        Me.trySecond.Name = "trySecond"
        Me.trySecond.Size = New System.Drawing.Size(19, 20)
        Me.trySecond.Text = "0"
        Me.trySecond.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.trySecond.ToolTipText = "시간(초)"
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.Color.Silver
        Me.ProgressBar1.ForeColor = System.Drawing.Color.MediumBlue
        Me.ProgressBar1.Maximum = 0
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(100, 19)
        Me.ProgressBar1.Visible = False
        '
        'lblPGBStatus
        '
        Me.lblPGBStatus.Name = "lblPGBStatus"
        Me.lblPGBStatus.Size = New System.Drawing.Size(94, 20)
        Me.lblPGBStatus.Text = "lblPGBStatus"
        Me.lblPGBStatus.Visible = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.picItemsL)
        Me.Panel6.Controls.Add(Me.picRangeR)
        Me.Panel6.Controls.Add(Me.picItemsR)
        Me.Panel6.Controls.Add(Me.pnlItems)
        Me.Panel6.Controls.Add(Me.pnlRange)
        Me.Panel6.Controls.Add(Me.picRangeL)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 23)
        Me.Panel6.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(632, 84)
        Me.Panel6.TabIndex = 36
        '
        'picItemsL
        '
        Me.picItemsL.Image = Global.Reminder20.My.Resources.Resources.Left
        Me.picItemsL.Location = New System.Drawing.Point(592, 36)
        Me.picItemsL.Name = "picItemsL"
        Me.picItemsL.Size = New System.Drawing.Size(12, 32)
        Me.picItemsL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picItemsL.TabIndex = 46
        Me.picItemsL.TabStop = False
        Me.picItemsL.Visible = False
        '
        'picRangeR
        '
        Me.picRangeR.Image = Global.Reminder20.My.Resources.Resources.Right
        Me.picRangeR.Location = New System.Drawing.Point(576, 0)
        Me.picRangeR.Name = "picRangeR"
        Me.picRangeR.Size = New System.Drawing.Size(12, 32)
        Me.picRangeR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picRangeR.TabIndex = 45
        Me.picRangeR.TabStop = False
        Me.picRangeR.Visible = False
        '
        'picItemsR
        '
        Me.picItemsR.Image = Global.Reminder20.My.Resources.Resources.Right
        Me.picItemsR.Location = New System.Drawing.Point(576, 36)
        Me.picItemsR.Name = "picItemsR"
        Me.picItemsR.Size = New System.Drawing.Size(12, 32)
        Me.picItemsR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picItemsR.TabIndex = 47
        Me.picItemsR.TabStop = False
        Me.picItemsR.Visible = False
        '
        'pnlItems
        '
        Me.pnlItems.Controls.Add(Me.pnlItemList)
        Me.pnlItems.Controls.Add(Me.cmdBefore)
        Me.pnlItems.Controls.Add(Me.cmdNext)
        Me.pnlItems.Location = New System.Drawing.Point(0, 36)
        Me.pnlItems.Name = "pnlItems"
        Me.pnlItems.Size = New System.Drawing.Size(564, 36)
        Me.pnlItems.TabIndex = 43
        '
        'pnlItemList
        '
        Me.pnlItemList.Location = New System.Drawing.Point(64, 0)
        Me.pnlItemList.Name = "pnlItemList"
        Me.pnlItemList.Size = New System.Drawing.Size(56, 36)
        Me.pnlItemList.TabIndex = 39
        '
        'cmdBefore
        '
        Me.cmdBefore.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmdBefore.Location = New System.Drawing.Point(0, 4)
        Me.cmdBefore.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.cmdBefore.Name = "cmdBefore"
        Me.cmdBefore.Size = New System.Drawing.Size(32, 27)
        Me.cmdBefore.TabIndex = 37
        Me.cmdBefore.Text = "<"
        Me.cmdBefore.UseVisualStyleBackColor = True
        '
        'cmdNext
        '
        Me.cmdNext.BackColor = System.Drawing.SystemColors.Control
        Me.cmdNext.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmdNext.Location = New System.Drawing.Point(32, 4)
        Me.cmdNext.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.cmdNext.Name = "cmdNext"
        Me.cmdNext.Size = New System.Drawing.Size(32, 27)
        Me.cmdNext.TabIndex = 38
        Me.cmdNext.Text = ">"
        Me.cmdNext.UseVisualStyleBackColor = False
        '
        'pnlRange
        '
        Me.pnlRange.Controls.Add(Me.udFontSize)
        Me.pnlRange.Controls.Add(Me.lblInterval)
        Me.pnlRange.Controls.Add(Me.lblRangeTo)
        Me.pnlRange.Controls.Add(Me.lblRange)
        Me.pnlRange.Controls.Add(Me.lblFontSize)
        Me.pnlRange.Controls.Add(Me.Range2)
        Me.pnlRange.Controls.Add(Me.udInterval)
        Me.pnlRange.Controls.Add(Me.Range)
        Me.pnlRange.Location = New System.Drawing.Point(0, 0)
        Me.pnlRange.Name = "pnlRange"
        Me.pnlRange.Size = New System.Drawing.Size(500, 36)
        Me.pnlRange.TabIndex = 42
        '
        'udFontSize
        '
        Me.udFontSize.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.udFontSize.Location = New System.Drawing.Point(388, 8)
        Me.udFontSize.Maximum = New Decimal(New Integer() {201, 0, 0, 0})
        Me.udFontSize.Minimum = New Decimal(New Integer() {11, 0, 0, 0})
        Me.udFontSize.Name = "udFontSize"
        Me.udFontSize.Size = New System.Drawing.Size(56, 20)
        Me.udFontSize.TabIndex = 49
        Me.udFontSize.Value = New Decimal(New Integer() {21, 0, 0, 0})
        '
        'lblInterval
        '
        Me.lblInterval.AutoSize = True
        Me.lblInterval.Location = New System.Drawing.Point(196, 12)
        Me.lblInterval.Name = "lblInterval"
        Me.lblInterval.Size = New System.Drawing.Size(72, 11)
        Me.lblInterval.TabIndex = 48
        Me.lblInterval.Text = "표시 간격(분)"
        '
        'lblRangeTo
        '
        Me.lblRangeTo.AutoSize = True
        Me.lblRangeTo.Location = New System.Drawing.Point(120, 12)
        Me.lblRangeTo.Name = "lblRangeTo"
        Me.lblRangeTo.Size = New System.Drawing.Size(11, 11)
        Me.lblRangeTo.TabIndex = 47
        Me.lblRangeTo.Text = "~"
        '
        'lblRange
        '
        Me.lblRange.AutoSize = True
        Me.lblRange.Location = New System.Drawing.Point(0, 12)
        Me.lblRange.Name = "lblRange"
        Me.lblRange.Size = New System.Drawing.Size(53, 11)
        Me.lblRange.TabIndex = 46
        Me.lblRange.Text = "표시 범위"
        '
        'Range2
        '
        Me.Range2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Range2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Range2.FormattingEnabled = True
        Me.Range2.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"})
        Me.Range2.Location = New System.Drawing.Point(56, 8)
        Me.Range2.Name = "Range2"
        Me.Range2.Size = New System.Drawing.Size(56, 19)
        Me.Range2.TabIndex = 39
        '
        'udInterval
        '
        Me.udInterval.DecimalPlaces = 1
        Me.udInterval.Location = New System.Drawing.Point(268, 8)
        Me.udInterval.Maximum = New Decimal(New Integer() {32767, 0, 0, 0})
        Me.udInterval.Minimum = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.udInterval.Name = "udInterval"
        Me.udInterval.Size = New System.Drawing.Size(56, 20)
        Me.udInterval.TabIndex = 41
        Me.udInterval.Value = New Decimal(New Integer() {3, 0, 0, 0})
        '
        'Range
        '
        Me.Range.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Range.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Range.FormattingEnabled = True
        Me.Range.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15"})
        Me.Range.Location = New System.Drawing.Point(132, 8)
        Me.Range.Name = "Range"
        Me.Range.Size = New System.Drawing.Size(56, 19)
        Me.Range.TabIndex = 40
        '
        'picRangeL
        '
        Me.picRangeL.Image = CType(resources.GetObject("picRangeL.Image"), System.Drawing.Image)
        Me.picRangeL.Location = New System.Drawing.Point(592, 0)
        Me.picRangeL.Name = "picRangeL"
        Me.picRangeL.Size = New System.Drawing.Size(12, 32)
        Me.picRangeL.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picRangeL.TabIndex = 44
        Me.picRangeL.TabStop = False
        Me.picRangeL.Visible = False
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.MenuStrip1.Font = New System.Drawing.Font("Gulim", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnWork, Me.mnItems, Me.mnSetDropDown})
        Me.MenuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.MenuStrip1.Size = New System.Drawing.Size(632, 23)
        Me.MenuStrip1.TabIndex = 38
        '
        'mnWork
        '
        Me.mnWork.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnNWindow, Me.mnOpen, Me.mnSave, Me.mnSaveAs, Me.mnExport, Me.mnClose, Me.Sep3, Me.mnAbout})
        Me.mnWork.ForeColor = System.Drawing.Color.Black
        Me.mnWork.Name = "mnWork"
        Me.mnWork.Size = New System.Drawing.Size(75, 19)
        Me.mnWork.Text = "작업(&W)"
        '
        'mnNWindow
        '
        Me.mnNWindow.Image = Global.Reminder20.My.Resources.Resources.filenewS
        Me.mnNWindow.ImageTransparentColor = System.Drawing.Color.Silver
        Me.mnNWindow.Name = "mnNWindow"
        Me.mnNWindow.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.mnNWindow.Size = New System.Drawing.Size(258, 22)
        Me.mnNWindow.Text = "새 파일(&N)"
        '
        'mnOpen
        '
        Me.mnOpen.Image = Global.Reminder20.My.Resources.Resources.OpenFolder
        Me.mnOpen.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.mnOpen.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.mnOpen.Name = "mnOpen"
        Me.mnOpen.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.mnOpen.Size = New System.Drawing.Size(258, 22)
        Me.mnOpen.Text = "열기(&O)"
        '
        'mnSave
        '
        Me.mnSave.Image = Global.Reminder20.My.Resources.Resources.SAVE
        Me.mnSave.ImageTransparentColor = System.Drawing.Color.Cyan
        Me.mnSave.Name = "mnSave"
        Me.mnSave.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnSave.Size = New System.Drawing.Size(258, 22)
        Me.mnSave.Text = "저장(&S)"
        '
        'mnSaveAs
        '
        Me.mnSaveAs.ImageTransparentColor = System.Drawing.Color.Red
        Me.mnSaveAs.Name = "mnSaveAs"
        Me.mnSaveAs.ShortcutKeys = CType(((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Shift) _
            Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnSaveAs.Size = New System.Drawing.Size(258, 22)
        Me.mnSaveAs.Text = "다르게 저장(&A)"
        '
        'mnExport
        '
        Me.mnExport.Image = Global.Reminder20.My.Resources.Resources.doccnv
        Me.mnExport.Name = "mnExport"
        Me.mnExport.Size = New System.Drawing.Size(258, 22)
        Me.mnExport.Text = "문서로 내보내기"
        '
        'mnClose
        '
        Me.mnClose.Name = "mnClose"
        Me.mnClose.Size = New System.Drawing.Size(258, 22)
        Me.mnClose.Text = "닫기(&C)"
        '
        'Sep3
        '
        Me.Sep3.Name = "Sep3"
        Me.Sep3.Size = New System.Drawing.Size(255, 6)
        '
        'mnAbout
        '
        Me.mnAbout.ImageTransparentColor = System.Drawing.Color.Silver
        Me.mnAbout.Name = "mnAbout"
        Me.mnAbout.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.mnAbout.Size = New System.Drawing.Size(258, 22)
        Me.mnAbout.Text = "정보(&B)"
        '
        'mnItems
        '
        Me.mnItems.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnBefore, Me.mnNext})
        Me.mnItems.ForeColor = System.Drawing.Color.Black
        Me.mnItems.Name = "mnItems"
        Me.mnItems.Size = New System.Drawing.Size(64, 19)
        Me.mnItems.Text = "항목(&I)"
        '
        'mnBefore
        '
        Me.mnBefore.Name = "mnBefore"
        Me.mnBefore.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Left), System.Windows.Forms.Keys)
        Me.mnBefore.Size = New System.Drawing.Size(229, 22)
        Me.mnBefore.Text = "이전 항목(&P)"
        Me.mnBefore.ToolTipText = "현재 편집하고 있는 항목의 이전 항목을 봅니다."
        '
        'mnNext
        '
        Me.mnNext.Name = "mnNext"
        Me.mnNext.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Right), System.Windows.Forms.Keys)
        Me.mnNext.Size = New System.Drawing.Size(229, 22)
        Me.mnNext.Text = "다음 항목(&N)"
        Me.mnNext.ToolTipText = "현재 편집하고 있는 항목의 다음 항목을 봅니다."
        '
        'mnSetDropDown
        '
        Me.mnSetDropDown.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnSndShow, Me.mnRndShow, Me.mnNotify2, Me.Sep4, Me.mnSet})
        Me.mnSetDropDown.ForeColor = System.Drawing.Color.Black
        Me.mnSetDropDown.Name = "mnSetDropDown"
        Me.mnSetDropDown.Size = New System.Drawing.Size(69, 19)
        Me.mnSetDropDown.Text = "설정(&T)"
        '
        'mnSndShow
        '
        Me.mnSndShow.CheckOnClick = True
        Me.mnSndShow.Name = "mnSndShow"
        Me.mnSndShow.Size = New System.Drawing.Size(211, 22)
        Me.mnSndShow.Text = "효과음(&S)"
        Me.mnSndShow.ToolTipText = "항목을 표시할 때마다 효과음을 냅니다."
        '
        'mnRndShow
        '
        Me.mnRndShow.CheckOnClick = True
        Me.mnRndShow.Name = "mnRndShow"
        Me.mnRndShow.Size = New System.Drawing.Size(211, 22)
        Me.mnRndShow.Text = "표시 순서 무작위(&R)"
        Me.mnRndShow.ToolTipText = "'표시 예정'란에 있는 항목과 무관하게 아무 항목이나 표시합니다." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "결과적으로 표시하는 항목 순서가 무작위가 됩니다."
        '
        'mnNotify2
        '
        Me.mnNotify2.CheckOnClick = True
        Me.mnNotify2.Name = "mnNotify2"
        Me.mnNotify2.Size = New System.Drawing.Size(211, 22)
        Me.mnNotify2.Text = "다른 작업용 표시(&2)"
        Me.mnNotify2.ToolTipText = "항목을 표시할 때 오른쪽 하단에 표시합니다." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "항목 표시시 표시 창에 초점이 가지 않아" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "다른 작업을 하면서 사용하기에 좋습니다."
        '
        'Sep4
        '
        Me.Sep4.Name = "Sep4"
        Me.Sep4.Size = New System.Drawing.Size(208, 6)
        '
        'mnSet
        '
        Me.mnSet.Name = "mnSet"
        Me.mnSet.Size = New System.Drawing.Size(211, 22)
        Me.mnSet.Text = "환경 설정(&O)"
        Me.mnSet.ToolTipText = "사용자가 원하는 방식으로 프로그램이 작동하도록 " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "프로그램의 동작을 사용자 정의합니다."
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.RTB)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 107)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(632, 194)
        Me.Panel2.TabIndex = 39
        '
        'tAsv
        '
        Me.tAsv.Interval = 1000
        '
        'tOpen
        '
        Me.tOpen.Interval = 1
        '
        'tDrop
        '
        Me.tDrop.Interval = 1
        '
        'tRangeMove
        '
        '
        'tItemsMove
        '
        '
        'frmMain
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(632, 371)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Gulim", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(2, 4, 2, 4)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "구사 반복 알림"
        Me.PopMenu.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        CType(Me.picItemsL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRangeR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picItemsR, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlItems.ResumeLayout(False)
        Me.pnlRange.ResumeLayout(False)
        Me.pnlRange.PerformLayout()
        CType(Me.udFontSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.udInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picRangeL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PopMenu As ContextMenuStrip
    Friend WithEvents MnCopy As ToolStripMenuItem
    Friend WithEvents MnPut As ToolStripMenuItem
    Friend WithEvents MnCut As ToolStripMenuItem
    Friend WithEvents tShow As Timer
    Friend WithEvents cmdNotify As Button
    Friend WithEvents dlgSave As SaveFileDialog
    Friend WithEvents dlgOpen As OpenFileDialog
    Friend WithEvents RTB As RichTextBox
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents sep1 As ToolStripSeparator
    Friend WithEvents mnUndo As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblFontSize As Label
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents tryNotifyIndex As ToolStripStatusLabel
    Friend WithEvents trySecond As ToolStripStatusLabel
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents tAsv As System.Windows.Forms.Timer
    Friend WithEvents cmdPlay As CheckBox
    Friend WithEvents cmdNext As System.Windows.Forms.Button
    Friend WithEvents cmdBefore As System.Windows.Forms.Button
    Friend WithEvents trySave As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents mnWork As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnNWindow As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnOpen As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnSave As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnSaveAs As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnClose As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Sep3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnAbout As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnSetDropDown As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnItems As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnBefore As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnNext As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnSndShow As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnRndShow As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnNotify2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Sep4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnSet As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents tOpen As System.Windows.Forms.Timer
    Friend WithEvents tDrop As System.Windows.Forms.Timer
    Friend WithEvents mnExport As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents trySound As ToolStripStatusLabel
    Friend WithEvents udInterval As NumericUpDown
    Friend WithEvents Range As ComboBox
    Friend WithEvents Range2 As ComboBox
    Friend WithEvents pnlItems As Panel
    Friend WithEvents pnlRange As Panel
    Friend WithEvents picItemsL As PictureBox
    Friend WithEvents picItemsR As PictureBox
    Friend WithEvents picRangeL As PictureBox
    Friend WithEvents picRangeR As PictureBox
    Friend WithEvents lblInterval As Label
    Friend WithEvents lblRangeTo As Label
    Friend WithEvents lblRange As Label
    Friend WithEvents udFontSize As NumericUpDown
    Friend WithEvents tRangeMove As Timer
    Friend WithEvents tItemsMove As Timer
    Friend WithEvents pnlItemList As Panel
    Friend WithEvents ProgressBar1 As ToolStripProgressBar
    Friend WithEvents lblPGBStatus As ToolStripStatusLabel
End Class
