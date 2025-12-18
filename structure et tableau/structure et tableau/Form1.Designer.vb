<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Txtnom = New TextBox()
        Txtnote = New TextBox()
        Txtpre = New TextBox()
        Btnajouter = New Button()
        btnannuler = New Button()
        DataGridView1 = New DataGridView()
        Nom = New DataGridViewTextBoxColumn()
        Prenom = New DataGridViewTextBoxColumn()
        Note = New DataGridViewTextBoxColumn()
        Btnafficher = New Button()
        NumericUpDown1 = New NumericUpDown()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(73, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(34, 15)
        Label1.TabIndex = 0
        Label1.Text = "Nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(73, 207)
        Label2.Name = "Label2"
        Label2.Size = New Size(33, 15)
        Label2.TabIndex = 1
        Label2.Text = "Note"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(73, 131)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 2
        Label3.Text = "Prenom"
        ' 
        ' Txtnom
        ' 
        Txtnom.Location = New Point(195, 58)
        Txtnom.Name = "Txtnom"
        Txtnom.Size = New Size(183, 23)
        Txtnom.TabIndex = 3
        ' 
        ' Txtnote
        ' 
        Txtnote.Location = New Point(195, 199)
        Txtnote.Name = "Txtnote"
        Txtnote.Size = New Size(183, 23)
        Txtnote.TabIndex = 4
        ' 
        ' Txtpre
        ' 
        Txtpre.Location = New Point(195, 131)
        Txtpre.Name = "Txtpre"
        Txtpre.Size = New Size(183, 23)
        Txtpre.TabIndex = 5
        ' 
        ' Btnajouter
        ' 
        Btnajouter.Location = New Point(172, 296)
        Btnajouter.Name = "Btnajouter"
        Btnajouter.Size = New Size(98, 47)
        Btnajouter.TabIndex = 6
        Btnajouter.Text = "Ajouter"
        Btnajouter.UseVisualStyleBackColor = True
        ' 
        ' btnannuler
        ' 
        btnannuler.Location = New Point(424, 302)
        btnannuler.Name = "btnannuler"
        btnannuler.Size = New Size(100, 41)
        btnannuler.TabIndex = 7
        btnannuler.Text = "Annuler"
        btnannuler.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Nom, Prenom, Note})
        DataGridView1.Location = New Point(459, 72)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(342, 150)
        DataGridView1.TabIndex = 8
        ' 
        ' Nom
        ' 
        Nom.HeaderText = "Nom"
        Nom.Name = "Nom"
        ' 
        ' Prenom
        ' 
        Prenom.HeaderText = "Prenom"
        Prenom.Name = "Prenom"
        ' 
        ' Note
        ' 
        Note.HeaderText = "Note"
        Note.Name = "Note"
        ' 
        ' Btnafficher
        ' 
        Btnafficher.Location = New Point(286, 302)
        Btnafficher.Name = "Btnafficher"
        Btnafficher.Size = New Size(119, 41)
        Btnafficher.TabIndex = 9
        Btnafficher.Text = "Afficher"
        Btnafficher.UseVisualStyleBackColor = True
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(602, 310)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(150, 23)
        NumericUpDown1.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(923, 450)
        Controls.Add(NumericUpDown1)
        Controls.Add(Btnafficher)
        Controls.Add(DataGridView1)
        Controls.Add(btnannuler)
        Controls.Add(Btnajouter)
        Controls.Add(Txtpre)
        Controls.Add(Txtnote)
        Controls.Add(Txtnom)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Txtnom As TextBox
    Friend WithEvents Txtnote As TextBox
    Friend WithEvents Txtpre As TextBox
    Friend WithEvents Btnajouter As Button
    Friend WithEvents btnannuler As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents Prenom As DataGridViewTextBoxColumn
    Friend WithEvents Note As DataGridViewTextBoxColumn
    Friend WithEvents Btnafficher As Button
    Friend WithEvents NumericUpDown1 As NumericUpDown

End Class
