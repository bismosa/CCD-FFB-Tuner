Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class MainForm


    Private ReadOnly _rows As New List(Of ParamRow)
    Private _cars As New List(Of CarFile)
    Private _carsFolder As String
    Private _selectedIndex As Integer = -1
    Private _profilesFile As String
    Private _profiles As New List(Of PlayerProfile)

    ''' <summary>Rückfrage an den Nutzer; austauschbar für Tests.</summary>
    Public Property Confirm As Func(Of String, Boolean) =
        Function(text) MessageBox.Show(text, "CCD-FFB-Tuner", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes

    Public Sub New()
        InitializeComponent()
        Text = "CCD-FFB-Tuner " & ToolVersion
        lblVersion.Text = "Version " & ToolVersion
        CollectRows(tabMain)
        For Each row In _rows
            row.BindParam()
            row.ShowFile(New String() {})
            AddHandler row.UserChanged, AddressOf Row_UserChanged
        Next
        SetLanguage(Lang.English)
    End Sub

    ''' <summary>Stellt die Sprache um. Noch nicht angewendete Änderungen bleiben erhalten.</summary>
    Public Sub SetLanguage(english As Boolean)
        Lang.English = english
        cboLanguage.SelectedIndex = If(english, 1, 0)
        Lang.Apply(Me)
        dlgFolder.Description = T(Lang.Original(dlgFolder, dlgFolder.Description))
        dlgOpen.Title = T(Lang.Original(dlgOpen, dlgOpen.Title))
        dlgSave.Title = T(Lang.Original(dlgSave, dlgSave.Title))
        dlgProfiles.Title = T(Lang.Original(dlgProfiles, dlgProfiles.Title))
        dlgProfiles.Filter = T("Profildatenbank (profiles.db3)|profiles.db3")
        If cboCar.Items.Count > 0 Then cboCar.Items(0) = T("Alle Autos")
        LoadProfiles()
        UpdateButtons()
        ShowCarCount()
    End Sub

    Private Sub cboLanguage_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboLanguage.SelectionChangeCommitted
        SetLanguage(cboLanguage.SelectedIndex = 1)
        Lang.SaveSetting()
    End Sub

    Private Sub ShowCarCount()
        If _carsFolder Is Nothing Then
            SetStatus(T("Spielordner nicht gefunden. Bitte über ""Ordner..."" auswählen."), True)
        Else
            SetStatus(T("{0} Fahrzeuge mit Force Feedback gefunden.", _cars.Count), _cars.Count = 0)
        End If
    End Sub

    ''' <summary>Version aus der Projektdatei (Eigenschaft Version)</summary>
    Public Shared ReadOnly Property ToolVersion As String
        Get
            Return GetType(MainForm).Assembly.GetName().Version.ToString(3)
        End Get
    End Property

    Private Sub CollectRows(parent As Control)
        For Each c As Control In parent.Controls
            Dim row = TryCast(c, ParamRow)
            If row IsNot Nothing Then _rows.Add(row) Else CollectRows(c)
        Next
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _carsFolder IsNot Nothing Then Return
        Dim folder = GameFolder.FindCarsFolder()
        If folder Is Nothing Then
            ShowCarCount()
        Else
            OpenFolder(folder)
            SelectLastDrivenCar()
        End If
        UpdateButtons()
    End Sub

#Region "Fahrzeuge"

    Public Sub OpenFolder(carsFolder As String)
        Try
            _cars = CarFile.LoadAll(carsFolder)
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Ordner nicht lesbar: {0}", ex.Message), True)
            Return
        End Try
        _carsFolder = carsFolder
        txtFolder.Text = carsFolder
        _selectedIndex = -1
        cboCar.Items.Clear()
        If _cars.Count > 0 Then
            cboCar.Items.Add(T("Alle Autos"))
            cboCar.Items.AddRange(_cars.Select(Function(c) CObj(c.Name)).ToArray())
            cboCar.SelectedIndex = 1
        End If
        OpenProfiles(ProfileDb.Find(carsFolder))
        ShowCarCount()
        UpdateButtons()
    End Sub

    Private Function SelectedCars() As List(Of CarFile)
        If _selectedIndex < 0 Then Return New List(Of CarFile)
        If _selectedIndex = 0 Then Return _cars
        Return New List(Of CarFile) From {_cars(_selectedIndex - 1)}
    End Function

    Public Sub SelectCar(name As String)
        Dim index = cboCar.Items.IndexOf(name)
        If index >= 0 Then cboCar.SelectedIndex = index
    End Sub

    Private Sub cboCar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCar.SelectedIndexChanged
        If cboCar.SelectedIndex = _selectedIndex OrElse cboCar.SelectedIndex < 0 Then Return
        If Not DiscardPending() Then
            cboCar.SelectedIndex = _selectedIndex
            Return
        End If
        _selectedIndex = cboCar.SelectedIndex
        ShowSelection()
    End Sub

    Private Function DiscardPending() As Boolean
        Dim count = ChangedRows().Count
        Return count = 0 OrElse Confirm(T("{0} Änderungen sind noch nicht angewendet. Verwerfen?", count))
    End Function

    ''' <summary>Zeigt den tatsächlichen Stand der Dateien.</summary>
    Private Sub ShowSelection()
        Try
            For Each car In SelectedCars()
                car.Reload()
            Next
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Datei nicht lesbar: {0}", ex.Message), True)
        End Try
        Dim selected = SelectedCars()
        For Each row In _rows
            Dim p = row.Param
            row.ShowFile(selected.Select(Function(c) c.GetValue(p)).ToList())
        Next
        UpdateButtons()
    End Sub

    Private Sub FillCarList()
        lstCars.BeginUpdate()
        lstCars.Items.Clear()
        For Each car In _cars
            Dim item As New ListViewItem(car.Name)
            For Each key In {"ff_SideForce_SteeringFactorLimit", "ff_SideForce_MaxSpeed",
                             "ff_SteeringResistanceAdd", "ff_Crash_periodic.Magnitude"}
                item.SubItems.Add(If(car.GetValue(FfbParams.Find(key)), "-"))
            Next
            Dim carName = car.Name
            Dim drivers = _profiles.Where(Function(p) String.Equals(p.CarName, carName, StringComparison.OrdinalIgnoreCase)).
                Select(Function(p) p.Name).ToArray()
            If drivers.Length > 0 Then
                item.BackColor = Color.FromArgb(221, 235, 250)
                item.ToolTipText = T("Aktuelles Auto von: {0}", String.Join(", ", drivers))
            End If
            If car.IsChanged Then item.Font = New Font(lstCars.Font, FontStyle.Bold)
            lstCars.Items.Add(item)
        Next
        lstCars.EndUpdate()
    End Sub

    Private Sub lstCars_DoubleClick(sender As Object, e As EventArgs) Handles lstCars.DoubleClick
        If lstCars.SelectedItems.Count > 0 Then SelectCar(lstCars.SelectedItems(0).Text)
    End Sub

    Private Sub btnFolder_Click(sender As Object, e As EventArgs) Handles btnFolder.Click
        If Not DiscardPending() Then Return
        dlgFolder.SelectedPath = If(_carsFolder, "")
        If dlgFolder.ShowDialog(Me) <> DialogResult.OK Then Return
        Dim folder = GameFolder.ResolveCarsFolder(dlgFolder.SelectedPath)
        If folder Is Nothing Then
            SetStatus(T("In diesem Ordner liegen keine Fahrzeuge: {0}", dlgFolder.SelectedPath), True)
            Return
        End If
        For Each row In _rows
            row.ResetToFile()
        Next
        OpenFolder(folder)
        SelectLastDrivenCar()
        Try
            GameFolder.Remember(folder)
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Der Pfad konnte nicht gemerkt werden: {0}", ex.Message), True)
        End Try
    End Sub

