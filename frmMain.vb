Option Explicit On
Imports System.ComponentModel

Public Class frmMain
    ' FileOpen에서 초기화 작업 마무리하기!!!
    Public OptIdx As Byte ' 선택된 항목의 번호를 표시
    Dim AsvTime As Long ' 자동 저장 시간 표시
    Dim FormLoad As Byte ' 폼이 구성하고 있어서 사용자용 코드가 실행되면 안 되는지 표시
    Dim SMode As Byte ' 시작음 없이 시작하는지 표시
    ' 파일 설정 관련
    Public CoreFilename As String ' 핵심 파일명 표시
    Dim FileFormat As Byte ' 파일 형식 유형 0: v0.1, 1: v0.x(0.2포함 이후)
    Dim FileFormatOldNew As Byte ' 파일 형식의 Minor

    Public OptionArray() As Reminder20.Opt ' Opt의 배열

    Private Sub frmMain_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        AsvTime = 0
        DecSecond = 0
        ItemShowNum = 1
        OptIdx = 1
        FileFormat = 1
        FileFormatOldNew = FFverMinor
        SMode = 0
        trySound.Image = My.Resources.blank
        Call Module1.Load()
        Select Case VisualStyle
            Case 0
                Application.VisualStyleState = VisualStyles.VisualStyleState.ClientAndNonClientAreasEnabled
            Case 1
                Application.VisualStyleState = VisualStyles.VisualStyleState.NonClientAreaEnabled
            Case 2
                Application.VisualStyleState = VisualStyles.VisualStyleState.NoneEnabled
        End Select
        Me.Font = New Font(Me.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
        MenuStrip1.Font = Me.Font
        StatusStrip1.Font = Me.Font
        mdlMainUI.CreateToolBoxSeparator()
        FormLoad = 1 ' 폼 구성 시작
        Range.Text = 15
        Range2.Text = 1
        ReDim OptionArray(14)
        Dim i As Integer
        For i = 0 To 14
            TxtDat(i) = ""
            Dim TmpOpt As New Reminder20.Opt
            With TmpOpt
                .Height = 27
                .Width = 32
                .Location = New Point(32 * i, 4)
                .Text = i + 1
                .Parent = pnlItemList
                .Visible = True
                .Tag = i + 1
                .Appearance = Appearance.Button
                .FlatStyle = FlatStyle.Standard
                .TextAlign = ContentAlignment.MiddleCenter
                .Font = New Font(Me.Font.Name, Me.Font.Size, FontStyle.Underline)
                TmpOpt.BackColor = Color.FromArgb(192, 255, 192)
                TmpOpt.ForeColor = Color.Black
            End With
            OptionArray(i) = TmpOpt
        Next i
        OptionArray(0).Checked = True
        Changed = 0
        trySave.BackColor = Color.FromArgb(255, 128, 255, 128)
        RTB.LanguageOption = RichTextBoxLanguageOptions.UIFonts
        RTB.AutoWordSelection = True
        RTB.AutoWordSelection = False
        FormLoad = 0 ' 폼 구성 종료
        ' 파일 열기, 모드 설정 시작
        Dim OpenFile As Byte = 0
        Dim FileCompatibility As Byte = 0 ' 파일이 v0.1인지 표시
        i = 0
        Dim FileNameSet As String = ""
        Do While My.Application.CommandLineArgs.Count > i
            Select Case Microsoft.VisualBasic.Left(My.Application.CommandLineArgs(i), 1)
                Case Is = "-"
                    Select Case Microsoft.VisualBasic.Right(My.Application.CommandLineArgs(i),
                    My.Application.CommandLineArgs(i).Length - 1)
                        Case "s" ' silent
                            SMode = 1
                        Case "c" ' compatibility
                            If MsgBox("명령줄 인수에 -c를 입력하셨습니다. 이 기능을 사용하면" &
                                " 오류가 발생할 수 있습니다. 계속하시겠습니까?", vbYesNo, My.Application.Info.Title) =
                                vbYes Then FileCompatibility = 1
                    End Select
                Case Else
                    OpenFile = 1
                    If FileNameSet = "" Then
                        FileNameSet = My.Application.CommandLineArgs(i)
                    Else
                        FileNameSet &= "**|**" & My.Application.CommandLineArgs(i) '파일 주소 5문자로 나눔. split함.
                    End If
            End Select
            i += 1
        Loop
        Dim FileNames() As String = Split(FileNameSet, "**|**") 'tst
        SavePlace = ""
        CoreFilename = "제목없음.rmb"
        If OpenFile = 1 Then
            Call FileOpenRmb(FileNames, 1 - FileCompatibility)
        End If
        '파일 열기 완료
        mdlMainUI.ToolBoxOrganize()
        If PlayStartupSound = 1 And SMode = 0 Then My.Computer.Audio.Play(My.Resources.SUS1, AudioPlayMode.Background)
    End Sub

    Private Sub cmdPlay_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdPlay.Click
        If tShow.Enabled = True Then
            tShow.Enabled = False
            Me.Icon = My.Resources.aamwin4_ico
        ElseIf tShow.Enabled = False Then
            tShow.Enabled = True
            Me.Icon = My.Resources.aam4_ico
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles tShow.Tick
        If DecSecond >= Val(udInterval.Text) * 600 - 60 Then
            Call Notify()
        Else
            DecSecond += 60
        End If
        trySecond.Text = DecSecond \ 10
    End Sub

    Private Sub cmdNotify_Click(ByVal sender As Object, ByVal e As EventArgs) Handles cmdNotify.Click
        Call Notify()
    End Sub

    Private Sub MnOpen_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnOpen.Click
        dlgOpen.Reset()
        dlgOpen.Multiselect = True
        dlgOpen.Title = "기존 묶음 열기"
        dlgOpen.Filter = "구사 반복 알림(v0.2)(*.rmb)|*.rmb|구사 반복 알림(v0.1)(*.rmb)|*.rmb|모든 파일 (*.*)|*.*"
        dlgOpen.InitialDirectory = Module1.LastVisitedDir
        If (dlgOpen.ShowDialog() = DialogResult.OK) Then
            If dlgOpen.FilterIndex = 2 Then
                FileFormat = 0
            Else
                FileFormat = 1
            End If
            Module1.LastVisitedDir = Microsoft.VisualBasic.Left(dlgOpen.FileName, Len(dlgOpen.FileName) - Len(Split(dlgOpen.FileName, "\")(Split(dlgOpen.FileName, "\").GetLength(0) - 1)) - 1)
            Call FileOpenRmb(dlgOpen.FileNames, FileFormat)
        End If
    End Sub

    Private Sub MnSave2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnSaveAs.Click
        dlgSave.Reset()
        dlgSave.Filter = "구사 반복 알림(v0.2)(*.rmb)|*.rmb"
        dlgSave.Title = "새로 저장"
        dlgSave.InitialDirectory = Module1.LastVisitedDir
        dlgSave.ShowDialog()
        dlgSave.FileName = CoreFilename
    End Sub

    Private Sub dlgSave_FileOk(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles dlgSave.FileOk
        Call FileSaveRmb(dlgSave.FileName)
        Module1.LastVisitedDir = Microsoft.VisualBasic.Left(dlgSave.FileName, Len(dlgSave.FileName) - Len(Split(dlgSave.FileName, "\")(Split(dlgSave.FileName, "\").GetLength(0) - 1)) - 1)
    End Sub

    Private Sub RTB_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles RTB.DragDrop
        tDrop.Enabled = True
    End Sub

    Private Sub tDrop_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tDrop.Tick
        RTB.Text = RTB.Text
        RTB.Font = RTB.Font
        Input()
        tDrop.Enabled = False
    End Sub

    Private Sub RTB_DragOver(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs) Handles RTB.DragOver
        Input()
    End Sub

    Private Sub RTB_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles RTB.KeyDown
        If ((e.Control = False AndAlso e.Alt = False) Or (e.Control = True AndAlso (e.KeyCode = Keys.X Or e.KeyCode = Keys.V))) AndAlso
        e.KeyData <> Keys.Right AndAlso e.KeyData <> Keys.Left AndAlso e.KeyData <> Keys.Up AndAlso e.KeyData <> Keys.Down Then
            Changed = 1
            trySave.BackColor = Color.Red
        End If
    End Sub

    Private Sub MnCopy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles MnCopy.Click
        If Not RTB.SelectedText = "" Then
            Clipboard.SetText(RTB.SelectedText)
        End If
    End Sub

    Private Sub MnPut_Click(ByVal sender As Object, ByVal e As EventArgs) Handles MnPut.Click
        RTB.SelectedText = Clipboard.GetText()
        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub MnCut_Click(ByVal sender As Object, ByVal e As EventArgs) Handles MnCut.Click
        If Not RTB.SelectedText = "" Then
            Clipboard.SetText(RTB.SelectedText)
            RTB.SelectedText = ""
        End If
        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub tryNotifyIndex_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles tryNotifyIndex.DoubleClick
        frmRng.ShowDialog()
    End Sub

    Private Sub mnAbout_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnAbout.Click
        frmAbout.ShowDialog()
    End Sub

    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = App_Close()
        If e.Cancel = False Then End
    End Sub

    Private Sub mnUndo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnUndo.Click
        Try
            RTB.Undo()
        Catch
            MsgBox("실행취소가 불가합니다.", vbCritical, My.Application.Info.Title)
        End Try
    End Sub

    Private Sub MnSave1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnSave.Click
        If SavePlace = "" Then
            mnSaveAs.PerformClick()
            Exit Sub
        End If
        FileSaveRmb(SavePlace)
        RTB.Focus()
    End Sub

    Private Sub MnClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnClose.Click
        Dim Cancel As Boolean
        Cancel = App_Close()
        If Cancel = False Then
            Shell(System.Reflection.Assembly.GetExecutingAssembly().Location, AppWinStyle.NormalFocus)
            End
        End If
    End Sub

    Private Sub Range2_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Range2.SelectedIndexChanged
        If ItemShowNum < Val(Range2.Text) Then
            ItemShowNum = Val(Range2.Text)
            tryNotifyIndex.Text = "표시 예정: " & Range2.Text
        End If
        If FormLoad = 0 Then
            Dim TmpRngTxt As Integer = Val(Range.Text)
            Range.Items.Clear()
            Dim i As Integer
            For i = Int(Range2.Text) To 15
                Range.Items.Add(i)
            Next
            FormLoad = 1
            Range.Text = TmpRngTxt
            FormLoad = 0
            For i = 1 To 15
                If i >= Val(Range2.Text) AndAlso i <= Val(Range.Text) Then
                    OptionArray(i - 1).BackColor = Color.FromArgb(192, 255, 192)
                Else
                    OptionArray(i - 1).BackColor = Color.FromArgb(255, 192, 255)
                End If
                OptionArray(i - 1).ForeColor = Color.Black
            Next
        End If

        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub Range_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Range.SelectedIndexChanged
        If Val(Range.Text) < ItemShowNum Then
            ItemShowNum = Val(Range.Text)
            tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
        End If
        If FormLoad = 0 Then
            Dim TmpRngTxt As Integer = Val(Range2.Text)
            Range2.Items.Clear()
            Dim i As Integer
            For i = 1 To Int(Range.Text)
                Range2.Items.Add(i)
            Next
            FormLoad = 1
            Range2.Text = TmpRngTxt
            FormLoad = 0
            For i = 1 To 15
                If i >= Val(Range2.Text) AndAlso i <= Val(Range.Text) Then
                    OptionArray(i - 1).BackColor = Color.FromArgb(192, 255, 255)
                Else
                    OptionArray(i - 1).BackColor = Color.FromArgb(255, 192, 255)
                End If
                OptionArray(i - 1).ForeColor = Color.Black
            Next
        End If
        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub txtInterval_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles udInterval.TextChanged
        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub MnNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnNext.Click
        If OptIdx = 15 Then
            OptionArray(0).PerformClick()
        Else
            OptionArray(OptIdx).PerformClick()
        End If
    End Sub

    Private Sub MnBefore_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnBefore.Click
        If OptIdx = 1 Then
            OptionArray(14).PerformClick()
        Else
            OptionArray(OptIdx - 2).PerformClick()
        End If
    End Sub

    Private Sub MnNWindow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnNWindow.Click
        Shell(Chr(34) & System.Reflection.Assembly.GetExecutingAssembly().Location & Chr(34) & " -s", AppWinStyle.NormalFocus)
    End Sub

    Private Sub mnSet_Click(ByVal sender As Object, ByVal e As EventArgs) Handles mnSet.Click
        FrmSet.ShowDialog()
    End Sub

    Private Sub tAsv_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tAsv.Tick
        AsvTime += 1
        If AsvTime >= AutoSaveInterval * 60 Then
            AsvTime = 0
            Dim FocusedControl As System.Windows.Forms.Control = Me.ActiveControl
            Call Input()
            If Changed <> 0 Then
                ProgressBar1.Visible = True
                lblPGBStatus.Visible = True
                lblPGBStatus.Text = "자동저장중"
                Dim TmpDat(TxtDat.GetLength(0)) As String
                TmpDat = TxtDat ' 지속적 편집을 허용함
                ProgressBar1.Value = 0
                ProgressBar1.Visible = True
                ProgressBar1.Maximum = 15 + 1
                Dim MainString As String
                MainString = "AAMPGRMBFileVer=0.2"
                MainString &= "&MItemsCount=" & TmpDat.GetLength(0)
                MainString &= "&PInterval=" & Val(udInterval.Text)
                MainString &= "&PFontSize=" & Val(RTB.Font.Size)
                MainString &= "&PRemStart=" & Range2.Text
                MainString &= "&PRemEnd=" & Range.Text
                Dim i, j As Integer
                Dim SplitDat As String()
                Dim PartDat As String
                For i = 1 To TmpDat.GetLength(0)
                    SplitDat = TmpDat(i - 1).Split("&")
                    PartDat = ""
                    For j = 1 To SplitDat.GetLength(0)
                        If j <> 1 Then PartDat &= "&A"
                        PartDat &= SplitDat(j - 1)
                    Next j
                    MainString = MainString & "&N" & PartDat
                    ProgressBar1.Value = i
                Next
                ProgressBar1.Value = 16
                ProgressBar1.Visible = False
                lblPGBStatus.Visible = False
                Try
                    Dim AsvFileName As String = Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv" & "\PGRemAsv" & Microsoft.VisualBasic.Left(CoreFilename, Len(CoreFilename) - 4) & FileSerialNum & ".rmb"
                    My.Computer.FileSystem.CreateDirectory(Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv")
                    My.Computer.FileSystem.WriteAllText(AsvFileName, MainString, False)
                    trySave.BackColor = Color.Yellow
                Catch
                    MsgBox("자동저장을 할 수 없습니다.", vbCritical, My.Application.Info.Title)
                End Try
            End If
            FocusedControl.Focus()
        End If
    End Sub

    Private Sub mnRndShow_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnRndShow.Click
        Call SaveSettings()
    End Sub

    Private Sub mnSndShow_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles mnSndShow.Click
        Call SaveSettings()
        If mnSndShow.Checked = True Then
            trySound.Image = My.Resources.sound
        Else
            trySound.Image = My.Resources.blank
        End If
    End Sub

    Private Sub mnNotify2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnNotify2.Click
        Call SaveSettings()
    End Sub

    Private Sub cmdBefore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBefore.Click
        If OptIdx = 1 Then
            OptionArray(14).PerformClick()
        Else
            OptionArray(OptIdx - 2).PerformClick()
        End If
    End Sub

    Private Sub cmdNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNext.Click
        If OptIdx = 15 Then
            OptionArray(0).PerformClick()
        Else
            OptionArray(OptIdx).PerformClick()
        End If
    End Sub

    Private Sub Notify()
        DecSecond = 0
        Call Input()
        If mnRndShow.Checked = True Then
            Randomize()
            ItemShowNum = Int((Val(Range.Text) - Val(Range2.Text) + 1) * Rnd() + Val(Range2.Text))
        End If
        If mnNotify2.Checked = False Then
            frmNotify1.Text = CoreFilename
            frmNotify1.TextBox.Text = TxtDat(ItemShowNum - 1)
            frmNotify1.Label1.Text = "번호: " & ItemShowNum
            frmNotify1.Show()
        Else
            frmNotify2.RichTextBox1.Text = TxtDat(ItemShowNum - 1)
            frmNotify2.Label2.Text = ItemShowNum
            frmNotify2.Label1.Text = CoreFilename
            With frmNotify2
                .Size = NotifySize2
                If .Width > My.Computer.Screen.WorkingArea.Width Then .Width = My.Computer.Screen.WorkingArea.Width
                If .Height > My.Computer.Screen.WorkingArea.Height Then .Height = My.Computer.Screen.WorkingArea.Height
                .Location = New Point(My.Computer.Screen.WorkingArea.Width - .Width, My.Computer.Screen.WorkingArea.Height - .Height)
                .cmdMag.Left = .Width - 69 - 5 ' 10은 단추간 간격
                .cmdClose.Left = .cmdMag.Left + 28 + 5
            End With
            With frmNotify2.RichTextBox1
                .Width = frmNotify2.Width - 28
                .Height = frmNotify2.Height - 57
                .Font = Me.RTB.Font
            End With
            frmNotify2.Show()
        End If
        If mnSndShow.Checked = True Then
            If SoundSource = 1 Then
                Try
                    My.Computer.Audio.Play(Module1.SoundLocation, AudioPlayMode.Background)
                Catch
                    My.Computer.Audio.Play(My.Resources.SHOW1, AudioPlayMode.Background)
                End Try
            Else
                My.Computer.Audio.Play(My.Resources.SHOW1, AudioPlayMode.Background)
            End If
        End If
        If ItemShowNum >= Val(Range.Text) Then
            ItemShowNum = Val(Range2.Text)
        Else
            ItemShowNum += 1
        End If
        tryNotifyIndex.Text = "표시 예정: " & ItemShowNum
    End Sub

    Private Sub FileOpenRmb(ByVal FilePath As String(), ByVal FFormat As Byte)
        Dim FileCount As Integer = FilePath.GetLength(0) - 1
        '여러 개 열지 않는다하면 작업 안함.
        If (FileCount >= 1 AndAlso MsgBox("열려는 파일이 " & (FileCount + 1) & "개입니다. 계속하시겠습니까?", vbYesNo + vbQuestion, My.Application.Info.Title) = vbYes) Or FileCount <= 0 Then
            If SavePlace <> "" Or Changed = 1 Or FileCount >= 1 Then
                Dim i As Integer
                For i = 0 To FileCount
                    Dim ShellString As String = Chr(34) & System.Reflection.Assembly.GetExecutingAssembly().Location & Chr(34) & " -s " & Chr(34) & FilePath(i) & Chr(34)
                    If FFormat = 0 Then ShellString &= " -c"
                    Shell(ShellString, AppWinStyle.NormalFocus)
                Next i
                If FileCount > 0 AndAlso (SavePlace = "" AndAlso Changed = 0) Then End
                '아래: 여러 파일을 여는 것이 아닌 경우
            Else
                Try
                    FileSerialNum = Now.Hour & Now.Minute & Now.Second & Now.Millisecond
                    RTB.Enabled = False
                    lblPGBStatus.Visible = True
                    lblPGBStatus.Text = "여는중"
                    ProgressBar1.Value = 0
                    ProgressBar1.Visible = True ' 변경시 아래에 복구작업 필요해 변경필요
                    Select Case FFormat
                        Case 0
                            Dim TmpDat2 As String()
                            TmpDat2 = Split(My.Computer.FileSystem.ReadAllText(FilePath(0)), "¶")
                            ProgressBar1.Maximum = 16
                            ProgressBar1.Value = 1
                            Dim i As Integer
                            For i = 1 To 15
                                TxtDat(i - 1) = TmpDat2(i - 1)
                                If Trim(TxtDat(i - 1)) = "" Then
                                    OptionArray(i - 1).Font = New Font("Gulim", Me.Font.Size, FontStyle.Underline)
                                Else
                                    OptionArray(i - 1).Font = New Font("Gulim", Me.Font.Size, FontStyle.Regular)
                                End If
                                ProgressBar1.Value = i + 1
                            Next
                        Case 1 ' 버전 0.x(0.0, 0.1 제외), 그 이후 주요 버전(출시 시 구조 조정 필요)
                            Dim TmpDat As String()
                            TmpDat = Split(My.Computer.FileSystem.ReadAllText(FilePath(0)), "&")
                            Dim arrVersion As String() = Split(Split(TmpDat(0), "=")(1), ".")
                            If Val(arrVersion(0)) > FFverMajor Then
                                MsgBox("구조가 완전히 바뀐 상위 버전 파일 형식으로, 현재 버전에서 지원하지 않습니다.",
                                vbCritical, My.Application.Info.Title)
                                ProgressBar1.Visible = False
                                RTB.Enabled = True
                                lblPGBStatus.Visible = False
                                Exit Sub ' 위에서 언급한 복구 변경필요 부분
                            Else
                                FileFormatOldNew = Val(arrVersion(1))
                            End If
                            Dim ItemsCount As Integer = Val(Split(TmpDat(1), "=")(1))
                            If ItemsCount <> 15 Then
                                MsgBox("이 프로그램은 rmb 0.1, rmb 0.2만을 지원하며, 온라인 버전의 rmb 0.3과 같이 항목의 개수가 15개가 아닌 파일은 아직 지원하지 않습니다.",
                                vbCritical, My.Application.Info.Title)
                                ProgressBar1.Visible = False
                                RTB.Enabled = True
                                lblPGBStatus.Visible = False
                                Exit Sub
                            End If
                            ProgressBar1.Maximum = TmpDat.GetLength(0) - 2 + 2
                            ProgressBar1.Value = 1
                            Dim i As Integer
                            Dim j As Integer = 0 ' 입력하는 항목 번호. TxtDat(j)형식으로...
                            Dim FormatSupported As Byte = 1
                            For i = 2 To TmpDat.GetLength(0) - 1
                                Select Case Microsoft.VisualBasic.Left(TmpDat(i), 1)
                                    Case "P"
                                        Dim PropertyValue As String() = Split(TmpDat(i), "=")
                                        Select Case PropertyValue(0)
                                            Case "PInterval"
                                                udInterval.Text = PropertyValue(1)
                                            Case "PFontSize"
                                                If PropertyValue(1) > 201 Or PropertyValue(1) < 11 Then
                                                    udFontSize.Value = 21
                                                    RTB.Font = New Font(RTB.Font.Name, 21)
                                                Else
                                                    udFontSize.Value = Int(Val(PropertyValue(1)))
                                                    RTB.Font = New Font(RTB.Font.Name, Int(Val(PropertyValue(1))))
                                                End If
                                            Case "PRemStart"
                                                Range2.Text = Val(PropertyValue(1))
                                            Case "PRemEnd"
                                                Range.Text = Val(PropertyValue(1))
                                            Case Else
                                                FormatSupported = 0
                                        End Select
                                    Case "N"
                                        If j <= 14 Then
                                            TxtDat(j) = Microsoft.VisualBasic.Right(TmpDat(i), Len(TmpDat(i)) - 1)
                                            j += 1
                                        Else
                                            MsgBox("항목이 15개를 초과합니다", vbCritical, My.Application.Info.Title)
                                        End If
                                    Case "A"
                                        TxtDat(j - 1) &= "&"
                                        TxtDat(j - 1) &= Microsoft.VisualBasic.Right(TmpDat(i), Len(TmpDat(i)) - 1)
                                    Case Else
                                        FormatSupported = 0
                                End Select
                                ProgressBar1.Value += 1
                            Next (i)
                            For i = 1 To 15
                                If Trim(TxtDat(i - 1)) = "" Then
                                    OptionArray(i - 1).Font = New Font("Gulim", Me.Font.Size, FontStyle.Underline)
                                Else
                                    OptionArray(i - 1).Font = New Font("Gulim", Me.Font.Size, FontStyle.Regular)
                                End If
                            Next
                            ProgressBar1.Value += 1
                            If FormatSupported = 0 Then
                                Dim helpsub As New clsHelp
                                AddHandler Me.HelpRequested, AddressOf helpsub.FormatUnsupported
                                MsgBox("파일에 이 프로그램에서 읽을 수 없는 내용이 있습니다.", vbCritical + vbMsgBoxHelp, My.Application.Info.Title)
                                RemoveHandler Me.HelpRequested, AddressOf helpsub.FormatUnsupported
                            End If
                        Case Else
                            MsgBox("프로그램 오류: 파일 형식 설정이 잘못되었습니다.", vbCritical, My.Application.Info.Title)
                    End Select
                    FormLoad = 1
                    OptionArray(0).Checked = True
                    RTB.Text = TxtDat(0)
                    ProgressBar1.Visible = False
                    lblPGBStatus.Visible = False
                    RTB.Enabled = True
                    SavePlace = FilePath(0)
                    Dim FilePth As String
                    FilePth = My.Computer.FileSystem.GetParentPath(SavePlace)
                    CoreFilename = Mid(SavePlace, Len(FilePth) + 2)
                    Me.Text = "[" & CoreFilename & "] - ComphyCat Reminder"
                    mnSave.Enabled = True
                    Changed = 0
                    trySave.BackColor = Color.FromArgb(255, 128, 255, 128)
                    FormLoad = 0
                Catch
                    MsgBox("파일을 열 수 없었습니다.", vbCritical, My.Application.Info.Title)
                    Shell(System.Reflection.Assembly.GetExecutingAssembly().Location, AppWinStyle.NormalFocus)
                    End
                End Try
            End If
        End If
    End Sub

    Private Function FileSaveRmb(ByVal FilePath As String) As Integer
        ' 자동 저장은 별개로 진행됨...
        Call Input()
        Dim TmpDat(TxtDat.GetLength(0)) As String
        TmpDat = TxtDat ' 지속적 편집을 허용함
        Try
            ProgressBar1.Visible = True
            lblPGBStatus.Visible = True
            lblPGBStatus.Text = "저장하는 중"
            ProgressBar1.Value = 0
            ProgressBar1.Visible = True
            ProgressBar1.Maximum = 15 + 1
            Dim MainString As String
            MainString = "AAMPGRMBFileVer=0.2"
            MainString &= "&MItemsCount=" & TmpDat.GetLength(0)
            MainString &= "&PInterval=" & Val(udInterval.Text)
            MainString &= "&PFontSize=" & Val(RTB.Font.Size)
            MainString &= "&PRemStart=" & Range2.Text
            MainString &= "&PRemEnd=" & Range.Text
            Dim i, j As Integer
            Dim SplitDat As String()
            Dim PartDat As String
            For i = 1 To TmpDat.GetLength(0)
                SplitDat = TmpDat(i - 1).Split("&")
                PartDat = ""
                For j = 1 To SplitDat.GetLength(0)
                    If j <> 1 Then PartDat &= "&A"
                    PartDat &= SplitDat(j - 1)
                Next j
                MainString = MainString & "&N" & PartDat
                ProgressBar1.Value = i
            Next
            My.Computer.FileSystem.WriteAllText(FilePath, MainString, False)
            ProgressBar1.Value = 16
            Changed = 0
            trySave.BackColor = Color.FromArgb(255, 128, 255, 128)
            SavePlace = FilePath
            Dim FilePth As String
            FilePth = My.Computer.FileSystem.GetParentPath(SavePlace)
            CoreFilename = Mid(SavePlace, Len(FilePth) + 2)
            Me.Text = "[" & CoreFilename & "] - ComphyCat Reminder"
            ProgressBar1.Visible = False
            lblPGBStatus.Visible = False
            Return 0
        Catch
            MsgBox("파일 저장을 할 수 없었습니다.", vbCritical, My.Application.Info.Title)
            ProgressBar1.Visible = False
            lblPGBStatus.Visible = False
            Return 1
        End Try
    End Function

    Public Sub Input()
        If TxtDat(OptIdx - 1) <> RTB.Text Then
            Changed = 1
            trySave.BackColor = Color.Red
            TxtDat(OptIdx - 1) = RTB.Text
        End If
    End Sub

    ' Public Sub StraightupRTBFont()
    '   RTB.Font = New Font("굴림", 200 - FontSize.Value, FontStyle.Regular)
    'End Sub

    Private Function App_Close() As Boolean
        Call Input()
        Dim Cancel As Boolean = False
        If Changed = 1 Then
            Select Case MsgBox("내용을 저장하시겠습니까?", vbQuestion + vbYesNoCancel, My.Application.Info.Title)
                Case vbYes
                    If SavePlace = "" Then
                        dlgSave.Filter = "구사 반복 알림(v0.2)(*.rmb)|*.rmb"
                        dlgSave.ShowDialog()
                        dlgSave.FileName = CoreFilename
                        If MsgBox("이제 프로그램을 종료하시겠습니까?", vbQuestion + vbYesNo, My.Application.Info.Title) = vbNo Then Cancel = True
                    Else
                        If FileSaveRmb(SavePlace) = 1 Then Cancel = True
                    End If
                Case vbCancel
                    Cancel = True
            End Select
        End If
        Call SaveSettings()
        Dim AsvFileName As String = Microsoft.VisualBasic.FileIO.SpecialDirectories.CurrentUserApplicationData & "\Asv" & "\PGRemAsv" & Microsoft.VisualBasic.Left(CoreFilename, Len(CoreFilename) - 4) & FileSerialNum & ".rmb"
        'On Error Resume Next
        If Microsoft.VisualBasic.FileIO.FileSystem.FileExists(AsvFileName) = True Then
            Microsoft.VisualBasic.FileSystem.Kill(AsvFileName)
        End If
        Return Cancel
    End Function

    Public Sub OptChanged()
        If Trim(RTB.Text) = "" Then
            OptionArray(OptIdx - 1).Font = New Font(OptionArray(OptIdx - 1).Font.Name, OptionArray(OptIdx - 1).Font.Size, FontStyle.Underline)
        Else
            OptionArray(OptIdx - 1).Font = New Font(OptionArray(OptIdx - 1).Font.Name, OptionArray(OptIdx - 1).Font.Size, FontStyle.Regular)
        End If
    End Sub

    Private Sub Panel6_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Panel6.SizeChanged
        If mdlMainUI.lblToolSeparator IsNot Nothing Then
            mdlMainUI.lblToolSeparator.Width = Panel6.Width
        End If
    End Sub

    Private Sub frmMain_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        cmdPlay.Left = Me.Width - (578 - 336)
        cmdNotify.Left = Me.Width - (578 - 444)
        pnlItems.Width = Me.ClientSize.Width
        If Me.ClientSize.Width < pnlRange.Width Then ' 도구 상자가 끼어들어감.
            If pnlRange.Left >= 0 Then ' 좌측이 여유있을 때 또는 꼭 맞을 때
                picRangeL.Left = Me.ClientSize.Width - picRangeL.Width
                picRangeL.Visible = True
                picRangeL.BringToFront()
            ElseIf pnlRange.Left + pnlRange.Width < Me.ClientSize.Width Then ' 우측이 여유있을떼
                picRangeL.Visible = False
                pnlRange.Left = Me.ClientSize.Width - pnlRange.Width
            ElseIf pnlRange.Left + pnlRange.Width = Me.ClientSize.Width Then ' 우측이 맞을때
                picRangeL.Visible = False
            ElseIf pnlRange.Left + pnlRange.Width > Me.ClientSize.Width Then ' 우측이 부족할 때
                picRangeL.Left = Me.ClientSize.Width - picRangeL.Width
                picRangeL.Visible = True
                picRangeL.BringToFront()
            End If
        ElseIf ClientSize.Width >= pnlRange.Width Then
            pnlRange.Left = 0
            picRangeL.Visible = False
            picRangeR.Visible = False
        End If

        If Me.ClientSize.Width < pnlItemList.Width + cmdBefore.Width * 2 Then ' 도구 상자가 끼어들어감.
            If pnlItems.Left >= cmdBefore.Width * 2 Then ' 좌측이 여유있을 때 또는 꼭 맞을 때
                picItemsL.Left = Me.ClientSize.Width - picItemsL.Width
                picItemsL.Visible = True
                picItemsL.BringToFront()
            ElseIf pnlItemList.Left + pnlItemList.Width < Me.ClientSize.Width Then ' 우측이 여유있을떼
                picItemsL.Visible = False
                pnlItemList.Left = Me.ClientSize.Width - pnlItemList.Width
            ElseIf pnlItemList.Left + pnlItemList.Width = Me.ClientSize.Width Then ' 우측이 맞을때
                picItemsL.Visible = False
            ElseIf pnlItemList.Left + pnlItemList.Width > Me.ClientSize.Width Then ' 우측이 부족할 때
                picItemsL.Left = Me.ClientSize.Width - picRangeL.Width
                picItemsL.Visible = True
                picItemsL.BringToFront()
            End If
        ElseIf ClientSize.Width >= pnlItemList.Width + cmdBefore.Width * 2 Then
            pnlItemList.Left = cmdBefore.Width * 2
            picItemsL.Visible = False
            picItemsR.Visible = False
        End If

    End Sub

    Private Sub frmMain_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LostFocus
        Call Input()
        ' dragleave가 안돼서 만듦.
    End Sub

    Private Sub mnExport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnExport.Click
        Input()
        frmExport.ShowDialog()
    End Sub

    Private Sub trySound_DoubleClick(sender As Object, e As EventArgs) Handles trySound.DoubleClick
        If mnSndShow.Checked = False Then
            trySound.Image = My.Resources.sound
            mnSndShow.Checked = True
        Else
            trySound.Image = My.Resources.blank
            mnSndShow.Checked = False
        End If
    End Sub

    Private Sub udFontSize_ValueChanged(sender As Object, e As EventArgs) Handles udFontSize.ValueChanged
        RTB.Font = New Font(RTB.Font.Name, udFontSize.Value)
        Changed = 1
        trySave.BackColor = Color.Red
    End Sub

    Private Sub picRangeL_MouseEnter(sender As Object, e As EventArgs) Handles picRangeL.MouseEnter
        tRangeMove.Enabled = True
        tRangeMove.Tag = "Left"
    End Sub

    Private Sub picRangeL_MouseLeave(sender As Object, e As EventArgs) Handles picRangeL.MouseLeave
        tRangeMove.Enabled = False
    End Sub

    Private Sub tRangeMove_Tick(sender As Object, e As EventArgs) Handles tRangeMove.Tick
        If tRangeMove.Tag = "Left" Then
            pnlRange.Left -= 10
            picRangeR.Left = 0
            picRangeR.Visible = True
            picRangeR.BringToFront()
            If pnlRange.Width + pnlRange.Left <= Me.ClientSize.Width Then
                picRangeL.Visible = False
            End If
        Else
            pnlRange.Left += 10
            picRangeL.Left = Me.ClientSize.Width - picRangeL.Width
            picRangeL.Visible = True
            picRangeL.BringToFront()
            If pnlRange.Left >= 0 Then
                picRangeR.Visible = False
            End If
        End If
    End Sub

    Private Sub picRangeR_MouseEnter(sender As Object, e As EventArgs) Handles picRangeR.MouseEnter
        tRangeMove.Enabled = True
        tRangeMove.Tag = "Right"
    End Sub

    Private Sub picRangeR_MouseLeave(sender As Object, e As EventArgs) Handles picRangeR.MouseLeave
        tRangeMove.Enabled = False
    End Sub

    Private Sub picItemsL_MouseLeave(sender As Object, e As EventArgs) Handles picItemsL.MouseLeave
        tItemsMove.Enabled = False
    End Sub

    Private Sub picItemsL_MouseEnter(sender As Object, e As EventArgs) Handles picItemsL.MouseEnter
        cmdBefore.BringToFront()
        cmdNext.BringToFront()
        tItemsMove.Enabled = True
        tItemsMove.Tag = "Left"
    End Sub

    Private Sub tItemsMove_Tick(sender As Object, e As EventArgs) Handles tItemsMove.Tick
        If tItemsMove.Tag = "Left" Then
            pnlItemList.Left -= 10
            picItemsR.Left = cmdBefore.Width * 2
            picItemsR.Visible = True
            picItemsR.BringToFront()
            If pnlItemList.Width + pnlItemList.Left <= Me.ClientSize.Width Then
                picItemsL.Visible = False
            End If
        Else
            pnlItemList.Left += 10
            picItemsL.Left = Me.ClientSize.Width - picItemsL.Width
            picItemsL.Visible = True
            picItemsL.BringToFront()
            If pnlItemList.Left >= cmdBefore.Width * 2 Then
                picItemsR.Visible = False
            End If
        End If
    End Sub

    Private Sub picItemsR_MouseEnter(sender As Object, e As EventArgs) Handles picItemsR.MouseEnter
        tItemsMove.Enabled = True
        tItemsMove.Tag = "Right"
    End Sub

    Private Sub picItemsR_MouseLeave(sender As Object, e As EventArgs) Handles picItemsR.MouseLeave
        tItemsMove.Enabled = False
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs)

    End Sub
End Class