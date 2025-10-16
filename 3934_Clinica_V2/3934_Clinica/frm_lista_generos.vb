Imports System.Data
Imports System.Data.SqlClient
Public Class frm_lista_generos
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
    System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_lista_generos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()
        Dim dt As DataTable = New DataTable()
        adapt = New SqlDataAdapter("select * from generos", cn)
        adapt.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        cn.Close()
        Me.Close()
    End Sub
End Class