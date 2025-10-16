Imports System.Data
Imports System.Data.SqlClient
Public Class frm_marcacoes
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
    System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_marcacoes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()
        'Mostra_Dados()

        Dim da = New SqlDataAdapter("select * from medicos", cn)
        Dim ds = New DataSet()
        da.Fill(ds, "medicos")

        cbo_medico.DisplayMember = "nome"
        cbo_medico.ValueMember = "id_medico"
        cbo_medico.DataSource = ds.Tables("medicos")

        cbo_medico.Text = ""


        Dim da1 = New SqlDataAdapter("select * from pacientes", cn)
        Dim ds1 = New DataSet()
        da1.Fill(ds1, "pacientes")

        cbo_paciente.DisplayMember = "nome"
        cbo_paciente.ValueMember = "id_paciente"
        cbo_paciente.DataSource = ds1.Tables("pacientes")

        cbo_paciente.Text = ""

    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        cn.Close()
        Me.Close()
    End Sub
End Class