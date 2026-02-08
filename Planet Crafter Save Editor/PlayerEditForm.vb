Public Class PlayerEditForm
    Public Apply As Boolean = False

    Public ID As String = String.Empty
    Public PlayerName As String = String.Empty
    Public InventoryID As String = String.Empty
    Public EquipmentID As String = String.Empty
    Public Position As String = String.Empty
    Public Rotation As String = String.Empty
    Public Oxygen As String = String.Empty
    Public Thirst As String = String.Empty
    Public Health As String = String.Empty
    Public Toxic As String = String.Empty
    Public Host As Boolean = False
    Public Planet As String = String.Empty
    Private Sub PlayerEditForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        IDTextBox.Text = ID
        NameTextBox.Text = PlayerName
        InventoryIDTextBox.Text = InventoryID
        EquipmentIDTextBox.Text = EquipmentID
        PositionTextBox.Text = Position
        RotationTextBox.Text = Rotation
        OxygenTextBox.Text = Oxygen
        ThirstTextBox.Text = Thirst
        HealthTextBox.Text = Health
        ToxicTextBox.Text = Toxic
        HostCheckBox.Checked = Host
        PlanetTextBox.Text = Planet
    End Sub
    Private Sub IDTextBox_TextChanged(sender As Object, e As EventArgs) Handles IDTextBox.TextChanged
        ID = IDTextBox.Text
    End Sub
    Private Sub NameTextBox_TextChanged(sender As Object, e As EventArgs) Handles NameTextBox.TextChanged
        PlayerName = NameTextBox.Text
    End Sub
    Private Sub InventoryIDTextBox_TextChanged(sender As Object, e As EventArgs) Handles InventoryIDTextBox.TextChanged
        InventoryID = InventoryIDTextBox.Text
    End Sub
    Private Sub EquipmentIDTextBox_TextChanged(sender As Object, e As EventArgs) Handles EquipmentIDTextBox.TextChanged
        EquipmentID = EquipmentIDTextBox.Text
    End Sub
    Private Sub PositionTextBox_TextChanged(sender As Object, e As EventArgs) Handles PositionTextBox.TextChanged
        Position = PositionTextBox.Text
    End Sub
    Private Sub RotationTextBox_TextChanged(sender As Object, e As EventArgs) Handles RotationTextBox.TextChanged
        Rotation = RotationTextBox.Text
    End Sub
    Private Sub OxygenTextBox_TextChanged(sender As Object, e As EventArgs) Handles OxygenTextBox.TextChanged
        Oxygen = OxygenTextBox.Text
    End Sub
    Private Sub ThirstTextBox_TextChanged(sender As Object, e As EventArgs) Handles ThirstTextBox.TextChanged
        Thirst = ThirstTextBox.Text
    End Sub
    Private Sub HealthTextBox_TextChanged(sender As Object, e As EventArgs) Handles HealthTextBox.TextChanged
        Health = HealthTextBox.Text
    End Sub
    Private Sub ToxicTextBox_TextChanged(sender As Object, e As EventArgs) Handles ToxicTextBox.TextChanged
        Toxic = ToxicTextBox.Text
    End Sub
    Private Sub HostCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles HostCheckBox.CheckedChanged
        Host = HostCheckBox.Checked
    End Sub
    Private Sub PlanetTextBox_TextChanged(sender As Object, e As EventArgs) Handles PlanetTextBox.TextChanged
        Planet = PlanetTextBox.Text
    End Sub
    Private Sub ConfirmEditButton_Click(sender As Object, e As EventArgs) Handles ConfirmEditButton.Click
        Apply = True
        Close()
    End Sub
End Class