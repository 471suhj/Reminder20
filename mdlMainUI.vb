Module mdlMainUI

   Public lblToolSeparator As Label
   Public lblIntervalSeparator As Label
   Public lblFontSizeSeparator As Label

   Public Sub CreateToolBoxSeparator()
      Dim lblToolSep As New Label
      With lblToolSep
         .Parent = frmMain.Panel6
         .Location = New Point(0, 0)
         .Text = Nothing
         .BackColor = SystemColors.ActiveBorder
         .Visible = True
      End With
      lblToolSeparator = lblToolSep

      Dim lblIntervalSep As New Label
      With lblIntervalSep
         .Parent = frmMain.pnlRange
         .Location = New Point(0, 0)
         .Text = Nothing
         .BackColor = SystemColors.ActiveBorder
         .Visible = True
      End With
      lblIntervalSeparator = lblIntervalSep

      Dim lblFontSSep As New Label
      With lblFontSSep
         .Parent = frmMain.pnlRange
         .Location = New Point(0, 0)
         .Text = Nothing
         .BackColor = SystemColors.ActiveBorder
         .Visible = True
      End With
      lblFontSizeSeparator = lblFontSSep
   End Sub

   Public Sub ToolBoxOrganize()
      With frmMain
         '도구상자 1 구성
         ' 표시범위
         .lblRange.Location = New Point(0, 8)
         .Range2.Location = New Point(.lblRange.Width, 4)
         .lblRangeTo.Location = New Point(.Range2.Left + .Range2.Width, 8)
         .Range.Location = New Point(.lblRangeTo.Left + .lblRangeTo.Width, 4)

         ' 표시간격
         lblIntervalSeparator.Location = New Point(.Range.Left + .Range.Width + 2, 1)
         .lblInterval.Location = New Point(lblIntervalSeparator.Left + 1, 8)
         .udInterval.Location = New Point(.lblInterval.Left + .lblInterval.Width, 4)

         '글자크기
         lblFontSizeSeparator.Location = New Point(.udInterval.Left + .udInterval.Width + 4, 1)
         .lblFontSize.Location = New Point(lblFontSizeSeparator.Left + 1, 8)
         .udFontSize.Location = New Point(.lblFontSize.Left + .lblFontSize.Width, 4)

         ' 도구상자 크기설정, 분리기 크기설정
         .pnlRange.Size = New Size(.udFontSize.Left + .udFontSize.Width, .udInterval.Height + 8)
         lblToolSeparator.Location = New Point(0, .pnlRange.Height)
         lblToolSeparator.Size = New Size(.Panel6.Width, 1)
         lblIntervalSeparator.Size = New Size(1, .pnlRange.Height - 1)
         lblFontSizeSeparator.Size = New Size(1, .pnlRange.Height - 1)
         .picRangeL.Height = .pnlRange.Height
         .picRangeR.Height = .pnlRange.Height
         .picRangeL.Top = 0
         .picRangeR.Top = 0

         '항목 목록 관련 위치 지정
         .pnlItems.Top = .pnlRange.Height
         .pnlItems.Size = New Size(.cmdBefore.Width * (.OptionArray.GetLength(0) + 2), .cmdBefore.Height + 8)
         .pnlItemList.Parent = .pnlItems
         .pnlItemList.Height = .pnlItems.Height
         .pnlItemList.Width = .cmdBefore.Width * .OptionArray.GetLength(0)
         .pnlItemList.Top = 0
         .picItemsL.Top = .pnlRange.Height
         .picItemsR.Top = .pnlRange.Height
         .picItemsL.Height = .pnlItems.Height
         .picItemsR.Height = .pnlItems.Height
         lblToolSeparator.BringToFront()
         .Panel6.Height = .pnlItems.Top + .pnlItems.Height
      End With
   End Sub
End Module
