Imports System.Data
Imports System.Data.SqlClient
Public Class frm_medicos
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
    System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_medicos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()
        Mostra_Dados()

        Dim da = New SqlDataAdapter("select * from especialidades", cn)
        Dim ds = New DataSet()
        da.Fill(ds, "especialidades")

        cbo_especialidade.DisplayMember = "especialidade"
        cbo_especialidade.ValueMember = "id_especialidade"
        cbo_especialidade.DataSource = ds.Tables("especialidades")

        cbo_especialidade.Text = ""
    End Sub
    Sub Limpa_Campos()
        txt_id.Clear()
        txt_nome.Clear()
        cbo_especialidade.Text = ""
    End Sub
    Sub Mostra_Dados()
        Dim dt As DataTable = New DataTable()
        adapt = New SqlDataAdapter("select id_medico,nome,medicos.id_especialidade, especialidade from medicos, especialidades " &
                                   "where medicos.id_especialidade=especialidades.id_especialidade", cn)
        adapt.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub btn_atualizar_Click(sender As Object, e As EventArgs) Handles btn_atualizar.Click
        If (txt_nome.Text.Length > 0) Then
            cmd = New SqlCommand("update medicos set nome=@no, id_especialidade=@es where id_medico=@id", cn)
            cmd.Parameters.AddWithValue("@id", txt_id.Text)
            cmd.Parameters.AddWithValue("@no", txt_nome.Text)
            cmd.Parameters.AddWithValue("@es", cbo_especialidade.SelectedValue)
            cmd.ExecuteNonQuery()
            MsgBox("Médico atualizado", MsgBoxStyle.Information, "CRUD Médicos")
            Mostra_Dados()
            Limpa_Campos()
        End If
    End Sub

    Private Sub btn_inserir_Click(sender As Object, e As EventArgs) Handles btn_inserir.Click
        If btn_inserir.Text = "Novo" Then
            Limpa_Campos()
            btn_inserir.Text = "Inserir"
        Else
            If txt_nome.Text.Length > 0 Then
                cmd = New SqlCommand("insert into medicos(nome,id_especialidade) values(@no,@es)", cn)
                cmd.Parameters.AddWithValue("@no", txt_nome.Text)
                cmd.Parameters.AddWithValue("@es", cbo_especialidade.SelectedValue)
                cmd.ExecuteNonQuery()
                MsgBox("Médico registado", MsgBoxStyle.Information, "CRUD Médicos")
                Mostra_Dados()
                Limpa_Campos()
                btn_inserir.Text = "Novo"
            Else
                MsgBox("Erro ao registar o médico", MsgBoxStyle.Critical, "CRUD Médicos")
            End If
        End If
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        If txt_id.Text <> "" Then
            cmd = New SqlCommand("delete from medicos where id_medico=@id", cn)
            cmd.Parameters.AddWithValue("@id", txt_id.Text)
            cmd.ExecuteNonQuery()
            MsgBox("Médico eliminado", MsgBoxStyle.Information, "CRUD Médicos")
            Mostra_Dados()
            Limpa_Campos()
        Else
            MsgBox("Erro ao eliminar o médico", MsgBoxStyle.Critical, "CRUD Médicos")
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DataGridView1_RowHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.RowHeaderMouseClick
        Dim linha As DataGridViewRow
        linha = DataGridView1.Rows(e.RowIndex)
        txt_id.Text = linha.Cells(0).Value.ToString
        txt_nome.Text = linha.Cells(1).Value.ToString
        cbo_especialidade.Text = linha.Cells(3).Value.ToString
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        cn.Close()
        Me.Close()
    End Sub
End Class