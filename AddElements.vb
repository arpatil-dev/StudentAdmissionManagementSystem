Imports MySql.Data.MySqlClient
Public Class AddElements

    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim Dta As New MySqlDataAdapter

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "addmissioninfo"
    Dim sqlquery As String
    Dim id As Integer
    Dim i As Integer





    Private Sub getDataFromDb()
        Dim sqldt1 As New DataTable
        Dim sqldt2 As New DataTable
        Dim sqldt3 As New DataTable
        Dim sqldt4 As New DataTable
        sqlquery = "SELECT Cast,Id FROM addmissioninfo.cast"

        sqldt.Clear()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = sqlquery

        sqlrd = sqlcmd.ExecuteReader
        sqldt1.Load(sqlrd)
        sqlrd.Close()
        sqlcon.Close()

        DataGridView2.DataSource = sqldt1

        sqlquery = "SELECT Category,Id FROM addmissioninfo.category"

        sqldt.Clear()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = sqlquery
        sqlrd = sqlcmd.ExecuteReader
        sqldt2.Load(sqlrd)
        sqlrd.Close()
        sqlcon.Close()

        DataGridView3.DataSource = sqldt2

        sqlquery = "SELECT Dept,Id FROM addmissioninfo.department"

        sqldt.Clear()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = sqlquery
        sqlrd = sqlcmd.ExecuteReader
        sqldt3.Load(sqlrd)
        sqlrd.Close()
        sqlcon.Close()

        DataGridView4.DataSource = sqldt3

        sqlquery = "SELECT Staff_Name,Staff_Department,Staff_Phone_No,Staff_Qualification,Id FROM addmissioninfo.staff"

        sqldt.Clear()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = sqlquery
        sqlrd = sqlcmd.ExecuteReader
        sqldt4.Load(sqlrd)
        sqlrd.Close()
        sqlcon.Close()

        DataGridView1.DataSource = sqldt4
        sqldt.Clear()

    End Sub






    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub
    Private Sub clearAllTextBox()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
    End Sub

    Private Sub AddElements_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.ConnectionString = "server=" + server + ";" + "user id=" + username + ";" + "password=" + password + ";" + "database=" + database + ";" + "Convert Zero Datetime=True;"

        getDataFromDb()


    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        id = Convert.ToInt16(DataGridView1.SelectedCells.Item(4).Value.ToString())

        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.staff WHERE Id = " & id
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            TextBox1.Text = sqlrd.GetString(1)
            TextBox2.Text = sqlrd.GetString(2)
            TextBox3.Text = sqlrd.GetString(3)
            TextBox4.Text = sqlrd.GetString(4)
        End While
        sqlrd.Close()
        sqlcon.Close()

    End Sub

    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick
        id = Convert.ToInt16(DataGridView2.SelectedCells.Item(1).Value.ToString())

        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.cast WHERE Id = " & id
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            TextBox5.Text = sqlrd.GetString(1)

        End While
        sqlrd.Close()
        sqlcon.Close()
    End Sub

    Private Sub DataGridView3_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellClick
        id = Convert.ToInt16(DataGridView3.SelectedCells.Item(1).Value.ToString())

        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.category WHERE Id = " & id
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            TextBox6.Text = sqlrd.GetString(1)
        End While
        sqlrd.Close()
        sqlcon.Close()
    End Sub

    Private Sub DataGridView4_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView4.CellClick
        id = Convert.ToInt16(DataGridView4.SelectedCells.Item(1).Value.ToString())

        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * FROM addmissioninfo.department WHERE Id = " & id
        sqlrd = sqlcmd.ExecuteReader
        While sqlrd.Read
            TextBox7.Text = sqlrd.GetString(1)
        End While
        sqlrd.Close()
        sqlcon.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        clearAllTextBox()
        Panel3.Visible = True
        Button6.Visible = False
        Button11.Visible = True
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False
        Button12.Visible = False
        Button10.Visible = False
        Button1.Visible = False
        Button5.Visible = True
        Button7.Visible = True
        Button8.Visible = True
        Button9.Visible = True
        Panel3.Visible = True
        Panel4.Visible = True
        Panel5.Visible = True
        Panel6.Visible = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "UPDATE addmissioninfo.staff SET Id=" & id & ",Staff_Name='" + TextBox1.Text + "',Staff_Department='" + TextBox2.Text + "',Staff_Phone_No='" + TextBox3.Text + "',Staff_Qualification='" + TextBox4.Text + "' WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()


    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        clearAllTextBox()
        Button10.Visible = False
        Button1.Visible = False
        Button6.Visible = False
        Button11.Visible = True
        Button13.Visible = True
        Button15.Visible = True
        Button16.Visible = True
        Button17.Visible = True
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click

        Button13.Visible = False
        Button15.Visible = False
        Button16.Visible = False
        Button17.Visible = False
        Button6.Visible = True
        Button11.Visible = False
        Panel3.Visible = False
        Panel4.Visible = False
        Panel5.Visible = False
        Panel6.Visible = False
        Button2.Visible = False
        Button5.Visible = False
        Button7.Visible = False
        Button8.Visible = False
        Button9.Visible = False

        Button1.Visible = True
        Button10.Visible = True
    End Sub

    Private Sub Button1_Click_2(sender As Object, e As EventArgs) Handles Button1.Click
        clearAllTextBox()
        Button1.Visible = False
        Panel3.Visible = True
        Panel4.Visible = True
        Panel5.Visible = True
        Panel6.Visible = True
        Button5.Visible = False
        Button7.Visible = False
        Button8.Visible = False
        Button9.Visible = False
        Button2.Visible = True
        Button3.Visible = True
        Button4.Visible = True
        Button12.Visible = True
        Button11.Visible = True
        Button10.Visible = False
        Button6.Visible = False

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Dim n6 As Boolean
        If (TextBox3.Text = "") Then

            TextBox3.Text = ""
        ElseIf IsNumeric(TextBox3.Text) = False Then

            TextBox3.Text = ""
        ElseIf Len(Trim(TextBox3.Text)) <> 10 Then

            TextBox3.Text = ""
        ElseIf Len(Trim(TextBox3.Text)) > 10 Then
            TextBox3.Text = ""
        Else
            TextBox3.Enabled = True
            n6 = True
        End If

        If n6 = True Then
            sqlcon.Open()
            sqlcmd.Connection = sqlcon
            sqlcmd.CommandText = "INSERT INTO addmissioninfo.staff VALUES (" & i & ",'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "')"
            sqlcmd.ExecuteNonQuery()
            sqlcon.Close()
            getDataFromDb()

        Else
            MsgBox("Enter Valid Number")
        End If


    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "INSERT INTO addmissioninfo.cast VALUES (" & i & ",'" + TextBox5.Text + "')"
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "INSERT INTO addmissioninfo.category VALUES (" & i & ",'" + TextBox6.Text + "')"
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "INSERT INTO addmissioninfo.department VALUES (" & i & ",'" + TextBox7.Text + "')"
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "UPDATE addmissioninfo.department SET Id=" & id & ",Dept='" + TextBox7.Text + "' WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "UPDATE addmissioninfo.cast SET Id=" & id & ",Cast='" + TextBox5.Text + "' WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "UPDATE addmissioninfo.category SET Id=" & id & ",Category='" + TextBox6.Text + "' WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "DELETE FROM addmissioninfo.staff WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "DELETE FROM addmissioninfo.cast WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "DELETE FROM addmissioninfo.category WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "DELETE FROM addmissioninfo.department WHERE Id=" & id & ""
        sqlcmd.ExecuteNonQuery()
        sqlcon.Close()
        getDataFromDb()
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub
End Class