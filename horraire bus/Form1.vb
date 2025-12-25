Public Class Form1
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles express.CheckedChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles res.CellContentClick

    End Sub

    Private Sub ajouter_Click(sender As Object, e As EventArgs) Handles ajouter.Click
        Dim ligne As String = ""
        Dim videpart As String = ""
        Dim viarrivee As String = ""
        Dim hedepart As String = ""
        Dim hearrivee As String = ""
        Dim places As Integer
        Dim optionss As String = ""
        Dim typee As String = ""
        ligne = lignee.Text
        videpart = vdepart.Text
        viarrivee = varrivee.Text
        hedepart = hdepart.Text
        hearrivee = harrivee.Text
        places = CInt(nbr.Text)
        Dim v As voyage

        If ligne = "" Then
            ErrorProvider1.SetError(GroupBox1, "choisir une ligne")
        End If
        If videpart = "" Then
            ErrorProvider1.SetError(GroupBox1, "choisir une ville de depart")
        End If
        If viarrivee = "" Then
            ErrorProvider1.SetError(GroupBox1, "choisir une ville d arrivee")
        End If
        If places = 0 Then
            ErrorProvider1.SetError(GroupBox1, "choisir un noùbre plus que 0")


        End If
        If climatiseur.Checked Then
            optionss = optionss + "   climatiseur"
        End If
        If wifi.Checked Then
            optionss = optionss + "   wifi"
        End If
        If bus.Checked Then
            optionss = optionss + "   bus"
        End If
        If regulier.Checked Then
            typee = "regulier"
        End If
        If express.Checked Then
            typee = "express"
        End If
        If Nocturne.Checked Then
            typee = "nocturne"
        End If
        If Not (Nocturne.Checked Or express.Checked Or regulier.Checked) Then
            ErrorProvider1.SetError(type, "choisir une type")
        End If
        v.ligne = ligne
        v.villedepart = videpart
        v.villearrivee = viarrivee
        v.heuredepart = hedepart
        v.heurearrivee = hearrivee
        v.place = places
        v.options = optionss
        v.type = typee
        ajouterlistevoyage(v)
        res.Rows.Add(v.ligne, v.options, v.type, v.villedepart, v.villearrivee, v.heuredepart, v.heurearrivee, v.place)






















    End Sub

    Private Sub effacer_Click(sender As Object, e As EventArgs) Handles effacer.Click
        lignee.Text = ""
        vdepart.Text = ""
        varrivee.Text = ""
        hdepart.Text = ""
        harrivee.Text = ""
        nbr.Value = 0
        climatiseur.Checked = False
        wifi.Checked = False
        bus.Checked = False
        regulier.Checked = False
        express.Checked = False
        Nocturne.Checked = False
        res.Rows.Clear()



    End Sub
End Class
