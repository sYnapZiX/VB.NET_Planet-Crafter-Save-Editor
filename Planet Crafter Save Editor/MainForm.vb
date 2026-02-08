Imports System.IO
Public Class MainForm
    Private LastFileName As String = String.Empty
    Private SaveFileData As New List(Of String)
    Private UnlockCheckBoxes() As CheckBox
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) & "Low\MijuGames\Planet Crafter") Then
                OpenSaveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) & "Low\MijuGames\Planet Crafter"
                SaveAsSaveDialog.InitialDirectory = OpenSaveDialog.InitialDirectory
            End If
        Catch
        End Try
        LoadSaveFileDialog(True)
        UnlockCheckBoxes = {Unlock_BootsSpeed1CheckBox,
                            Unlock_MultiToolMineSpeed1CheckBox,
                            Unlock_HudCompassCheckBox,
                            Unlock_BootsSpeed2CheckBox,
                            Unlock_MultiToolMineSpeed2CheckBox,
                            Unlock_podAngleCheckBox,
                            Unlock_MultiToolMineSpeed3CheckBox,
                            Unlock_RecyclingMachineCheckBox,
                            Unlock_ScreenMap1CheckBox,
                            Unlock_MultiToolLight2CheckBox,
                            Unlock_RocketMap1CheckBox,
                            Unlock_InsideLamp1CheckBox,
                            Unlock_Pod4xCheckBox,
                            Unlock_Destructor1CheckBox,
                            Unlock_RocketInformations1CheckBox,
                            Unlock_BootsSpeed3CheckBox,
                            Unlock_Jetpack2CheckBox,
                            Unlock_PinChip2CheckBox,
                            Unlock_FenceCheckBox,
                            Unlock_RocketMap2CheckBox,
                            Unlock_MultiToolMineSpeed4CheckBox,
                            Unlock_VehicleSpeed2CheckBox,
                            Unlock_VehicleEquipmentSize2CheckBox,
                            Unlock_DisplayCaseCheckBox,
                            Unlock_VehicleOxygen1CheckBox,
                            Unlock_VehicleInventorySize2CheckBox,
                            Unlock_MapChipCheckBox,
                            Unlock_MultiToolDeconstruct2CheckBox,
                            Unlock_RocketMap3CheckBox,
                            Unlock_VehicleLights2CheckBox,
                            Unlock_Jetpack3CheckBox,
                            Unlock_SkinDisplayerCheckBox,
                            Unlock_HudChipCleanConstructionCheckBox,
                            Unlock_WallInsideCheckBox,
                            Unlock_TradePlatform1CheckBox,
                            Unlock_RocketDrones1CheckBox,
                            Unlock_FlareCheckBox,
                            Unlock_VehicleInventorySize3CheckBox,
                            Unlock_RocketMap4CheckBox,
                            Unlock_ExplosiveCheckBox,
                            Unlock_MultiToolLight3CheckBox,
                            Unlock_MultiToolDeconstruct3CheckBox,
                            Unlock_RocketInformations2CheckBox,
                            Unlock_VehicleSpeed3CheckBox,
                            Unlock_PinChip3CheckBox,
                            Unlock_Server1CheckBox,
                            Unlock_Vault1CheckBox}
    End Sub
    Private Sub LoadButton_Click(sender As Object, e As EventArgs) Handles LoadButton.Click
        LoadSaveFileDialog()
    End Sub
    Private Sub ReloadButton_Click(sender As Object, e As EventArgs) Handles ReloadButton.Click
        LoadJSON(LastFileName)
    End Sub
    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        Try
            If File.Exists(LastFileName & ".bak") Then
                Dim DeleteBackupDialogResult As DialogResult = MessageBox.Show("A backup file (%1%) already exists. Do you want to overwrite it?".Replace("%1%", Path.GetFileName(LastFileName) & ".bak"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If DeleteBackupDialogResult = DialogResult.Yes Then
                    File.Delete(LastFileName & ".bak")
                    File.Copy(LastFileName, LastFileName & ".bak")
                End If
            Else
                File.Copy(LastFileName, LastFileName & ".bak")
            End If
            SaveJSON(LastFileName)
        Catch
        End Try
    End Sub
    Private Sub SaveAsButton_Click(sender As Object, e As EventArgs) Handles SaveAsButton.Click
        SaveAsSaveFileDialog()
    End Sub
    Private Sub PlayersListView_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles PlayersListView.MouseDoubleClick
        CallPlayerEditor()
    End Sub
    Private Sub Difficulty_TerraformationPace_ValueChanged(sender As Object, e As EventArgs) Handles Difficulty_TerraformationPace.ValueChanged
        TerraformationPaceValueLabel.Text = ConvertTrackbarToDecimal(Difficulty_TerraformationPace.Value)
    End Sub
    Private Sub Difficulty_PowerConsumption_ValueChanged(sender As Object, e As EventArgs) Handles Difficulty_PowerConsumption.ValueChanged
        PowerConsumptionValueLabel.Text = ConvertTrackbarToDecimal(Difficulty_PowerConsumption.Value)
    End Sub
    Private Sub Difficulty_GaugeDrain_ValueChanged(sender As Object, e As EventArgs) Handles Difficulty_GaugeDrain.ValueChanged
        GaugeDrainValueLabel.Text = ConvertTrackbarToDecimal(Difficulty_GaugeDrain.Value)
    End Sub
    Private Sub Difficulty_MeteoOccurence_ValueChanged(sender As Object, e As EventArgs) Handles Difficulty_MeteoOccurence.ValueChanged
        MeteoOccurenceValueLabel.Text = ConvertTrackbarToDecimal(Difficulty_MeteoOccurence.Value)
    End Sub
    Private Sub Difficulty_MultiplayerModifier_ValueChanged(sender As Object, e As EventArgs) Handles Difficulty_MultiplayerModifier.ValueChanged
        MultiplayerModifierValueLabel.Text = ConvertTrackbarToDecimal(Difficulty_MultiplayerModifier.Value)
    End Sub
    Private Sub ModeComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ModeComboBox.SelectedIndexChanged
        Select Case ModeComboBox.SelectedIndex
            Case 0
                Difficulty_TerraformationPace.Enabled = False
                Difficulty_TerraformationPace.Value = 12
                Difficulty_GaugeDrain.Enabled = False
                Difficulty_GaugeDrain.Value = 8
                Difficulty_MeteoOccurence.Enabled = False
                Difficulty_MeteoOccurence.Value = 10
                Difficulty_PowerConsumption.Enabled = False
                Difficulty_PowerConsumption.Value = 8
                Difficulty_MultiplayerModifier.Enabled = False
                Difficulty_MultiplayerModifier.Value = 0

                Difficulty_FreeCrafting.Enabled = False
                Difficulty_FreeCrafting.Checked = False
                Difficulty_UnlockedEverything.Enabled = False
                Difficulty_UnlockedEverything.Checked = False
                Difficulty_UnlockedAutocrafter.Enabled = False
                Difficulty_UnlockedAutocrafter.Checked = False
                Difficulty_UnlockedDrones.Enabled = False
                Difficulty_UnlockedDrones.Checked = False
                Difficulty_UnlockedOreExtractors.Enabled = False
                Difficulty_UnlockedOreExtractors.Checked = False
                Difficulty_UnlockedSpaceTrading.Enabled = False
                Difficulty_UnlockedSpaceTrading.Checked = False
                Difficulty_UnlockedTeleporters.Enabled = False
                Difficulty_UnlockedTeleporters.Checked = False
                Difficulty_RandomizeMineables.Enabled = False
                Difficulty_RandomizeMineables.Checked = False

                DyingConsequencesComboBox.Enabled = False
                DyingConsequencesComboBox.SelectedIndex = 0
            Case 1
                Difficulty_TerraformationPace.Enabled = False
                Difficulty_TerraformationPace.Value = 10
                Difficulty_GaugeDrain.Enabled = False
                Difficulty_GaugeDrain.Value = 10
                Difficulty_MeteoOccurence.Enabled = False
                Difficulty_MeteoOccurence.Value = 10
                Difficulty_PowerConsumption.Enabled = False
                Difficulty_PowerConsumption.Value = 10
                Difficulty_MultiplayerModifier.Enabled = False
                Difficulty_MultiplayerModifier.Value = 5

                Difficulty_FreeCrafting.Enabled = False
                Difficulty_FreeCrafting.Checked = False
                Difficulty_UnlockedEverything.Enabled = False
                Difficulty_UnlockedEverything.Checked = False
                Difficulty_UnlockedAutocrafter.Enabled = False
                Difficulty_UnlockedAutocrafter.Checked = False
                Difficulty_UnlockedDrones.Enabled = False
                Difficulty_UnlockedDrones.Checked = False
                Difficulty_UnlockedOreExtractors.Enabled = False
                Difficulty_UnlockedOreExtractors.Checked = False
                Difficulty_UnlockedSpaceTrading.Enabled = False
                Difficulty_UnlockedSpaceTrading.Checked = False
                Difficulty_UnlockedTeleporters.Enabled = False
                Difficulty_UnlockedTeleporters.Checked = False
                Difficulty_RandomizeMineables.Enabled = False
                Difficulty_RandomizeMineables.Checked = False

                DyingConsequencesComboBox.Enabled = False
                DyingConsequencesComboBox.SelectedIndex = 1
            Case 2
                Difficulty_TerraformationPace.Enabled = False
                Difficulty_TerraformationPace.Value = 8
                Difficulty_GaugeDrain.Enabled = False
                Difficulty_GaugeDrain.Value = 12
                Difficulty_MeteoOccurence.Enabled = False
                Difficulty_MeteoOccurence.Value = 12
                Difficulty_PowerConsumption.Enabled = False
                Difficulty_PowerConsumption.Value = 12
                Difficulty_MultiplayerModifier.Enabled = False
                Difficulty_MultiplayerModifier.Value = 15

                Difficulty_FreeCrafting.Enabled = False
                Difficulty_FreeCrafting.Checked = False
                Difficulty_UnlockedEverything.Enabled = False
                Difficulty_UnlockedEverything.Checked = False
                Difficulty_UnlockedAutocrafter.Enabled = False
                Difficulty_UnlockedAutocrafter.Checked = False
                Difficulty_UnlockedDrones.Enabled = False
                Difficulty_UnlockedDrones.Checked = False
                Difficulty_UnlockedOreExtractors.Enabled = False
                Difficulty_UnlockedOreExtractors.Checked = False
                Difficulty_UnlockedSpaceTrading.Enabled = False
                Difficulty_UnlockedSpaceTrading.Checked = False
                Difficulty_UnlockedTeleporters.Enabled = False
                Difficulty_UnlockedTeleporters.Checked = False
                Difficulty_RandomizeMineables.Enabled = False
                Difficulty_RandomizeMineables.Checked = False

                DyingConsequencesComboBox.Enabled = False
                DyingConsequencesComboBox.SelectedIndex = 2
            Case 3
                Difficulty_TerraformationPace.Enabled = False
                Difficulty_TerraformationPace.Value = 5
                Difficulty_GaugeDrain.Enabled = False
                Difficulty_GaugeDrain.Value = 16
                Difficulty_MeteoOccurence.Enabled = False
                Difficulty_MeteoOccurence.Value = 15
                Difficulty_PowerConsumption.Enabled = False
                Difficulty_PowerConsumption.Value = 13
                Difficulty_MultiplayerModifier.Enabled = False
                Difficulty_MultiplayerModifier.Value = 20

                Difficulty_FreeCrafting.Enabled = False
                Difficulty_FreeCrafting.Checked = False
                Difficulty_UnlockedEverything.Enabled = False
                Difficulty_UnlockedEverything.Checked = False
                Difficulty_UnlockedAutocrafter.Enabled = False
                Difficulty_UnlockedAutocrafter.Checked = False
                Difficulty_UnlockedDrones.Enabled = False
                Difficulty_UnlockedDrones.Checked = False
                Difficulty_UnlockedOreExtractors.Enabled = False
                Difficulty_UnlockedOreExtractors.Checked = False
                Difficulty_UnlockedSpaceTrading.Enabled = False
                Difficulty_UnlockedSpaceTrading.Checked = False
                Difficulty_UnlockedTeleporters.Enabled = False
                Difficulty_UnlockedTeleporters.Checked = False
                Difficulty_RandomizeMineables.Enabled = False
                Difficulty_RandomizeMineables.Checked = False

                DyingConsequencesComboBox.Enabled = False
                DyingConsequencesComboBox.SelectedIndex = 3
            Case 4
                Difficulty_TerraformationPace.Enabled = False
                Difficulty_TerraformationPace.Value = 10
                Difficulty_GaugeDrain.Enabled = False
                Difficulty_GaugeDrain.Value = 0
                Difficulty_MeteoOccurence.Enabled = False
                Difficulty_MeteoOccurence.Value = 10
                Difficulty_PowerConsumption.Enabled = False
                Difficulty_PowerConsumption.Value = 10
                Difficulty_MultiplayerModifier.Enabled = False
                Difficulty_MultiplayerModifier.Value = 0

                Difficulty_FreeCrafting.Enabled = False
                Difficulty_FreeCrafting.Checked = True
                Difficulty_UnlockedEverything.Enabled = False
                Difficulty_UnlockedEverything.Checked = True
                Difficulty_UnlockedAutocrafter.Enabled = False
                Difficulty_UnlockedAutocrafter.Checked = True
                Difficulty_UnlockedDrones.Enabled = False
                Difficulty_UnlockedDrones.Checked = True
                Difficulty_UnlockedOreExtractors.Enabled = False
                Difficulty_UnlockedOreExtractors.Checked = True
                Difficulty_UnlockedSpaceTrading.Enabled = False
                Difficulty_UnlockedSpaceTrading.Checked = True
                Difficulty_UnlockedTeleporters.Enabled = False
                Difficulty_UnlockedTeleporters.Checked = True
                Difficulty_RandomizeMineables.Enabled = False
                Difficulty_RandomizeMineables.Checked = False

                DyingConsequencesComboBox.Enabled = False
                DyingConsequencesComboBox.SelectedIndex = 0
            Case 5
                Difficulty_TerraformationPace.Enabled = True
                Difficulty_GaugeDrain.Enabled = True
                Difficulty_MeteoOccurence.Enabled = True
                Difficulty_PowerConsumption.Enabled = True
                Difficulty_MultiplayerModifier.Enabled = True

                Difficulty_FreeCrafting.Enabled = True
                Difficulty_UnlockedEverything.Enabled = True
                Difficulty_UnlockedAutocrafter.Enabled = True
                Difficulty_UnlockedDrones.Enabled = True
                Difficulty_UnlockedOreExtractors.Enabled = True
                Difficulty_UnlockedSpaceTrading.Enabled = True
                Difficulty_UnlockedTeleporters.Enabled = True
                Difficulty_RandomizeMineables.Enabled = True

                DyingConsequencesComboBox.Enabled = True
                DyingConsequencesComboBox.SelectedIndex = 0
        End Select
    End Sub
    Private Sub LoadJSON(Filename As String)
        Try
            SaveFileData.Clear()
            For Each Line As String In File.ReadAllLines(Filename)
                SaveFileData.Add(Line)
            Next
            PlayersListView.Items.Clear()
            ToolStripStatusLabel1.Text = Path.GetFileName(Filename)
        Catch
            MessageBox.Show("An error occured while loading.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            End
        End Try
        For Each Line As String In SaveFileData
            If JSON.LineStartsWith(Line, "terraTokens") Then
                TerraTokenTextBox.Text = JSON.GetData(Line, 1)
                TerraTokenAllTimeTextBox.Text = JSON.GetData(Line, 2)
                Dim Unlocks As String()
                Unlocks = JSON.GetData(Line, 3, False).Split(CChar(","))
                For Each Unlock As String In Unlocks
                    Try
                        Dim UnlockCheckBox As CheckBox = CType(Controls.Find("Unlock_" & Unlock & "CheckBox", True)(0), CheckBox)
                        If Not UnlockCheckBox Is Nothing Then UnlockCheckBox.Checked = True
                    Catch
                    End Try
                Next
                Array.Clear(Unlocks, 0, Unlocks.Length - 1)
            ElseIf JSON.LineStartsWith(Line, "planetId") Then
                OxygenTextBox.Text = JSON.GetData(Line, 2)
                HeatTextBox.Text = JSON.GetData(Line, 3)
                PressureTextBox.Text = JSON.GetData(Line, 4)
                PlantsTextBox.Text = JSON.GetData(Line, 5)
                InsectsTextBox.Text = JSON.GetData(Line, 6)
                AnimalsTextBox.Text = JSON.GetData(Line, 7)
                PurificationTextBox.Text = JSON.GetData(Line, 8)
            ElseIf JSON.LineStartsWith(Line, "id", "playerPosition") Then
                Dim Player As New ListViewItem
                Player.Text = JSON.GetData(Line, 1)
                Player.SubItems.Add(JSON.GetData(Line, 2))
                Player.SubItems.Add(JSON.GetData(Line, 3))
                Player.SubItems.Add(JSON.GetData(Line, 4))
                Player.SubItems.Add(JSON.GetData(Line, 5, False).Replace(",playerRotation", ""))
                Player.SubItems.Add(JSON.GetData(Line, 6, False).Replace(",playerGaugeOxygen", ""))
                Player.SubItems.Add(JSON.GetData(Line, 7))
                Player.SubItems.Add(JSON.GetData(Line, 8))
                Player.SubItems.Add(JSON.GetData(Line, 9))
                Player.SubItems.Add(JSON.GetData(Line, 10))
                Player.SubItems.Add(JSON.GetData(Line, 11))
                Player.SubItems.Add(JSON.GetData(Line, 12))
                PlayersListView.Items.Add(Player)
            ElseIf JSON.LineStartsWith(Line, "saveDisplayName") Then
                DisplayNameTextBox.Text = JSON.GetData(Line, 1)
                PlanetTextBox.Text = JSON.GetData(Line, 2)
                Difficulty_UnlockedSpaceTrading.Checked = JSON.GetDataAsBool(Line, 3)
                Difficulty_UnlockedOreExtractors.Checked = JSON.GetDataAsBool(Line, 4)
                Difficulty_UnlockedTeleporters.Checked = JSON.GetDataAsBool(Line, 5)
                Difficulty_UnlockedDrones.Checked = JSON.GetDataAsBool(Line, 6)
                Difficulty_UnlockedAutocrafter.Checked = JSON.GetDataAsBool(Line, 7)
                Difficulty_UnlockedEverything.Checked = JSON.GetDataAsBool(Line, 8)
                Difficulty_FreeCrafting.Checked = JSON.GetDataAsBool(Line, 9)
                PreInterplanetarySave.Checked = JSON.GetDataAsBool(Line, 10)
                Difficulty_RandomizeMineables.Checked = JSON.GetDataAsBool(Line, 11)
                Difficulty_TerraformationPace.Value = JSON.GetDataAsInteger(Line, 12)
                Difficulty_PowerConsumption.Value = JSON.GetDataAsInteger(Line, 13)
                Difficulty_GaugeDrain.Value = JSON.GetDataAsInteger(Line, 14)
                Difficulty_MeteoOccurence.Value = JSON.GetDataAsInteger(Line, 15)
                Difficulty_MultiplayerModifier.Value = JSON.GetDataAsInteger(Line, 16)
                ModdedCheckBox.Checked = JSON.GetDataAsBool(Line, 17)
                VersionTextBox.Text = JSON.GetData(Line, 18)
                Select Case JSON.GetData(Line, 19)
                    Case "Chill"
                        ModeComboBox.SelectedIndex = 0
                    Case "Standard"
                        ModeComboBox.SelectedIndex = 1
                    Case "Intense"
                        ModeComboBox.SelectedIndex = 2
                    Case "Hardcore"
                        ModeComboBox.SelectedIndex = 3
                    Case "Creative"
                        ModeComboBox.SelectedIndex = 4
                    Case "Custom"
                        ModeComboBox.SelectedIndex = 5
                End Select
                Select Case JSON.GetData(Line, 20)
                    Case "NoConsequences"
                        DyingConsequencesComboBox.SelectedIndex = 0
                    Case "DropSomeItems"
                        DyingConsequencesComboBox.SelectedIndex = 1
                    Case "DropAllItems"
                        DyingConsequencesComboBox.SelectedIndex = 2
                    Case "DeleteSaveFile"
                        DyingConsequencesComboBox.SelectedIndex = 3
                End Select
                StartingLocationTextBox.Text = JSON.GetData(Line, 21)
                WorldSeedTextBox.Text = JSON.GetData(Line, 22)
                HasPlayedIntroCheckBox.Checked = JSON.GetDataAsBool(Line, 23)
            End If
        Next
    End Sub
    Private Sub SaveJSON(Filename As String)
        Try
            Using JSONWriter As New StreamWriter(Filename, False)
                Dim PlayerIndex As Integer = 0
                For i = 0 To SaveFileData.Count - 1
                    If JSON.LineStartsWith(SaveFileData(i), "terraTokens") Then
                        Dim Unlocks As String = String.Empty
                        For i2 = 0 To UnlockCheckBoxes.Length - 1
                            If i2 = 0 Then
                                If UnlockCheckBoxes(i2).Checked Then Unlocks &= UnlockCheckBoxes(i2).Name.Replace("Unlock_", "").Replace("CheckBox", "")
                            Else
                                If UnlockCheckBoxes(i2).Checked Then
                                    If Unlocks = String.Empty Then
                                        Unlocks &= UnlockCheckBoxes(i2).Name.Replace("Unlock_", "").Replace("CheckBox", "")
                                    Else
                                        Unlocks &= "," & UnlockCheckBoxes(i2).Name.Replace("Unlock_", "").Replace("CheckBox", "")
                                    End If
                                End If
                            End If
                        Next
                        JSONWriter.Write("{'terraTokens':%1%,'allTimeTerraTokens':%2%,'unlockedGroups':'%3%','openedInstanceSeed':0,'openedInstanceTimeLeft':0}".Replace("'", """").Replace("%1%", TerraTokenTextBox.Text).Replace("%2%", TerraTokenAllTimeTextBox.Text).Replace("%3%", Unlocks) & vbCr)
                        Unlocks = String.Empty
                    ElseIf JSON.LineStartsWith(SaveFileData(i), "planetId") Then
                        JSONWriter.Write("{'planetId':'%1%','unitOxygenLevel':%2%,'unitHeatLevel':%3%,'unitPressureLevel':%4%,'unitPlantsLevel':%5%,'unitInsectsLevel':%6%,'unitAnimalsLevel':%7%,'unitPurificationLevel':%8%}".Replace("'", """").Replace("%1%", PlanetTextBox.Text).Replace("%2%", OxygenTextBox.Text).Replace("%3%", HeatTextBox.Text).Replace("%4%", PressureTextBox.Text).Replace("%5%", PlantsTextBox.Text).Replace("%6%", InsectsTextBox.Text).Replace("%7%", AnimalsTextBox.Text).Replace("%8%", PurificationTextBox.Text) & vbCr)
                    ElseIf JSON.LineStartsWith(SaveFileData(i), "id", "playerPosition") Then
                        If PlayerIndex = PlayersListView.Items.Count - 1 Then
                            JSONWriter.Write("{'id':%1%,'name':'%2%','inventoryId':%3%,'equipmentId':%4%,'playerPosition':'%5%','playerRotation':'%6%','playerGaugeOxygen':%7%,'playerGaugeThirst':%8%,'playerGaugeHealth':%9%,'playerGaugeToxic':%10%,'host':%11%,'planetId':'%12%'}".Replace("'", """").Replace("%1%", PlayersListView.Items(PlayerIndex).Text).Replace("%2%", PlayersListView.Items(PlayerIndex).SubItems(1).Text).Replace("%3%", PlayersListView.Items(PlayerIndex).SubItems(2).Text).Replace("%4%", PlayersListView.Items(PlayerIndex).SubItems(3).Text).Replace("%5%", PlayersListView.Items(PlayerIndex).SubItems(4).Text).Replace("%6%", PlayersListView.Items(PlayerIndex).SubItems(5).Text).Replace("%7%", PlayersListView.Items(PlayerIndex).SubItems(6).Text).Replace("%8%", PlayersListView.Items(PlayerIndex).SubItems(7).Text).Replace("%9%", PlayersListView.Items(PlayerIndex).SubItems(8).Text).Replace("%10%", PlayersListView.Items(PlayerIndex).SubItems(9).Text).Replace("%11%", PlayersListView.Items(PlayerIndex).SubItems(10).Text).Replace("%12%", PlayersListView.Items(PlayerIndex).SubItems(11).Text) & vbCr)
                        Else
                            JSONWriter.Write("{'id':%1%,'name':'%2%','inventoryId':%3%,'equipmentId':%4%,'playerPosition':'%5%','playerRotation':'%6%','playerGaugeOxygen':%7%,'playerGaugeThirst':%8%,'playerGaugeHealth':%9%,'playerGaugeToxic':%10%,'host':%11%,'planetId':'%12%'}|".Replace("'", """").Replace("%1%", PlayersListView.Items(PlayerIndex).Text).Replace("%2%", PlayersListView.Items(PlayerIndex).SubItems(1).Text).Replace("%3%", PlayersListView.Items(PlayerIndex).SubItems(2).Text).Replace("%4%", PlayersListView.Items(PlayerIndex).SubItems(3).Text).Replace("%5%", PlayersListView.Items(PlayerIndex).SubItems(4).Text).Replace("%6%", PlayersListView.Items(PlayerIndex).SubItems(5).Text).Replace("%7%", PlayersListView.Items(PlayerIndex).SubItems(6).Text).Replace("%8%", PlayersListView.Items(PlayerIndex).SubItems(7).Text).Replace("%9%", PlayersListView.Items(PlayerIndex).SubItems(8).Text).Replace("%10%", PlayersListView.Items(PlayerIndex).SubItems(9).Text).Replace("%11%", PlayersListView.Items(PlayerIndex).SubItems(10).Text).Replace("%12%", PlayersListView.Items(PlayerIndex).SubItems(11).Text) & vbCr)
                        End If
                        PlayerIndex += 1
                    ElseIf JSON.LineStartsWith(SaveFileData(i), "saveDisplayName") Then
                        JSONWriter.Write("{'saveDisplayName':'%1%','planetId':'%2%','unlockedSpaceTrading':%3%,'unlockedOreExtrators':%4%,'unlockedTeleporters':%5%,'unlockedDrones':%6%,'unlockedAutocrafter':%7%,'unlockedEverything':%8%,'freeCraft':%9%,'preInterplanetarySave':%10%,'randomizeMineables':%11%,'modifierTerraformationPace':%12%,'modifierPowerConsumption':%13%,'modifierGaugeDrain':%14%,'modifierMeteoOccurence':%15%,'modifierMultiplayerTerraformationFactor':%16%,'modded':%17%,'version':'%18%','mode':'%19%','dyingConsequencesLabel':'%20%','startLocationLabel':'%21%','worldSeed':%22%,'hasPlayedIntro':%23%,'gameStartLocation':'%21%'}".Replace("'", """").Replace("%1%", DisplayNameTextBox.Text).Replace("%2%", PlanetTextBox.Text).Replace("%3%", Difficulty_UnlockedSpaceTrading.Checked.ToString.ToLower).Replace("%4%", Difficulty_UnlockedOreExtractors.Checked.ToString.ToLower).Replace("%5%", Difficulty_UnlockedTeleporters.Checked.ToString.ToLower).Replace("%6%", Difficulty_UnlockedDrones.Checked.ToString.ToLower).Replace("%7%", Difficulty_UnlockedAutocrafter.Checked.ToString.ToLower).Replace("%8%", Difficulty_UnlockedEverything.Checked.ToString.ToLower).Replace("%9%", Difficulty_FreeCrafting.Checked.ToString.ToLower).Replace("%10%", PreInterplanetarySave.Checked.ToString.ToLower).Replace("%11%", Difficulty_RandomizeMineables.Checked.ToString.ToLower).Replace("%12%", TerraformationPaceValueLabel.Text).Replace("%13%", PowerConsumptionValueLabel.Text).Replace("%14%", GaugeDrainValueLabel.Text).Replace("%15%", MeteoOccurenceValueLabel.Text).Replace("%16%", MultiplayerModifierValueLabel.Text).Replace("%17%", ModdedCheckBox.Checked.ToString.ToLower).Replace("%18%", VersionTextBox.Text).Replace("%19%", ModeComboBox.Text).Replace("%20%", DyingConsequencesComboBox.Text.Replace(" ", "")).Replace("%21%", StartingLocationTextBox.Text).Replace("%22%", WorldSeedTextBox.Text).Replace("%23%", HasPlayedIntroCheckBox.Checked.ToString.ToLower) & vbCr)
                    ElseIf i = SaveFileData.Count - 1 Then
                        JSONWriter.Write(SaveFileData(i))
                    Else
                        JSONWriter.Write(SaveFileData(i) & vbCr)
                    End If
                Next
                JSONWriter.Flush()
                JSONWriter.Close()
            End Using
            LastFileName = Filename
            ToolStripStatusLabel1.Text = Path.GetFileName(Filename)
            MessageBox.Show("Success.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch
            MessageBox.Show("An error occured while saving.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub LoadSaveFileDialog(Optional OnLoad As Boolean = False)
        Dim OpenSaveFileDialogResult As DialogResult = OpenSaveDialog.ShowDialog
        If OpenSaveFileDialogResult = DialogResult.OK Then
            LastFileName = OpenSaveDialog.FileName
            LoadJSON(LastFileName)
        Else
            If OnLoad Then End
        End If
    End Sub
    Private Sub SaveAsSaveFileDialog()
        Dim SaveAsSaveFileDialogResult As DialogResult = SaveAsSaveDialog.ShowDialog
        If SaveAsSaveFileDialogResult = DialogResult.OK Then
            SaveJSON(SaveAsSaveDialog.FileName)
        End If
    End Sub
    Private Sub CallPlayerEditor()
        If PlayersListView.SelectedItems.Count > 0 Then
            Using PlayerEditor As New PlayerEditForm
                PlayerEditor.ID = PlayersListView.SelectedItems(0).Text
                PlayerEditor.PlayerName = PlayersListView.SelectedItems(0).SubItems(1).Text
                PlayerEditor.InventoryID = PlayersListView.SelectedItems(0).SubItems(2).Text
                PlayerEditor.EquipmentID = PlayersListView.SelectedItems(0).SubItems(3).Text
                PlayerEditor.Position = PlayersListView.SelectedItems(0).SubItems(4).Text
                PlayerEditor.Rotation = PlayersListView.SelectedItems(0).SubItems(5).Text
                PlayerEditor.Oxygen = PlayersListView.SelectedItems(0).SubItems(6).Text
                PlayerEditor.Thirst = PlayersListView.SelectedItems(0).SubItems(7).Text
                PlayerEditor.Health = PlayersListView.SelectedItems(0).SubItems(8).Text
                PlayerEditor.Toxic = PlayersListView.SelectedItems(0).SubItems(9).Text
                PlayerEditor.Host = CBool(PlayersListView.SelectedItems(0).SubItems(10).Text)
                PlayerEditor.Planet = PlayersListView.SelectedItems(0).SubItems(11).Text

                PlayerEditor.ShowDialog()

                If PlayerEditor.Apply Then
                    PlayersListView.SelectedItems(0).Text = PlayerEditor.ID
                    PlayersListView.SelectedItems(0).SubItems(1).Text = PlayerEditor.PlayerName
                    PlayersListView.SelectedItems(0).SubItems(2).Text = PlayerEditor.InventoryID
                    PlayersListView.SelectedItems(0).SubItems(3).Text = PlayerEditor.EquipmentID
                    PlayersListView.SelectedItems(0).SubItems(4).Text = PlayerEditor.Position
                    PlayersListView.SelectedItems(0).SubItems(5).Text = PlayerEditor.Rotation
                    PlayersListView.SelectedItems(0).SubItems(6).Text = PlayerEditor.Oxygen
                    PlayersListView.SelectedItems(0).SubItems(7).Text = PlayerEditor.Thirst
                    PlayersListView.SelectedItems(0).SubItems(8).Text = PlayerEditor.Health
                    PlayersListView.SelectedItems(0).SubItems(9).Text = PlayerEditor.Toxic
                    PlayersListView.SelectedItems(0).SubItems(10).Text = PlayerEditor.Host.ToString.ToLower
                    PlayersListView.SelectedItems(0).SubItems(11).Text = PlayerEditor.Planet
                End If
            End Using
        End If
    End Sub
    Private Function ConvertTrackbarToDecimal(TrackBarValue As Integer) As String
        Try
            Return (CDec(TrackBarValue) / 10).ToString("F1").Replace(",", ".")
        Catch
            Return ("Invalid Data")
        End Try
    End Function
    Private Structure JSON
        Public Shared Function LineStartsWith(Line As String, StartsWith As String, Optional Contains As String = "") As Boolean
            Try
                If Contains <> "" Then
                    Return Line.StartsWith("{""" & StartsWith & """:") AndAlso Line.Contains(Contains)
                Else
                    Return Line.StartsWith("{""" & StartsWith & """:")
                End If
            Catch
                Return False
            End Try
        End Function
        Public Shared Function GetData(Line As String, Index As Integer, Optional Split As Boolean = True) As String
            If Split Then
                Try
                    Return Line.Split(CChar(":"))(Index).Split(CChar(","))(0).Replace("""", "").Replace("}", "").Replace("|", "")
                Catch
                    Try
                        Return Line.Split(CChar(":"))(Index).Replace("""", "").Replace("}", "").Replace("|", "")
                    Catch
                    End Try
                End Try
            Else
                Try
                    Return Line.Split(CChar(":"))(Index).Replace("""", "").Replace("}", "").Replace("|", "")
                Catch
                End Try
            End If
            Return "Invalid JSON Data"
        End Function
        Public Shared Function GetDataAsBool(Line As String, Index As Integer) As Boolean
            Try
                Return CBool(Line.Split(CChar(":"))(Index).Split(CChar(","))(0).Replace("""", "").Replace("}", ""))
            Catch
                Try
                    Return CBool(Line.Split(CChar(":"))(Index).Replace("""", "").Replace("}", ""))
                Catch
                End Try
            End Try
            Return False
        End Function
        Public Shared Function GetDataAsInteger(Line As String, Index As Integer) As Integer
            Try
                Return CInt(Line.Split(CChar(":"))(Index).Split(CChar(","))(0).Replace("""", "").Replace(".", "").Replace("}", ""))
            Catch
                Try
                    Return CInt(Line.Split(CChar(":"))(Index).Replace("""", "").Replace(".", "").Replace("}", ""))
                Catch
                End Try
            End Try
            Return 1
        End Function
    End Structure
End Class
