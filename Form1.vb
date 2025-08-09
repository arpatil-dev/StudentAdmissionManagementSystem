Public Class AMP_Addmission
    Public currentchildform As Form

    Public Sub openChildForm(childForm As Form)
        If currentchildform IsNot Nothing Then
            currentchildform.Close()
        End If
        currentchildform = childForm
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        Panel1.Controls.Add(childForm)
        Panel1.Tag = childForm
        childForm.BringToFront()
        childForm.Show()

    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        openChildForm(New AddmisionForm)

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint



    End Sub




    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        openChildForm(New Home)


    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        openChildForm(New AddmisionForm)
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        openChildForm(New AddElements)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        openChildForm(New Report)
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        openChildForm(New Login)
        Panel10.Visible = False
        Button7.Visible = False
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click

        Button1.Visible = False
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False

        Button6.Visible = False
        Button8.Visible = False
        'Button7.Visible = True
        'Button7.SendToBack()
        'PictureBox1.BringToFront()
        MsgBox("Logged Out Succesfully")

        openChildForm(New Login)





    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Button7.Visible = False
        Button1.Visible = False
        Button2.Visible = False
        Button3.Visible = False
        Button4.Visible = False

        Button6.Visible = False
        Button8.Visible = False
        'Button7.Visible = True
        MsgBox("Logged Out Succesfully")
        openChildForm(New Login)
        Button7.SendToBack()


    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs)

    End Sub
End Class
