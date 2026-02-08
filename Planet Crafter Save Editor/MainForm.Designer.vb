<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.OpenSaveDialog = New System.Windows.Forms.OpenFileDialog()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.MainPage = New System.Windows.Forms.TabPage()
        Me.SaveAsButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.ReloadButton = New System.Windows.Forms.Button()
        Me.LoadButton = New System.Windows.Forms.Button()
        Me.HasPlayedIntroCheckBox = New System.Windows.Forms.CheckBox()
        Me.WorldSeedTextBox = New System.Windows.Forms.TextBox()
        Me.WorldSeedLabel = New System.Windows.Forms.Label()
        Me.PlanetTextBox = New System.Windows.Forms.TextBox()
        Me.PlanetLabel = New System.Windows.Forms.Label()
        Me.PreInterplanetarySave = New System.Windows.Forms.CheckBox()
        Me.StartingLocationTextBox = New System.Windows.Forms.TextBox()
        Me.StartingLocationLabel = New System.Windows.Forms.Label()
        Me.ModdedCheckBox = New System.Windows.Forms.CheckBox()
        Me.VersionTextBox = New System.Windows.Forms.TextBox()
        Me.VersionLabel = New System.Windows.Forms.Label()
        Me.DisplayNameTextBox = New System.Windows.Forms.TextBox()
        Me.DisplayNameLabel = New System.Windows.Forms.Label()
        Me.DifficultyTabPage = New System.Windows.Forms.TabPage()
        Me.ModeLabel = New System.Windows.Forms.Label()
        Me.ModeComboBox = New System.Windows.Forms.ComboBox()
        Me.DyingConsequencesLabel = New System.Windows.Forms.Label()
        Me.DyingConsequencesComboBox = New System.Windows.Forms.ComboBox()
        Me.MultiplayerModifierValueLabel = New System.Windows.Forms.Label()
        Me.MultiplayerModifierLabel = New System.Windows.Forms.Label()
        Me.Difficulty_MultiplayerModifier = New System.Windows.Forms.TrackBar()
        Me.MeteoOccurenceValueLabel = New System.Windows.Forms.Label()
        Me.MeteoOccurenceLabel = New System.Windows.Forms.Label()
        Me.Difficulty_MeteoOccurence = New System.Windows.Forms.TrackBar()
        Me.GaugeDrainValueLabel = New System.Windows.Forms.Label()
        Me.GaugeDrainLabel = New System.Windows.Forms.Label()
        Me.Difficulty_GaugeDrain = New System.Windows.Forms.TrackBar()
        Me.PowerConsumptionValueLabel = New System.Windows.Forms.Label()
        Me.PowerConsumptionLabel = New System.Windows.Forms.Label()
        Me.Difficulty_PowerConsumption = New System.Windows.Forms.TrackBar()
        Me.Difficulty_UnlockedDrones = New System.Windows.Forms.CheckBox()
        Me.TerraformationPaceValueLabel = New System.Windows.Forms.Label()
        Me.TerraformationPaceLabel = New System.Windows.Forms.Label()
        Me.Difficulty_TerraformationPace = New System.Windows.Forms.TrackBar()
        Me.Difficulty_RandomizeMineables = New System.Windows.Forms.CheckBox()
        Me.Difficulty_FreeCrafting = New System.Windows.Forms.CheckBox()
        Me.Difficulty_UnlockedEverything = New System.Windows.Forms.CheckBox()
        Me.Difficulty_UnlockedAutocrafter = New System.Windows.Forms.CheckBox()
        Me.Difficulty_UnlockedTeleporters = New System.Windows.Forms.CheckBox()
        Me.Difficulty_UnlockedOreExtractors = New System.Windows.Forms.CheckBox()
        Me.Difficulty_UnlockedSpaceTrading = New System.Windows.Forms.CheckBox()
        Me.StatisticsTabPage = New System.Windows.Forms.TabPage()
        Me.TerraTokenAllTimeTextBox = New System.Windows.Forms.TextBox()
        Me.TerraTokenAllTimeLabel = New System.Windows.Forms.Label()
        Me.TerraTokenTextBox = New System.Windows.Forms.TextBox()
        Me.TerraTokenLabel = New System.Windows.Forms.Label()
        Me.PurificationTextBox = New System.Windows.Forms.TextBox()
        Me.PurificationLabel = New System.Windows.Forms.Label()
        Me.AnimalsTextBox = New System.Windows.Forms.TextBox()
        Me.AnimalsLabel = New System.Windows.Forms.Label()
        Me.InsectsTextBox = New System.Windows.Forms.TextBox()
        Me.InsectsLabel = New System.Windows.Forms.Label()
        Me.PlantsTextBox = New System.Windows.Forms.TextBox()
        Me.PlantsLabel = New System.Windows.Forms.Label()
        Me.PressureTextBox = New System.Windows.Forms.TextBox()
        Me.PressureLabel = New System.Windows.Forms.Label()
        Me.HeatTextBox = New System.Windows.Forms.TextBox()
        Me.HeatLabel = New System.Windows.Forms.Label()
        Me.OxygenTextBox = New System.Windows.Forms.TextBox()
        Me.OxygenLabel = New System.Windows.Forms.Label()
        Me.Unlocks1TabPage = New System.Windows.Forms.TabPage()
        Me.Unlock_VehicleLights2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketMap3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolDeconstruct2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MapChipCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleInventorySize2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleOxygen1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_DisplayCaseCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleEquipmentSize2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleSpeed2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolMineSpeed4CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketMap2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_FenceCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_PinChip2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Jetpack2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_BootsSpeed3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketInformations1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Destructor1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Pod4xCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_InsideLamp1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketMap1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolLight2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_ScreenMap1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolMineSpeed2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RecyclingMachineCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_BootsSpeed1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolMineSpeed1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolMineSpeed3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_podAngleCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_BootsSpeed2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_HudCompassCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlocks2TabPage = New System.Windows.Forms.TabPage()
        Me.Unlock_PinChip3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolLight3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_MultiToolDeconstruct3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Vault1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Server1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleSpeed3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketInformations2CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_ExplosiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketMap4CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_TradePlatform1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_VehicleInventorySize3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_Jetpack3CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_SkinDisplayerCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_FlareCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_RocketDrones1CheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_WallInsideCheckBox = New System.Windows.Forms.CheckBox()
        Me.Unlock_HudChipCleanConstructionCheckBox = New System.Windows.Forms.CheckBox()
        Me.PlayersTabPage = New System.Windows.Forms.TabPage()
        Me.SaveAsSaveDialog = New System.Windows.Forms.SaveFileDialog()
        Me.PlayersListView = New System.Windows.Forms.ListView()
        Me.IDColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.NameColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.InventoryIDColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.EquipmentIDColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.PositionColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.RotationColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.OxygenColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ThirstColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.HealthColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ToxicColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.HostColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.PlanetColumnHeader = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.StatusStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.MainPage.SuspendLayout()
        Me.DifficultyTabPage.SuspendLayout()
        CType(Me.Difficulty_MultiplayerModifier, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Difficulty_MeteoOccurence, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Difficulty_GaugeDrain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Difficulty_PowerConsumption, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Difficulty_TerraformationPace, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatisticsTabPage.SuspendLayout()
        Me.Unlocks1TabPage.SuspendLayout()
        Me.Unlocks2TabPage.SuspendLayout()
        Me.PlayersTabPage.SuspendLayout()
        Me.SuspendLayout()
        '
        'OpenSaveDialog
        '
        Me.OpenSaveDialog.DefaultExt = "json"
        Me.OpenSaveDialog.FileName = "Default-1.json"
        Me.OpenSaveDialog.Filter = "The Planet Crafter Save File|*.json"
        Me.OpenSaveDialog.Title = "Select a 'The Planet Crafter' save file..."
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 238)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(493, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 0
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(0, 17)
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.MainPage)
        Me.TabControl1.Controls.Add(Me.DifficultyTabPage)
        Me.TabControl1.Controls.Add(Me.StatisticsTabPage)
        Me.TabControl1.Controls.Add(Me.Unlocks1TabPage)
        Me.TabControl1.Controls.Add(Me.Unlocks2TabPage)
        Me.TabControl1.Controls.Add(Me.PlayersTabPage)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(493, 238)
        Me.TabControl1.TabIndex = 1
        '
        'MainPage
        '
        Me.MainPage.BackColor = System.Drawing.SystemColors.Control
        Me.MainPage.Controls.Add(Me.SaveAsButton)
        Me.MainPage.Controls.Add(Me.SaveButton)
        Me.MainPage.Controls.Add(Me.ReloadButton)
        Me.MainPage.Controls.Add(Me.LoadButton)
        Me.MainPage.Controls.Add(Me.HasPlayedIntroCheckBox)
        Me.MainPage.Controls.Add(Me.WorldSeedTextBox)
        Me.MainPage.Controls.Add(Me.WorldSeedLabel)
        Me.MainPage.Controls.Add(Me.PlanetTextBox)
        Me.MainPage.Controls.Add(Me.PlanetLabel)
        Me.MainPage.Controls.Add(Me.PreInterplanetarySave)
        Me.MainPage.Controls.Add(Me.StartingLocationTextBox)
        Me.MainPage.Controls.Add(Me.StartingLocationLabel)
        Me.MainPage.Controls.Add(Me.ModdedCheckBox)
        Me.MainPage.Controls.Add(Me.VersionTextBox)
        Me.MainPage.Controls.Add(Me.VersionLabel)
        Me.MainPage.Controls.Add(Me.DisplayNameTextBox)
        Me.MainPage.Controls.Add(Me.DisplayNameLabel)
        Me.MainPage.Location = New System.Drawing.Point(4, 22)
        Me.MainPage.Name = "MainPage"
        Me.MainPage.Padding = New System.Windows.Forms.Padding(3)
        Me.MainPage.Size = New System.Drawing.Size(485, 212)
        Me.MainPage.TabIndex = 0
        Me.MainPage.Text = "Main"
        '
        'SaveAsButton
        '
        Me.SaveAsButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SaveAsButton.Location = New System.Drawing.Point(405, 184)
        Me.SaveAsButton.Name = "SaveAsButton"
        Me.SaveAsButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveAsButton.TabIndex = 40
        Me.SaveAsButton.Text = "Save as..."
        Me.SaveAsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SaveAsButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SaveButton.Location = New System.Drawing.Point(405, 159)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 39
        Me.SaveButton.Text = "Save"
        Me.SaveButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'ReloadButton
        '
        Me.ReloadButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ReloadButton.Location = New System.Drawing.Point(405, 134)
        Me.ReloadButton.Name = "ReloadButton"
        Me.ReloadButton.Size = New System.Drawing.Size(75, 23)
        Me.ReloadButton.TabIndex = 38
        Me.ReloadButton.Text = "Reload"
        Me.ReloadButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ReloadButton.UseVisualStyleBackColor = True
        '
        'LoadButton
        '
        Me.LoadButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LoadButton.Location = New System.Drawing.Point(405, 109)
        Me.LoadButton.Name = "LoadButton"
        Me.LoadButton.Size = New System.Drawing.Size(75, 23)
        Me.LoadButton.TabIndex = 37
        Me.LoadButton.Text = "Load..."
        Me.LoadButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LoadButton.UseVisualStyleBackColor = True
        '
        'HasPlayedIntroCheckBox
        '
        Me.HasPlayedIntroCheckBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HasPlayedIntroCheckBox.AutoSize = True
        Me.HasPlayedIntroCheckBox.Enabled = False
        Me.HasPlayedIntroCheckBox.Location = New System.Drawing.Point(334, 31)
        Me.HasPlayedIntroCheckBox.Name = "HasPlayedIntroCheckBox"
        Me.HasPlayedIntroCheckBox.Size = New System.Drawing.Size(104, 17)
        Me.HasPlayedIntroCheckBox.TabIndex = 36
        Me.HasPlayedIntroCheckBox.Text = "Has Played Intro"
        Me.HasPlayedIntroCheckBox.UseVisualStyleBackColor = True
        '
        'WorldSeedTextBox
        '
        Me.WorldSeedTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WorldSeedTextBox.Location = New System.Drawing.Point(125, 133)
        Me.WorldSeedTextBox.Name = "WorldSeedTextBox"
        Me.WorldSeedTextBox.ReadOnly = True
        Me.WorldSeedTextBox.Size = New System.Drawing.Size(144, 20)
        Me.WorldSeedTextBox.TabIndex = 35
        '
        'WorldSeedLabel
        '
        Me.WorldSeedLabel.AutoSize = True
        Me.WorldSeedLabel.Location = New System.Drawing.Point(8, 136)
        Me.WorldSeedLabel.Name = "WorldSeedLabel"
        Me.WorldSeedLabel.Size = New System.Drawing.Size(66, 13)
        Me.WorldSeedLabel.TabIndex = 34
        Me.WorldSeedLabel.Text = "World Seed:"
        '
        'PlanetTextBox
        '
        Me.PlanetTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PlanetTextBox.Location = New System.Drawing.Point(125, 83)
        Me.PlanetTextBox.Name = "PlanetTextBox"
        Me.PlanetTextBox.ReadOnly = True
        Me.PlanetTextBox.Size = New System.Drawing.Size(144, 20)
        Me.PlanetTextBox.TabIndex = 33
        '
        'PlanetLabel
        '
        Me.PlanetLabel.AutoSize = True
        Me.PlanetLabel.Location = New System.Drawing.Point(8, 86)
        Me.PlanetLabel.Name = "PlanetLabel"
        Me.PlanetLabel.Size = New System.Drawing.Size(40, 13)
        Me.PlanetLabel.TabIndex = 32
        Me.PlanetLabel.Text = "Planet:"
        '
        'PreInterplanetarySave
        '
        Me.PreInterplanetarySave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PreInterplanetarySave.AutoSize = True
        Me.PreInterplanetarySave.Enabled = False
        Me.PreInterplanetarySave.Location = New System.Drawing.Point(334, 52)
        Me.PreInterplanetarySave.Name = "PreInterplanetarySave"
        Me.PreInterplanetarySave.Size = New System.Drawing.Size(137, 17)
        Me.PreInterplanetarySave.TabIndex = 31
        Me.PreInterplanetarySave.Text = "Pre Interplanetary Save"
        Me.PreInterplanetarySave.UseVisualStyleBackColor = True
        '
        'StartingLocationTextBox
        '
        Me.StartingLocationTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.StartingLocationTextBox.Location = New System.Drawing.Point(125, 108)
        Me.StartingLocationTextBox.Name = "StartingLocationTextBox"
        Me.StartingLocationTextBox.ReadOnly = True
        Me.StartingLocationTextBox.Size = New System.Drawing.Size(144, 20)
        Me.StartingLocationTextBox.TabIndex = 30
        '
        'StartingLocationLabel
        '
        Me.StartingLocationLabel.AutoSize = True
        Me.StartingLocationLabel.Location = New System.Drawing.Point(8, 111)
        Me.StartingLocationLabel.Name = "StartingLocationLabel"
        Me.StartingLocationLabel.Size = New System.Drawing.Size(90, 13)
        Me.StartingLocationLabel.TabIndex = 29
        Me.StartingLocationLabel.Text = "Starting Location:"
        '
        'ModdedCheckBox
        '
        Me.ModdedCheckBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ModdedCheckBox.AutoSize = True
        Me.ModdedCheckBox.Location = New System.Drawing.Point(334, 10)
        Me.ModdedCheckBox.Name = "ModdedCheckBox"
        Me.ModdedCheckBox.Size = New System.Drawing.Size(65, 17)
        Me.ModdedCheckBox.TabIndex = 4
        Me.ModdedCheckBox.Text = "Modded"
        Me.ModdedCheckBox.UseVisualStyleBackColor = True
        '
        'VersionTextBox
        '
        Me.VersionTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.VersionTextBox.Location = New System.Drawing.Point(125, 33)
        Me.VersionTextBox.Name = "VersionTextBox"
        Me.VersionTextBox.Size = New System.Drawing.Size(144, 20)
        Me.VersionTextBox.TabIndex = 3
        '
        'VersionLabel
        '
        Me.VersionLabel.AutoSize = True
        Me.VersionLabel.Location = New System.Drawing.Point(8, 36)
        Me.VersionLabel.Name = "VersionLabel"
        Me.VersionLabel.Size = New System.Drawing.Size(45, 13)
        Me.VersionLabel.TabIndex = 2
        Me.VersionLabel.Text = "Version:"
        '
        'DisplayNameTextBox
        '
        Me.DisplayNameTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisplayNameTextBox.Location = New System.Drawing.Point(125, 8)
        Me.DisplayNameTextBox.Name = "DisplayNameTextBox"
        Me.DisplayNameTextBox.Size = New System.Drawing.Size(144, 20)
        Me.DisplayNameTextBox.TabIndex = 1
        '
        'DisplayNameLabel
        '
        Me.DisplayNameLabel.AutoSize = True
        Me.DisplayNameLabel.Location = New System.Drawing.Point(8, 11)
        Me.DisplayNameLabel.Name = "DisplayNameLabel"
        Me.DisplayNameLabel.Size = New System.Drawing.Size(75, 13)
        Me.DisplayNameLabel.TabIndex = 0
        Me.DisplayNameLabel.Text = "Display Name:"
        '
        'DifficultyTabPage
        '
        Me.DifficultyTabPage.BackColor = System.Drawing.SystemColors.Control
        Me.DifficultyTabPage.Controls.Add(Me.ModeLabel)
        Me.DifficultyTabPage.Controls.Add(Me.ModeComboBox)
        Me.DifficultyTabPage.Controls.Add(Me.DyingConsequencesLabel)
        Me.DifficultyTabPage.Controls.Add(Me.DyingConsequencesComboBox)
        Me.DifficultyTabPage.Controls.Add(Me.MultiplayerModifierValueLabel)
        Me.DifficultyTabPage.Controls.Add(Me.MultiplayerModifierLabel)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_MultiplayerModifier)
        Me.DifficultyTabPage.Controls.Add(Me.MeteoOccurenceValueLabel)
        Me.DifficultyTabPage.Controls.Add(Me.MeteoOccurenceLabel)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_MeteoOccurence)
        Me.DifficultyTabPage.Controls.Add(Me.GaugeDrainValueLabel)
        Me.DifficultyTabPage.Controls.Add(Me.GaugeDrainLabel)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_GaugeDrain)
        Me.DifficultyTabPage.Controls.Add(Me.PowerConsumptionValueLabel)
        Me.DifficultyTabPage.Controls.Add(Me.PowerConsumptionLabel)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_PowerConsumption)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedDrones)
        Me.DifficultyTabPage.Controls.Add(Me.TerraformationPaceValueLabel)
        Me.DifficultyTabPage.Controls.Add(Me.TerraformationPaceLabel)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_TerraformationPace)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_RandomizeMineables)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_FreeCrafting)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedEverything)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedAutocrafter)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedTeleporters)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedOreExtractors)
        Me.DifficultyTabPage.Controls.Add(Me.Difficulty_UnlockedSpaceTrading)
        Me.DifficultyTabPage.Location = New System.Drawing.Point(4, 22)
        Me.DifficultyTabPage.Name = "DifficultyTabPage"
        Me.DifficultyTabPage.Size = New System.Drawing.Size(485, 212)
        Me.DifficultyTabPage.TabIndex = 1
        Me.DifficultyTabPage.Text = "Difficulty"
        '
        'ModeLabel
        '
        Me.ModeLabel.AutoSize = True
        Me.ModeLabel.Location = New System.Drawing.Point(8, 11)
        Me.ModeLabel.Name = "ModeLabel"
        Me.ModeLabel.Size = New System.Drawing.Size(37, 13)
        Me.ModeLabel.TabIndex = 27
        Me.ModeLabel.Text = "Mode:"
        '
        'ModeComboBox
        '
        Me.ModeComboBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ModeComboBox.FormattingEnabled = True
        Me.ModeComboBox.Items.AddRange(New Object() {"Chill", "Standard", "Intense", "Hardcore", "Creative", "Custom"})
        Me.ModeComboBox.Location = New System.Drawing.Point(125, 8)
        Me.ModeComboBox.Name = "ModeComboBox"
        Me.ModeComboBox.Size = New System.Drawing.Size(143, 21)
        Me.ModeComboBox.TabIndex = 26
        '
        'DyingConsequencesLabel
        '
        Me.DyingConsequencesLabel.AutoSize = True
        Me.DyingConsequencesLabel.Location = New System.Drawing.Point(8, 36)
        Me.DyingConsequencesLabel.Name = "DyingConsequencesLabel"
        Me.DyingConsequencesLabel.Size = New System.Drawing.Size(111, 13)
        Me.DyingConsequencesLabel.TabIndex = 25
        Me.DyingConsequencesLabel.Text = "Dying Consequences:"
        '
        'DyingConsequencesComboBox
        '
        Me.DyingConsequencesComboBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DyingConsequencesComboBox.FormattingEnabled = True
        Me.DyingConsequencesComboBox.Items.AddRange(New Object() {"No Consequences", "Drop Some Items", "Drop All Items", "Delete Save File"})
        Me.DyingConsequencesComboBox.Location = New System.Drawing.Point(125, 33)
        Me.DyingConsequencesComboBox.Name = "DyingConsequencesComboBox"
        Me.DyingConsequencesComboBox.Size = New System.Drawing.Size(143, 21)
        Me.DyingConsequencesComboBox.TabIndex = 24
        '
        'MultiplayerModifierValueLabel
        '
        Me.MultiplayerModifierValueLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MultiplayerModifierValueLabel.AutoSize = True
        Me.MultiplayerModifierValueLabel.Location = New System.Drawing.Point(246, 185)
        Me.MultiplayerModifierValueLabel.Name = "MultiplayerModifierValueLabel"
        Me.MultiplayerModifierValueLabel.Size = New System.Drawing.Size(22, 13)
        Me.MultiplayerModifierValueLabel.TabIndex = 23
        Me.MultiplayerModifierValueLabel.Text = "0.0"
        Me.MultiplayerModifierValueLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'MultiplayerModifierLabel
        '
        Me.MultiplayerModifierLabel.AutoSize = True
        Me.MultiplayerModifierLabel.Location = New System.Drawing.Point(8, 185)
        Me.MultiplayerModifierLabel.Name = "MultiplayerModifierLabel"
        Me.MultiplayerModifierLabel.Size = New System.Drawing.Size(100, 13)
        Me.MultiplayerModifierLabel.TabIndex = 22
        Me.MultiplayerModifierLabel.Text = "Multiplayer Modifier:"
        '
        'Difficulty_MultiplayerModifier
        '
        Me.Difficulty_MultiplayerModifier.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_MultiplayerModifier.AutoSize = False
        Me.Difficulty_MultiplayerModifier.LargeChange = 1
        Me.Difficulty_MultiplayerModifier.Location = New System.Drawing.Point(121, 182)
        Me.Difficulty_MultiplayerModifier.Maximum = 20
        Me.Difficulty_MultiplayerModifier.Name = "Difficulty_MultiplayerModifier"
        Me.Difficulty_MultiplayerModifier.Size = New System.Drawing.Size(120, 21)
        Me.Difficulty_MultiplayerModifier.TabIndex = 21
        Me.Difficulty_MultiplayerModifier.TickStyle = System.Windows.Forms.TickStyle.None
        '
        'MeteoOccurenceValueLabel
        '
        Me.MeteoOccurenceValueLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MeteoOccurenceValueLabel.AutoSize = True
        Me.MeteoOccurenceValueLabel.Location = New System.Drawing.Point(246, 160)
        Me.MeteoOccurenceValueLabel.Name = "MeteoOccurenceValueLabel"
        Me.MeteoOccurenceValueLabel.Size = New System.Drawing.Size(22, 13)
        Me.MeteoOccurenceValueLabel.TabIndex = 20
        Me.MeteoOccurenceValueLabel.Text = "1.0"
        Me.MeteoOccurenceValueLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'MeteoOccurenceLabel
        '
        Me.MeteoOccurenceLabel.AutoSize = True
        Me.MeteoOccurenceLabel.Location = New System.Drawing.Point(8, 160)
        Me.MeteoOccurenceLabel.Name = "MeteoOccurenceLabel"
        Me.MeteoOccurenceLabel.Size = New System.Drawing.Size(96, 13)
        Me.MeteoOccurenceLabel.TabIndex = 19
        Me.MeteoOccurenceLabel.Text = "Meteo Occurence:"
        '
        'Difficulty_MeteoOccurence
        '
        Me.Difficulty_MeteoOccurence.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_MeteoOccurence.AutoSize = False
        Me.Difficulty_MeteoOccurence.LargeChange = 1
        Me.Difficulty_MeteoOccurence.Location = New System.Drawing.Point(120, 157)
        Me.Difficulty_MeteoOccurence.Maximum = 20
        Me.Difficulty_MeteoOccurence.Name = "Difficulty_MeteoOccurence"
        Me.Difficulty_MeteoOccurence.Size = New System.Drawing.Size(121, 21)
        Me.Difficulty_MeteoOccurence.TabIndex = 18
        Me.Difficulty_MeteoOccurence.TickStyle = System.Windows.Forms.TickStyle.None
        Me.Difficulty_MeteoOccurence.Value = 20
        '
        'GaugeDrainValueLabel
        '
        Me.GaugeDrainValueLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GaugeDrainValueLabel.AutoSize = True
        Me.GaugeDrainValueLabel.Location = New System.Drawing.Point(246, 136)
        Me.GaugeDrainValueLabel.Name = "GaugeDrainValueLabel"
        Me.GaugeDrainValueLabel.Size = New System.Drawing.Size(22, 13)
        Me.GaugeDrainValueLabel.TabIndex = 17
        Me.GaugeDrainValueLabel.Text = "1.0"
        Me.GaugeDrainValueLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'GaugeDrainLabel
        '
        Me.GaugeDrainLabel.AutoSize = True
        Me.GaugeDrainLabel.Location = New System.Drawing.Point(8, 136)
        Me.GaugeDrainLabel.Name = "GaugeDrainLabel"
        Me.GaugeDrainLabel.Size = New System.Drawing.Size(70, 13)
        Me.GaugeDrainLabel.TabIndex = 16
        Me.GaugeDrainLabel.Text = "Gauge Drain:"
        '
        'Difficulty_GaugeDrain
        '
        Me.Difficulty_GaugeDrain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_GaugeDrain.AutoSize = False
        Me.Difficulty_GaugeDrain.LargeChange = 1
        Me.Difficulty_GaugeDrain.Location = New System.Drawing.Point(121, 133)
        Me.Difficulty_GaugeDrain.Maximum = 20
        Me.Difficulty_GaugeDrain.Name = "Difficulty_GaugeDrain"
        Me.Difficulty_GaugeDrain.Size = New System.Drawing.Size(120, 21)
        Me.Difficulty_GaugeDrain.TabIndex = 15
        Me.Difficulty_GaugeDrain.TickStyle = System.Windows.Forms.TickStyle.None
        Me.Difficulty_GaugeDrain.Value = 20
        '
        'PowerConsumptionValueLabel
        '
        Me.PowerConsumptionValueLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PowerConsumptionValueLabel.AutoSize = True
        Me.PowerConsumptionValueLabel.Location = New System.Drawing.Point(246, 112)
        Me.PowerConsumptionValueLabel.Name = "PowerConsumptionValueLabel"
        Me.PowerConsumptionValueLabel.Size = New System.Drawing.Size(22, 13)
        Me.PowerConsumptionValueLabel.TabIndex = 14
        Me.PowerConsumptionValueLabel.Text = "1.0"
        Me.PowerConsumptionValueLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'PowerConsumptionLabel
        '
        Me.PowerConsumptionLabel.AutoSize = True
        Me.PowerConsumptionLabel.Location = New System.Drawing.Point(8, 111)
        Me.PowerConsumptionLabel.Name = "PowerConsumptionLabel"
        Me.PowerConsumptionLabel.Size = New System.Drawing.Size(104, 13)
        Me.PowerConsumptionLabel.TabIndex = 13
        Me.PowerConsumptionLabel.Text = "Power Consumption:"
        '
        'Difficulty_PowerConsumption
        '
        Me.Difficulty_PowerConsumption.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_PowerConsumption.AutoSize = False
        Me.Difficulty_PowerConsumption.LargeChange = 1
        Me.Difficulty_PowerConsumption.Location = New System.Drawing.Point(120, 109)
        Me.Difficulty_PowerConsumption.Maximum = 20
        Me.Difficulty_PowerConsumption.Name = "Difficulty_PowerConsumption"
        Me.Difficulty_PowerConsumption.Size = New System.Drawing.Size(121, 21)
        Me.Difficulty_PowerConsumption.TabIndex = 12
        Me.Difficulty_PowerConsumption.TickStyle = System.Windows.Forms.TickStyle.None
        Me.Difficulty_PowerConsumption.Value = 20
        '
        'Difficulty_UnlockedDrones
        '
        Me.Difficulty_UnlockedDrones.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedDrones.AutoSize = True
        Me.Difficulty_UnlockedDrones.Location = New System.Drawing.Point(334, 94)
        Me.Difficulty_UnlockedDrones.Name = "Difficulty_UnlockedDrones"
        Me.Difficulty_UnlockedDrones.Size = New System.Drawing.Size(109, 17)
        Me.Difficulty_UnlockedDrones.TabIndex = 11
        Me.Difficulty_UnlockedDrones.Text = "Unlocked Drones"
        Me.Difficulty_UnlockedDrones.UseVisualStyleBackColor = True
        '
        'TerraformationPaceValueLabel
        '
        Me.TerraformationPaceValueLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerraformationPaceValueLabel.AutoSize = True
        Me.TerraformationPaceValueLabel.Location = New System.Drawing.Point(246, 87)
        Me.TerraformationPaceValueLabel.Name = "TerraformationPaceValueLabel"
        Me.TerraformationPaceValueLabel.Size = New System.Drawing.Size(22, 13)
        Me.TerraformationPaceValueLabel.TabIndex = 10
        Me.TerraformationPaceValueLabel.Text = "1.0"
        Me.TerraformationPaceValueLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'TerraformationPaceLabel
        '
        Me.TerraformationPaceLabel.AutoSize = True
        Me.TerraformationPaceLabel.Location = New System.Drawing.Point(8, 87)
        Me.TerraformationPaceLabel.Name = "TerraformationPaceLabel"
        Me.TerraformationPaceLabel.Size = New System.Drawing.Size(106, 13)
        Me.TerraformationPaceLabel.TabIndex = 9
        Me.TerraformationPaceLabel.Text = "Terraformation Pace:"
        '
        'Difficulty_TerraformationPace
        '
        Me.Difficulty_TerraformationPace.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_TerraformationPace.AutoSize = False
        Me.Difficulty_TerraformationPace.LargeChange = 1
        Me.Difficulty_TerraformationPace.Location = New System.Drawing.Point(121, 84)
        Me.Difficulty_TerraformationPace.Maximum = 20
        Me.Difficulty_TerraformationPace.Minimum = 1
        Me.Difficulty_TerraformationPace.Name = "Difficulty_TerraformationPace"
        Me.Difficulty_TerraformationPace.Size = New System.Drawing.Size(120, 21)
        Me.Difficulty_TerraformationPace.TabIndex = 8
        Me.Difficulty_TerraformationPace.TickStyle = System.Windows.Forms.TickStyle.None
        Me.Difficulty_TerraformationPace.Value = 20
        '
        'Difficulty_RandomizeMineables
        '
        Me.Difficulty_RandomizeMineables.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_RandomizeMineables.AutoSize = True
        Me.Difficulty_RandomizeMineables.Location = New System.Drawing.Point(334, 157)
        Me.Difficulty_RandomizeMineables.Name = "Difficulty_RandomizeMineables"
        Me.Difficulty_RandomizeMineables.Size = New System.Drawing.Size(130, 17)
        Me.Difficulty_RandomizeMineables.TabIndex = 7
        Me.Difficulty_RandomizeMineables.Text = "Randomize Mineables"
        Me.Difficulty_RandomizeMineables.UseVisualStyleBackColor = True
        '
        'Difficulty_FreeCrafting
        '
        Me.Difficulty_FreeCrafting.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_FreeCrafting.AutoSize = True
        Me.Difficulty_FreeCrafting.Location = New System.Drawing.Point(334, 10)
        Me.Difficulty_FreeCrafting.Name = "Difficulty_FreeCrafting"
        Me.Difficulty_FreeCrafting.Size = New System.Drawing.Size(86, 17)
        Me.Difficulty_FreeCrafting.TabIndex = 5
        Me.Difficulty_FreeCrafting.Text = "Free Crafting"
        Me.Difficulty_FreeCrafting.UseVisualStyleBackColor = True
        '
        'Difficulty_UnlockedEverything
        '
        Me.Difficulty_UnlockedEverything.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedEverything.AutoSize = True
        Me.Difficulty_UnlockedEverything.Location = New System.Drawing.Point(334, 31)
        Me.Difficulty_UnlockedEverything.Name = "Difficulty_UnlockedEverything"
        Me.Difficulty_UnlockedEverything.Size = New System.Drawing.Size(125, 17)
        Me.Difficulty_UnlockedEverything.TabIndex = 4
        Me.Difficulty_UnlockedEverything.Text = "Unlocked Everything"
        Me.Difficulty_UnlockedEverything.UseVisualStyleBackColor = True
        '
        'Difficulty_UnlockedAutocrafter
        '
        Me.Difficulty_UnlockedAutocrafter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedAutocrafter.AutoSize = True
        Me.Difficulty_UnlockedAutocrafter.Location = New System.Drawing.Point(334, 136)
        Me.Difficulty_UnlockedAutocrafter.Name = "Difficulty_UnlockedAutocrafter"
        Me.Difficulty_UnlockedAutocrafter.Size = New System.Drawing.Size(127, 17)
        Me.Difficulty_UnlockedAutocrafter.TabIndex = 3
        Me.Difficulty_UnlockedAutocrafter.Text = "Unlocked Autocrafter"
        Me.Difficulty_UnlockedAutocrafter.UseVisualStyleBackColor = True
        '
        'Difficulty_UnlockedTeleporters
        '
        Me.Difficulty_UnlockedTeleporters.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedTeleporters.AutoSize = True
        Me.Difficulty_UnlockedTeleporters.Location = New System.Drawing.Point(334, 115)
        Me.Difficulty_UnlockedTeleporters.Name = "Difficulty_UnlockedTeleporters"
        Me.Difficulty_UnlockedTeleporters.Size = New System.Drawing.Size(128, 17)
        Me.Difficulty_UnlockedTeleporters.TabIndex = 2
        Me.Difficulty_UnlockedTeleporters.Text = "Unlocked Teleporters"
        Me.Difficulty_UnlockedTeleporters.UseVisualStyleBackColor = True
        '
        'Difficulty_UnlockedOreExtractors
        '
        Me.Difficulty_UnlockedOreExtractors.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedOreExtractors.AutoSize = True
        Me.Difficulty_UnlockedOreExtractors.Location = New System.Drawing.Point(334, 73)
        Me.Difficulty_UnlockedOreExtractors.Name = "Difficulty_UnlockedOreExtractors"
        Me.Difficulty_UnlockedOreExtractors.Size = New System.Drawing.Size(142, 17)
        Me.Difficulty_UnlockedOreExtractors.TabIndex = 1
        Me.Difficulty_UnlockedOreExtractors.Text = "Unlocked Ore Extractors"
        Me.Difficulty_UnlockedOreExtractors.UseVisualStyleBackColor = True
        '
        'Difficulty_UnlockedSpaceTrading
        '
        Me.Difficulty_UnlockedSpaceTrading.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Difficulty_UnlockedSpaceTrading.AutoSize = True
        Me.Difficulty_UnlockedSpaceTrading.Location = New System.Drawing.Point(334, 52)
        Me.Difficulty_UnlockedSpaceTrading.Name = "Difficulty_UnlockedSpaceTrading"
        Me.Difficulty_UnlockedSpaceTrading.Size = New System.Drawing.Size(145, 17)
        Me.Difficulty_UnlockedSpaceTrading.TabIndex = 0
        Me.Difficulty_UnlockedSpaceTrading.Text = "Unlocked Space Trading"
        Me.Difficulty_UnlockedSpaceTrading.UseVisualStyleBackColor = True
        '
        'StatisticsTabPage
        '
        Me.StatisticsTabPage.BackColor = System.Drawing.SystemColors.Control
        Me.StatisticsTabPage.Controls.Add(Me.TerraTokenAllTimeTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.TerraTokenAllTimeLabel)
        Me.StatisticsTabPage.Controls.Add(Me.TerraTokenTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.TerraTokenLabel)
        Me.StatisticsTabPage.Controls.Add(Me.PurificationTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.PurificationLabel)
        Me.StatisticsTabPage.Controls.Add(Me.AnimalsTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.AnimalsLabel)
        Me.StatisticsTabPage.Controls.Add(Me.InsectsTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.InsectsLabel)
        Me.StatisticsTabPage.Controls.Add(Me.PlantsTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.PlantsLabel)
        Me.StatisticsTabPage.Controls.Add(Me.PressureTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.PressureLabel)
        Me.StatisticsTabPage.Controls.Add(Me.HeatTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.HeatLabel)
        Me.StatisticsTabPage.Controls.Add(Me.OxygenTextBox)
        Me.StatisticsTabPage.Controls.Add(Me.OxygenLabel)
        Me.StatisticsTabPage.Location = New System.Drawing.Point(4, 22)
        Me.StatisticsTabPage.Name = "StatisticsTabPage"
        Me.StatisticsTabPage.Size = New System.Drawing.Size(485, 212)
        Me.StatisticsTabPage.TabIndex = 2
        Me.StatisticsTabPage.Text = "Statistics"
        '
        'TerraTokenAllTimeTextBox
        '
        Me.TerraTokenAllTimeTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerraTokenAllTimeTextBox.Location = New System.Drawing.Point(401, 33)
        Me.TerraTokenAllTimeTextBox.Name = "TerraTokenAllTimeTextBox"
        Me.TerraTokenAllTimeTextBox.Size = New System.Drawing.Size(76, 20)
        Me.TerraTokenAllTimeTextBox.TabIndex = 19
        '
        'TerraTokenAllTimeLabel
        '
        Me.TerraTokenAllTimeLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerraTokenAllTimeLabel.AutoSize = True
        Me.TerraTokenAllTimeLabel.Location = New System.Drawing.Point(275, 36)
        Me.TerraTokenAllTimeLabel.Name = "TerraTokenAllTimeLabel"
        Me.TerraTokenAllTimeLabel.Size = New System.Drawing.Size(120, 13)
        Me.TerraTokenAllTimeLabel.TabIndex = 18
        Me.TerraTokenAllTimeLabel.Text = "Terra Tokens (All Time):"
        '
        'TerraTokenTextBox
        '
        Me.TerraTokenTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerraTokenTextBox.Location = New System.Drawing.Point(401, 8)
        Me.TerraTokenTextBox.Name = "TerraTokenTextBox"
        Me.TerraTokenTextBox.Size = New System.Drawing.Size(76, 20)
        Me.TerraTokenTextBox.TabIndex = 17
        '
        'TerraTokenLabel
        '
        Me.TerraTokenLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerraTokenLabel.AutoSize = True
        Me.TerraTokenLabel.Location = New System.Drawing.Point(275, 11)
        Me.TerraTokenLabel.Name = "TerraTokenLabel"
        Me.TerraTokenLabel.Size = New System.Drawing.Size(74, 13)
        Me.TerraTokenLabel.TabIndex = 16
        Me.TerraTokenLabel.Text = "Terra Tokens:"
        '
        'PurificationTextBox
        '
        Me.PurificationTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PurificationTextBox.Location = New System.Drawing.Point(125, 158)
        Me.PurificationTextBox.Name = "PurificationTextBox"
        Me.PurificationTextBox.Size = New System.Drawing.Size(144, 20)
        Me.PurificationTextBox.TabIndex = 15
        '
        'PurificationLabel
        '
        Me.PurificationLabel.AutoSize = True
        Me.PurificationLabel.Location = New System.Drawing.Point(8, 161)
        Me.PurificationLabel.Name = "PurificationLabel"
        Me.PurificationLabel.Size = New System.Drawing.Size(62, 13)
        Me.PurificationLabel.TabIndex = 14
        Me.PurificationLabel.Text = "Purification:"
        '
        'AnimalsTextBox
        '
        Me.AnimalsTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AnimalsTextBox.Location = New System.Drawing.Point(125, 133)
        Me.AnimalsTextBox.Name = "AnimalsTextBox"
        Me.AnimalsTextBox.Size = New System.Drawing.Size(144, 20)
        Me.AnimalsTextBox.TabIndex = 13
        '
        'AnimalsLabel
        '
        Me.AnimalsLabel.AutoSize = True
        Me.AnimalsLabel.Location = New System.Drawing.Point(8, 136)
        Me.AnimalsLabel.Name = "AnimalsLabel"
        Me.AnimalsLabel.Size = New System.Drawing.Size(46, 13)
        Me.AnimalsLabel.TabIndex = 12
        Me.AnimalsLabel.Text = "Animals:"
        '
        'InsectsTextBox
        '
        Me.InsectsTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InsectsTextBox.Location = New System.Drawing.Point(125, 108)
        Me.InsectsTextBox.Name = "InsectsTextBox"
        Me.InsectsTextBox.Size = New System.Drawing.Size(144, 20)
        Me.InsectsTextBox.TabIndex = 11
        '
        'InsectsLabel
        '
        Me.InsectsLabel.AutoSize = True
        Me.InsectsLabel.Location = New System.Drawing.Point(8, 111)
        Me.InsectsLabel.Name = "InsectsLabel"
        Me.InsectsLabel.Size = New System.Drawing.Size(44, 13)
        Me.InsectsLabel.TabIndex = 10
        Me.InsectsLabel.Text = "Insects:"
        '
        'PlantsTextBox
        '
        Me.PlantsTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PlantsTextBox.Location = New System.Drawing.Point(125, 83)
        Me.PlantsTextBox.Name = "PlantsTextBox"
        Me.PlantsTextBox.Size = New System.Drawing.Size(144, 20)
        Me.PlantsTextBox.TabIndex = 9
        '
        'PlantsLabel
        '
        Me.PlantsLabel.AutoSize = True
        Me.PlantsLabel.Location = New System.Drawing.Point(8, 86)
        Me.PlantsLabel.Name = "PlantsLabel"
        Me.PlantsLabel.Size = New System.Drawing.Size(39, 13)
        Me.PlantsLabel.TabIndex = 8
        Me.PlantsLabel.Text = "Plants:"
        '
        'PressureTextBox
        '
        Me.PressureTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PressureTextBox.Location = New System.Drawing.Point(125, 58)
        Me.PressureTextBox.Name = "PressureTextBox"
        Me.PressureTextBox.Size = New System.Drawing.Size(144, 20)
        Me.PressureTextBox.TabIndex = 7
        '
        'PressureLabel
        '
        Me.PressureLabel.AutoSize = True
        Me.PressureLabel.Location = New System.Drawing.Point(8, 61)
        Me.PressureLabel.Name = "PressureLabel"
        Me.PressureLabel.Size = New System.Drawing.Size(51, 13)
        Me.PressureLabel.TabIndex = 6
        Me.PressureLabel.Text = "Pressure:"
        '
        'HeatTextBox
        '
        Me.HeatTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeatTextBox.Location = New System.Drawing.Point(125, 33)
        Me.HeatTextBox.Name = "HeatTextBox"
        Me.HeatTextBox.Size = New System.Drawing.Size(144, 20)
        Me.HeatTextBox.TabIndex = 5
        '
        'HeatLabel
        '
        Me.HeatLabel.AutoSize = True
        Me.HeatLabel.Location = New System.Drawing.Point(8, 36)
        Me.HeatLabel.Name = "HeatLabel"
        Me.HeatLabel.Size = New System.Drawing.Size(33, 13)
        Me.HeatLabel.TabIndex = 4
        Me.HeatLabel.Text = "Heat:"
        '
        'OxygenTextBox
        '
        Me.OxygenTextBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OxygenTextBox.Location = New System.Drawing.Point(125, 8)
        Me.OxygenTextBox.Name = "OxygenTextBox"
        Me.OxygenTextBox.Size = New System.Drawing.Size(144, 20)
        Me.OxygenTextBox.TabIndex = 3
        '
        'OxygenLabel
        '
        Me.OxygenLabel.AutoSize = True
        Me.OxygenLabel.Location = New System.Drawing.Point(8, 11)
        Me.OxygenLabel.Name = "OxygenLabel"
        Me.OxygenLabel.Size = New System.Drawing.Size(46, 13)
        Me.OxygenLabel.TabIndex = 2
        Me.OxygenLabel.Text = "Oxygen:"
        '
        'Unlocks1TabPage
        '
        Me.Unlocks1TabPage.BackColor = System.Drawing.SystemColors.Control
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_VehicleLights2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_RocketMap3CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolDeconstruct2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MapChipCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_VehicleInventorySize2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_VehicleOxygen1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_DisplayCaseCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_VehicleEquipmentSize2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_VehicleSpeed2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolMineSpeed4CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_RocketMap2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_FenceCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_PinChip2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_Jetpack2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_BootsSpeed3CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_RocketInformations1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_Destructor1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_Pod4xCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_InsideLamp1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_RocketMap1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolLight2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_ScreenMap1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolMineSpeed2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_RecyclingMachineCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_BootsSpeed1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolMineSpeed1CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_MultiToolMineSpeed3CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_podAngleCheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_BootsSpeed2CheckBox)
        Me.Unlocks1TabPage.Controls.Add(Me.Unlock_HudCompassCheckBox)
        Me.Unlocks1TabPage.Location = New System.Drawing.Point(4, 22)
        Me.Unlocks1TabPage.Name = "Unlocks1TabPage"
        Me.Unlocks1TabPage.Size = New System.Drawing.Size(485, 212)
        Me.Unlocks1TabPage.TabIndex = 3
        Me.Unlocks1TabPage.Text = "Unlocks 1"
        '
        'Unlock_VehicleLights2CheckBox
        '
        Me.Unlock_VehicleLights2CheckBox.AutoSize = True
        Me.Unlock_VehicleLights2CheckBox.Location = New System.Drawing.Point(294, 190)
        Me.Unlock_VehicleLights2CheckBox.Name = "Unlock_VehicleLights2CheckBox"
        Me.Unlock_VehicleLights2CheckBox.Size = New System.Drawing.Size(101, 17)
        Me.Unlock_VehicleLights2CheckBox.TabIndex = 41
        Me.Unlock_VehicleLights2CheckBox.Text = "Vehicle Lights 2"
        Me.Unlock_VehicleLights2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketMap3CheckBox
        '
        Me.Unlock_RocketMap3CheckBox.AutoSize = True
        Me.Unlock_RocketMap3CheckBox.Location = New System.Drawing.Point(294, 170)
        Me.Unlock_RocketMap3CheckBox.Name = "Unlock_RocketMap3CheckBox"
        Me.Unlock_RocketMap3CheckBox.Size = New System.Drawing.Size(94, 17)
        Me.Unlock_RocketMap3CheckBox.TabIndex = 40
        Me.Unlock_RocketMap3CheckBox.Text = "Rocket Map 3"
        Me.Unlock_RocketMap3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolDeconstruct2CheckBox
        '
        Me.Unlock_MultiToolDeconstruct2CheckBox.AutoSize = True
        Me.Unlock_MultiToolDeconstruct2CheckBox.Location = New System.Drawing.Point(294, 150)
        Me.Unlock_MultiToolDeconstruct2CheckBox.Name = "Unlock_MultiToolDeconstruct2CheckBox"
        Me.Unlock_MultiToolDeconstruct2CheckBox.Size = New System.Drawing.Size(139, 17)
        Me.Unlock_MultiToolDeconstruct2CheckBox.TabIndex = 39
        Me.Unlock_MultiToolDeconstruct2CheckBox.Text = "MultiTool Deconstruct 2"
        Me.Unlock_MultiToolDeconstruct2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MapChipCheckBox
        '
        Me.Unlock_MapChipCheckBox.AutoSize = True
        Me.Unlock_MapChipCheckBox.Location = New System.Drawing.Point(294, 130)
        Me.Unlock_MapChipCheckBox.Name = "Unlock_MapChipCheckBox"
        Me.Unlock_MapChipCheckBox.Size = New System.Drawing.Size(71, 17)
        Me.Unlock_MapChipCheckBox.TabIndex = 38
        Me.Unlock_MapChipCheckBox.Text = "Map Chip"
        Me.Unlock_MapChipCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleInventorySize2CheckBox
        '
        Me.Unlock_VehicleInventorySize2CheckBox.AutoSize = True
        Me.Unlock_VehicleInventorySize2CheckBox.Location = New System.Drawing.Point(294, 110)
        Me.Unlock_VehicleInventorySize2CheckBox.Name = "Unlock_VehicleInventorySize2CheckBox"
        Me.Unlock_VehicleInventorySize2CheckBox.Size = New System.Drawing.Size(140, 17)
        Me.Unlock_VehicleInventorySize2CheckBox.TabIndex = 37
        Me.Unlock_VehicleInventorySize2CheckBox.Text = "Vehicle Inventory Size 2"
        Me.Unlock_VehicleInventorySize2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleOxygen1CheckBox
        '
        Me.Unlock_VehicleOxygen1CheckBox.AutoSize = True
        Me.Unlock_VehicleOxygen1CheckBox.Location = New System.Drawing.Point(294, 90)
        Me.Unlock_VehicleOxygen1CheckBox.Name = "Unlock_VehicleOxygen1CheckBox"
        Me.Unlock_VehicleOxygen1CheckBox.Size = New System.Drawing.Size(109, 17)
        Me.Unlock_VehicleOxygen1CheckBox.TabIndex = 36
        Me.Unlock_VehicleOxygen1CheckBox.Text = "Vehicle Oxygen 1"
        Me.Unlock_VehicleOxygen1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_DisplayCaseCheckBox
        '
        Me.Unlock_DisplayCaseCheckBox.AutoSize = True
        Me.Unlock_DisplayCaseCheckBox.Location = New System.Drawing.Point(294, 70)
        Me.Unlock_DisplayCaseCheckBox.Name = "Unlock_DisplayCaseCheckBox"
        Me.Unlock_DisplayCaseCheckBox.Size = New System.Drawing.Size(87, 17)
        Me.Unlock_DisplayCaseCheckBox.TabIndex = 35
        Me.Unlock_DisplayCaseCheckBox.Text = "Display Case"
        Me.Unlock_DisplayCaseCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleEquipmentSize2CheckBox
        '
        Me.Unlock_VehicleEquipmentSize2CheckBox.AutoSize = True
        Me.Unlock_VehicleEquipmentSize2CheckBox.Location = New System.Drawing.Point(294, 50)
        Me.Unlock_VehicleEquipmentSize2CheckBox.Name = "Unlock_VehicleEquipmentSize2CheckBox"
        Me.Unlock_VehicleEquipmentSize2CheckBox.Size = New System.Drawing.Size(146, 17)
        Me.Unlock_VehicleEquipmentSize2CheckBox.TabIndex = 34
        Me.Unlock_VehicleEquipmentSize2CheckBox.Text = "Vehicle Equipment Size 2"
        Me.Unlock_VehicleEquipmentSize2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleSpeed2CheckBox
        '
        Me.Unlock_VehicleSpeed2CheckBox.AutoSize = True
        Me.Unlock_VehicleSpeed2CheckBox.Location = New System.Drawing.Point(294, 30)
        Me.Unlock_VehicleSpeed2CheckBox.Name = "Unlock_VehicleSpeed2CheckBox"
        Me.Unlock_VehicleSpeed2CheckBox.Size = New System.Drawing.Size(104, 17)
        Me.Unlock_VehicleSpeed2CheckBox.TabIndex = 33
        Me.Unlock_VehicleSpeed2CheckBox.Text = "Vehicle Speed 2"
        Me.Unlock_VehicleSpeed2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolMineSpeed4CheckBox
        '
        Me.Unlock_MultiToolMineSpeed4CheckBox.AutoSize = True
        Me.Unlock_MultiToolMineSpeed4CheckBox.Location = New System.Drawing.Point(294, 10)
        Me.Unlock_MultiToolMineSpeed4CheckBox.Name = "Unlock_MultiToolMineSpeed4CheckBox"
        Me.Unlock_MultiToolMineSpeed4CheckBox.Size = New System.Drawing.Size(138, 17)
        Me.Unlock_MultiToolMineSpeed4CheckBox.TabIndex = 32
        Me.Unlock_MultiToolMineSpeed4CheckBox.Text = "MultiTool Mine Speed 4"
        Me.Unlock_MultiToolMineSpeed4CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketMap2CheckBox
        '
        Me.Unlock_RocketMap2CheckBox.AutoSize = True
        Me.Unlock_RocketMap2CheckBox.Location = New System.Drawing.Point(158, 190)
        Me.Unlock_RocketMap2CheckBox.Name = "Unlock_RocketMap2CheckBox"
        Me.Unlock_RocketMap2CheckBox.Size = New System.Drawing.Size(94, 17)
        Me.Unlock_RocketMap2CheckBox.TabIndex = 31
        Me.Unlock_RocketMap2CheckBox.Text = "Rocket Map 2"
        Me.Unlock_RocketMap2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_FenceCheckBox
        '
        Me.Unlock_FenceCheckBox.AutoSize = True
        Me.Unlock_FenceCheckBox.Location = New System.Drawing.Point(158, 170)
        Me.Unlock_FenceCheckBox.Name = "Unlock_FenceCheckBox"
        Me.Unlock_FenceCheckBox.Size = New System.Drawing.Size(56, 17)
        Me.Unlock_FenceCheckBox.TabIndex = 30
        Me.Unlock_FenceCheckBox.Text = "Fence"
        Me.Unlock_FenceCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_PinChip2CheckBox
        '
        Me.Unlock_PinChip2CheckBox.AutoSize = True
        Me.Unlock_PinChip2CheckBox.Location = New System.Drawing.Point(158, 150)
        Me.Unlock_PinChip2CheckBox.Name = "Unlock_PinChip2CheckBox"
        Me.Unlock_PinChip2CheckBox.Size = New System.Drawing.Size(74, 17)
        Me.Unlock_PinChip2CheckBox.TabIndex = 29
        Me.Unlock_PinChip2CheckBox.Text = "Pin Chip 2"
        Me.Unlock_PinChip2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Jetpack2CheckBox
        '
        Me.Unlock_Jetpack2CheckBox.AutoSize = True
        Me.Unlock_Jetpack2CheckBox.Location = New System.Drawing.Point(158, 130)
        Me.Unlock_Jetpack2CheckBox.Name = "Unlock_Jetpack2CheckBox"
        Me.Unlock_Jetpack2CheckBox.Size = New System.Drawing.Size(73, 17)
        Me.Unlock_Jetpack2CheckBox.TabIndex = 28
        Me.Unlock_Jetpack2CheckBox.Text = "Jetpack 2"
        Me.Unlock_Jetpack2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_BootsSpeed3CheckBox
        '
        Me.Unlock_BootsSpeed3CheckBox.AutoSize = True
        Me.Unlock_BootsSpeed3CheckBox.Location = New System.Drawing.Point(158, 110)
        Me.Unlock_BootsSpeed3CheckBox.Name = "Unlock_BootsSpeed3CheckBox"
        Me.Unlock_BootsSpeed3CheckBox.Size = New System.Drawing.Size(96, 17)
        Me.Unlock_BootsSpeed3CheckBox.TabIndex = 27
        Me.Unlock_BootsSpeed3CheckBox.Text = "Boots Speed 3"
        Me.Unlock_BootsSpeed3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketInformations1CheckBox
        '
        Me.Unlock_RocketInformations1CheckBox.AutoSize = True
        Me.Unlock_RocketInformations1CheckBox.Location = New System.Drawing.Point(158, 90)
        Me.Unlock_RocketInformations1CheckBox.Name = "Unlock_RocketInformations1CheckBox"
        Me.Unlock_RocketInformations1CheckBox.Size = New System.Drawing.Size(130, 17)
        Me.Unlock_RocketInformations1CheckBox.TabIndex = 26
        Me.Unlock_RocketInformations1CheckBox.Text = "Rocket Informations 1"
        Me.Unlock_RocketInformations1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Destructor1CheckBox
        '
        Me.Unlock_Destructor1CheckBox.AutoSize = True
        Me.Unlock_Destructor1CheckBox.Location = New System.Drawing.Point(158, 70)
        Me.Unlock_Destructor1CheckBox.Name = "Unlock_Destructor1CheckBox"
        Me.Unlock_Destructor1CheckBox.Size = New System.Drawing.Size(84, 17)
        Me.Unlock_Destructor1CheckBox.TabIndex = 25
        Me.Unlock_Destructor1CheckBox.Text = "Destructor 1"
        Me.Unlock_Destructor1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Pod4xCheckBox
        '
        Me.Unlock_Pod4xCheckBox.AutoSize = True
        Me.Unlock_Pod4xCheckBox.Location = New System.Drawing.Point(158, 50)
        Me.Unlock_Pod4xCheckBox.Name = "Unlock_Pod4xCheckBox"
        Me.Unlock_Pod4xCheckBox.Size = New System.Drawing.Size(56, 17)
        Me.Unlock_Pod4xCheckBox.TabIndex = 24
        Me.Unlock_Pod4xCheckBox.Text = "Pod4x"
        Me.Unlock_Pod4xCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_InsideLamp1CheckBox
        '
        Me.Unlock_InsideLamp1CheckBox.AutoSize = True
        Me.Unlock_InsideLamp1CheckBox.Location = New System.Drawing.Point(158, 30)
        Me.Unlock_InsideLamp1CheckBox.Name = "Unlock_InsideLamp1CheckBox"
        Me.Unlock_InsideLamp1CheckBox.Size = New System.Drawing.Size(92, 17)
        Me.Unlock_InsideLamp1CheckBox.TabIndex = 23
        Me.Unlock_InsideLamp1CheckBox.Text = "Inside Lamp 1"
        Me.Unlock_InsideLamp1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketMap1CheckBox
        '
        Me.Unlock_RocketMap1CheckBox.AutoSize = True
        Me.Unlock_RocketMap1CheckBox.Location = New System.Drawing.Point(158, 10)
        Me.Unlock_RocketMap1CheckBox.Name = "Unlock_RocketMap1CheckBox"
        Me.Unlock_RocketMap1CheckBox.Size = New System.Drawing.Size(94, 17)
        Me.Unlock_RocketMap1CheckBox.TabIndex = 22
        Me.Unlock_RocketMap1CheckBox.Text = "Rocket Map 1"
        Me.Unlock_RocketMap1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolLight2CheckBox
        '
        Me.Unlock_MultiToolLight2CheckBox.AutoSize = True
        Me.Unlock_MultiToolLight2CheckBox.Location = New System.Drawing.Point(11, 190)
        Me.Unlock_MultiToolLight2CheckBox.Name = "Unlock_MultiToolLight2CheckBox"
        Me.Unlock_MultiToolLight2CheckBox.Size = New System.Drawing.Size(104, 17)
        Me.Unlock_MultiToolLight2CheckBox.TabIndex = 21
        Me.Unlock_MultiToolLight2CheckBox.Text = "MultiTool Light 2"
        Me.Unlock_MultiToolLight2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_ScreenMap1CheckBox
        '
        Me.Unlock_ScreenMap1CheckBox.AutoSize = True
        Me.Unlock_ScreenMap1CheckBox.Location = New System.Drawing.Point(11, 170)
        Me.Unlock_ScreenMap1CheckBox.Name = "Unlock_ScreenMap1CheckBox"
        Me.Unlock_ScreenMap1CheckBox.Size = New System.Drawing.Size(93, 17)
        Me.Unlock_ScreenMap1CheckBox.TabIndex = 20
        Me.Unlock_ScreenMap1CheckBox.Text = "Screen Map 1"
        Me.Unlock_ScreenMap1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolMineSpeed2CheckBox
        '
        Me.Unlock_MultiToolMineSpeed2CheckBox.AutoSize = True
        Me.Unlock_MultiToolMineSpeed2CheckBox.Location = New System.Drawing.Point(11, 90)
        Me.Unlock_MultiToolMineSpeed2CheckBox.Name = "Unlock_MultiToolMineSpeed2CheckBox"
        Me.Unlock_MultiToolMineSpeed2CheckBox.Size = New System.Drawing.Size(138, 17)
        Me.Unlock_MultiToolMineSpeed2CheckBox.TabIndex = 19
        Me.Unlock_MultiToolMineSpeed2CheckBox.Text = "MultiTool Mine Speed 2"
        Me.Unlock_MultiToolMineSpeed2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RecyclingMachineCheckBox
        '
        Me.Unlock_RecyclingMachineCheckBox.AutoSize = True
        Me.Unlock_RecyclingMachineCheckBox.Location = New System.Drawing.Point(11, 150)
        Me.Unlock_RecyclingMachineCheckBox.Name = "Unlock_RecyclingMachineCheckBox"
        Me.Unlock_RecyclingMachineCheckBox.Size = New System.Drawing.Size(117, 17)
        Me.Unlock_RecyclingMachineCheckBox.TabIndex = 18
        Me.Unlock_RecyclingMachineCheckBox.Text = "Recycling Machine"
        Me.Unlock_RecyclingMachineCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_BootsSpeed1CheckBox
        '
        Me.Unlock_BootsSpeed1CheckBox.AutoSize = True
        Me.Unlock_BootsSpeed1CheckBox.Location = New System.Drawing.Point(11, 10)
        Me.Unlock_BootsSpeed1CheckBox.Name = "Unlock_BootsSpeed1CheckBox"
        Me.Unlock_BootsSpeed1CheckBox.Size = New System.Drawing.Size(96, 17)
        Me.Unlock_BootsSpeed1CheckBox.TabIndex = 17
        Me.Unlock_BootsSpeed1CheckBox.Text = "Boots Speed 1"
        Me.Unlock_BootsSpeed1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolMineSpeed1CheckBox
        '
        Me.Unlock_MultiToolMineSpeed1CheckBox.AutoSize = True
        Me.Unlock_MultiToolMineSpeed1CheckBox.Location = New System.Drawing.Point(11, 30)
        Me.Unlock_MultiToolMineSpeed1CheckBox.Name = "Unlock_MultiToolMineSpeed1CheckBox"
        Me.Unlock_MultiToolMineSpeed1CheckBox.Size = New System.Drawing.Size(138, 17)
        Me.Unlock_MultiToolMineSpeed1CheckBox.TabIndex = 16
        Me.Unlock_MultiToolMineSpeed1CheckBox.Text = "MultiTool Mine Speed 1"
        Me.Unlock_MultiToolMineSpeed1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolMineSpeed3CheckBox
        '
        Me.Unlock_MultiToolMineSpeed3CheckBox.AutoSize = True
        Me.Unlock_MultiToolMineSpeed3CheckBox.Location = New System.Drawing.Point(11, 130)
        Me.Unlock_MultiToolMineSpeed3CheckBox.Name = "Unlock_MultiToolMineSpeed3CheckBox"
        Me.Unlock_MultiToolMineSpeed3CheckBox.Size = New System.Drawing.Size(138, 17)
        Me.Unlock_MultiToolMineSpeed3CheckBox.TabIndex = 15
        Me.Unlock_MultiToolMineSpeed3CheckBox.Text = "MultiTool Mine Speed 3"
        Me.Unlock_MultiToolMineSpeed3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_podAngleCheckBox
        '
        Me.Unlock_podAngleCheckBox.AutoSize = True
        Me.Unlock_podAngleCheckBox.Location = New System.Drawing.Point(11, 110)
        Me.Unlock_podAngleCheckBox.Name = "Unlock_podAngleCheckBox"
        Me.Unlock_podAngleCheckBox.Size = New System.Drawing.Size(75, 17)
        Me.Unlock_podAngleCheckBox.TabIndex = 14
        Me.Unlock_podAngleCheckBox.Text = "Pod Angle"
        Me.Unlock_podAngleCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_BootsSpeed2CheckBox
        '
        Me.Unlock_BootsSpeed2CheckBox.AutoSize = True
        Me.Unlock_BootsSpeed2CheckBox.Location = New System.Drawing.Point(11, 70)
        Me.Unlock_BootsSpeed2CheckBox.Name = "Unlock_BootsSpeed2CheckBox"
        Me.Unlock_BootsSpeed2CheckBox.Size = New System.Drawing.Size(96, 17)
        Me.Unlock_BootsSpeed2CheckBox.TabIndex = 13
        Me.Unlock_BootsSpeed2CheckBox.Text = "Boots Speed 2"
        Me.Unlock_BootsSpeed2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_HudCompassCheckBox
        '
        Me.Unlock_HudCompassCheckBox.AutoSize = True
        Me.Unlock_HudCompassCheckBox.Location = New System.Drawing.Point(11, 50)
        Me.Unlock_HudCompassCheckBox.Name = "Unlock_HudCompassCheckBox"
        Me.Unlock_HudCompassCheckBox.Size = New System.Drawing.Size(92, 17)
        Me.Unlock_HudCompassCheckBox.TabIndex = 12
        Me.Unlock_HudCompassCheckBox.Text = "Hud Compass"
        Me.Unlock_HudCompassCheckBox.UseVisualStyleBackColor = True
        '
        'Unlocks2TabPage
        '
        Me.Unlocks2TabPage.BackColor = System.Drawing.SystemColors.Control
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_PinChip3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_MultiToolLight3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_MultiToolDeconstruct3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_Vault1CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_Server1CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_VehicleSpeed3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_RocketInformations2CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_ExplosiveCheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_RocketMap4CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_TradePlatform1CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_VehicleInventorySize3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_Jetpack3CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_SkinDisplayerCheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_FlareCheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_RocketDrones1CheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_WallInsideCheckBox)
        Me.Unlocks2TabPage.Controls.Add(Me.Unlock_HudChipCleanConstructionCheckBox)
        Me.Unlocks2TabPage.Location = New System.Drawing.Point(4, 22)
        Me.Unlocks2TabPage.Name = "Unlocks2TabPage"
        Me.Unlocks2TabPage.Size = New System.Drawing.Size(485, 212)
        Me.Unlocks2TabPage.TabIndex = 5
        Me.Unlocks2TabPage.Text = "Unlocks 2"
        '
        'Unlock_PinChip3CheckBox
        '
        Me.Unlock_PinChip3CheckBox.AutoSize = True
        Me.Unlock_PinChip3CheckBox.Location = New System.Drawing.Point(179, 90)
        Me.Unlock_PinChip3CheckBox.Name = "Unlock_PinChip3CheckBox"
        Me.Unlock_PinChip3CheckBox.Size = New System.Drawing.Size(74, 17)
        Me.Unlock_PinChip3CheckBox.TabIndex = 39
        Me.Unlock_PinChip3CheckBox.Text = "Pin Chip 3"
        Me.Unlock_PinChip3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolLight3CheckBox
        '
        Me.Unlock_MultiToolLight3CheckBox.AutoSize = True
        Me.Unlock_MultiToolLight3CheckBox.Location = New System.Drawing.Point(179, 10)
        Me.Unlock_MultiToolLight3CheckBox.Name = "Unlock_MultiToolLight3CheckBox"
        Me.Unlock_MultiToolLight3CheckBox.Size = New System.Drawing.Size(104, 17)
        Me.Unlock_MultiToolLight3CheckBox.TabIndex = 37
        Me.Unlock_MultiToolLight3CheckBox.Text = "MultiTool Light 3"
        Me.Unlock_MultiToolLight3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_MultiToolDeconstruct3CheckBox
        '
        Me.Unlock_MultiToolDeconstruct3CheckBox.AutoSize = True
        Me.Unlock_MultiToolDeconstruct3CheckBox.Location = New System.Drawing.Point(179, 30)
        Me.Unlock_MultiToolDeconstruct3CheckBox.Name = "Unlock_MultiToolDeconstruct3CheckBox"
        Me.Unlock_MultiToolDeconstruct3CheckBox.Size = New System.Drawing.Size(139, 17)
        Me.Unlock_MultiToolDeconstruct3CheckBox.TabIndex = 36
        Me.Unlock_MultiToolDeconstruct3CheckBox.Text = "MultiTool Deconstruct 3"
        Me.Unlock_MultiToolDeconstruct3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Vault1CheckBox
        '
        Me.Unlock_Vault1CheckBox.AutoSize = True
        Me.Unlock_Vault1CheckBox.Location = New System.Drawing.Point(179, 130)
        Me.Unlock_Vault1CheckBox.Name = "Unlock_Vault1CheckBox"
        Me.Unlock_Vault1CheckBox.Size = New System.Drawing.Size(59, 17)
        Me.Unlock_Vault1CheckBox.TabIndex = 35
        Me.Unlock_Vault1CheckBox.Text = "Vault 1"
        Me.Unlock_Vault1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Server1CheckBox
        '
        Me.Unlock_Server1CheckBox.AutoSize = True
        Me.Unlock_Server1CheckBox.Location = New System.Drawing.Point(179, 110)
        Me.Unlock_Server1CheckBox.Name = "Unlock_Server1CheckBox"
        Me.Unlock_Server1CheckBox.Size = New System.Drawing.Size(66, 17)
        Me.Unlock_Server1CheckBox.TabIndex = 34
        Me.Unlock_Server1CheckBox.Text = "Server 1"
        Me.Unlock_Server1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleSpeed3CheckBox
        '
        Me.Unlock_VehicleSpeed3CheckBox.AutoSize = True
        Me.Unlock_VehicleSpeed3CheckBox.Location = New System.Drawing.Point(179, 70)
        Me.Unlock_VehicleSpeed3CheckBox.Name = "Unlock_VehicleSpeed3CheckBox"
        Me.Unlock_VehicleSpeed3CheckBox.Size = New System.Drawing.Size(104, 17)
        Me.Unlock_VehicleSpeed3CheckBox.TabIndex = 33
        Me.Unlock_VehicleSpeed3CheckBox.Text = "Vehicle Speed 3"
        Me.Unlock_VehicleSpeed3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketInformations2CheckBox
        '
        Me.Unlock_RocketInformations2CheckBox.AutoSize = True
        Me.Unlock_RocketInformations2CheckBox.Location = New System.Drawing.Point(179, 50)
        Me.Unlock_RocketInformations2CheckBox.Name = "Unlock_RocketInformations2CheckBox"
        Me.Unlock_RocketInformations2CheckBox.Size = New System.Drawing.Size(130, 17)
        Me.Unlock_RocketInformations2CheckBox.TabIndex = 32
        Me.Unlock_RocketInformations2CheckBox.Text = "Rocket Informations 2"
        Me.Unlock_RocketInformations2CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_ExplosiveCheckBox
        '
        Me.Unlock_ExplosiveCheckBox.AutoSize = True
        Me.Unlock_ExplosiveCheckBox.Location = New System.Drawing.Point(11, 190)
        Me.Unlock_ExplosiveCheckBox.Name = "Unlock_ExplosiveCheckBox"
        Me.Unlock_ExplosiveCheckBox.Size = New System.Drawing.Size(71, 17)
        Me.Unlock_ExplosiveCheckBox.TabIndex = 31
        Me.Unlock_ExplosiveCheckBox.Text = "Explosive"
        Me.Unlock_ExplosiveCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketMap4CheckBox
        '
        Me.Unlock_RocketMap4CheckBox.AutoSize = True
        Me.Unlock_RocketMap4CheckBox.Location = New System.Drawing.Point(11, 170)
        Me.Unlock_RocketMap4CheckBox.Name = "Unlock_RocketMap4CheckBox"
        Me.Unlock_RocketMap4CheckBox.Size = New System.Drawing.Size(94, 17)
        Me.Unlock_RocketMap4CheckBox.TabIndex = 30
        Me.Unlock_RocketMap4CheckBox.Text = "Rocket Map 4"
        Me.Unlock_RocketMap4CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_TradePlatform1CheckBox
        '
        Me.Unlock_TradePlatform1CheckBox.AutoSize = True
        Me.Unlock_TradePlatform1CheckBox.Location = New System.Drawing.Point(11, 90)
        Me.Unlock_TradePlatform1CheckBox.Name = "Unlock_TradePlatform1CheckBox"
        Me.Unlock_TradePlatform1CheckBox.Size = New System.Drawing.Size(104, 17)
        Me.Unlock_TradePlatform1CheckBox.TabIndex = 29
        Me.Unlock_TradePlatform1CheckBox.Text = "Trade Platform 1"
        Me.Unlock_TradePlatform1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_VehicleInventorySize3CheckBox
        '
        Me.Unlock_VehicleInventorySize3CheckBox.AutoSize = True
        Me.Unlock_VehicleInventorySize3CheckBox.Location = New System.Drawing.Point(11, 150)
        Me.Unlock_VehicleInventorySize3CheckBox.Name = "Unlock_VehicleInventorySize3CheckBox"
        Me.Unlock_VehicleInventorySize3CheckBox.Size = New System.Drawing.Size(140, 17)
        Me.Unlock_VehicleInventorySize3CheckBox.TabIndex = 28
        Me.Unlock_VehicleInventorySize3CheckBox.Text = "Vehicle Inventory Size 3"
        Me.Unlock_VehicleInventorySize3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_Jetpack3CheckBox
        '
        Me.Unlock_Jetpack3CheckBox.AutoSize = True
        Me.Unlock_Jetpack3CheckBox.Location = New System.Drawing.Point(11, 10)
        Me.Unlock_Jetpack3CheckBox.Name = "Unlock_Jetpack3CheckBox"
        Me.Unlock_Jetpack3CheckBox.Size = New System.Drawing.Size(73, 17)
        Me.Unlock_Jetpack3CheckBox.TabIndex = 27
        Me.Unlock_Jetpack3CheckBox.Text = "Jetpack 3"
        Me.Unlock_Jetpack3CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_SkinDisplayerCheckBox
        '
        Me.Unlock_SkinDisplayerCheckBox.AutoSize = True
        Me.Unlock_SkinDisplayerCheckBox.Location = New System.Drawing.Point(11, 30)
        Me.Unlock_SkinDisplayerCheckBox.Name = "Unlock_SkinDisplayerCheckBox"
        Me.Unlock_SkinDisplayerCheckBox.Size = New System.Drawing.Size(93, 17)
        Me.Unlock_SkinDisplayerCheckBox.TabIndex = 26
        Me.Unlock_SkinDisplayerCheckBox.Text = "Skin Displayer"
        Me.Unlock_SkinDisplayerCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_FlareCheckBox
        '
        Me.Unlock_FlareCheckBox.AutoSize = True
        Me.Unlock_FlareCheckBox.Location = New System.Drawing.Point(11, 130)
        Me.Unlock_FlareCheckBox.Name = "Unlock_FlareCheckBox"
        Me.Unlock_FlareCheckBox.Size = New System.Drawing.Size(49, 17)
        Me.Unlock_FlareCheckBox.TabIndex = 25
        Me.Unlock_FlareCheckBox.Text = "Flare"
        Me.Unlock_FlareCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_RocketDrones1CheckBox
        '
        Me.Unlock_RocketDrones1CheckBox.AutoSize = True
        Me.Unlock_RocketDrones1CheckBox.Location = New System.Drawing.Point(11, 110)
        Me.Unlock_RocketDrones1CheckBox.Name = "Unlock_RocketDrones1CheckBox"
        Me.Unlock_RocketDrones1CheckBox.Size = New System.Drawing.Size(107, 17)
        Me.Unlock_RocketDrones1CheckBox.TabIndex = 24
        Me.Unlock_RocketDrones1CheckBox.Text = "Rocket Drones 1"
        Me.Unlock_RocketDrones1CheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_WallInsideCheckBox
        '
        Me.Unlock_WallInsideCheckBox.AutoSize = True
        Me.Unlock_WallInsideCheckBox.Location = New System.Drawing.Point(11, 70)
        Me.Unlock_WallInsideCheckBox.Name = "Unlock_WallInsideCheckBox"
        Me.Unlock_WallInsideCheckBox.Size = New System.Drawing.Size(78, 17)
        Me.Unlock_WallInsideCheckBox.TabIndex = 23
        Me.Unlock_WallInsideCheckBox.Text = "Wall Inside"
        Me.Unlock_WallInsideCheckBox.UseVisualStyleBackColor = True
        '
        'Unlock_HudChipCleanConstructionCheckBox
        '
        Me.Unlock_HudChipCleanConstructionCheckBox.AutoSize = True
        Me.Unlock_HudChipCleanConstructionCheckBox.Location = New System.Drawing.Point(11, 50)
        Me.Unlock_HudChipCleanConstructionCheckBox.Name = "Unlock_HudChipCleanConstructionCheckBox"
        Me.Unlock_HudChipCleanConstructionCheckBox.Size = New System.Drawing.Size(162, 17)
        Me.Unlock_HudChipCleanConstructionCheckBox.TabIndex = 22
        Me.Unlock_HudChipCleanConstructionCheckBox.Text = "Hud Chip Clean Construction"
        Me.Unlock_HudChipCleanConstructionCheckBox.UseVisualStyleBackColor = True
        '
        'PlayersTabPage
        '
        Me.PlayersTabPage.BackColor = System.Drawing.SystemColors.Control
        Me.PlayersTabPage.Controls.Add(Me.PlayersListView)
        Me.PlayersTabPage.Location = New System.Drawing.Point(4, 22)
        Me.PlayersTabPage.Name = "PlayersTabPage"
        Me.PlayersTabPage.Size = New System.Drawing.Size(485, 212)
        Me.PlayersTabPage.TabIndex = 4
        Me.PlayersTabPage.Text = "Players"
        '
        'SaveAsSaveDialog
        '
        Me.SaveAsSaveDialog.DefaultExt = "json"
        Me.SaveAsSaveDialog.FileName = "Default-1.json"
        Me.SaveAsSaveDialog.Filter = "The Planet Crafter Save File|*.json"
        Me.SaveAsSaveDialog.Title = "Select a destination for the 'The Planet Crafter' save file..."
        '
        'PlayersListView
        '
        Me.PlayersListView.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.IDColumnHeader, Me.NameColumnHeader, Me.InventoryIDColumnHeader, Me.EquipmentIDColumnHeader, Me.PositionColumnHeader, Me.RotationColumnHeader, Me.OxygenColumnHeader, Me.ThirstColumnHeader, Me.HealthColumnHeader, Me.ToxicColumnHeader, Me.HostColumnHeader, Me.PlanetColumnHeader})
        Me.PlayersListView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PlayersListView.FullRowSelect = True
        Me.PlayersListView.GridLines = True
        Me.PlayersListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.PlayersListView.HideSelection = False
        Me.PlayersListView.Location = New System.Drawing.Point(0, 0)
        Me.PlayersListView.MultiSelect = False
        Me.PlayersListView.Name = "PlayersListView"
        Me.PlayersListView.Size = New System.Drawing.Size(485, 212)
        Me.PlayersListView.TabIndex = 0
        Me.PlayersListView.UseCompatibleStateImageBehavior = False
        Me.PlayersListView.View = System.Windows.Forms.View.Details
        '
        'IDColumnHeader
        '
        Me.IDColumnHeader.Text = "ID"
        Me.IDColumnHeader.Width = 115
        '
        'NameColumnHeader
        '
        Me.NameColumnHeader.Text = "Name"
        Me.NameColumnHeader.Width = 65
        '
        'InventoryIDColumnHeader
        '
        Me.InventoryIDColumnHeader.Text = "Inventory ID"
        Me.InventoryIDColumnHeader.Width = 70
        '
        'EquipmentIDColumnHeader
        '
        Me.EquipmentIDColumnHeader.Text = "Equipment ID"
        Me.EquipmentIDColumnHeader.Width = 76
        '
        'PositionColumnHeader
        '
        Me.PositionColumnHeader.Text = "Position"
        Me.PositionColumnHeader.Width = 170
        '
        'RotationColumnHeader
        '
        Me.RotationColumnHeader.Text = "Rotation"
        Me.RotationColumnHeader.Width = 170
        '
        'OxygenColumnHeader
        '
        Me.OxygenColumnHeader.Text = "Oxygen"
        Me.OxygenColumnHeader.Width = 100
        '
        'ThirstColumnHeader
        '
        Me.ThirstColumnHeader.Text = "Thirst"
        Me.ThirstColumnHeader.Width = 100
        '
        'HealthColumnHeader
        '
        Me.HealthColumnHeader.Text = "Health"
        Me.HealthColumnHeader.Width = 100
        '
        'ToxicColumnHeader
        '
        Me.ToxicColumnHeader.Text = "Toxic"
        Me.ToxicColumnHeader.Width = 100
        '
        'HostColumnHeader
        '
        Me.HostColumnHeader.Text = "Host"
        Me.HostColumnHeader.Width = 50
        '
        'PlanetColumnHeader
        '
        Me.PlanetColumnHeader.Text = "Planet"
        Me.PlanetColumnHeader.Width = 100
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(493, 260)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "The Planet Crafter - Save Editor 0.1 - by sYnapZiX"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.MainPage.ResumeLayout(False)
        Me.MainPage.PerformLayout()
        Me.DifficultyTabPage.ResumeLayout(False)
        Me.DifficultyTabPage.PerformLayout()
        CType(Me.Difficulty_MultiplayerModifier, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Difficulty_MeteoOccurence, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Difficulty_GaugeDrain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Difficulty_PowerConsumption, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Difficulty_TerraformationPace, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatisticsTabPage.ResumeLayout(False)
        Me.StatisticsTabPage.PerformLayout()
        Me.Unlocks1TabPage.ResumeLayout(False)
        Me.Unlocks1TabPage.PerformLayout()
        Me.Unlocks2TabPage.ResumeLayout(False)
        Me.Unlocks2TabPage.PerformLayout()
        Me.PlayersTabPage.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents OpenSaveDialog As OpenFileDialog
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents MainPage As TabPage
    Friend WithEvents DisplayNameTextBox As TextBox
    Friend WithEvents DisplayNameLabel As Label
    Friend WithEvents DifficultyTabPage As TabPage
    Friend WithEvents Difficulty_UnlockedSpaceTrading As CheckBox
    Friend WithEvents Difficulty_RandomizeMineables As CheckBox
    Friend WithEvents Difficulty_FreeCrafting As CheckBox
    Friend WithEvents Difficulty_UnlockedEverything As CheckBox
    Friend WithEvents Difficulty_UnlockedAutocrafter As CheckBox
    Friend WithEvents Difficulty_UnlockedTeleporters As CheckBox
    Friend WithEvents Difficulty_UnlockedOreExtractors As CheckBox
    Friend WithEvents Difficulty_TerraformationPace As TrackBar
    Friend WithEvents TerraformationPaceLabel As Label
    Friend WithEvents TerraformationPaceValueLabel As Label
    Friend WithEvents Difficulty_UnlockedDrones As CheckBox
    Friend WithEvents MultiplayerModifierValueLabel As Label
    Friend WithEvents MultiplayerModifierLabel As Label
    Friend WithEvents Difficulty_MultiplayerModifier As TrackBar
    Friend WithEvents MeteoOccurenceValueLabel As Label
    Friend WithEvents MeteoOccurenceLabel As Label
    Friend WithEvents Difficulty_MeteoOccurence As TrackBar
    Friend WithEvents GaugeDrainValueLabel As Label
    Friend WithEvents GaugeDrainLabel As Label
    Friend WithEvents Difficulty_GaugeDrain As TrackBar
    Friend WithEvents PowerConsumptionValueLabel As Label
    Friend WithEvents PowerConsumptionLabel As Label
    Friend WithEvents Difficulty_PowerConsumption As TrackBar
    Friend WithEvents VersionTextBox As TextBox
    Friend WithEvents VersionLabel As Label
    Friend WithEvents ModdedCheckBox As CheckBox
    Friend WithEvents DyingConsequencesLabel As Label
    Friend WithEvents DyingConsequencesComboBox As ComboBox
    Friend WithEvents ModeLabel As Label
    Friend WithEvents ModeComboBox As ComboBox
    Friend WithEvents StartingLocationLabel As Label
    Friend WithEvents StartingLocationTextBox As TextBox
    Friend WithEvents PreInterplanetarySave As CheckBox
    Friend WithEvents PlanetTextBox As TextBox
    Friend WithEvents PlanetLabel As Label
    Friend WithEvents WorldSeedTextBox As TextBox
    Friend WithEvents WorldSeedLabel As Label
    Friend WithEvents HasPlayedIntroCheckBox As CheckBox
    Friend WithEvents SaveAsButton As Button
    Friend WithEvents SaveButton As Button
    Friend WithEvents ReloadButton As Button
    Friend WithEvents LoadButton As Button
    Friend WithEvents SaveAsSaveDialog As SaveFileDialog
    Friend WithEvents StatisticsTabPage As TabPage
    Friend WithEvents Unlocks1TabPage As TabPage
    Friend WithEvents PlayersTabPage As TabPage
    Friend WithEvents OxygenTextBox As TextBox
    Friend WithEvents OxygenLabel As Label
    Friend WithEvents TerraTokenTextBox As TextBox
    Friend WithEvents TerraTokenLabel As Label
    Friend WithEvents PurificationTextBox As TextBox
    Friend WithEvents PurificationLabel As Label
    Friend WithEvents AnimalsTextBox As TextBox
    Friend WithEvents AnimalsLabel As Label
    Friend WithEvents InsectsTextBox As TextBox
    Friend WithEvents InsectsLabel As Label
    Friend WithEvents PlantsTextBox As TextBox
    Friend WithEvents PlantsLabel As Label
    Friend WithEvents PressureTextBox As TextBox
    Friend WithEvents PressureLabel As Label
    Friend WithEvents HeatTextBox As TextBox
    Friend WithEvents HeatLabel As Label
    Friend WithEvents TerraTokenAllTimeTextBox As TextBox
    Friend WithEvents TerraTokenAllTimeLabel As Label
    Friend WithEvents Unlock_MultiToolMineSpeed2CheckBox As CheckBox
    Friend WithEvents Unlock_RecyclingMachineCheckBox As CheckBox
    Friend WithEvents Unlock_BootsSpeed1CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolMineSpeed1CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolMineSpeed3CheckBox As CheckBox
    Friend WithEvents Unlock_podAngleCheckBox As CheckBox
    Friend WithEvents Unlock_BootsSpeed2CheckBox As CheckBox
    Friend WithEvents Unlock_HudCompassCheckBox As CheckBox
    Friend WithEvents Unlock_ScreenMap1CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolLight2CheckBox As CheckBox
    Friend WithEvents Unlock_RocketMap1CheckBox As CheckBox
    Friend WithEvents Unlock_BootsSpeed3CheckBox As CheckBox
    Friend WithEvents Unlock_RocketInformations1CheckBox As CheckBox
    Friend WithEvents Unlock_Destructor1CheckBox As CheckBox
    Friend WithEvents Unlock_Pod4xCheckBox As CheckBox
    Friend WithEvents Unlock_InsideLamp1CheckBox As CheckBox
    Friend WithEvents Unlock_Jetpack2CheckBox As CheckBox
    Friend WithEvents Unlock_PinChip2CheckBox As CheckBox
    Friend WithEvents Unlock_RocketMap2CheckBox As CheckBox
    Friend WithEvents Unlock_FenceCheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolMineSpeed4CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleInventorySize2CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleOxygen1CheckBox As CheckBox
    Friend WithEvents Unlock_DisplayCaseCheckBox As CheckBox
    Friend WithEvents Unlock_VehicleEquipmentSize2CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleSpeed2CheckBox As CheckBox
    Friend WithEvents Unlock_MapChipCheckBox As CheckBox
    Friend WithEvents Unlock_RocketMap3CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolDeconstruct2CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleLights2CheckBox As CheckBox
    Friend WithEvents Unlocks2TabPage As TabPage
    Friend WithEvents Unlock_ExplosiveCheckBox As CheckBox
    Friend WithEvents Unlock_RocketMap4CheckBox As CheckBox
    Friend WithEvents Unlock_TradePlatform1CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleInventorySize3CheckBox As CheckBox
    Friend WithEvents Unlock_Jetpack3CheckBox As CheckBox
    Friend WithEvents Unlock_SkinDisplayerCheckBox As CheckBox
    Friend WithEvents Unlock_FlareCheckBox As CheckBox
    Friend WithEvents Unlock_RocketDrones1CheckBox As CheckBox
    Friend WithEvents Unlock_WallInsideCheckBox As CheckBox
    Friend WithEvents Unlock_HudChipCleanConstructionCheckBox As CheckBox
    Friend WithEvents Unlock_PinChip3CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolLight3CheckBox As CheckBox
    Friend WithEvents Unlock_MultiToolDeconstruct3CheckBox As CheckBox
    Friend WithEvents Unlock_Vault1CheckBox As CheckBox
    Friend WithEvents Unlock_Server1CheckBox As CheckBox
    Friend WithEvents Unlock_VehicleSpeed3CheckBox As CheckBox
    Friend WithEvents Unlock_RocketInformations2CheckBox As CheckBox
    Friend WithEvents PlayersListView As ListView
    Friend WithEvents IDColumnHeader As ColumnHeader
    Friend WithEvents NameColumnHeader As ColumnHeader
    Friend WithEvents InventoryIDColumnHeader As ColumnHeader
    Friend WithEvents EquipmentIDColumnHeader As ColumnHeader
    Friend WithEvents PositionColumnHeader As ColumnHeader
    Friend WithEvents RotationColumnHeader As ColumnHeader
    Friend WithEvents OxygenColumnHeader As ColumnHeader
    Friend WithEvents ThirstColumnHeader As ColumnHeader
    Friend WithEvents HealthColumnHeader As ColumnHeader
    Friend WithEvents ToxicColumnHeader As ColumnHeader
    Friend WithEvents HostColumnHeader As ColumnHeader
    Friend WithEvents PlanetColumnHeader As ColumnHeader
End Class
