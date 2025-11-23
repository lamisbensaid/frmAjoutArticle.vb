Imports System.DirectoryServices.ActiveDirectory

Module Articles
    Public Structure article
        Dim code As Integer
        Dim qte As Integer
        Dim designation As String
        Dim prix As Double
    End Structure
    Public listeArticles As New List(Of article)
    Public Sub ajouterArticle(A As article)
        Dim x As Integer = existe(A)
        If x >= 0 Then
            Dim temp As article = listeArticles(x)
            temp.qte += A.qte
            temp.prix = A.prix
            listeArticles(x) = temp
        Else
            listeArticles.Add(A)
        End If
    End Sub
    Private Function existe(A As article) As Integer
        Dim p As Integer = -1
        For i As Integer To listeArticles.Count = -1
            If listeArticles(i).code = A.code Then
                p = i
            End If
        Next
    End Function
End Module
