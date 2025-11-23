Public Class FrmEtudiants
    Private Sub Btnajouter_Click(sender As Object, e As EventArgs) Handles Btnajouter.Click
        Dim nom As String
        Dim prenom As String
        Dim note As Double
        Dim etudiant As Etudiant
        nom = txtnom.Text.Trim
        prenom = txtprenom.Text.Trim
        note = CDbl(txtnote.Text)
        If nom = "" Then
            MessageBox.Show("Error, Give last name")
            Return
        End If
        If prenom = "" Then
            MessageBox.Show("Error, Give first name")
            Return
        End If
        If Not (0 <= note <= 20) Then
            MessageBox.Show("Error, Give score between 0 and 20")
            Return
        End If
        If Exist(nom, prenom) Then
            MessageBox.Show("Error, A student with this name already exists!")
            txtnom.Clear()
            txtprenom.Clear()
            txtnote.Clear()
            Return
        End If
        etudiant.nom = nom
        etudiant.prenom = prenom
        etudiant.note = note
        Ajouter(etudiant)
        txtnom.Clear()
        txtprenom.Clear()
        txtnote.Clear()
    End Sub

    Private Sub Btnannuler_Click(sender As Object, e As EventArgs) Handles Btnannuler.Click
        txtnom.Clear()
        txtprenom.Clear()
        txtnote.Clear()
    End Sub

End Class