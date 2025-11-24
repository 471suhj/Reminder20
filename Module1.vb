Module Module1
   Public ItemShowNum As Integer ' 표시할 항목 표시
   Public TxtDat(14) As String ' 입력된 내용을 표시
   Public Changed As Byte ' 내용이 변경되었는지 표시
   Public SavePlace As String ' 저장할 장소

   Public NotifySize, NotifySize2 As Size ' FrmNotify 크기
   Public NotifyLocation As Point ' FrmNotify 위치
   Public DecSecond As Long ' 0.1초가 반복된 수를 표시
   Public TopT As Byte = 1 ' 알림창이 항상 위에 있을지 표시
   Public FileSerialNum As Integer ' 자동저장용 파일 일련번호
   Public Const FFverMajor As Byte = 0 ' 파일 형식 버전
   Public Const FFverMinor As Byte = 2 ' 파일 형식 버전
   Public LastVisitedDir As String ' 마지막으로 방문한 디렉토리 설정(열기/저장에 기본값으로 활용)
   Public LastExportDir As String ' 마지막으로 파일로 내보내기 한 디렉토리 설정
   ' Public FormNum As Integer = 1 ' Form1 의 개수 표시

   Public SoundLocation As String ' 외부 효과음 위치. 내장 설정돼있어도 저장됨.
   Public SoundSource As Byte ' 0은 내장 효과음, 1은 외부 효과음
   Public AutoSaveInterval As Integer ' -1은 미사용, 0은 실제 파일, 1이상은 임시저장
   Public VisualStyle As Byte ' 시각 효과
   Public PlayStartupSound As Byte ' 시작음 재생 여부

   'Public SetDlgOpen As Byte = 0 ' 환경설정 창이 열려있는지 표시

   Public Sub Load()
      Try
         Dim SettingPlace As String = "RN" & My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor
         If GetSetting(SettingPlace, "Sound", "D", 1) = 1 Then
            frmMain.mnSndShow.Checked = True
            frmMain.trySound.Image = My.Resources.sound
         Else
            frmMain.mnSndShow.Checked = False
            frmMain.trySound.Image = My.Resources.blank
         End If
         If GetSetting(SettingPlace, "RnDm", "D", 0) = 1 Then
            frmMain.mnRndShow.Checked = True
         Else
            frmMain.mnRndShow.Checked = False
         End If
         If GetSetting(SettingPlace, "NotifyWin", "D", 1) = 1 Then
            frmMain.mnNotify2.Checked = False
         Else
            frmMain.mnNotify2.Checked = True
         End If
         AutoSaveInterval = GetSetting(SettingPlace, "AutoSaveInterval", "D", 5)
         If AutoSaveInterval >= 1 Then
            frmMain.tAsv.Enabled = True
         ElseIf AutoSaveInterval = -1 Then
            frmMain.tAsv.Enabled = False
         Else
            frmMain.tAsv.Enabled = False
            MsgBox("현재 이 자동저장 기능은 지원되지 않습니다.", , My.Application.Info.Title)
         End If
         Dim TmpA, TmpB As Long
         TmpA = GetSetting(SettingPlace, "Size", "N_W", 370)
         TmpB = GetSetting(SettingPlace, "Size", "N_H", 380)
         NotifySize = New Size(TmpA, TmpB)
         TmpA = GetSetting(SettingPlace, "Loc", "N_X", (My.Computer.Screen.WorkingArea.Width - NotifySize.Width) / 2)
         TmpB = GetSetting(SettingPlace, "Loc", "N_Y", (My.Computer.Screen.WorkingArea.Height - NotifySize.Height) / 2)
         NotifyLocation = New Point(TmpA, TmpB)
         TmpA = GetSetting(SettingPlace, "Size", "N2_W", 280)
         TmpB = GetSetting(SettingPlace, "Size", "N2_H", 159)
         NotifySize2 = New Point(TmpA, TmpB)
         SoundLocation = GetSetting(SettingPlace, "Sound", "Loc", SoundLocation)
         SoundSource = GetSetting(SettingPlace, "Sound", "Source", 0)
         LastVisitedDir = GetSetting(SettingPlace, "LastDir", "D", Microsoft.VisualBasic.FileIO.SpecialDirectories.Desktop)
         LastExportDir = GetSetting(SettingPlace, "LastDir", "Exp", Microsoft.VisualBasic.FileIO.SpecialDirectories.Desktop)
         VisualStyle = GetSetting(SettingPlace, "VisualStyle", "D", 2)
         PlayStartupSound = GetSetting(SettingPlace, "Startup", "Sound", 0)
      Catch
         MsgBox("기본 설정을 읽는 것에 실패했습니다.", vbCritical, My.Application.Info.Title)
        End Try
    End Sub

    Public Sub SaveSettings()
      Try
         Dim SettingPlace As String = "RN" & My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor
         If frmMain.mnSndShow.Checked = True Then
            SaveSetting(SettingPlace, "Sound", "D", 1)
         Else
            SaveSetting(SettingPlace, "Sound", "D", 0)
         End If
         SaveSetting(SettingPlace, "Sound", "Loc", SoundLocation)
         SaveSetting(SettingPlace, "Sound", "Source", SoundSource)
         If frmMain.mnRndShow.Checked = False Then
            SaveSetting(SettingPlace, "RnDm", "D", 0)
         Else
            SaveSetting(SettingPlace, "RnDm", "D", 1)
         End If
         If frmMain.mnNotify2.Checked = True Then
            SaveSetting(SettingPlace, "NotifyWin", "D", 2)
         Else
            SaveSetting(SettingPlace, "NotifyWin", "D", 1)
         End If
         SaveSetting(SettingPlace, "Size", "N_W", NotifySize.Width)
         SaveSetting(SettingPlace, "Size", "N_H", NotifySize.Height)
         SaveSetting(SettingPlace, "Loc", "N_X", NotifyLocation.X)
         SaveSetting(SettingPlace, "Loc", "N_Y", NotifyLocation.Y)
         SaveSetting(SettingPlace, "AutoSaveInterval", "D", AutoSaveInterval)
         SaveSetting(SettingPlace, "Size", "N2_W", NotifySize2.Width)
         SaveSetting(SettingPlace, "Size", "N2_H", NotifySize2.Height)
         SaveSetting(SettingPlace, "VisualStyle", "D", VisualStyle)
         SaveSetting(SettingPlace, "Startup", "Sound", PlayStartupSound)
         SaveSetting(SettingPlace, "LastDir", "D", LastVisitedDir)
         SaveSetting(SettingPlace, "LastDir", "Exp", LastExportDir)
      Catch
         MsgBox("설정 저장에 실패하였습니다.", vbCritical, My.Application.Info.Title)
      End Try
   End Sub

End Module