#End Region

#Region "Profile"

    Public Sub OpenProfiles(file As String)
        _profilesFile = file
        LoadProfiles()
    End Sub

    Private Sub LoadProfiles()
        Dim problem = T("profiles.db3 nicht gefunden")
        If _profilesFile IsNot Nothing Then
            Try
                _profiles = ProfileDb.Load(_profilesFile)
                problem = Nothing
            Catch ex As IOException
                ' Das Spiel schreibt gerade: die letzte Anzeige behalten.
                If _profiles.Count > 0 Then Return
                problem = ex.Message
            End Try
        Else
            _profiles.Clear()
        End If

        lstProfiles.BeginUpdate()
        lstProfiles.Items.Clear()
        For Each p In _profiles
            Dim item As New ListViewItem(New String() {p.Name, If(CarOf(p)?.Name, p.CarName), p.FfbText})
            item.Tag = p
            item.ToolTipText = T("Doppelklick wählt dieses Auto.")
            lstProfiles.Items.Add(item)
        Next
        If problem IsNot Nothing Then
            lstProfiles.Items.Add(New ListViewItem(New String() {T("(nicht gefunden)"), T("auswählen...")}) With {
                .ForeColor = SystemColors.GrayText, .ToolTipText = T("{0}. Doppelklick, um die Datei auszuwählen.", problem.TrimEnd("."c))})
        End If
        lstProfiles.EndUpdate()

        Dim selectedName = cboProfile.Text
        cboProfile.Items.Clear()
        cboProfile.Items.AddRange(_profiles.Select(Function(p) CObj(p.Name)).ToArray())
        If _profiles.Count > 0 Then cboProfile.SelectedIndex = Math.Max(0, cboProfile.Items.IndexOf(selectedName))
        ShowFreeDrives()
        FillCarList()
    End Sub

    Private Sub ShowFreeDrives() Handles cboProfile.SelectedIndexChanged
        Dim profile = _profiles.FirstOrDefault(Function(p) p.Name = cboProfile.Text)
        btnResetFree.Enabled = profile IsNot Nothing AndAlso profile.FreeDrives > 0
        If profile Is Nothing Then
            lblFreeDrive.Text = T("Keine Profildatenbank gefunden")
        Else
            lblFreeDrive.Text = T("{0} freie Fahrten mit zusammen {1} Strafpunkten", profile.FreeDrives, profile.FreeDrivePoints)
        End If
    End Sub

    Private Sub btnResetFree_Click(sender As Object, e As EventArgs) Handles btnResetFree.Click
        ResetFreeDrives(cboProfile.Text)
    End Sub

    Public Sub ResetFreeDrives(profileName As String)
        If GameFolder.IsGameRunning(_carsFolder) Then
            SetStatus(T("Das Spiel läuft noch. Bitte erst beenden, dann zurücksetzen."), True)
            Return
        End If
        If Not Confirm(T("Alle freien Fahrten von ""{0}"" mit ihren Strafpunkten löschen?", profileName) & vbCrLf &
                       T("Übungen, Prüfungen und Karriere bleiben erhalten. Die Datenbank wird vorher gesichert.")) Then Return
        Try
            Dim backup = ProfileDb.ResetFreeDrives(_profilesFile, profileName)
            LoadProfiles()
            SetStatus(T("Freie Fahrt von {0} zurückgesetzt. Sicherung: {1}", profileName, Path.GetFileName(backup)))
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Nicht zurückgesetzt: {0}", ex.Message), True)
        End Try
    End Sub

    Private Function CarOf(profile As PlayerProfile) As CarFile
        Return _cars.FirstOrDefault(Function(c) String.Equals(c.Name, profile.CarName, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Sub SelectProfile(profile As PlayerProfile)
        Dim car = CarOf(profile)
        If car Is Nothing Then
            SetStatus(T("Das Auto von {0} ({1}) hat keine FFB-Werte in diesem Ordner.", profile.Name, profile.CarName), True)
        Else
            SelectCar(car.Name)
        End If
    End Sub

    Private Sub SelectLastDrivenCar()
        If _profiles.Count > 0 AndAlso CarOf(_profiles(0)) IsNot Nothing Then SelectProfile(_profiles(0))
    End Sub

    Private Sub lstProfiles_DoubleClick(sender As Object, e As EventArgs) Handles lstProfiles.DoubleClick
        If lstProfiles.SelectedItems.Count = 0 Then Return
        Dim profile = TryCast(lstProfiles.SelectedItems(0).Tag, PlayerProfile)
        If profile IsNot Nothing Then
            SelectProfile(profile)
            Return
        End If
        If dlgProfiles.ShowDialog(Me) <> DialogResult.OK Then Return
        OpenProfiles(dlgProfiles.FileName)
        Try
            If _profiles.Count > 0 Then ProfileDb.Remember(dlgProfiles.FileName)
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Der Pfad konnte nicht gemerkt werden: {0}", ex.Message), True)
        End Try
    End Sub

    ' Nach dem Wechsel aus dem Spiel zurück: Autos und Stärke neu lesen.
    Private Sub MainForm_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        If _profilesFile IsNot Nothing Then LoadProfiles()
    End Sub

#End Region

#Region "Regler"

    Private Function ChangedRows() As List(Of ParamRow)
        Return _rows.Where(Function(r) r.IsChanged).ToList()
    End Function

    Private Sub Row_UserChanged(sender As Object, e As EventArgs)
        Dim master = DirectCast(sender, ParamRow)
        For Each key In master.Param.LinkedKeys
            Dim linkedKey = key
            Dim linked = _rows.FirstOrDefault(Function(r) r.ParamKey = linkedKey)
            If linked Is Nothing OrElse linked.IsMissing Then Continue For
            ' Von Hand gesetzte Werte nicht überschreiben
            If linked.IsChanged AndAlso Not linked.IsLinkedChange Then Continue For
            Dim raw = If(master.IsChanged, LinkedValue(master, linked), Nothing)
            If raw Is Nothing Then linked.ResetToFile() Else linked.SetPending(raw, True)
        Next
        UpdateButtons()
    End Sub

    ''' <summary>Dateiwert des mitziehenden Reglers, im selben Verhältnis geändert wie der Hauptregler.</summary>
    Private Shared Function LinkedValue(master As ParamRow, linked As ParamRow) As String
        Dim target, masterOld, linkedOld As Double
        If Not FfbParam.TryParseRaw(master.CurrentRaw, target) Then Return Nothing
        If FfbParam.TryParseRaw(master.FileRaw, masterOld) AndAlso masterOld > 0 AndAlso
           FfbParam.TryParseRaw(linked.FileRaw, linkedOld) Then
            If target = masterOld Then Return Nothing
            Dim value = Math.Min(linkedOld * target / masterOld, Math.Max(linkedOld, linked.Param.SliderMax))
            Return linked.Param.ToRaw(Math.Round(value, linked.Param.Decimals))
        End If
        ' Ohne gemeinsamen Ausgangswert ("Alle Autos"): Beim Lenkwiderstand sind beide Werte ab Werk gleich.
        If linked.ParamKey = "ff_SteeringResistancePoint.Resistance" Then Return master.CurrentRaw
        Return Nothing
    End Function

    Private Sub UpdateButtons()
        Dim count = ChangedRows().Count
        Dim selected = SelectedCars()
        btnApply.Text = If(count = 0, T("Anwenden"), T("Anwenden ({0})", count))
        btnApply.Enabled = count > 0
        btnReset.Enabled = count > 0
        btnUndo.Enabled = selected.Any(Function(c) File.Exists(c.PreviousPath))
        btnOriginal.Enabled = selected.Any(Function(c) File.Exists(c.OriginalPath))
        btnPost.Enabled = selected.Count > 0
        btnPresetSave.Enabled = selected.Count > 0
        btnPresetLoad.Enabled = selected.Count > 0
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ShowSelection()
        SetStatus(T("Änderungen verworfen, angezeigt wird wieder der Stand der Datei."))
    End Sub

#End Region

#Region "Schreiben"

    Public Sub ApplyChanges()
        Dim changes = ChangedRows().Select(Function(r) New KeyValuePair(Of FfbParam, String)(r.Param, r.CurrentRaw)).ToList()
        If changes.Count = 0 Then Return
        If _selectedIndex = 0 AndAlso
           Not Confirm(T("{0} Werte in alle {1} Fahrzeuge schreiben?", changes.Count, _cars.Count)) Then Return
        RunOnCars(T("geändert"), Function(car) car.Apply(changes))
    End Sub

    Public Sub UndoLast()
        If Not ConfirmReplace(T("Den Stand vor dem letzten Schreiben zurückholen?")) Then Return
        RunOnCars(T("auf den vorherigen Stand gesetzt"), Function(car) car.Undo())
    End Sub

    Public Sub RestoreOriginal()
        If Not ConfirmReplace(T("Den gesicherten Originalstand wiederherstellen?")) Then Return
        RunOnCars(T("auf das Original zurückgesetzt"), Function(car) car.RestoreOriginal())
    End Sub

    Private Function ConfirmReplace(question As String) As Boolean
        Dim target = If(_selectedIndex = 0, T("Alle {0} Fahrzeuge, jedes mit seiner eigenen Sicherung", _cars.Count), cboCar.Text)
        Dim pending = If(ChangedRows().Count > 0, vbCrLf & T("Noch nicht angewendete Änderungen gehen verloren."), "")
        Return Confirm(question & vbCrLf & T("Betrifft: {0}", target) & pending)
    End Function

    Private Sub RunOnCars(what As String, action As Func(Of CarFile, Boolean))
        Dim written = 0
        Dim errors As New List(Of String)
        Dim denied = False
        For Each car In SelectedCars()
            Try
                If action(car) Then written += 1
            Catch ex As Exception When IsFileError(ex)
                errors.Add(car.Name & ": " & ex.Message)
                denied = denied OrElse TypeOf ex Is UnauthorizedAccessException
            End Try
        Next

        If errors.Count > 0 AndAlso written = 0 Then
            ' Nichts geschrieben: Änderungen behalten, damit der Nutzer es erneut versuchen kann.
            SetStatus(T("Nichts geschrieben.") & " " & If(denied, T("Keine Schreibrechte, bitte als Administrator starten.") & " ", "") & errors(0), True)
            Return
        End If
        ShowSelection()
        FillCarList()
        Dim result = If(written = 1, T("1 Fahrzeug"), T("{0} Fahrzeuge", written)) & " " & what
        If errors.Count > 0 Then
            SetStatus(result & ", " & T("{0} Fehler: {1}", errors.Count, errors(0)), True)
        ElseIf written = 0 Then
            SetStatus(T("Keine Änderung nötig, die Dateien haben diesen Stand schon."))
        Else
            SetStatus(result & ". " & T("Im Spiel die Fahrt neu starten."))
        End If
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        ApplyChanges()
    End Sub

    Private Sub btnUndo_Click(sender As Object, e As EventArgs) Handles btnUndo.Click
        UndoLast()
    End Sub

    Private Sub btnOriginal_Click(sender As Object, e As EventArgs) Handles btnOriginal.Click
        RestoreOriginal()
    End Sub

#End Region

#Region "Text zum Posten"

    ''' <summary>Text mit den geschriebenen Änderungen; Nothing, wenn nichts vom Original abweicht.</summary>
    Public Function CreatePostText(english As Boolean) As String
        Dim captions = _rows.ToDictionary(Function(r) r.ParamKey, Function(r) TIn(english, Lang.Original(r.Parent, r.Parent.Text)) & ", " & TIn(english, r.Caption))
        ' Stärke des zuletzt gefahrenen Profils, ohne dessen Namen
        Dim last = _profiles.FirstOrDefault()
        Dim gain = If(last IsNot Nothing AndAlso last.FfbEnabled AndAlso last.Gain.HasValue, last.FfbText, Nothing)
        Return PostText.Build(SelectedCars(), captions, gain, ToolVersion, english)
    End Function

    Private Sub btnPost_Click(sender As Object, e As EventArgs) Handles btnPost.Click
        Try
            If CreatePostText(False) Is Nothing Then
                SetStatus(T("{0}: Keine Abweichung vom gesicherten Original, es gibt nichts zu posten.", cboCar.Text))
                Return
            End If
            If ChangedRows().Count > 0 Then SetStatus(T("Der Text enthält nur bereits angewendete Änderungen."))
            Using dialog As New PostForm(AddressOf CreatePostText)
                dialog.ShowDialog(Me)
            End Using
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Text nicht erstellt: {0}", ex.Message), True)
        End Try
    End Sub

#End Region

#Region "Presets"

    Public Sub SavePreset(path As String)
        Dim values = _rows.Where(Function(r) r.CurrentRaw IsNot Nothing).
            Select(Function(r) New KeyValuePair(Of FfbParam, String)(r.Param, r.CurrentRaw)).ToList()
        Preset.Save(path, values)
        Dim skipped = _rows.Where(Function(r) r.CurrentRaw Is Nothing).Count()
        SetStatus(T("Preset mit {0} Werten gespeichert.", values.Count) &
                  If(skipped > 0, " " & T("{0} fehlende oder unterschiedliche Werte ausgelassen.", skipped), ""))
    End Sub

    Public Sub LoadPreset(path As String)
        Dim ignored As New List(Of String)
        Dim values = Preset.Load(path, ignored)
        Dim count = 0
        Dim missing = 0
        For Each row In _rows
            Dim raw As String = Nothing
            If Not values.TryGetValue(row.Param, raw) Then
                row.ResetToFile()
            ElseIf row.IsMissing Then
                missing += 1
            Else
                row.SetPending(raw, False)
                If row.IsChanged Then count += 1
            End If
        Next
        UpdateButtons()
        SetStatus(If(count = 0, T("Preset geladen: Das Fahrzeug hat diese Werte schon."), T("Preset geladen: {0} Werte weichen ab. ""Anwenden"" schreibt sie.", count)) &
                  If(missing > 0, " " & T("{0} gibt es in diesem Fahrzeug nicht.", missing), "") &
                  If(ignored.Count > 0, " " & T("{0} unbekannt oder ungültig.", ignored.Count), ""), ignored.Count > 0)
    End Sub

    Private Shared Function PresetFolder() As String
        Dim folder = Path.Combine(Application.StartupPath, "Presets")
        Return If(Directory.Exists(folder), folder, Application.StartupPath)
    End Function

    Private Sub btnPresetSave_Click(sender As Object, e As EventArgs) Handles btnPresetSave.Click
        If dlgSave.InitialDirectory = "" Then dlgSave.InitialDirectory = PresetFolder()
        If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            SavePreset(dlgSave.FileName)
        Catch ex As Exception When IsFileError(ex)
            SetStatus(T("Preset nicht gespeichert: {0}", ex.Message), True)
        End Try
    End Sub

    Private Sub btnPresetLoad_Click(sender As Object, e As EventArgs) Handles btnPresetLoad.Click
        If dlgOpen.InitialDirectory = "" Then dlgOpen.InitialDirectory = PresetFolder()
        If dlgOpen.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            LoadPreset(dlgOpen.FileName)
        Catch ex As Exception When IsFileError(ex) OrElse TypeOf ex Is ArgumentException OrElse
                                   TypeOf ex Is InvalidDataException OrElse TypeOf ex Is InvalidOperationException
            SetStatus(T("Preset nicht lesbar: {0}", ex.Message), True)
        End Try
    End Sub

#End Region

    Private Shared Function IsFileError(ex As Exception) As Boolean
        Return TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
    End Function

    Private Sub SetStatus(text As String, Optional isError As Boolean = False)
        lblStatus.Text = text
        lblStatus.ForeColor = If(isError, Color.Firebrick, SystemColors.ControlText)
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Not DiscardPending() Then e.Cancel = True
    End Sub
End Class
