Imports System.Data.SqlClient

Public Class Form6
    Private Sub cancel_btn_Click(sender As Object, e As EventArgs) Handles cancel_btn.Click
        Form1.Show()
        Me.Hide()
        TextBox1.Text = ""

    End Sub

    Private Sub cnt_btn_Click(sender As Object, e As EventArgs) Handles cnt_btn.Click
        Dim MyInteger As Double = 60126940101
        MsgBox("Admin Contact No: " & MyInteger.ToString & vbCrLf & "Admin Email: bts@gmail.com", MsgBoxStyle.Information, "Contact Admin")
    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub login_btn_Click(sender As Object, e As EventArgs) Handles login_btn.Click
        checkPassword(TextBox1.Text)
        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim theQuery As String = "SELECT * FROM Staff_Register WHERE StaffID=@StaffID "
        Dim cmd1 As SqlCommand = New SqlCommand(theQuery, con)
        cmd1.Parameters.AddWithValue("@StaffID", TextBox1.Text)
        con.Open()

        Using reader As SqlDataReader = cmd1.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Login Success", MsgBoxStyle.Information, "Information")
                Form7.Show()
                Me.Hide()
                TextBox1.Text = ""
            ElseIf TextBox1.Text = "" Then
                MsgBox("Enter Your ID!", MsgBoxStyle.Exclamation, "Information")
            Else
                MsgBox("Not An Staff!", MsgBoxStyle.Exclamation, "Try Different ID!")
                TextBox1.Text = ""
            End If
        End Using
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        checkPassword(TextBox1.Text)
    End Sub

    Private Sub checkPassword(password As String)
        If Not password.Length <= 4 Then
            MsgBox("The password must not be more than 4 characters", MsgBoxStyle.Exclamation, "Information")
            TextBox1.Clear()
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If Not CheckBox1.Checked Then
            TextBox1.PasswordChar = "●"c
        Else
            TextBox1.PasswordChar = ControlChars.NullChar
        End If
    End Sub
End Class