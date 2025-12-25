<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.effacer = New System.Windows.Forms.Button()
        Me.ajouter = New System.Windows.Forms.Button()
        Me.nbr = New System.Windows.Forms.NumericUpDown()
        Me.harrivee = New System.Windows.Forms.DateTimePicker()
        Me.hdepart = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.options = New System.Windows.Forms.GroupBox()
        Me.bus = New System.Windows.Forms.CheckBox()
        Me.wifi = New System.Windows.Forms.CheckBox()
        Me.climatiseur = New System.Windows.Forms.CheckBox()
        Me.type = New System.Windows.Forms.GroupBox()
        Me.Nocturne = New System.Windows.Forms.RadioButton()
        Me.express = New System.Windows.Forms.RadioButton()
        Me.regulier = New System.Windows.Forms.RadioButton()
        Me.res = New System.Windows.Forms.DataGridView()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lignee = New System.Windows.Forms.ComboBox()
        Me.vdepart = New System.Windows.Forms.ComboBox()
        Me.varrivee = New System.Windows.Forms.ComboBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.nbr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.options.SuspendLayout()
        Me.type.SuspendLayout()
        CType(Me.res, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.varrivee)
        Me.GroupBox1.Controls.Add(Me.vdepart)
        Me.GroupBox1.Controls.Add(Me.lignee)
        Me.GroupBox1.Controls.Add(Me.effacer)
        Me.GroupBox1.Controls.Add(Me.ajouter)
        Me.GroupBox1.Controls.Add(Me.nbr)
        Me.GroupBox1.Controls.Add(Me.harrivee)
        Me.GroupBox1.Controls.Add(Me.hdepart)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(36, 46)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(634, 288)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "information du trajet"
        '
        'effacer
        '
        Me.effacer.Location = New System.Drawing.Point(495, 193)
        Me.effacer.Name = "effacer"
        Me.effacer.Size = New System.Drawing.Size(75, 23)
        Me.effacer.TabIndex = 13
        Me.effacer.Text = "effacer"
        Me.effacer.UseVisualStyleBackColor = True
        '
        'ajouter
        '
        Me.ajouter.Location = New System.Drawing.Point(495, 129)
        Me.ajouter.Name = "ajouter"
        Me.ajouter.Size = New System.Drawing.Size(75, 23)
        Me.ajouter.TabIndex = 12
        Me.ajouter.Text = "ajouter"
        Me.ajouter.UseVisualStyleBackColor = True
        '
        'nbr
        '
        Me.nbr.Location = New System.Drawing.Point(202, 249)
        Me.nbr.Name = "nbr"
        Me.nbr.Size = New System.Drawing.Size(120, 22)
        Me.nbr.TabIndex = 11
        '
        'harrivee
        '
        Me.harrivee.Location = New System.Drawing.Point(202, 194)
        Me.harrivee.Name = "harrivee"
        Me.harrivee.Size = New System.Drawing.Size(200, 22)
        Me.harrivee.TabIndex = 10
        '
        'hdepart
        '
        Me.hdepart.Location = New System.Drawing.Point(202, 148)
        Me.hdepart.Name = "hdepart"
        Me.hdepart.Size = New System.Drawing.Size(200, 22)
        Me.hdepart.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(19, 251)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 16)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "places"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(19, 200)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 16)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "heure arrivee"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(19, 153)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "heure depart"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "ville arrivee"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 70)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(73, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "ville depart"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ligne"
        '
        'options
        '
        Me.options.Controls.Add(Me.bus)
        Me.options.Controls.Add(Me.wifi)
        Me.options.Controls.Add(Me.climatiseur)
        Me.options.Location = New System.Drawing.Point(784, 26)
        Me.options.Name = "options"
        Me.options.Size = New System.Drawing.Size(200, 145)
        Me.options.TabIndex = 1
        Me.options.TabStop = False
        Me.options.Text = "options"
        '
        'bus
        '
        Me.bus.AutoSize = True
        Me.bus.Location = New System.Drawing.Point(24, 105)
        Me.bus.Name = "bus"
        Me.bus.Size = New System.Drawing.Size(101, 20)
        Me.bus.TabIndex = 2
        Me.bus.Text = "Bus a etage"
        Me.bus.UseVisualStyleBackColor = True
        '
        'wifi
        '
        Me.wifi.AutoSize = True
        Me.wifi.Location = New System.Drawing.Point(24, 66)
        Me.wifi.Name = "wifi"
        Me.wifi.Size = New System.Drawing.Size(56, 20)
        Me.wifi.TabIndex = 1
        Me.wifi.Text = "WiFi"
        Me.wifi.UseVisualStyleBackColor = True
        '
        'climatiseur
        '
        Me.climatiseur.AutoSize = True
        Me.climatiseur.Location = New System.Drawing.Point(24, 22)
        Me.climatiseur.Name = "climatiseur"
        Me.climatiseur.Size = New System.Drawing.Size(95, 20)
        Me.climatiseur.TabIndex = 0
        Me.climatiseur.Text = "Climatiseur"
        Me.climatiseur.UseVisualStyleBackColor = True
        '
        'type
        '
        Me.type.Controls.Add(Me.Nocturne)
        Me.type.Controls.Add(Me.express)
        Me.type.Controls.Add(Me.regulier)
        Me.type.Location = New System.Drawing.Point(784, 199)
        Me.type.Name = "type"
        Me.type.Size = New System.Drawing.Size(200, 139)
        Me.type.TabIndex = 2
        Me.type.TabStop = False
        Me.type.Text = "type du trajet"
        '
        'Nocturne
        '
        Me.Nocturne.AutoSize = True
        Me.Nocturne.Location = New System.Drawing.Point(24, 96)
        Me.Nocturne.Name = "Nocturne"
        Me.Nocturne.Size = New System.Drawing.Size(82, 20)
        Me.Nocturne.TabIndex = 2
        Me.Nocturne.TabStop = True
        Me.Nocturne.Text = "Nocturne"
        Me.Nocturne.UseVisualStyleBackColor = True
        '
        'express
        '
        Me.express.AutoSize = True
        Me.express.Location = New System.Drawing.Point(24, 51)
        Me.express.Name = "express"
        Me.express.Size = New System.Drawing.Size(76, 20)
        Me.express.TabIndex = 1
        Me.express.TabStop = True
        Me.express.Text = "express"
        Me.express.UseVisualStyleBackColor = True
        '
        'regulier
        '
        Me.regulier.AutoSize = True
        Me.regulier.Location = New System.Drawing.Point(24, 21)
        Me.regulier.Name = "regulier"
        Me.regulier.Size = New System.Drawing.Size(73, 20)
        Me.regulier.TabIndex = 0
        Me.regulier.TabStop = True
        Me.regulier.Text = "regulier"
        Me.regulier.UseVisualStyleBackColor = True
        '
        'res
        '
        Me.res.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.res.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column7, Me.Column8, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.res.Location = New System.Drawing.Point(26, 340)
        Me.res.Name = "res"
        Me.res.RowHeadersWidth = 51
        Me.res.RowTemplate.Height = 24
        Me.res.Size = New System.Drawing.Size(1054, 150)
        Me.res.TabIndex = 3
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'Column1
        '
        Me.Column1.HeaderText = "ligne"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 125
        '
        'Column7
        '
        Me.Column7.HeaderText = "options"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.Width = 125
        '
        'Column8
        '
        Me.Column8.HeaderText = "type"
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.Width = 125
        '
        'Column2
        '
        Me.Column2.HeaderText = "ville depart"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "ville arrivee"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 125
        '
        'Column4
        '
        Me.Column4.HeaderText = "heure depart"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.Width = 125
        '
        'Column5
        '
        Me.Column5.HeaderText = "heure arrivee"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.Width = 125
        '
        'Column6
        '
        Me.Column6.HeaderText = "places"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.Width = 125
        '
        'lignee
        '
        Me.lignee.FormattingEnabled = True
        Me.lignee.Items.AddRange(New Object() {"10", "20", "30"})
        Me.lignee.Location = New System.Drawing.Point(201, 14)
        Me.lignee.Name = "lignee"
        Me.lignee.Size = New System.Drawing.Size(121, 24)
        Me.lignee.TabIndex = 14
        '
        'vdepart
        '
        Me.vdepart.FormattingEnabled = True
        Me.vdepart.Items.AddRange(New Object() {"Bizerte", "Tunis", "Sousse"})
        Me.vdepart.Location = New System.Drawing.Point(201, 62)
        Me.vdepart.Name = "vdepart"
        Me.vdepart.Size = New System.Drawing.Size(121, 24)
        Me.vdepart.TabIndex = 15
        '
        'varrivee
        '
        Me.varrivee.FormattingEnabled = True
        Me.varrivee.Items.AddRange(New Object() {"Sfax", "Mednin", "Touzer"})
        Me.varrivee.Location = New System.Drawing.Point(202, 109)
        Me.varrivee.Name = "varrivee"
        Me.varrivee.Size = New System.Drawing.Size(121, 24)
        Me.varrivee.TabIndex = 16
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1124, 536)
        Me.Controls.Add(Me.res)
        Me.Controls.Add(Me.type)
        Me.Controls.Add(Me.options)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.nbr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.options.ResumeLayout(False)
        Me.options.PerformLayout()
        Me.type.ResumeLayout(False)
        Me.type.PerformLayout()
        CType(Me.res, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents options As GroupBox
    Friend WithEvents bus As CheckBox
    Friend WithEvents wifi As CheckBox
    Friend WithEvents climatiseur As CheckBox
    Friend WithEvents type As GroupBox
    Friend WithEvents Nocturne As RadioButton
    Friend WithEvents express As RadioButton
    Friend WithEvents regulier As RadioButton
    Friend WithEvents ajouter As Button
    Friend WithEvents nbr As NumericUpDown
    Friend WithEvents harrivee As DateTimePicker
    Friend WithEvents hdepart As DateTimePicker
    Friend WithEvents res As DataGridView
    Friend WithEvents effacer As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents varrivee As ComboBox
    Friend WithEvents vdepart As ComboBox
    Friend WithEvents lignee As ComboBox
End Class
