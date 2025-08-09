Imports MySql.Data.MySqlClient
Imports System.IO
Public Class AddmisionForm

    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim Dta As New MySqlDataAdapter

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "addmissioninfo"

    Dim eligiblefor As String
    Dim n1, n2, n3, n4, n5, n6 As Boolean
    Dim yearsel As String
    Dim comdemo As String
    Dim gen As String
    Dim var1 As String
    Dim var2 As String
    Dim var3 As String
    Dim i As Integer


    Private Sub getData()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.studentinfo"

        sqlrd = sqlcmd.ExecuteReader
        sqldt.Load(sqlrd)

        sqlrd.Close()
        sqlcon.Close()


    End Sub

    Private Sub insertData()

        If RadioButton1.Checked = True Then
            eligiblefor = "EBC"
        ElseIf RadioButton2.Checked = True Then
            eligiblefor = "Scholarship"
        ElseIf RadioButton3.Checked = True Then
            eligiblefor = "Minority"
        ElseIf RadioButton4.Checked = True Then
            eligiblefor = "Other"
        ElseIf RadioButton5.Checked = True Then
            eligiblefor = "None"
        Else
            MsgBox("Please Fill All Details Before Proceding")

        End If



        If RadioButton8.Checked = True Then
            yearsel = "First Year"
        Else
            yearsel = "Direct Second Year"
        End If

        If RadioButton10.Checked Then
            gen = "Male"
        Else
            gen = "Female"
        End If

        If ComboBox7.SelectedItem = "" Then
            var1 = ComboBox6.SelectedItem
            var2 = ""
            var3 = ""
        Else


            var1 = ""
            var2 = ComboBox6.SelectedItem
            var3 = ComboBox7.SelectedItem
        End If

        sqlcon.Open()
            sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "INSERT INTO addmissioninfo.studentinfo VALUES(" & i & ",'" + DateTimePicker1.Text + " ','" + TextBox1.Text + "','" + TextBox2.Text + "','" + gen + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + ComboBox8.Text + "','" + ComboBox9.Text + "','" + ComboBox10.Text + "','" + ComboBox1.SelectedItem + "','" + ComboBox5.SelectedItem + "','" + eligiblefor + "','" + TextBox9.Text + "','" + TextBox10.Text + "','" + TextBox11.Text + "','" + TextBox12.Text + "','" + TextBox13.Text + "','" + TextBox14.Text + "','" + TextBox15.Text + "','" + TextBox16.Text + "','" + yearsel + "','" + ComboBox2.SelectedItem + "','" + ComboBox3.SelectedItem + "','" + ComboBox4.SelectedItem + "','" + var1 + "','" + var2 + "','" + var3 + "','" + TextBox21.Text + "','" + TextBox6.Text + "')"
        sqlcmd.ExecuteNonQuery()


        MsgBox("Record Sucessfully Submitted")
        sqlcon.Close()

        clearAllTextBoxes()

    End Sub
    Private Sub getAllComboFilled()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.staff"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Staff_Name")

            ComboBox6.Items.Add(check)

        End While
        sqlrd.Close()


        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.cast"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Cast")

            ComboBox5.Items.Add(check)

        End While
        sqlrd.Close()
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.category"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Category")

            ComboBox1.Items.Add(check)

        End While
        sqlrd.Close()
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.department"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Dept")

            ComboBox2.Items.Add(check)


        End While

        sqlrd.Close()
        sqlcon.Close()

    End Sub
    Private Sub checkrowsfilled()


        validateNo()
        If n1 = False Then
            MsgBox("Please Enter A Valid Phone Number")
        ElseIf n2 = False Then
            MsgBox("Please Enter A Valid Phone Number")
        ElseIf n3 = False Then
            MsgBox("Please Enter A Valid Phone Number")
        ElseIf n4 = False Then
            MsgBox("Please Enter A Valid Phone Number")
        ElseIf n5 = False Then
            MsgBox("Please Enter A Valid Phone Number")
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Or TextBox7.Text = "" Or TextBox8.Text = "" Or TextBox9.Text = "" Or TextBox10.Text = "" Or TextBox16.Text = "" Or TextBox21.Text = "" Then
                MsgBox("Please Enter All The Fields")
            Else
                insertData()
            End If

        End If
    End Sub

    Private Sub clearAllTextBoxes()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        TextBox8.Clear()
        TextBox9.Clear()
        TextBox10.Clear()
        TextBox11.Clear()
        TextBox12.Clear()
        TextBox13.Clear()
        TextBox14.Clear()
        TextBox15.Clear()
        TextBox16.Clear()
        TextBox21.Clear()
        ComboBox8.ResetText()
        ComboBox9.ResetText()
        ComboBox10.ResetText()
        ComboBox1.ResetText()
        ComboBox5.ResetText()
        ComboBox2.ResetText()
        ComboBox3.ResetText()
        ComboBox4.ResetText()
        ComboBox6.ResetText()

        RadioButton1.Checked = False
        RadioButton10.Checked = False
        RadioButton5.Checked = False
        RadioButton8.Checked = False
        RadioButton9.Checked = False
        RadioButton10.Checked = False
        RadioButton11.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
        RadioButton4.Checked = False


    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox15_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub AddmisionForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.ConnectionString = "server=" + server + ";" + "user id=" + username + ";" + "password=" + password + ";" + "database=" + database + ";" + "Convert Zero Datetime=True;"
        getData()
        getAllComboFilled()

        Dim readfile As New StreamReader("taluka.txt")
        Do Until readfile.EndOfStream = True
            ComboBox10.Items.Add(readfile.ReadLine)
        Loop
        readfile.Close()
        Dim readfile1 As New StreamReader("state.txt")
        Do Until readfile1.EndOfStream = True
            ComboBox8.Items.Add(readfile1.ReadLine)
        Loop
        readfile1.Close()
        Dim readfile2 As New StreamReader("district.txt")
        Do Until readfile2.EndOfStream = True
            ComboBox9.Items.Add(readfile2.ReadLine)
        Loop
        readfile2.Close()


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)


    End Sub

    Private Sub TextBox19_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub GroupBox3_Enter(sender As Object, e As EventArgs) Handles GroupBox3.Enter

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        checkrowsfilled()
        Button3.Visible = True
        ComboBox7.Visible = False

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        clearAllTextBoxes()
    End Sub

    Private Sub Label30_Click(sender As Object, e As EventArgs) Handles Label30.Click

    End Sub

    Private Sub GroupBox5_Enter(sender As Object, e As EventArgs) Handles GroupBox5.Enter

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        ComboBox4.Items.Clear()
        ComboBox4.ResetText()

        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Dept From department WHERE Dept <>'" + ComboBox3.SelectedItem + "' AND Dept <> '" + ComboBox2.SelectedItem + "'"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Dept")

            ComboBox4.Items.Add(check)

        End While
        sqlrd.Close()
        sqlcon.Close()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub GroupBox4_Enter(sender As Object, e As EventArgs) Handles GroupBox4.Enter

    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox5_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox5.SelectedIndexChanged

    End Sub

    Private Sub Button3_Click_2(sender As Object, e As EventArgs) Handles Button3.Click

        If ComboBox6.SelectedItem = "" Then
            MsgBox("Select First Reference ")
        Else
            sqlcon.Open()
            sqlcmd.Connection = sqlcon
            sqlcmd.CommandText = "SELECT Staff_Name From staff WHERE Staff_Name <>'" + ComboBox6.SelectedItem + "'"
            sqlrd = sqlcmd.ExecuteReader
            While sqlrd.Read
                Dim check As String
                check = sqlrd.GetString("Staff_Name")

                ComboBox7.Items.Add(check)

            End While
            sqlrd.Close()
            sqlcon.Close()
            Button4.Visible = True
            ComboBox7.Visible = True
            Button3.Visible = False
            TextBox6.Visible = True
        End If


    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Button3.Visible = True
        ComboBox7.Visible = False
        Button4.Visible = False
        ComboBox7.Items.Clear()
        ComboBox7.ResetText()
        TextBox6.Visible = False
        TextBox6.ResetText()


    End Sub

    Private Sub ComboBox8_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox8.SelectedIndexChanged
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox2.Focus()
        End If
    End Sub

    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox5.Focus()
        End If
    End Sub

    Private Sub TextBox5_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox5.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox8.Focus()
        End If
    End Sub

    Private Sub ComboBox8_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox8.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox9.Focus()
        End If
    End Sub

    Private Sub ComboBox9_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox9.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox10.Focus()
        End If
    End Sub

    Private Sub ComboBox10_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox10.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox3.Focus()
        End If
    End Sub

    Private Sub TextBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox3.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox4.Focus()
        End If
    End Sub

    Private Sub TextBox7_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox7.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox8.Focus()
        End If
    End Sub

    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox4.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox7.Focus()
        End If
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged

    End Sub

    Private Sub TextBox8_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox8.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox1.Focus()
        End If
    End Sub

    Private Sub ComboBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox5.Focus()
        End If
    End Sub

    Private Sub ComboBox5_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox5.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox9.Focus()
        End If
    End Sub

    Private Sub TextBox9_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox9.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox10.Focus()
        End If
    End Sub

    Private Sub TextBox10_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox10.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox11.Focus()
        End If
    End Sub

    Private Sub TextBox11_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox11.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox12.Focus()
        End If
    End Sub

    Private Sub TextBox12_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox12.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox13.Focus()
        End If
    End Sub

    Private Sub TextBox13_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox13.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox14.Focus()
        End If
    End Sub

    Private Sub TextBox14_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox14.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox15.Focus()
        End If
    End Sub

    Private Sub TextBox15_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox15.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox16.Focus()
        End If
    End Sub

    Private Sub TextBox16_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox16.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox2.Focus()
        End If
    End Sub

    Private Sub ComboBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox2.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox3.Focus()
        End If
    End Sub

    Private Sub ComboBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox3.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox4.Focus()
        End If
    End Sub

    Private Sub ComboBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox4.KeyDown
        If e.KeyCode = Keys.Enter Then
            ComboBox6.Focus()
        End If
    End Sub

    Private Sub ComboBox6_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox6.KeyDown
        If e.KeyCode = Keys.Enter Then
            TextBox21.Focus()
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        ComboBox3.Items.Clear()
        ComboBox3.ResetText()
        ComboBox4.ResetText()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Dept From department WHERE Dept <>'" + ComboBox2.SelectedItem + "'"
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            Dim check As String
            check = sqlrd.GetString("Dept")

            ComboBox3.Items.Add(check)

        End While
        sqlrd.Close()
        sqlcon.Close()
    End Sub



    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub
    Private Sub validateNo()

        If (TextBox3.Text = "") Then

            TextBox3.Text = ""
        ElseIf IsNumeric(TextBox3.Text) = False Then

            TextBox3.Text = ""
        ElseIf Len(Trim(TextBox3.Text)) <> 10 Then

            TextBox3.Text = ""

        Else
            TextBox3.Enabled = True
            n1 = True
        End If



        If (TextBox4.Text = "") Then

            TextBox4.Text = ""
        ElseIf IsNumeric(TextBox4.Text) = False Then

            TextBox4.Text = ""
        ElseIf Len(Trim(TextBox4.Text)) <> 10 Then

            TextBox4.Text = ""

        Else
            TextBox4.Enabled = True
            n2 = True
        End If



        If (TextBox7.Text = "") Then

            TextBox7.Text = ""
        ElseIf IsNumeric(TextBox7.Text) = False Then

            TextBox7.Text = ""
        ElseIf Len(Trim(TextBox7.Text)) <> 10 Then

            TextBox7.Text = ""

        Else
            TextBox7.Enabled = True
            n3 = True
        End If



        If (TextBox8.Text = "") Then

            TextBox8.Text = ""
        ElseIf IsNumeric(TextBox8.Text) = False Then

            TextBox8.Text = ""
        ElseIf Len(Trim(TextBox8.Text)) <> 10 Then

            TextBox8.Text = ""

        Else
            TextBox8.Enabled = True
            n4 = True
        End If



        If (TextBox21.Text = "") Then

            TextBox21.Text = ""
        ElseIf IsNumeric(TextBox21.Text) = False Then

            TextBox21.Text = ""
        ElseIf Len(Trim(TextBox21.Text)) <> 10 Then

            TextBox21.Text = ""

        Else
            TextBox21.Enabled = True
            n5 = True
        End If



        If (TextBox6.Text = "") Then

            TextBox6.Text = ""
        ElseIf IsNumeric(TextBox6.Text) = False Then

            TextBox6.Text = ""
        ElseIf Len(Trim(TextBox6.Text)) <> 10 Then

            TextBox6.Text = ""

            Else
                TextBox6.Enabled = True
            n6 = True
        End If

    End Sub

    Private Sub TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox3.KeyPress


    End Sub
End Class