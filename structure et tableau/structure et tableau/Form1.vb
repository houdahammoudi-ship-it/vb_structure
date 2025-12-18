Public Class Form1

    ' Liste des étudiants
    Private listeEtudiants As New List(Of Etudiant)

    ' Structure Étudiant
    Public Structure Etudiant
        Public id As Integer
        Public nom As String
        Public prenom As String
        Public note As Double
    End Structure


    ' === INITIALISATION DU FORMULAIRE ===
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurer le DataGridView (colonnes : ID, Nom, Prenom, Note)
        With dgvEtudiants
            .Columns.Clear()
            .Columns.Add("ID", "ID")
            .Columns.Add("Nom", "Nom")
            .Columns.Add("Prenom", "Prénom")
            .Columns.Add("Note", "Note")
            .AllowUserToAddRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
        End With

        ' Configurer le NumericUpDown pour l'ID (désactivé pour empêcher la saisie manuelle)
        NumericUpDown1.Minimum = 1
        NumericUpDown1.Value = 1
        NumericUpDown1.Increment = 1
        NumericUpDown1.Enabled = False ' Empêche l'utilisateur de modifier l'ID directement
    End Sub


    ' === BOUTON AJOUTER ===
    Private Sub Btnajouter_Click(sender As Object, e As EventArgs) Handles Btnajouter.Click
        Dim nom As String = If(Txtnom.Text, "").Trim()
        Dim prenom As String = If(Txtprenom.Text, "").Trim()
        Dim note As Double
        Dim etudiant As Etudiant

        ' Validation du nom et prénom
        If String.IsNullOrEmpty(nom) Then
            MessageBox.Show("Veuillez indiquer le nom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Txtnom.Focus()
            Return
        End If

        If String.IsNullOrEmpty(prenom) Then
            MessageBox.Show("Veuillez indiquer le prénom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Txtprenom.Focus()
            Return
        End If

        ' Validation de la note (essayer de parser)
        If Not Double.TryParse(Txtnote.Text.Trim(), note) Then
            MessageBox.Show("Veuillez entrer une note valide (nombre).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Txtnote.Focus()
            Return
        End If

        If note < 0 OrElse note > 20 Then
            MessageBox.Show("La note doit être comprise entre 0 et 20.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Txtnote.Focus()
            Return
        End If

        ' Remplir l'objet étudiant
        etudiant.id = CInt(NumericUpDown1.Value)
        etudiant.nom = nom
        etudiant.prenom = prenom
        etudiant.note = note

        ' Ajouter à la liste
        listeEtudiants.Add(etudiant)

        ' Incrémenter l'ID pour le prochain ajout
        NumericUpDown1.Value = NumericUpDown1.Value + 1

        ' Message de confirmation et nettoyage des champs
        MessageBox.Show("Étudiant ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Txtnom.Clear()
        Txtprenom.Clear()
        Txtnote.Clear()
        Txtnom.Focus()
    End Sub


    ' === BOUTON ANNULER ===
    Private Sub Btnannuler_Click(sender As Object, e As EventArgs) Handles btnannuler.Click
        Txtnom.Clear()
        Txtprenom.Clear()
        Txtnote.Clear()
        Txtnom.Focus()
    End Sub


    ' === CONTROLE DE SAISIE POUR LA NOTE ===
    Private Sub Txtnote_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txtnote.KeyPress
        ' Autoriser uniquement les chiffres, le point décimal et les touches de contrôle
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub


    ' === BOUTON AFFICHER ===
    Private Sub Btnafficher_Click(sender As Object, e As EventArgs) Handles Btnafficher.Click
        dgvEtudiants.Rows.Clear()

        If listeEtudiants.Count = 0 Then
            MessageBox.Show("Aucun étudiant enregistré.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        For Each etu In listeEtudiants
            dgvEtudiants.Rows.Add(etu.id, etu.nom, etu.prenom, etu.note)
        Next
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class

