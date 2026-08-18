Imports System.Data.SqlClient
Public Class Form8
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles cancel_btn.Click
        Form3.Show()
        Me.Hide()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
    End Sub

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub save_btn_Click(sender As Object, e As EventArgs) Handles save_btn.Click
        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim cmd As SqlCommand = New SqlCommand("SELECT * FROM Admin_Login1 WHERE Username=@username and Password=@password", con)

        cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = TextBox1.Text
        cmd.Parameters.Add("@password", SqlDbType.VarChar).Value = TextBox2.Text

        Dim ad As New SqlDataAdapter(cmd)
        Dim table As New DataTable()
        ad.Fill(table)


        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
            MsgBox("Please Enter All Required Fields", MsgBoxStyle.Exclamation, "Error")


        ElseIf TextBox3.Text <> TextBox4.Text Then
            MsgBox("Password not Match! Please Re-type", MsgBoxStyle.Critical, "Error")
            TextBox4.Text = ""
            TextBox3.Focus()

        ElseIf table.Rows.Count() = 1 Then
            Dim cmd1 As SqlCommand = New SqlCommand("UPDATE [Admin_Login1]
   SET Password = '" & TextBox3.Text & "' WHERE Username = '" + TextBox1.Text + "'", con)
            con.Open()
            cmd1.ExecuteNonQuery()
            MessageBox.Show("Password Updated Succesfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            con.Close()
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
        Else
            MsgBox("Wrong Information, Try Again", MsgBoxStyle.Exclamation, "Error")
        End If


    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If Not CheckBox1.Checked Then
            TextBox2.PasswordChar = "●"c
        Else
            TextBox2.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If Not CheckBox2.Checked Then
            TextBox3.PasswordChar = "●"c
        Else
            TextBox3.PasswordChar = ControlChars.NullChar
        End If
    End Sub
End Class