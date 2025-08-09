Imports MySql.Data.MySqlClient
Public Class Login
    Dim sqlcon As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqldt As New DataTable
    Dim Dta As New MySqlDataAdapter

    Dim server As String = "localhost"
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "addmissioninfo"

    Dim user As String
    Dim pass As String

    Private Sub checkuser()
        user = TextBox1.Text
        pass = TextBox2.Text
        sqlcon.Open()
        sqlcmd.Connection = sqlcon
        sqlcmd.CommandText = "SELECT * From addmissioninfo.userinfo"
        sqlrd = sqlcmd.ExecuteReader
        Dim flag As Integer
        flag = 0
        While sqlrd.Read
            If user = sqlrd.GetString(0) Then
                If pass = sqlrd.GetString(1) Then
                    flag = 1
                Else


                End If
            Else

            End If
        End While
        sqlrd.Close()
        sqlcon.Close()
        If flag = 1 Then
            If user = "admin" Then

                AMP_Addmission.Button7.Visible = False
                AMP_Addmission.Button1.Visible = True
                AMP_Addmission.Button2.Visible = True
                AMP_Addmission.Button3.Visible = True
                AMP_Addmission.Button4.Visible = True

                AMP_Addmission.Button6.Visible = True
                AMP_Addmission.Button8.Visible = False
                AMP_Addmission.openChildForm(New Home)
                Me.Close()
            Else
                AMP_Addmission.Button7.Visible = False
                AMP_Addmission.Button1.Visible = True
                AMP_Addmission.Button2.Visible = True
                AMP_Addmission.Button3.Visible = True

                AMP_Addmission.Button6.Visible = False
                AMP_Addmission.Button8.Visible = True
                AMP_Addmission.openChildForm(New Home)
                Me.Close()
            End If

        Else
            MsgBox("Wrong Credentials")
        End If

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        checkuser()

    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.ConnectionString = "server=" + server + ";" + "user id=" + username + ";" + "password=" + password + ";" + "database=" + database + ";" + "Convert Zero Datetime=True;"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub
End Class