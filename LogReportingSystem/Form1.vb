Public Class Form1
    Private Sub admin_btn_Click(sender As Object, e As EventArgs) Handles admin_btn.Click
        Form2.Show()
        Me.Hide()

    End Sub

    Private Sub staff_btn_Click(sender As Object, e As EventArgs) Handles staff_btn.Click
        Form6.Show()
        Me.Hide()

    End Sub

    Private Sub ext_btn_Click(sender As Object, e As EventArgs) Handles ext_btn.Click
        If MsgBox(“Are You Sure You Want To Quit?”, vbYesNo + vbQuestion, ”Exit”) = vbYes Then
            Me.Close()
        End If

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
