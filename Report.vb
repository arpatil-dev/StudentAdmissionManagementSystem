Imports MySql.Data.MySqlClient
Imports System.IO
Public Class Report
    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim ds As DataSet
    Dim tables As DataTableCollection
    Dim Dta As New MySqlDataAdapter

    Dim runQuery As String
    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "addmissioninfo"
    Dim id As Integer
    Dim rpt As New CrystalReport2

    Dim searchQuery As String
    Dim i As Integer
    Dim j As Integer
    Dim k As Integer
    Dim combined As Double



    Private Sub search()

        i = 0
        j = 0
        k = 0
        If ComboBox1.SelectedItem = "Total_Admissions" Then
            sqlcon.Open()
            sqlcmd.Connection = sqlcon
            sqlcmd.CommandText = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Clear()


            While sqlrd.Read
                i = i + 1
            End While
            sqldt.Load(sqlrd)
            DataGridView1.DataSource = sqldt
        End If

        If ComboBox1.SelectedItem = "Total_Admissions" Then
            sqlcmd.Connection = sqlcon
            sqlcmd.CommandText = "SELECT * FROM addmissioninfo.studentinfo WHERE Combined_Admission1 ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Clear()

            While sqlrd.Read
                j = j + 1
            End While
            sqldt.Load(sqlrd)

            DataGridView1.DataSource = sqldt
        End If
        If ComboBox1.SelectedItem = "Total_Admissions" Then
            sqlcmd.Connection = sqlcon
            sqlcmd.CommandText = "SELECT * FROM addmissioninfo.studentinfo WHERE Combined_Admission2 ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader

            sqldt.Clear()

            While sqlrd.Read
                k = k + 1
            End While
            sqldt.Load(sqlrd)
            DataGridView1.DataSource = sqldt
            combined = (k + j) / 2
            combined = combined + i
            MsgBox("Total Number of Admissions For " + ComboBox7.SelectedItem + " Is " & combined)
        End If
        If ComboBox1.SelectedItem = "Total_Admissions" Then
            sqldt.Clear()

            sqlcmd.Connection = sqlcon
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.CommandText = searchQuery
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Load(sqlrd)
            DataGridView1.DataSource = sqldt

            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Combined_Admission1 ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.CommandText = searchQuery
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Load(sqlrd)
            DataGridView1.DataSource = sqldt

            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Combined_Admission2 ='" + ComboBox7.SelectedItem + "'"
            sqlcmd.CommandText = searchQuery
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Load(sqlrd)
            DataGridView1.DataSource = sqldt
            sqlrd.Close()
            sqlcon.Close()

            Button1.Visible = False
        Else

            sqlcon.Open()
            sqldt.Clear()
            sqlcmd.CommandText = searchQuery
            sqlcmd.ExecuteNonQuery()
            sqlrd = sqlcmd.ExecuteReader
            sqldt.Load(sqlrd)

            sqlrd.Close()
            sqlcon.Close()
            DataGridView1.DataSource = sqldt


        End If
    End Sub









    Private Sub getAllSearchComboFilled()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.cast"
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Cast")
            If check = "" Then

            Else
                ComboBox6.Items.Add(sqlrd.GetString("Cast"))
            End If

        End While

        sqlrd.Close()
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.category"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Category")
            If check = "" Then

            Else
                ComboBox5.Items.Add(sqlrd.GetString("Category"))
            End If

        End While
        sqlrd.Close()

        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.department"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Dept")
            If check = "" Then

            Else
                ComboBox8.Items.Add(sqlrd.GetString("Dept"))
            End If

        End While

        sqlrd.Close()
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.staff"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Staff_Name")
            If check = "" Then

            Else
                ComboBox7.Items.Add(sqlrd.GetString("Staff_Name"))
            End If

        End While
        sqlrd.Close()

        sqlcon.Close()

    End Sub


    Private Sub getData()
        sqldt.Clear()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.studentinfo"

        sqlrd = sqlcmd.ExecuteReader
        sqldt.Load(sqlrd)

        sqlrd.Close()
        sqlcon.Close()
        DataGridView1.DataSource = sqldt


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)




    End Sub

    Private Sub Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.ConnectionString = "server=" + server + ";" + "user id=" + username + ";" + "password=" + password + ";" + "database=" + database + ";" + "Convert Zero Datetime=True;"
        getAllSearchComboFilled()
        getData()
        Dim readfile As New StreamReader("taluka.txt")
        Do Until readfile.EndOfStream = True
            ComboBox11.Items.Add(readfile.ReadLine)
        Loop
        readfile.Close()
        Dim readfile1 As New StreamReader("state.txt")
        Do Until readfile1.EndOfStream = True
            ComboBox12.Items.Add(readfile1.ReadLine)
        Loop
        readfile1.Close()
        Dim readfile2 As New StreamReader("district.txt")
        Do Until readfile2.EndOfStream = True
            ComboBox10.Items.Add(readfile2.ReadLine)
        Loop
        readfile2.Close()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        id = Convert.ToInt16(DataGridView1.SelectedCells.Item(0).Value.ToString())


    End Sub

    Private Sub CrystalReportViewer1_Load(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs)

        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

        If ComboBox1.SelectedItem = "" Then
            MsgBox("Enter Search By")
        Else
            search()


            ComboBox1.ResetText()
            ComboBox2.ResetText()
            ComboBox3.ResetText()
            ComboBox4.ResetText()
            ComboBox5.ResetText()
            ComboBox6.ResetText()
            ComboBox7.ResetText()
            ComboBox8.ResetText()
            DateTimePicker1.ResetText()
            ComboBox10.ResetText()
            ComboBox11.ResetText()
            ComboBox12.ResetText()
            ComboBox2.Visible = False
            ComboBox3.Visible = False
            ComboBox4.Visible = False
            ComboBox5.Visible = False
            ComboBox6.Visible = False
            ComboBox7.Visible = False
            ComboBox8.Visible = False
            DateTimePicker1.Visible = False
            ComboBox10.Visible = False
            ComboBox11.Visible = False
            ComboBox12.Visible = False
            Button1.Visible = False
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        If id = 0 Then
            MsgBox("Please Select A Record Then Proceed")
        Else
            runQuery = "SELECT * FROM addmissioninfo.studentinfo Where Id  = '" & id & "'"

            ds = New DataSet
            tables = ds.Tables
            Dta = New MySqlDataAdapter(runQuery, sqlcon)
            Dta.Fill(ds, "studentinfo")


            rpt.SetDataSource(ds.Tables(0))
            ReportFromSearch.CrystalReportViewer1.ReportSource = rpt
            ReportFromSearch.Show()
        End If

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem = "" Then
            MsgBox("Please Select A Filter")
        Else

            ComboBox2.Visible = False
            ComboBox3.Visible = False
            ComboBox4.Visible = False
            ComboBox5.Visible = False
            ComboBox6.Visible = False
            ComboBox7.Visible = False
            ComboBox8.Visible = False
            DateTimePicker1.Visible = False
            ComboBox10.Visible = False
            ComboBox11.Visible = False
            ComboBox12.Visible = False



            If ComboBox1.SelectedItem = "Gender" Then
                ComboBox2.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

            ElseIf ComboBox1.SelectedItem = "Date" Then
                DateTimePicker1.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
            ElseIf ComboBox1.SelectedItem = "Cast" Then
                ComboBox6.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Category" Then
                ComboBox5.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
                ComboBox4.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
                ComboBox7.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
                ComboBox3.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
                ComboBox8.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "District" Then
                ComboBox10.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "State" Then
                ComboBox12.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Taluka" Then
                ComboBox11.Visible = True
                searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
            ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
                ComboBox7.Visible = True
            End If
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox12_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox12.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox11_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox11.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox10_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox10.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox9_SelectedIndexChanged(sender As Object, e As EventArgs)
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox8_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox8.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox7_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox7.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox6_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox6.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox5_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox5.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox4.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        ComboBox2.Visible = False
        ComboBox3.Visible = False
        ComboBox4.Visible = False
        ComboBox5.Visible = False
        ComboBox6.Visible = False
        ComboBox7.Visible = False
        ComboBox8.Visible = False
        DateTimePicker1.Visible = False
        ComboBox10.Visible = False
        ComboBox11.Visible = False
        ComboBox12.Visible = False

        Button1.Visible = True



        If ComboBox1.SelectedItem = "Gender" Then
            ComboBox2.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Gender ='" + ComboBox2.SelectedItem + "'"

        ElseIf ComboBox1.SelectedItem = "Date" Then
            DateTimePicker1.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Date ='" + DateTimePicker1.Text + "'"
        ElseIf ComboBox1.SelectedItem = "Cast" Then
            ComboBox6.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Cast ='" + ComboBox6.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Category" Then
            ComboBox5.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Category ='" + ComboBox5.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Eligible_For" Then
            ComboBox4.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Eligible_For ='" + ComboBox4.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "State" Then
            ComboBox12.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE State ='" + ComboBox12.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Reference_Name" Then
            ComboBox7.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Reference_Name ='" + ComboBox7.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Intrested_Year" Then
            ComboBox3.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Intrested_Year ='" + ComboBox3.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Branch_Op_1" Then
            ComboBox8.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='" + ComboBox8.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "District" Then
            ComboBox10.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE District ='" + ComboBox10.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Taluka" Then
            ComboBox11.Visible = True
            searchQuery = "SELECT * FROM addmissioninfo.studentinfo WHERE Taluka ='" + ComboBox11.SelectedItem + "'"
        ElseIf ComboBox1.SelectedItem = "Total_Admissions" Then
            ComboBox7.Visible = True

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "DELETE FROM addmissioninfo.studentinfo WHERE Id=" & id
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getData()

    End Sub
End Class