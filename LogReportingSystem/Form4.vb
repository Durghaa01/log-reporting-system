Imports System.IO
Imports System.Data.SqlClient
Public Class Form4
    Shared random As New Random()


    Private Sub updpic_btn_Click(sender As Object, e As EventArgs) Handles updpic_btn.Click
        If OpenFileDialog1.ShowDialog <> Windows.Forms.DialogResult.Cancel Then
            PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
        End If


    End Sub

    Private Sub getID_btn_Click(sender As Object, e As EventArgs) Handles getID_btn.Click
        Dim i As Integer
        For i = 0 To 1
            TextBox3.Text = (Convert.ToString(random.Next(1000, 2000)))
        Next

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub reset_btn_Click(sender As Object, e As EventArgs) Handles reset_btn.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        DateTimePicker1.ResetText()
        PictureBox1.Image = Nothing

    End Sub

    Private Sub back_btn_Click(sender As Object, e As EventArgs) Handles back_btn.Click
        Form3.Show()
        Me.Hide()
        For Each txt As Control In Me.Controls

            If txt.GetType Is GetType(TextBox) Then

                txt.Text = Nothing
            End If
        Next
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        DateTimePicker1.ResetText()
        PictureBox1.Image = Nothing
    End Sub

    Private Sub logout_btn_Click(sender As Object, e As EventArgs) Handles logout_btn.Click
        Form1.Show()
        Me.Hide()
        For Each txt As Control In Me.Controls

            If txt.GetType Is GetType(TextBox) Then

                txt.Text = Nothing
            End If
        Next
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        DateTimePicker1.ResetText()
        PictureBox1.Image = Nothing
    End Sub

    Private Sub register_btn_Click(sender As Object, e As EventArgs) Handles register_btn.Click
        Dim name As String = TextBox1.Text()
        Dim ic As String = TextBox2.Text()
        Dim dob As String = DateTimePicker1.Value()
        Dim gender As String = String.Empty
        Dim religion As String = TextBox4.Text()
        Dim phone As String = TextBox6.Text()
        Dim address As String = TextBox7.Text()
        Dim staffid As String = TextBox3.Text()



        If RadioButton1.Checked Then
            gender = "Male"
        ElseIf RadioButton2.Checked Then
            gender = "Female"
        End If

        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or
            TextBox6.Text = "" Or TextBox7.Text = "" Or PictureBox1.Image Is Nothing Or
            Not RadioButton1.Checked And Not RadioButton2.Checked Or DateTimePicker1.Value > Date.Today Then

            MsgBox("Enter All Required Data!", MsgBoxStyle.Exclamation, "Error!")

        Else
            Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
            Dim cmd As SqlCommand = New SqlCommand("INSERT INTO Staff_Register(Name, IC, DOB, Gender, Religion, Phone, Address, StaffID, Picture) VALUES(@Name, @IC, @DOB, @Gender, @Religion, @Phone, @Address, @StaffID, @Picture)")
            Dim ms As New MemoryStream
            PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@Name", name)
            cmd.Parameters.AddWithValue("@IC", ic)
            cmd.Parameters.AddWithValue("DOB", dob)
            cmd.Parameters.AddWithValue("@Gender", gender)
            cmd.Parameters.AddWithValue("@Religion", religion)
            cmd.Parameters.AddWithValue("Phone", phone)
            cmd.Parameters.AddWithValue("Address", address)
            cmd.Parameters.AddWithValue("@StaffID", staffid)
            cmd.Parameters.AddWithValue("@Picture", ms.ToArray())



            con.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Data Registered Succesfully", "information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            con.Close()
            For Each txt As Control In Me.Controls

                If txt.GetType Is GetType(TextBox) Then

                    txt.Text = Nothing
                End If
            Next
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            DateTimePicker1.ResetText()
            PictureBox1.Image = Nothing
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim theQuery As String = "SELECT * FROM Staff_Register WHERE StaffID=@StaffID "
        Dim cmd1 As SqlCommand = New SqlCommand(theQuery, con)

        cmd1.Parameters.AddWithValue("@StaffID", TextBox3.Text)

        con.Open()



        Using reader As SqlDataReader = cmd1.ExecuteReader()
            If reader.HasRows = False Then
                MsgBox("Enter StaffID To Proceed!", MsgBoxStyle.Exclamation, "Error")

            ElseIf TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or
            TextBox6.Text = "" Or TextBox7.Text = "" Or PictureBox1.Image Is Nothing Or
            Not RadioButton1.Checked And Not RadioButton2.Checked Or DateTimePicker1.Value > Date.Today Then

                MsgBox("Enter All Required Data!", MsgBoxStyle.Exclamation, "Error!")



            Else

                Dim gender As String = String.Empty
                Dim dob As String = DateTimePicker1.Value()
                If RadioButton1.Checked Then
                    gender = "Male"
                ElseIf RadioButton2.Checked Then
                    gender = "Female"
                End If
                con.Close()




                Dim cmd As SqlCommand = New SqlCommand("UPDATE [Staff_Register]
        SET Name ='" & TextBox1.Text & "',IC= '" & TextBox2.Text & "',DOB =  '" & dob & "', Gender =  '" & gender & "',Religion =  '" & TextBox4.Text & "',Picture = @Picture, Phone =  '" & TextBox6.Text & "' ,Address ='" & TextBox7.Text & "' WHERE StaffID= '" + TextBox3.Text + "'", con)

                    Dim ms As New MemoryStream
                    PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
                    Dim Picture() As Byte
                    Picture = ms.ToArray()
                cmd.Parameters.AddWithValue("@Gender", gender)
                cmd.Parameters.AddWithValue("DOB", dob)
                    cmd.Parameters.AddWithValue("@Picture", SqlDbType.Image).Value = Picture

                    con.Open()
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Data Updated Succesfully", "information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                con.Close()
                For Each txt As Control In Me.Controls

                    If txt.GetType Is GetType(TextBox) Then

                        txt.Text = Nothing
                    End If
                Next
                RadioButton1.Checked = False
                RadioButton2.Checked = False
                DateTimePicker1.ResetText()
                PictureBox1.Image = Nothing

            End If


                con.Close()

        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim conne As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim cmd2 As SqlCommand = New SqlCommand("SELECT * FROM Staff_Register WHERE StaffID=@StaffID", conne)


        cmd2.Parameters.Add("@StaffID", SqlDbType.VarChar).Value = TextBox3.Text
        Dim ada As New SqlDataAdapter(cmd2)
        Dim table1 As New DataTable()
        ada.Fill(table1)

        If table1.Rows.Count() = 0 Then
            MsgBox("Not a Registered Staff", MsgBoxStyle.Exclamation, "Try Again")
            For Each txt As Control In Me.Controls

                If txt.GetType Is GetType(TextBox) Then

                    txt.Text = Nothing
                End If
            Next
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            DateTimePicker1.ResetText()
            PictureBox1.Image = Nothing




        Else

            Dim constr As String = "Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True "
            Using con As SqlConnection = New SqlConnection(constr)
                Using cmd As SqlCommand = New SqlCommand("SELECT Name, IC, DOB,  Religion, Phone, Address, Picture FROM Staff_Register WHERE StaffID=@StaffID")
                    cmd.Parameters.AddWithValue("@StaffID", TextBox3.Text)
                    cmd.CommandType = CommandType.Text
                    cmd.Connection = con
                    Dim ad As New SqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    ad.Fill(table)
                    con.Open()
                    Using sdr As SqlDataReader = cmd.ExecuteReader()
                        sdr.Read()
                        TextBox1.Text = sdr("Name").ToString()
                        TextBox2.Text = sdr("IC").ToString()

                        TextBox4.Text = sdr("Religion").ToString()
                        TextBox6.Text = sdr("Phone").ToString()
                        TextBox7.Text = sdr("Address").ToString()

                        Dim data As Byte() = DirectCast(sdr("Picture"), Byte())

                        Dim ms As New MemoryStream(data)

                        PictureBox1.Image = Image.FromStream(ms)

                        DateTimePicker1.Value = sdr(2)


                    End Using
                    con.Close()
                End Using
            End Using
            Dim conn As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
            conn.Open()
            Dim cmd1 As SqlCommand = New SqlCommand("SELECT Gender FROM Staff_Register WHERE StaffID=@StaffID ", conn)
            cmd1.Parameters.AddWithValue("@StaffID", TextBox3.Text)
            Dim myreader As SqlDataReader = cmd1.ExecuteReader
            If (myreader.Read()) Then
                Dim gender_v As String = myreader("Gender")

                If gender_v.Equals("MALE", StringComparison.CurrentCultureIgnoreCase) Then
                    RadioButton1.Checked = True
                    RadioButton2.Checked = False
                Else
                    RadioButton2.Checked = True
                    RadioButton1.Checked = False
                End If
            Else
            End If
            conn.Close()
        End If


    End Sub
End Class