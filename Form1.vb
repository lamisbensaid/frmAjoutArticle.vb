Public Class Form1
    Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
        Dim A As article

        If ValiderArticle(A) Then
            ajouterArticle(A)
            init()
            MessageBox.Show("Article ajouté avec succés!")
        End If
    End Sub
End Class
