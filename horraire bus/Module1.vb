Module Module1
    Public Structure voyage
        Dim ligne As String
        Dim villedepart As String
        Dim villearrivee As String
        Dim heuredepart As String
        Dim heurearrivee As String
        Dim place As Integer
        Dim options As String
        Dim type As String



    End Structure
    Public listevoyage As New List(Of voyage)
    Public Sub ajouterlistevoyage(v As voyage)
        listevoyage.Add(v)
    End Sub


End Module
