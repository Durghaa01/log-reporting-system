Imports System.Data.SqlClient
Imports System.IO
Public Class Form7
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles reset_btn.Click
        TextBox1.Clear()
        TextBox3.Clear()
        ComboBox1.Text = "- SELECT LOCATION -"
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
        PictureBox1.Image = Nothing
        DateTimePicker1.ResetText()
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged

        ComboBox1.Visible = True
        Dim federal As String = String.Empty
        Dim cb1 As String = ComboBox1.Text

        If RadioButton1.Checked Then
            federal = "CENTRAL REGION"
            ComboBox1.Items.Add("Lahat Water Resevoir")
            ComboBox1.Items.Add("Taman Lahat Indah Pam House")
            ComboBox1.Items.Add("Kledang Permai Pam House")
            ComboBox1.Items.Add("Puncak Jelapang Maju Pam House")
            ComboBox1.Items.Add("Puncak Jelapang Maju Elevator Tank")
            ComboBox1.Items.Add("Meru Raya Resevoir")
            ComboBox1.Items.Add("Meru Raya Pam House")
            ComboBox1.Items.Add("Lang Valley Pam House")
            ComboBox1.Items.Add("7th Mile Tambun Water Resevoir")
            ComboBox1.Items.Add("Panorama Perdana Pam House")
            ComboBox1.Items.Add("Tasek Water Resevoir")
            ComboBox1.Items.Add("Tronoh Water Resevoir")
            ComboBox1.Items.Add("Beban Water Resevoir")
            ComboBox1.Items.Add("Kampar Water Resevoir")
            ComboBox1.Items.Add("Meru Perdana Pam House")
            ComboBox1.Items.Add("Jelapang Water Resevoir")
            ComboBox1.Items.Add("Taman Lahat Indah Water Resevoir")
        Else ComboBox1.Items.Clear()
        End If

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged

        ComboBox1.Visible = True
        Dim federal As String = String.Empty
        Dim cb1 As String = ComboBox1.Text

        If RadioButton2.Checked Then
            federal = "WESTERN REGION"
            ComboBox1.Items.Add("Loji Air Kampung Senawan, Kuala Kangsar")
            ComboBox1.Items.Add("Loji Air Kroh3, Pengkalan Hulu")
            ComboBox1.Items.Add("Loji Air Pulau Banding, Pengkalan Hulu")
        Else ComboBox1.Items.Clear()

        End If


    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged

        ComboBox1.Visible = True
        Dim federal As String = String.Empty
        Dim cb1 As String = ComboBox1.Text

        If RadioButton3.Checked Then
            federal = "SOUTHERN REGION"
            ComboBox1.Items.Add("Loji Air Sungai Klah, Felda")
            ComboBox1.Items.Add("Loji Air Bukit Timoh, Tapah")
            ComboBox1.Items.Add("Kolam Air Sungai Gading, Tanjung Malim")
        Else ComboBox1.Items.Clear()

        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim name As String = TextBox1.Text()
        Dim staffid As String = Label2.Text()
        Dim description As String = TextBox3.Text()
        Dim federal As String = String.Empty
        Dim cb1 As String = ComboBox1.Text
        Dim dat As String = DateTimePicker1.Value()



        If RadioButton1.Checked Then
            federal = "CENTRAL REGION"
        ElseIf RadioButton2.Checked Then
            federal = "WESTERN REGION"
        ElseIf RadioButton3.Checked Then
            federal = "SOUTHERN REGION"
        End If

        If TextBox1.Text = "" Or Label2.Text = "" Or TextBox3.Text = "" Or ComboBox1.Text = "- SELECT LOCATION -" Or
            PictureBox1.Image Is Nothing Or
            Not RadioButton1.Checked And Not RadioButton2.Checked AndAlso Not RadioButton3.Checked Or DateTimePicker1.Value > Date.Now Then

            MsgBox("Enter All Required Data!", MsgBoxStyle.Exclamation, "Error!")

        Else



            Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
            Dim cmd As SqlCommand = New SqlCommand("INSERT INTO Log_Report(FederalTerritory, Location, Name, StaffID, Picture, Description, Date) VALUES(@FederalTerritory, @Location, @Name, @StaffID, @Picture, @Description, @Date)")
            Dim ms As New MemoryStream
            PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
            cmd.Connection = con
            cmd.Parameters.AddWithValue("@FederalTerritory", federal)
            cmd.Parameters.AddWithValue("@Location", cb1)
            cmd.Parameters.AddWithValue("@Name", name)
            cmd.Parameters.AddWithValue("@StaffID", staffid)
            cmd.Parameters.AddWithValue("@Picture", ms.ToArray())
            cmd.Parameters.AddWithValue("@Description", description)
            cmd.Parameters.AddWithValue("Date", dat)

            con.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Report Logged Succesfully", "information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            con.Close()
            For Each txt As Control In Me.Controls

                If txt.GetType Is GetType(TextBox) Then

                    txt.Text = Nothing
                End If
            Next

            RadioButton1.Checked = False
            RadioButton2.Checked = False
            RadioButton3.Checked = False
            ComboBox1.Text = "- SELECT LOCATION -"
            PictureBox1.Image = Nothing
            DateTimePicker1.ResetText()
        End If


    End Sub

    Private Sub img_btn_Click(sender As Object, e As EventArgs) Handles choose_btn.Click
        If OpenFileDialog1.ShowDialog <> Windows.Forms.DialogResult.Cancel Then
            PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
        End If
    End Sub

    Private Sub back_btn_Click(sender As Object, e As EventArgs) Handles back_btn.Click
        Form6.Show()
        Me.Hide()
        For Each txt As Control In Me.Controls

            If txt.GetType Is GetType(TextBox) Then

                txt.Text = Nothing
            End If
        Next

        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
        ComboBox1.Text = "- SELECT LOCATION -"
        PictureBox1.Image = Nothing
        DateTimePicker1.ResetText()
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
        RadioButton3.Checked = False
        ComboBox1.Text = "- SELECT LOCATION -"
        PictureBox1.Image = Nothing
        DateTimePicker1.ResetText()
    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Visible = True
        Me.Label2.Text = Form6.TextBox1.Text
        RadioButton2.Enabled = False
        RadioButton3.Enabled = False
    End Sub
End Class