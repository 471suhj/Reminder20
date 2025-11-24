Public Class clsHelp

    Public Sub FormatUnsupported(ByVal Sender As Object, ByVal hlpevent As System.Windows.Forms.HelpEventArgs)
        Dim HlpFrm As New frmHelp
        HlpFrm.Show()

    End Sub
End Class
