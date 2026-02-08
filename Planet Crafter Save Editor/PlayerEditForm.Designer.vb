<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PlayerEditForm
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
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

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

    'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
    'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
    'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.CancelEditButton = New System.Windows.Forms.Button()
        Me.ConfirmEditButton = New System.Windows.Forms.Button()
        Me.IDLabel = New System.Windows.Forms.Label()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.NameTextBox = New System.Windows.Forms.TextBox()
        Me.NameLabel = New System.Windows.Forms.Label()
        Me.InventoryIDTextBox = New System.Windows.Forms.TextBox()
        Me.InventoryIDLabel = New System.Windows.Forms.Label()
        Me.EquipmentIDTextBox = New System.Windows.Forms.TextBox()
        Me.EquipmentIDLabel = New System.Windows.Forms.Label()
        Me.PositionTextBox = New System.Windows.Forms.TextBox()
        Me.PositionLabel = New System.Windows.Forms.Label()
        Me.RotationTextBox = New System.Windows.Forms.TextBox()
        Me.RotationLabel = New System.Windows.Forms.Label()
        Me.OxygenTextBox = New System.Windows.Forms.TextBox()
        Me.OxygenLabel = New System.Windows.Forms.Label()
        Me.ThirstTextBox = New System.Windows.Forms.TextBox()
        Me.ThirstLabel = New System.Windows.Forms.Label()
        Me.HealthTextBox = New System.Windows.Forms.TextBox()
        Me.HealthLabel = New System.Windows.Forms.Label()
        Me.ToxicTextBox = New System.Windows.Forms.TextBox()
        Me.ToxicLabel = New System.Windows.Forms.Label()
        Me.PlanetTextBox = New System.Windows.Forms.TextBox()
        Me.PlanetLabel = New System.Windows.Forms.Label()
        Me.HostCheckBox = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'CancelEditButton
        '
        Me.CancelEditButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelEditButton.Location = New System.Drawing.Point(150, 313)
        Me.CancelEditButton.Name = "CancelEditButton"
        Me.CancelEditButton.Size = New System.Drawing.Size(75, 23)
        Me.CancelEditButton.TabIndex = 0
        Me.CancelEditButton.Text = "Cancel"
        Me.CancelEditButton.UseVisualStyleBackColor = True
        '
        'ConfirmEditButton
        '
        Me.ConfirmEditButton.Location = New System.Drawing.Point(231, 313)
        Me.ConfirmEditButton.Name = "ConfirmEditButton"
        Me.ConfirmEditButton.Size = New System.Drawing.Size(75, 23)
        Me.ConfirmEditButton.TabIndex = 1
        Me.ConfirmEditButton.Text = "Apply"
        Me.ConfirmEditButton.UseVisualStyleBackColor = True
        '
        'IDLabel
        '
        Me.IDLabel.AutoSize = True
        Me.IDLabel.Location = New System.Drawing.Point(12, 15)
        Me.IDLabel.Name = "IDLabel"
        Me.IDLabel.Size = New System.Drawing.Size(21, 13)
        Me.IDLabel.TabIndex = 2
        Me.IDLabel.Text = "ID:"
        '
        'IDTextBox
        '
        Me.IDTextBox.Location = New System.Drawing.Point(90, 12)
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(215, 20)
        Me.IDTextBox.TabIndex = 3
        '
        'NameTextBox
        '
        Me.NameTextBox.Location = New System.Drawing.Point(90, 37)
        Me.NameTextBox.Name = "NameTextBox"
        Me.NameTextBox.Size = New System.Drawing.Size(215, 20)
        Me.NameTextBox.TabIndex = 5
        '
        'NameLabel
        '
        Me.NameLabel.AutoSize = True
        Me.NameLabel.Location = New System.Drawing.Point(12, 40)
        Me.NameLabel.Name = "NameLabel"
        Me.NameLabel.Size = New System.Drawing.Size(38, 13)
        Me.NameLabel.TabIndex = 4
        Me.NameLabel.Text = "Name:"
        '
        'InventoryIDTextBox
        '
        Me.InventoryIDTextBox.Location = New System.Drawing.Point(90, 62)
        Me.InventoryIDTextBox.Name = "InventoryIDTextBox"
        Me.InventoryIDTextBox.ReadOnly = True
        Me.InventoryIDTextBox.Size = New System.Drawing.Size(215, 20)
        Me.InventoryIDTextBox.TabIndex = 7
        '
        'InventoryIDLabel
        '
        Me.InventoryIDLabel.AutoSize = True
        Me.InventoryIDLabel.Location = New System.Drawing.Point(12, 65)
        Me.InventoryIDLabel.Name = "InventoryIDLabel"
        Me.InventoryIDLabel.Size = New System.Drawing.Size(68, 13)
        Me.InventoryIDLabel.TabIndex = 6
        Me.InventoryIDLabel.Text = "Inventory ID:"
        '
        'EquipmentIDTextBox
        '
        Me.EquipmentIDTextBox.Location = New System.Drawing.Point(90, 87)
        Me.EquipmentIDTextBox.Name = "EquipmentIDTextBox"
        Me.EquipmentIDTextBox.ReadOnly = True
        Me.EquipmentIDTextBox.Size = New System.Drawing.Size(215, 20)
        Me.EquipmentIDTextBox.TabIndex = 9
        '
        'EquipmentIDLabel
        '
        Me.EquipmentIDLabel.AutoSize = True
        Me.EquipmentIDLabel.Location = New System.Drawing.Point(12, 90)
        Me.EquipmentIDLabel.Name = "EquipmentIDLabel"
        Me.EquipmentIDLabel.Size = New System.Drawing.Size(74, 13)
        Me.EquipmentIDLabel.TabIndex = 8
        Me.EquipmentIDLabel.Text = "Equipment ID:"
        '
        'PositionTextBox
        '
        Me.PositionTextBox.Location = New System.Drawing.Point(90, 112)
        Me.PositionTextBox.Name = "PositionTextBox"
        Me.PositionTextBox.Size = New System.Drawing.Size(215, 20)
        Me.PositionTextBox.TabIndex = 11
        '
        'PositionLabel
        '
        Me.PositionLabel.AutoSize = True
        Me.PositionLabel.Location = New System.Drawing.Point(12, 115)
        Me.PositionLabel.Name = "PositionLabel"
        Me.PositionLabel.Size = New System.Drawing.Size(47, 13)
        Me.PositionLabel.TabIndex = 10
        Me.PositionLabel.Text = "Position:"
        '
        'RotationTextBox
        '
        Me.RotationTextBox.Location = New System.Drawing.Point(90, 137)
        Me.RotationTextBox.Name = "RotationTextBox"
        Me.RotationTextBox.Size = New System.Drawing.Size(215, 20)
        Me.RotationTextBox.TabIndex = 13
        '
        'RotationLabel
        '
        Me.RotationLabel.AutoSize = True
        Me.RotationLabel.Location = New System.Drawing.Point(12, 140)
        Me.RotationLabel.Name = "RotationLabel"
        Me.RotationLabel.Size = New System.Drawing.Size(50, 13)
        Me.RotationLabel.TabIndex = 12
        Me.RotationLabel.Text = "Rotation:"
        '
        'OxygenTextBox
        '
        Me.OxygenTextBox.Location = New System.Drawing.Point(90, 162)
        Me.OxygenTextBox.Name = "OxygenTextBox"
        Me.OxygenTextBox.Size = New System.Drawing.Size(215, 20)
        Me.OxygenTextBox.TabIndex = 15
        '
        'OxygenLabel
        '
        Me.OxygenLabel.AutoSize = True
        Me.OxygenLabel.Location = New System.Drawing.Point(12, 165)
        Me.OxygenLabel.Name = "OxygenLabel"
        Me.OxygenLabel.Size = New System.Drawing.Size(46, 13)
        Me.OxygenLabel.TabIndex = 14
        Me.OxygenLabel.Text = "Oxygen:"
        '
        'ThirstTextBox
        '
        Me.ThirstTextBox.Location = New System.Drawing.Point(90, 187)
        Me.ThirstTextBox.Name = "ThirstTextBox"
        Me.ThirstTextBox.Size = New System.Drawing.Size(215, 20)
        Me.ThirstTextBox.TabIndex = 17
        '
        'ThirstLabel
        '
        Me.ThirstLabel.AutoSize = True
        Me.ThirstLabel.Location = New System.Drawing.Point(12, 190)
        Me.ThirstLabel.Name = "ThirstLabel"
        Me.ThirstLabel.Size = New System.Drawing.Size(36, 13)
        Me.ThirstLabel.TabIndex = 16
        Me.ThirstLabel.Text = "Thirst:"
        '
        'HealthTextBox
        '
        Me.HealthTextBox.Location = New System.Drawing.Point(90, 212)
        Me.HealthTextBox.Name = "HealthTextBox"
        Me.HealthTextBox.Size = New System.Drawing.Size(215, 20)
        Me.HealthTextBox.TabIndex = 19
        '
        'HealthLabel
        '
        Me.HealthLabel.AutoSize = True
        Me.HealthLabel.Location = New System.Drawing.Point(12, 215)
        Me.HealthLabel.Name = "HealthLabel"
        Me.HealthLabel.Size = New System.Drawing.Size(41, 13)
        Me.HealthLabel.TabIndex = 18
        Me.HealthLabel.Text = "Health:"
        '
        'ToxicTextBox
        '
        Me.ToxicTextBox.Location = New System.Drawing.Point(90, 237)
        Me.ToxicTextBox.Name = "ToxicTextBox"
        Me.ToxicTextBox.Size = New System.Drawing.Size(215, 20)
        Me.ToxicTextBox.TabIndex = 21
        '
        'ToxicLabel
        '
        Me.ToxicLabel.AutoSize = True
        Me.ToxicLabel.Location = New System.Drawing.Point(12, 240)
        Me.ToxicLabel.Name = "ToxicLabel"
        Me.ToxicLabel.Size = New System.Drawing.Size(36, 13)
        Me.ToxicLabel.TabIndex = 20
        Me.ToxicLabel.Text = "Toxic:"
        '
        'PlanetTextBox
        '
        Me.PlanetTextBox.Location = New System.Drawing.Point(90, 287)
        Me.PlanetTextBox.Name = "PlanetTextBox"
        Me.PlanetTextBox.ReadOnly = True
        Me.PlanetTextBox.Size = New System.Drawing.Size(215, 20)
        Me.PlanetTextBox.TabIndex = 25
        '
        'PlanetLabel
        '
        Me.PlanetLabel.AutoSize = True
        Me.PlanetLabel.Location = New System.Drawing.Point(12, 290)
        Me.PlanetLabel.Name = "PlanetLabel"
        Me.PlanetLabel.Size = New System.Drawing.Size(40, 13)
        Me.PlanetLabel.TabIndex = 24
        Me.PlanetLabel.Text = "Planet:"
        '
        'HostCheckBox
        '
        Me.HostCheckBox.AutoSize = True
        Me.HostCheckBox.Enabled = False
        Me.HostCheckBox.Location = New System.Drawing.Point(15, 264)
        Me.HostCheckBox.Name = "HostCheckBox"
        Me.HostCheckBox.Size = New System.Drawing.Size(48, 17)
        Me.HostCheckBox.TabIndex = 26
        Me.HostCheckBox.Text = "Host"
        Me.HostCheckBox.UseVisualStyleBackColor = True
        '
        'PlayerEditForm
        '
        Me.AcceptButton = Me.ConfirmEditButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.CancelEditButton
        Me.ClientSize = New System.Drawing.Size(316, 347)
        Me.ControlBox = False
        Me.Controls.Add(Me.HostCheckBox)
        Me.Controls.Add(Me.PlanetTextBox)
        Me.Controls.Add(Me.PlanetLabel)
        Me.Controls.Add(Me.ToxicTextBox)
        Me.Controls.Add(Me.ToxicLabel)
        Me.Controls.Add(Me.HealthTextBox)
        Me.Controls.Add(Me.HealthLabel)
        Me.Controls.Add(Me.ThirstTextBox)
        Me.Controls.Add(Me.ThirstLabel)
        Me.Controls.Add(Me.OxygenTextBox)
        Me.Controls.Add(Me.OxygenLabel)
        Me.Controls.Add(Me.RotationTextBox)
        Me.Controls.Add(Me.RotationLabel)
        Me.Controls.Add(Me.PositionTextBox)
        Me.Controls.Add(Me.PositionLabel)
        Me.Controls.Add(Me.EquipmentIDTextBox)
        Me.Controls.Add(Me.EquipmentIDLabel)
        Me.Controls.Add(Me.InventoryIDTextBox)
        Me.Controls.Add(Me.InventoryIDLabel)
        Me.Controls.Add(Me.NameTextBox)
        Me.Controls.Add(Me.NameLabel)
        Me.Controls.Add(Me.IDTextBox)
        Me.Controls.Add(Me.IDLabel)
        Me.Controls.Add(Me.ConfirmEditButton)
        Me.Controls.Add(Me.CancelEditButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "PlayerEditForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "The Planet Crafter - Player Editor"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CancelEditButton As Button
    Friend WithEvents ConfirmEditButton As Button
    Friend WithEvents IDLabel As Label
    Friend WithEvents IDTextBox As TextBox
    Friend WithEvents NameTextBox As TextBox
    Friend WithEvents NameLabel As Label
    Friend WithEvents InventoryIDTextBox As TextBox
    Friend WithEvents InventoryIDLabel As Label
    Friend WithEvents EquipmentIDTextBox As TextBox
    Friend WithEvents EquipmentIDLabel As Label
    Friend WithEvents PositionTextBox As TextBox
    Friend WithEvents PositionLabel As Label
    Friend WithEvents RotationTextBox As TextBox
    Friend WithEvents RotationLabel As Label
    Friend WithEvents OxygenTextBox As TextBox
    Friend WithEvents OxygenLabel As Label
    Friend WithEvents ThirstTextBox As TextBox
    Friend WithEvents ThirstLabel As Label
    Friend WithEvents HealthTextBox As TextBox
    Friend WithEvents HealthLabel As Label
    Friend WithEvents ToxicTextBox As TextBox
    Friend WithEvents ToxicLabel As Label
    Friend WithEvents PlanetTextBox As TextBox
    Friend WithEvents PlanetLabel As Label
    Friend WithEvents HostCheckBox As CheckBox
End Class
