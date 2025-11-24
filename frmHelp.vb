Public Class frmHelp

    Private Sub frmHelp_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
      Me.Font = New Font(frmMain.Font.Name, System.Drawing.SystemFonts.CaptionFont.Size)
      Dim IDX As String()
        Try
            IDX = Split(System.IO.File.ReadAllText(My.Application.Info.DirectoryPath & "\HelpFiles\index.cnp"), _
     Chr(13))
            Dim i As Integer
            Dim CurCategory As TreeNode
            CurCategory = trvIDX.Nodes.Add(Str(i), IDX(i), 1)
            For i = 1 To IDX.GetLength(0) - 1
                If Microsoft.VisualBasic.Right(Microsoft.VisualBasic.Left(IDX(i), 2), 1) = "=" Then
                    Try
                        CurCategory.Nodes.Add(IDX(i), IDX(i), 0, 0) ' 주의: 아래와달리 key를 제목으로 함. 중복시 오류가능
                    Catch
                        CurCategory.Nodes.Add(Str(i), IDX(i), 0, 0) ' 위의 주의 해결용
                    End Try
                Else
                    CurCategory = trvIDX.Nodes.Add(Str(i), IDX(i), 1, 1)
                End If
            Next
        Catch
            MsgBox("도움말 파일을 불러올 수 없었습니다.", vbCritical, My.Application.Info.Title)
        End Try
    End Sub
End Class