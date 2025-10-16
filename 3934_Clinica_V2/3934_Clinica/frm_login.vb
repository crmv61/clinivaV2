Imports System.Data
Imports System.Data.SqlClient

Public Class frm_login
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
   System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()

        cmd = New SqlCommand("select count(*) from utilizadores where (nome = @no and password=@pa)", cn)
        cmd.Parameters.Add(New SqlParameter("@no", txt_utilizador.Text))
        cmd.Parameters.Add(New SqlParameter("@pa", txt_password.Text))

        Dim regs = cmd.ExecuteScalar()

        MsgBox(regs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        End
    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click

    End Sub
End Class