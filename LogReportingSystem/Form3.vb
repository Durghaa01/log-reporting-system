Public Class Form3
    Private Sub staffRegister_btn_Click(sender As Object, e As EventArgs) Handles staffRegister_btn.Click
        Form4.Show()
        Me.Hide()

    End Sub

    Private Sub viewReport_btn_Click(sender As Object, e As EventArgs) Handles viewReport_btn.Click
        Form5.Show()
        Me.Hide()

    End Sub

    Private Sub cancel_btn_Click(sender As Object, e As EventArgs) Handles cancel_btn.Click
        Form2.Show()
        Me.Hide()

    End Sub

    Private Sub resetPsw_btn_Click(sender As Object, e As EventArgs) Handles resetPsw_btn.Click
        If MsgBox("Are you sure to reset the password?", MsgBoxStyle.YesNo + MsgBoxStyle.Exclamation, "Warning") = MsgBoxResult.Yes Then
            Me.Close()
            Form8.Show()
        Else

        End If

    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form9.Show()
        Me.Hide()
    End Sub
End Class