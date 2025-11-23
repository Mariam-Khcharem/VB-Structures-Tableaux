Module Etudiants
    Public Structure Etudiant
        Dim nom As String
        Dim prenom As String
        Dim note As Double
    End Structure
    Public listeEtudiants As New List(Of Etudiant)
    Function Ajouter(E As Etudiant) As Boolean
        listeEtudiants.Add(E)
        MessageBox.Show("Student added successfully! Total students: " & listeEtudiants.Count())
        Return True
    End Function
    Function Exist(nom As String, prenom As String)
        Dim test As Boolean = False
        For Each etudiant As Etudiant In listeEtudiants
            If etudiant.nom = nom And etudiant.prenom = prenom Then
                test = True
                Exit For
            End If
        Next
        Return test
    End Function
End Module
