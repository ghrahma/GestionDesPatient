<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPatient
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
        components = New ComponentModel.Container()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtNom = New TextBox()
        txtPrenom = New TextBox()
        NumAge = New NumericUpDown()
        lblDate = New Label()
        DataGridView1 = New DataGridView()
        code = New DataGridViewTextBoxColumn()
        Nom = New DataGridViewTextBoxColumn()
        Prenom = New DataGridViewTextBoxColumn()
        Age = New DataGridViewTextBoxColumn()
        btnAjout = New Button()
        btnAnnuler = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        CType(NumAge, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(53, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(467, 42)
        Label1.TabIndex = 0
        Label1.Text = "Ajouter Un Nouveau Patient"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(76, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 25)
        Label2.TabIndex = 1
        Label2.Text = "Nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(76, 226)
        Label3.Name = "Label3"
        Label3.Size = New Size(92, 25)
        Label3.TabIndex = 2
        Label3.Text = "Prenom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(76, 296)
        Label4.Name = "Label4"
        Label4.Size = New Size(36, 20)
        Label4.TabIndex = 3
        Label4.Text = "Age"
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(236, 143)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(125, 27)
        txtNom.TabIndex = 4
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(236, 219)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(125, 27)
        txtPrenom.TabIndex = 5
        ' 
        ' NumAge
        ' 
        NumAge.Location = New Point(236, 289)
        NumAge.Name = "NumAge"
        NumAge.Size = New Size(150, 27)
        NumAge.TabIndex = 6
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Location = New Point(447, 41)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(0, 20)
        lblDate.TabIndex = 7
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {code, Nom, Prenom, Age})
        DataGridView1.Location = New Point(417, 128)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(523, 243)
        DataGridView1.TabIndex = 8
        ' 
        ' code
        ' 
        code.HeaderText = "code"
        code.MinimumWidth = 6
        code.Name = "code"
        code.Width = 125
        ' 
        ' Nom
        ' 
        Nom.HeaderText = "Nom"
        Nom.MinimumWidth = 6
        Nom.Name = "Nom"
        Nom.Width = 125
        ' 
        ' Prenom
        ' 
        Prenom.HeaderText = "Prenom"
        Prenom.MinimumWidth = 6
        Prenom.Name = "Prenom"
        Prenom.Width = 125
        ' 
        ' Age
        ' 
        Age.HeaderText = "Age"
        Age.MinimumWidth = 6
        Age.Name = "Age"
        Age.Width = 125
        ' 
        ' btnAjout
        ' 
        btnAjout.Location = New Point(100, 372)
        btnAjout.Name = "btnAjout"
        btnAjout.Size = New Size(94, 29)
        btnAjout.TabIndex = 9
        btnAjout.Text = "Ajouter"
        btnAjout.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Location = New Point(253, 372)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(94, 29)
        btnAnnuler.TabIndex = 10
        btnAnnuler.Text = "Annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' frmPatient
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(967, 450)
        Controls.Add(btnAnnuler)
        Controls.Add(btnAjout)
        Controls.Add(DataGridView1)
        Controls.Add(lblDate)
        Controls.Add(NumAge)
        Controls.Add(txtPrenom)
        Controls.Add(txtNom)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmPatient"
        Text = "AjouterPateint"
        CType(NumAge, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents NumAge As NumericUpDown
    Friend WithEvents lblDate As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents code As DataGridViewTextBoxColumn
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents Prenom As DataGridViewTextBoxColumn
    Friend WithEvents Age As DataGridViewTextBoxColumn
    Friend WithEvents btnAjout As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
