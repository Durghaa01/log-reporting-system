Imports System.Data.SqlClient

Public Class Form2
    Private Sub lgn_btn_Click(sender As Object, e As EventArgs) Handles lgn_btn.Click
        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim cmd As SqlCommand = New SqlCommand("SELECT * FROM Admin_Login1 WHERE Username=@username and Password=@password", con)


        cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = TextBox1.Text
        cmd.Parameters.Add("@password", SqlDbType.VarChar).Value = TextBox2.Text

        Dim ad As New SqlDataAdapter(cmd)
        Dim table As New DataTable()
        ad.Fill(table)

        If table.Rows.Count() = 1 Then
            MsgBox("Login Success", MsgBoxStyle.Information, "Information")
            Form3.Show()
            Me.Hide()
            TextBox1.Clear()
            TextBox2.Clear()



        ElseIf TextBox1.Text = "" And TextBox2.Text = "" Then
            MsgBox("Please enter both Username and Password!", MsgBoxStyle.Exclamation, "Error")

        ElseIf TextBox1.Text = "" Then
            MsgBox("Please enter Username!", MsgBoxStyle.Exclamation, "Error")
            TextBox1.Focus()

        ElseIf TextBox2.Text = "" Then
            MsgBox("Please enter Password!", MsgBoxStyle.Exclamation, "Error")
            TextBox2.Focus()

        Else
            MsgBox("Wrong Information!", MsgBoxStyle.Exclamation, "Error")
            TextBox2.Text = ""
            TextBox1.Text = ""
        End If


    End Sub

    Private Sub cancel_btn_Click(sender As Object, e As EventArgs) Handles cancel_btn.Click
        Form1.Show()
        Me.Hide()
        TextBox1.Clear()
        TextBox2.Clear()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If Not CheckBox1.Checked Then
            TextBox2.PasswordChar = "●"c
        Else
            TextBox2.PasswordChar = ControlChars.NullChar
        End If
    End Sub
End Class