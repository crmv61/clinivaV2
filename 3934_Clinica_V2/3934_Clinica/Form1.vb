Public Class Form1
    Private Sub CRUDGenerosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CRUDGenerosToolStripMenuItem.Click
        frm_generos.ShowDialog()
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs)
        End
    End Sub

    Private Sub GénerosToolStripMenuItem_Click(sender As Object, e As EventArgs)
        frm_lista_generos.ShowDialog()
    End Sub

    Private Sub CRUDMédicosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CRUDMédicosToolStripMenuItem.Click
        frm_medicos.ShowDialog()
    End Sub

    Private Sub CRUDMarcaçõesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CRUDMarcaçõesToolStripMenuItem.Click
        frm_marcacoes.ShowDialog()
    End Sub

    Private Sub ListagensConsultasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListagensConsultasToolStripMenuItem.Click
        End
    End Sub
End Class
