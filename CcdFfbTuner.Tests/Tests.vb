Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms
Imports CcdFfbTuner

''' <summary>
''' Prüft Dateilogik und Oberfläche mit Kopien der Originaldateien.
''' Aufruf: CcdFfbTuner.Tests.exe [Projektordner] [Ordner für Bildschirmfotos]
''' </summary>
Public Module Tests
    Private _failed As Integer
    Private _passed As Integer

    <STAThread>
    Public Function Main(args As String()) As Integer
        Thread.CurrentThread.CurrentCulture = New CultureInfo("de-DE")
        Application.EnableVisualStyles()
        Dim root = If(args.Length > 0, args(0), FindRoot())
        Dim work = Path.Combine(Path.GetTempPath(), "ccd-ffb-test-" & Guid.NewGuid().ToString("N"))
        Try
            TestEveryValue(CopyCars(root, Path.Combine(work, "a")))
            TestBackups(CopyCars(root, Path.Combine(work, "b")))
            TestSpecialCases(Path.Combine(work, "c"))
            TestTranslations(Path.Combine(root, "CcdFfbTuner"))
            For Each presetFile In Directory.GetFiles(Path.Combine(root, "CcdFfbTuner", "Presets"), "*.json")
                TestShippedPreset(presetFile, CopyCars(root, Path.Combine(work, Path.GetFileNameWithoutExtension(presetFile))))
            Next
            TestForm(CopyCars(root, Path.Combine(work, "e")), work, If(args.Length > 1, args(1), Nothing),
                     Path.Combine(root, ProfileDb.FileName))
        Finally
            Directory.Delete(work, True)
        End Try
        Console.WriteLine(_passed & " bestanden, " & _failed & " fehlgeschlagen")
        Return If(_failed = 0, 0, 1)
    End Function

    Private Function FindRoot() As String
        Dim d = New DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory)
        While d IsNot Nothing AndAlso Not Directory.Exists(Path.Combine(d.FullName, "data-gamedata-cars"))
            d = d.Parent
        End While
        If d Is Nothing Then Throw New DirectoryNotFoundException("data-gamedata-cars nicht gefunden")
        Return d.FullName
    End Function

    Private Sub Check(ok As Boolean, name As String)
        If ok Then
            _passed += 1
        Else
            _failed += 1
            Console.WriteLine("FEHLER: " & name)
        End If
    End Sub

    Private Function CopyCars(root As String, target As String) As String
        For Each f In Directory.GetFiles(Path.Combine(root, "data-gamedata-cars"), CarFile.FileName, SearchOption.AllDirectories)
            Dim dir = Path.Combine(target, New DirectoryInfo(Path.GetDirectoryName(f)).Name)
            Directory.CreateDirectory(dir)
            File.Copy(f, Path.Combine(dir, CarFile.FileName))
        Next
        Return target
    End Function

    Private Function OtherValue(p As FfbParam, current As String) As String
        If p.IsChoice Then Return p.Choices.First(Function(c) Not FfbParam.SameValue(c.Key, current)).Key
        Return If(current = "0.37", "0.38", "0.37")
    End Function

    ''' <summary>Jeder Wert in jedem Auto: Nur die eine Zeile ändert sich, und der Rückweg ist bytegleich.</summary>
    Private Sub TestEveryValue(folder As String)
        Dim cars = CarFile.LoadAll(folder)
        Check(cars.Count = 30, "30 FFB-Fahrzeuge, gefunden: " & cars.Count)
        Check(cars(0).Name = "Car01" AndAlso cars(1).Name = "Car05", "Sortierung nach Nummer")
        For Each car In cars
            For Each p In FfbParams.All
                Dim label = car.Name & " " & p.Key
                Dim old = car.GetValue(p)
                If old Is Nothing Then
                    Check(CarFile.SetValue(car.Text, p, "1") = car.Text, label & ": fehlender Schlüssel ergänzt")
                    Continue For
                End If
                Check(p.IsValidRaw(old), label & ": Originalwert gilt als ungültig: " & old)
                Check(CarFile.SetValue(car.Text, p, old) = car.Text, label & ": gleicher Wert ändert Text")
                Dim raw = OtherValue(p, old)
                Dim changed = CarFile.SetValue(car.Text, p, raw)
                Dim before = car.Text.Split(ControlChars.Lf)
                Dim after = changed.Split(ControlChars.Lf)
                Dim diff = Enumerable.Range(0, before.Length).Where(Function(i) before(i) <> after(i)).ToList()
                Check(before.Length = after.Length AndAlso diff.Count = 1 AndAlso
                      after(diff(0)).TrimStart().StartsWith(p.FileKey), label & ": mehr als eine Zeile geändert")
                Check(changed.Length = car.Text.Length - old.Length + raw.Length, label & ": Länge falsch")
                Check(New String(changed.Where(Function(c) c = ControlChars.Cr).ToArray()).Length = before.Length - 1, label & ": CRLF")
            Next
        Next
    End Sub

    Private Sub TestBackups(folder As String)
        Dim car = CarFile.LoadAll(folder)(0)
        Dim original = File.ReadAllBytes(car.Path)
        Dim limit = FfbParams.Find("ff_SideForce_SteeringFactorLimit")
        Dim change = Function(v As String) New Dictionary(Of FfbParam, String) From {{limit, v}}

        Check(Not car.Apply(change("0.10")), "Gleicher Wert wird geschrieben")
        Check(Not File.Exists(car.OriginalPath), "Sicherung ohne Änderung angelegt")
        Check(car.Apply(change("0.03")), "Schreiben")
        Dim first = File.ReadAllBytes(car.Path)
        Check(File.ReadAllBytes(car.OriginalPath).SequenceEqual(original), "Original gesichert")
        Check(car.Apply(change("0.005")), "Zweites Schreiben")
        Dim second = File.ReadAllBytes(car.Path)
        Check(car.GetValue(limit) = "0.005", "Wert 0.005")
        Check(File.ReadAllBytes(car.OriginalPath).SequenceEqual(original), "Original nicht überschrieben")
        Check(File.ReadAllBytes(car.PreviousPath).SequenceEqual(first), "Vorher-Stand")
        Check(car.Undo() AndAlso File.ReadAllBytes(car.Path).SequenceEqual(first), "Zurück")
        Check(car.Undo() AndAlso File.ReadAllBytes(car.Path).SequenceEqual(second), "Zurück tauscht")
        Check(car.IsChanged, "Als geändert erkannt")
        Check(car.RestoreOriginal() AndAlso File.ReadAllBytes(car.Path).SequenceEqual(original), "Original bytegleich")
        Check(Not car.IsChanged, "Nicht mehr geändert")

        File.AppendAllText(car.Path, "# von Hand" & vbCrLf)
        car.Apply(change("0.02"))
        Check(File.ReadAllText(car.Path).Contains("# von Hand"), "Handänderung erhalten")
    End Sub

    Private Sub TestSpecialCases(folder As String)
        Dim resistance = FfbParams.Find("ff_SteeringResistancePoint.Resistance")
        Dim text = "#ff_SteeringResistancePoint=(Speed=1, Resistance=9)" & vbCrLf &
                   "ff_SteeringResistancePoint=(Speed=5, Resistance=0.2)" & vbCrLf &
                   "ff_SteeringResistancePoint=(Speed=50, Resistance=0.4) # Ende" & vbCrLf
        Dim expected = text.Replace("=0.2)", "=0.1)").Replace("=0.4)", "=0.2)")
        Check(CarFile.SetValue(text, resistance, "0.1") = expected, "Mehrere Stützpunkte im Verhältnis")

        Dim add = FfbParams.Find("ff_SteeringResistanceAdd")
        Check(CarFile.SetValue("ff_SteeringResistanceAdd = 0.3 # alt", add, "0.06") = "ff_SteeringResistanceAdd = 0.06 # alt",
              "Kommentar hinter dem Wert")

        Dim period = FfbParams.Find("ff_Crash_periodic.Period")
        Check(period.FormatRaw("120000") = "8.33" AndAlso period.ToRaw(100) = "10000", "Umrechnung Hz")
        Dim duration = FfbParams.Find("ff_Crash_duration")
        Check(duration.FormatRaw("-1") = "-1" AndAlso duration.ToRaw(-1) = "-1" AndAlso duration.ToRaw(400) = "400000", "Umrechnung ms")

        Directory.CreateDirectory(folder)
        Dim file1 = Path.Combine(folder, "p.json")
        File.WriteAllText(file1, "{""ff_Crash_duration"": ""5) boese"", ""gibtsnicht"": ""1"", ""ff_SideForce_MaxSpeed"": 6}")
        Dim ignored As New List(Of String)
        Dim values = Preset.Load(file1, ignored)
        Check(values.Count = 1 AndAlso ignored.Count = 2, "Ungültige Preset-Werte verworfen")
    End Sub

    ''' <summary>Das mitgelieferte Preset ist vollständig, gültig und kommt genau so in der Datei an.</summary>
    Private Sub TestShippedPreset(presetFile As String, folder As String)
        Dim ignored As New List(Of String)
        Dim values = Preset.Load(presetFile, ignored)
        Check(ignored.Count = 0 AndAlso values.Count = FfbParams.All.Count, "Preset vollständig")
        Dim car = CarFile.LoadAll(folder)(0)
        car.Apply(values)
        For Each p In FfbParams.All
            Check(FfbParam.SameValue(car.GetValue(p), values(p)), "Preset: " & p.Key)
        Next
    End Sub

    ''' <summary>Jeder Text in T("...") und TIn(..., "...") steht in der Übersetzungstabelle.</summary>
    Private Sub TestTranslations(sourceFolder As String)
        Dim found = 0
        For Each f In Directory.GetFiles(sourceFolder, "*.vb").Where(Function(x) Path.GetFileName(x) <> "Lang.vb")
            For Each m As Match In Regex.Matches(
                File.ReadAllText(f), "\b(?:T\(|TIn\(\w+, )""((?:[^""]|"""")*)""")
                Dim key = m.Groups(1).Value.Replace("""""", """")
                found += 1
                Check(Lang.HasTranslation(key), "Übersetzung fehlt: " & key)
            Next
        Next
        Check(found > 50, "Texte im Quellcode gefunden: " & found)
    End Sub

    Private Function Row(form As Form, key As String) As ParamRow
        Return AllRows(form).Single(Function(r) r.ParamKey = key)
    End Function

    Private Function AllRows(parent As Control) As List(Of ParamRow)
        Dim result As New List(Of ParamRow)
        For Each c As Control In parent.Controls
            If TypeOf c Is ParamRow Then result.Add(DirectCast(c, ParamRow)) Else result.AddRange(AllRows(c))
        Next
        Return result
    End Function

    Private Function Find(Of T As Control)(form As Control, name As String) As T
        Return DirectCast(form.Controls.Find(name, True).Single(), T)
    End Function

    Private Declare Auto Function SendMessage Lib "user32.dll" (hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr

    ' Echter Mausklick auf den Schalter (BM_CLICK)
    Private Sub ClickSwitch(row As ParamRow)
        SendMessage(Find(Of CheckBox)(row, "chkOn").Handle, &HF5, IntPtr.Zero, IntPtr.Zero)
    End Sub

    Private Function State(row As ParamRow) As CheckState
        Return Find(Of CheckBox)(row, "chkOn").CheckState
    End Function

    Private Sub TypeValue(row As ParamRow, text As String)
        Find(Of TextBox)(row, "txtValue").Text = text
        row.CommitText()
    End Sub

    ' Nur Aufbau und Verhalten prüfen, denn die Profile ändern sich beim Spielen.
    Private Sub TestProfiles(form As MainForm, work As String, source As String)
        If Not File.Exists(source) Then
            Console.WriteLine("Hinweis: keine profiles.db3, Profiltest übersprungen")
            Return
        End If
        Dim copy = Path.Combine(work, "Prüfung ä.db3")
        File.Copy(source, copy)
        Dim before = File.ReadAllBytes(copy)
        Dim profiles = ProfileDb.Load(copy)
        Check(profiles.Count > 0 AndAlso profiles.All(Function(p) p.Name <> "" AndAlso p.CarName.StartsWith("car")), "Profile gelesen")
        form.OpenProfiles(copy)
        Check(Find(Of ListView)(form, "lstProfiles").Items.Count = profiles.Count, "Profile angezeigt")
        For Each p In profiles
            form.SelectProfile(p)
            Check(String.Equals(Find(Of ComboBox)(form, "cboCar").Text, p.CarName, StringComparison.OrdinalIgnoreCase), "Profil wählt Auto: " & p.Name)
        Next
        Check(File.ReadAllBytes(copy).SequenceEqual(before), "Datenbank unverändert")

        TestFreeDriveReset(form, copy, profiles)

        Dim broken = Path.Combine(work, "kaputt.db3")
        File.WriteAllText(broken, New String("x"c, 2000))
        Dim failed = False
        Try
            ProfileDb.Load(broken)
        Catch ex As IOException
            failed = True
        End Try
        Check(failed, "Kaputte Datenbank gemeldet")
        form.SelectCar("Car01")
    End Sub

    Private Sub TestFreeDriveReset(form As MainForm, db As String, profiles As List(Of PlayerProfile))
        Dim victim = profiles.OrderByDescending(Function(p) p.FreeDrives).First()
        If victim.FreeDrives = 0 Then Return
        Dim before = File.ReadAllBytes(db)
        ' Alles, was nicht zur freien Fahrt dieses Profils gehört, muss gleich bleiben.
        Dim own = "Profile='" & victim.Name.Replace("'", "''") & "' AND Type='Unspecified' AND Status='NotApplicable'"
        Dim queries = {
            "SELECT * FROM DriveSessions WHERE NOT (" & own & ") ORDER BY GUID",
            "SELECT * FROM DriveStatistics WHERE Session NOT IN (SELECT GUID FROM DriveSessions WHERE " & own & ") ORDER BY rowid",
            "SELECT * FROM ProfileSettings ORDER BY rowid", "SELECT * FROM ProfilePresetBindings ORDER BY rowid",
            "SELECT * FROM ProfilePresetParameters ORDER BY rowid", "SELECT * FROM AchievementStatistics ORDER BY rowid",
            "SELECT Name, GUID FROM Profiles ORDER BY rowid"}
        Dim dump = Function() String.Join(vbLf, queries.SelectMany(Function(q) ProfileDb.Query(db, q)).Select(Function(r) String.Join("|", r)))
        Dim rest = dump()

        ' Offene Datei: ablehnen, nichts ändern
        Using New FileStream(db, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
            form.ResetFreeDrives(victim.Name)
        End Using
        Check(File.ReadAllBytes(db).SequenceEqual(before), "Offene Datenbank bleibt unberührt")

        form.ResetFreeDrives(victim.Name)
        Dim after = ProfileDb.Load(db).Single(Function(p) p.Name = victim.Name)
        Check(after.FreeDrives = 0 AndAlso after.FreeDrivePoints = 0, "Freie Fahrt zurückgesetzt")
        Check(dump() = rest, "Alles andere in der Datenbank gleich")
        Check(ProfileDb.Query(db, "SELECT COUNT(*) FROM DriveStatistics WHERE Session NOT IN (SELECT GUID FROM DriveSessions)")(0)(0) = "0", "Keine verwaisten Ereignisse")
        Check(ProfileDb.Query(db, "PRAGMA integrity_check")(0)(0) = "ok", "Datenbank in Ordnung")
        Dim backups = Directory.GetFiles(Path.GetDirectoryName(db), Path.GetFileName(db) & ".sicherung-*")
        Check(backups.Length = 1 AndAlso File.ReadAllBytes(backups(0)).SequenceEqual(before), "Datenbank bytegleich gesichert")
        Check(Not Find(Of Button)(form, "btnResetFree").Enabled OrElse Find(Of ComboBox)(form, "cboProfile").Text <> victim.Name, "Knopf danach aus")
    End Sub

    Private Sub TestForm(folder As String, work As String, shots As String, profilesFile As String)
        Using form As New MainForm()
            form.Confirm = Function(t) True
            form.OpenFolder(folder)
            form.Show()
            Application.DoEvents()

            TestProfiles(form, work, profilesFile)

            Dim keys = AllRows(form).Select(Function(r) r.ParamKey).ToList()
            Check(keys.Count = FfbParams.All.Count AndAlso Not FfbParams.All.Any(Function(p) Not keys.Contains(p.Key)), "Jeder Parameter hat eine Zeile")
            Check(Not AllRows(form).Any(Function(r) r.IsChanged), "Nach dem Start nichts geändert")

            Dim car = New CarFile(Path.Combine(folder, "Car01", CarFile.FileName))
            Dim original = car.Text
            Dim limit = Row(form, "ff_SideForce_SteeringFactorLimit")
            Dim add = Row(form, "ff_SteeringResistanceAdd")
            Dim point = Row(form, "ff_SteeringResistancePoint.Resistance")

            ' Eingabe mit deutschem Komma, Mitziehen im Verhältnis
            TypeValue(limit, "0,005")
            TypeValue(add, "0.06")
            Check(limit.CurrentRaw = "0.005" AndAlso limit.IsChanged, "Komma-Eingabe")
            Check(point.CurrentRaw = "0.06" AndAlso point.IsChanged, "Stützpunkt zieht mit")
            TypeValue(limit, "abc")
            Check(limit.CurrentRaw = "0.005", "Unsinn abgelehnt")
            Shot(form, shots, "lenkung.png", 0)

            ' Effekt-Auswahl zeigt nach dem Schreiben den Dateistand
            Dim ground = Row(form, "ff_GroundTrembling_enabled")
            For Each r In AllRows(form).Where(Function(x) x.Param.IsSwitch)
                Check(State(r) = If(car.GetValue(r.Param) = "true", CheckState.Checked, CheckState.Unchecked), "Schalter zeigt Datei: " & r.ParamKey)
            Next
            Find(Of TabControl)(form, "tabMain").SelectedIndex = 2
            Application.DoEvents()
            ClickSwitch(ground)
            Check(State(ground) = CheckState.Checked AndAlso ground.IsChanged, "Klick schaltet ein")
            ClickSwitch(ground)
            Check(State(ground) = CheckState.Unchecked AndAlso Not ground.IsChanged, "Zweiter Klick: wie Datei, keine Änderung")
            ClickSwitch(ground)
            Shot(form, shots, "vibrationen.png", 2)
            form.ApplyChanges()
            Find(Of TabControl)(form, "tabMain").SelectedIndex = 0
            Application.DoEvents()
            Check(State(ground) = CheckState.Checked, "Schalter bleibt nach dem Schreiben an")
            car.Reload()
            Check(car.GetValue(limit.Param) = "0.005" AndAlso car.GetValue(add.Param) = "0.06", "Aus der Oberfläche geschrieben")
            Check(car.GetValue(ground.Param) = "true" AndAlso ground.CurrentRaw = "true" AndAlso Not ground.IsChanged, "Schalter nach dem Schreiben")
            Dim newLines = car.Text.Split(ControlChars.Lf)
            Check(original.Split(ControlChars.Lf).Where(Function(l, i) l <> newLines(i)).Count() = 4, "Genau vier Zeilen geändert")

            ' Regler: kleinster Schritt bewegt den Wert, ganz links ist 0
            Dim track = Find(Of TrackBar)(limit, "trkValue")
            track.Value = 0
            Check(limit.CurrentRaw = "0", "Regler ganz links")
            track.Value = 1000
            Check(limit.CurrentRaw = "1", "Regler ganz rechts")
            Find(Of Button)(limit, "btnRevert").PerformClick()
            Check(limit.CurrentRaw = "0.005" AndAlso Not limit.IsChanged, "Zurücknehmen zeigt Dateiwert")

            ' Sprachwechsel: alles übersetzt, offene Änderung bleibt
            TypeValue(limit, "0.02")
            form.SetLanguage(True)
            Check(limit.IsChanged AndAlso limit.CurrentRaw = "0.02", "Änderung übersteht Sprachwechsel")
            Check(Find(Of Label)(limit, "lblFile").Text = "File: 0.005" AndAlso Find(Of Button)(form, "btnApply").Text = "Apply (1)", "Englische Texte")
            Dim wave = Find(Of ComboBox)(Row(form, "ff_Crash_periodic.type"), "cboValue")
            Check(wave.Text = "Sine" AndAlso Not Row(form, "ff_Crash_periodic.type").IsChanged, "Auswahlfeld übersetzt")
            Shot(form, shots, "english.png", 0)
            Shot(form, shots, "english2.png", 3)
            Using post As New PostForm(AddressOf form.CreatePostText)
                Check(Find(Of TextBox)(post, "txtPost").Text.StartsWith("City Car Driving - force feedback settings"), "Posting-Fenster startet englisch")
            End Using
            Check(Lang.Missing.Count = 0, "Nicht übersetzt: " & String.Join(" / ", Lang.Missing))
            form.SetLanguage(False)
            Check(Find(Of Label)(limit, "lblFile").Text = "Datei: 0.005" AndAlso Find(Of Button)(form, "btnUndo").Text = "Letzte Änderung zurück", "Zurück auf Deutsch")
            Find(Of TabControl)(form, "tabMain").SelectedIndex = 0
            Application.DoEvents()
            Find(Of Button)(limit, "btnRevert").PerformClick()

            ' Text zum Posten
            Dim german = form.CreatePostText(False)
            Dim english = form.CreatePostText(True)
            Check(german.Contains("== Car01 ==") AndAlso german.Contains("Rückstellung, Volle Kraft ab Einschlag: 0.1 -> 0.005"), "Text deutsch")
            Check(german.Contains(vbLf & "ff_SideForce_SteeringFactorLimit = 0.005") AndAlso german.Contains("(Speed=5, Resistance=0.06)"), "Text enthält Dateizeilen")
            Check(english.Contains("Ground, Ground effect: off -> on") AndAlso english.Contains(MainForm.ToolVersion), "Text englisch")
            Check(Not File.Exists(profilesFile) OrElse Not ProfileDb.Load(profilesFile).Any(Function(p) (german & english).Contains(p.Name)), "Kein Profilname im Text")
            If shots IsNot Nothing Then
                Using post As New PostForm(AddressOf form.CreatePostText)
                    post.Show()
                    Application.DoEvents()
                    Using bmp As New Bitmap(post.Width, post.Height)
                        post.DrawToBitmap(bmp, New Rectangle(0, 0, post.Width, post.Height))
                        bmp.Save(Path.Combine(shots, "text.png"))
                    End Using
                End Using
            End If

            form.UndoLast()
            Check(form.CreatePostText(False) Is Nothing, "Ohne Änderung kein Text")
            car.Reload()
            Check(car.Text = original, "Zurück aus der Oberfläche")

            ' Fehlender Schlüssel
            form.SelectCar("Car24")
            Check(add.IsMissing AndAlso Not add.Enabled, "Car24 ohne SteeringResistanceAdd")

            ' Alle Autos
            form.SelectCar("Alle Autos")
            Dim maxSpeed = Row(form, "ff_SideForce_MaxSpeed")
            Check(maxSpeed.CurrentRaw Is Nothing AndAlso limit.CurrentRaw = "0.1", "Unterschiedliche Werte erkannt")
            Shot(form, shots, "alle.png", 0)
            TypeValue(limit, "0.03")
            form.ApplyChanges()
            Dim cars = CarFile.LoadAll(folder)
            Check(cars.All(Function(c) c.GetValue(limit.Param) = "0.03"), "Alle Autos geschrieben")
            Check(cars.Select(Function(c) c.GetValue(maxSpeed.Param)).Distinct().Count() = 2, "Nicht Angehaktes unberührt")
            form.RestoreOriginal()
            Check(New CarFile(car.Path).Text = original, "Alle auf Original")

            ' Preset hin und zurück
            form.SelectCar("Car126")
            TypeValue(limit, "0.04")
            Dim presetFile = Path.Combine(work, "test.json")
            form.SavePreset(presetFile)
            form.SelectCar("Car01")
            form.LoadPreset(presetFile)
            Check(limit.IsChanged AndAlso limit.CurrentRaw = "0.04", "Preset angehakt")
            form.ApplyChanges()
            Check(New CarFile(car.Path).GetValue(limit.Param) = "0.04", "Preset geschrieben")

            ' Schreibgeschützte Datei: Fehler melden, Haken behalten
            TypeValue(limit, "0.07")
            File.SetAttributes(car.Path, FileAttributes.ReadOnly)
            form.ApplyChanges()
            File.SetAttributes(car.Path, FileAttributes.Normal)
            Check(limit.IsChanged AndAlso limit.CurrentRaw = "0.07", "Haken bleibt bei Schreibfehler")

            Shot(form, shots, "aufprall.png", 1)
            Shot(form, shots, "erweitert.png", 3)
        End Using
    End Sub

    Private Sub Shot(form As Form, folder As String, name As String, tab As Integer)
        If folder Is Nothing Then Return
        Find(Of TabControl)(form, "tabMain").SelectedIndex = tab
        Application.DoEvents()
        Using bmp As New Bitmap(form.Width, form.Height)
            form.DrawToBitmap(bmp, New Rectangle(0, 0, form.Width, form.Height))
            bmp.Save(Path.Combine(folder, name))
        End Using
    End Sub
End Module
