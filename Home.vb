Imports MySql.Data.MySqlClient
Public Class Home
    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim Dta As New MySqlDataAdapter

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "addmissioninfo"

    Dim k As Integer = 0
    Dim total As Integer = 0

    Private Sub allboxfilled()
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Automobile'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label1.Text = k
        sqlrd.Close()
        sqlcon.Close()
        total += k
        k = 0
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Civil'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label2.Text = k
        total += k
        sqlrd.Close()
        sqlcon.Close()
        k = 0
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Computer'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label4.Text = k
        total += k
        sqlrd.Close()
        sqlcon.Close()
        k = 0
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Electrical'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label5.Text = k
        total += k
        sqlrd.Close()
        sqlcon.Close()
        k = 0
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Electronics & Telecommunication'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label6.Text = k
        total += k
        sqlrd.Close()
        sqlcon.Close()
        k = 0
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT Id FROM addmissioninfo.studentinfo WHERE Branch_Op_1 ='Mechanical'"
        sqlcmd.ExecuteNonQuery()
        sqlrd = sqlcmd.ExecuteReader

        While sqlrd.Read
            k = k + 1
        End While
        Label7.Text = k
        total += k
        sqlrd.Close()
        sqlcon.Close()

        Label15.Text = total
    End Sub

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.ConnectionString = "server=" + server + ";" + "user id=" + username + ";" + "password=" + password + ";" + "database=" + database + ";" + "Convert Zero Datetime=True;"
        allboxfilled()
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint

    End Sub
End Class