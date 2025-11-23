<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEtudiants
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblnom = New Label()
        lblprenom = New Label()
        lblnote = New Label()
        txtnom = New TextBox()
        txtprenom = New TextBox()
        txtnote = New TextBox()
        Btnajouter = New Button()
        Btnannuler = New Button()
        SuspendLayout()
        ' 
        ' lblnom
        ' 
        lblnom.AutoSize = True
        lblnom.BackColor = Color.Orchid
        lblnom.Font = New Font("Sitka Banner Semibold", 14F, FontStyle.Bold)
        lblnom.ForeColor = SystemColors.ButtonHighlight
        lblnom.Location = New Point(56, 32)
        lblnom.Name = "lblnom"
        lblnom.Size = New Size(61, 35)
        lblnom.TabIndex = 0
        lblnom.Text = "Nom"
        ' 
        ' lblprenom
        ' 
        lblprenom.AutoSize = True
        lblprenom.BackColor = Color.Orchid
        lblprenom.Font = New Font("Sitka Banner Semibold", 14F, FontStyle.Bold)
        lblprenom.ForeColor = SystemColors.ButtonHighlight
        lblprenom.Location = New Point(56, 109)
        lblprenom.Name = "lblprenom"
        lblprenom.Size = New Size(89, 35)
        lblprenom.TabIndex = 1
        lblprenom.Text = "Prenom"
        ' 
        ' lblnote
        ' 
        lblnote.AutoSize = True
        lblnote.BackColor = Color.Orchid
        lblnote.Font = New Font("Sitka Banner Semibold", 14F, FontStyle.Bold)
        lblnote.ForeColor = SystemColors.ButtonHighlight
        lblnote.Location = New Point(56, 182)
        lblnote.Name = "lblnote"
        lblnote.Size = New Size(60, 35)
        lblnote.TabIndex = 2
        lblnote.Text = "Note"
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(167, 40)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(267, 27)
        txtnom.TabIndex = 3
        ' 
        ' txtprenom
        ' 
        txtprenom.Location = New Point(167, 117)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(267, 27)
        txtprenom.TabIndex = 4
        ' 
        ' txtnote
        ' 
        txtnote.Location = New Point(167, 189)
        txtnote.Name = "txtnote"
        txtnote.Size = New Size(267, 27)
        txtnote.TabIndex = 5
        ' 
        ' Btnajouter
        ' 
        Btnajouter.Font = New Font("Sitka Display", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnajouter.Location = New Point(56, 329)
        Btnajouter.Name = "Btnajouter"
        Btnajouter.Size = New Size(111, 52)
        Btnajouter.TabIndex = 6
        Btnajouter.Text = "Ajouter"
        Btnajouter.UseVisualStyleBackColor = True
        ' 
        ' Btnannuler
        ' 
        Btnannuler.Font = New Font("Sitka Display", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Btnannuler.Location = New Point(313, 329)
        Btnannuler.Name = "Btnannuler"
        Btnannuler.Size = New Size(121, 52)
        Btnannuler.TabIndex = 7
        Btnannuler.Text = "Annuler"
        Btnannuler.UseVisualStyleBackColor = True
        ' 
        ' FrmEtudiants
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightPink
        ClientSize = New Size(500, 450)
        Controls.Add(Btnannuler)
        Controls.Add(Btnajouter)
        Controls.Add(txtnote)
        Controls.Add(txtprenom)
        Controls.Add(txtnom)
        Controls.Add(lblnote)
        Controls.Add(lblprenom)
        Controls.Add(lblnom)
        Name = "FrmEtudiants"
        StartPosition = FormStartPosition.Manual
        Text = "Ajouter Etudiants"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblnom As Label
    Friend WithEvents lblprenom As Label
    Friend WithEvents lblnote As Label
    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents Btnajouter As Button
    Friend WithEvents Btnannuler As Button

End Class
