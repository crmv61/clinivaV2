Imports System.Data
Imports System.Data.SqlClient
Public Class frm_generos
    Dim cn As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" &
    System.AppDomain.CurrentDomain.BaseDirectory & "bdossos.mdf;Integrated Security=True;Connect Timeout=30")
    Dim adapt As New SqlDataAdapter
    Dim cmd As New SqlCommand
    Private Sub frm_generos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cn.Open()
        Mostra_Dados()
        desabilita()
    End Sub
    Sub Mostra_Dados()
        Dim dt As DataTable = New DataTable()
        adapt = New SqlDataAdapter("select * from generos", cn)
        adapt.Fill(dt)
        DataGridView1.DataSource = dt
    End Sub

    Private Sub DataGridView1_RowHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.RowHeaderMouseClick
        Dim linha As DataGridViewRow
        linha = DataGridView1.Rows(e.RowIndex)
        txt_id.Text = linha.Cells(0).Value.ToString
        txt_genero.Text = linha.Cells(1).Value.ToString
    End Sub
    Sub desabilita()
        txt_genero.Enabled = False
        btn_guardar.Enabled = False
        btn_cancelar.Enabled = False
    End Sub

    Private Sub btn_novo_Click(sender As Object, e As EventArgs) Handles btn_novo.Click
        btn_guardar.Enabled = True
        btn_cancelar.Enabled = True
        btn_novo.Enabled = False
        btn_alterar.Enabled = False
        btn_eliminar.Enabled = False
        txt_genero.Enabled = True
        txt_genero.Clear()
    End Sub

    Private Sub btn_cancelar_Click(sender As Object, e As EventArgs) Handles btn_cancelar.Click
        btn_guardar.Enabled = False
        btn_cancelar.Enabled = False
        btn_novo.Enabled = True
        btn_alterar.Enabled = True
        btn_eliminar.Enabled = True
        txt_genero.Enabled = False
        txt_genero.Clear()
    End Sub

    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        If (txt_genero.Text.Length > 0) Then
            cmd = New SqlCommand("insert into generos (genero) values(@ge)", cn)
            cmd.Parameters.AddWithValue("@ge", txt_genero.Text)
            cmd.ExecuteNonQuery()
            Mostra_Dados()
            btn_cancelar_Click(sender, e)
            MsgBox("Novo género adicionado",
                   MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
            "Adicionar género")
        Else
            MsgBox("Erro ao adicionar o género",
                    MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
             "Adicionar género")
        End If
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        If (txt_genero.Text.Length > 0) Then
            cmd = New SqlCommand("delete from generos where id_genero=@id", cn)
            cmd.Parameters.AddWithValue("@id", txt_id.Text)
            cmd.ExecuteNonQuery()
            Mostra_Dados()
            btn_cancelar_Click(sender, e)
            MsgBox("Género eliminado",
                   MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
            "Adicionar género")
        Else
            MsgBox("Erro ao eliminar o género",
                    MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
             "Adicionar género")
        End If
    End Sub

    Private Sub btn_sair_Click(sender As Object, e As EventArgs) Handles btn_sair.Click
        Me.Close()
    End Sub

    Private Sub btn_alterar_Click(sender As Object, e As EventArgs) Handles btn_alterar.Click
        If (btn_alterar.Text = "Alterar") Then
            txt_genero.Enabled = True
            btn_alterar.Text = "Atualizar"
        Else
            If (txt_genero.Text.Length > 0) Then
                cmd = New SqlCommand("update generos set genero=@ge where id_genero=@id", cn)
                cmd.Parameters.AddWithValue("@id", txt_id.Text)
                cmd.Parameters.AddWithValue("@ge", txt_genero.Text)
                cmd.ExecuteNonQuery()
                Mostra_Dados()
                btn_cancelar_Click(sender, e)
                MsgBox("Género alterado",
                       MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
                "Alterar género")
                btn_alterar.Text = "Alterar"
                txt_genero.Enabled = False
            Else
                MsgBox("Erro ao alterar o género",
                        MsgBoxStyle.OkOnly + MsgBoxStyle.Information,
                 "Alterar género")
            End If
        End If
    End Sub
End Class