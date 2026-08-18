
Imports System.Data.SqlClient


Public Class Form9


    Private Sub back_btn_Click(sender As Object, e As EventArgs) Handles back_btn.Click
        Form3.Show()
        Me.Hide()
        TextBox1.Text = ""
        DataGridView1.DataSource = Nothing

    End Sub

    Private Sub logout_btn_Click(sender As Object, e As EventArgs) Handles logout_btn.Click
        Form1.Show()
        Me.Hide()
        TextBox1.Text = ""
        DataGridView1.DataSource = Nothing

    End Sub

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim cmd As SqlCommand = New SqlCommand("SELECT * FROM Staff_Register WHERE StaffID=@StaffID ", con)


        cmd.Parameters.Add("@StaffID", SqlDbType.VarChar).Value = TextBox1.Text


        Dim ad As New SqlDataAdapter(cmd)
        Dim table As New DataTable()
        ad.Fill(table)
        If TextBox1.Text = "" Then
            MsgBox("No Information Entered!", MsgBoxStyle.Exclamation, "Error")
        ElseIf table.Rows.Count() = 0 Then
            MsgBox("No Such Data", MsgBoxStyle.Exclamation, "Error")
            TextBox1.Text = ""
        Else
            Dim con1 As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
            Dim cmd1 As SqlCommand = New SqlCommand("DELETE FROM [dbo].[Staff_Register]
      WHERE [StaffID]= '" + TextBox1.Text + "'", con1)
            con1.Open()
            cmd1.ExecuteNonQuery()
            MessageBox.Show("Data Deleted Succesfully", "information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            con.Close()

            DataGridView1.DataSource = Nothing
            TextBox1.Text = ""
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
        Dim cmd As SqlCommand = New SqlCommand("SELECT * FROM Staff_Register WHERE StaffID=@StaffID ", con)


        cmd.Parameters.Add("@StaffID", SqlDbType.VarChar).Value = TextBox1.Text


        Dim ad As New SqlDataAdapter(cmd)
        Dim table As New DataTable()
        ad.Fill(table)
        If TextBox1.Text = "" Then
            MsgBox("No Information Entered!", MsgBoxStyle.Exclamation, "Error")
        ElseIf table.Rows.Count() = 0 Then
            MsgBox("No Such Data", MsgBoxStyle.Exclamation, "Error")
            TextBox1.Text = ""
        Else
            Dim con1 As SqlConnection = New SqlConnection("Data Source =YOUR_SQL_SERVER; Initial Catalog= LogSystem; Integrated Security = True ")
            Dim cmd1 As SqlCommand = New SqlCommand("select * from Staff_Register where StaffID = @StaffID", con1)
            cmd1.Parameters.AddWithValue("@StaffID", TextBox1.Text)
            Dim data As New SqlDataAdapter
            data.SelectCommand = cmd1
            Dim system As New DataTable
            system.Clear()
            data.Fill(system)
            DataGridView1.DataSource = system
            DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        End If

    End Sub

    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting

        If (e.RowIndex < 0 Or e.ColumnIndex < 0) Then Return

        If DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).ValueType = GetType(Byte()) Then
            CType(DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex),
              DataGridViewImageCell).ImageLayout = DataGridViewImageCellLayout.Zoom
        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        PrintDocument1.Print()
    End Sub
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim bm As New Bitmap(Me.DataGridView1.Width, Me.DataGridView1.Height)
        DataGridView1.DrawToBitmap(bm, New Rectangle(0, 0, Me.DataGridView1.Width, Me.DataGridView1.Height))
        e.Graphics.DrawImage(bm, 0, 0)
    End Sub
End Class