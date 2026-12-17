Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms

''' <summary>
''' Deutsch/Englisch. Der deutsche Text ist zugleich der Schlüssel: Im Designer und im Code steht Deutsch,
''' hier steht die Übersetzung. Fehlt sie, bleibt der deutsche Text stehen und landet in Missing.
''' </summary>
Public Module Lang

    Public Property English As Boolean
    Public ReadOnly Missing As New HashSet(Of String)

    Private ReadOnly SettingsFile As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CCD-FFB-Tuner", "sprache.txt")
    Private ReadOnly Originals As New ConditionalWeakTable(Of Object, String)
    Private ReadOnly Table As Dictionary(Of String, String) = Build()

    Public Function T(german As String, ParamArray args As Object()) As String
        Return TIn(English, german, args)
    End Function

    ''' <summary>Übersetzt unabhängig von der eingestellten Sprache</summary>
    Public Function TIn(toEnglish As Boolean, german As String, ParamArray args As Object()) As String
        Dim text = german
        If toEnglish AndAlso german <> "" AndAlso Not Table.TryGetValue(german, text) Then
            Missing.Add(german)
            text = german
        End If
        Return If(args.Length = 0, text, String.Format(CultureInfo.InvariantCulture, text, args))
    End Function

    Public Function HasTranslation(german As String) As Boolean
        Return Table.ContainsKey(german)
    End Function

    ''' <summary>Gemerkte Sprache, sonst die von Windows: Deutsch oder Englisch für alle anderen</summary>
    Public Sub LoadSetting()
        English = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName <> "de"
        Try
            If File.Exists(SettingsFile) Then English = File.ReadAllText(SettingsFile).Trim() <> "de"
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
        End Try
    End Sub

    Public Sub SaveSetting()
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile))
            File.WriteAllText(SettingsFile, If(English, "en", "de"))
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Nicht schlimm: Dann gilt beim nächsten Start wieder die Sprache von Windows.
        End Try
    End Sub

    ''' <summary>Deutscher Text aus dem Designer</summary>
    Public Function Original(item As Object, current As String) As String
        Return Originals.GetValue(item, Function(x) current)
    End Function

    ''' <summary>Übersetzt alle festen Beschriftungen unterhalb eines Steuerelements.</summary>
    Public Sub Apply(parent As Control)
        For Each c As Control In parent.Controls
            Dim row = TryCast(c, ParamRow)
            Dim list = TryCast(c, ListView)
            If row IsNot Nothing Then
                row.ApplyLanguage()
            ElseIf list IsNot Nothing Then
                For Each column As ColumnHeader In list.Columns
                    column.Text = T(Original(column, column.Text))
                Next
            Else
                If TypeOf c Is Label OrElse TypeOf c Is ButtonBase OrElse TypeOf c Is GroupBox OrElse TypeOf c Is TabPage Then
                    Dim german = Original(c, c.Text)
                    If german <> "" Then c.Text = T(german)
                End If
                If TypeOf c IsNot StatusStrip Then Apply(c)
            End If
        Next
    End Sub

    Private Function Build() As Dictionary(Of String, String)
        Dim d As New Dictionary(Of String, String)

        ' --- Hauptfenster ---
        d("Fahrzeug") = "Car"
        d("Ordner...") = "Folder..."
        d("Alle Autos") = "All cars"
        d("Auto") = "Car"
        d("Einschlag") = "Angle"
        d("Tempo") = "Speed"
        d("Widerst.") = "Resist."
        d("Profil") = "Profile"
        d("Aktuelles Auto") = "Current car"
        d("FFB-Stärke") = "FFB strength"
        d("Preset laden...") = "Load preset..."
        d("Preset speichern...") = "Save preset..."
        d("Original wiederherstellen") = "Restore original"
        d("Letzte Änderung zurück") = "Undo last change"
        d("Text zum Posten...") = "Text for posting..."
        d("Alle verwerfen") = "Discard all"
        d("Anwenden") = "Apply"
        d("Anwenden ({0})") = "Apply ({0})"
        d("Spielordner von City Car Driving (oder ein Ordner mit Fahrzeugen)") = "City Car Driving game folder (or a folder containing cars)"
        d("Preset laden") = "Load preset"
        d("Preset speichern") = "Save preset"
        d("Profildatenbank des Spiels auswählen") = "Select the game's profile database"
        d("Profildatenbank (profiles.db3)|profiles.db3") = "Profile database (profiles.db3)|profiles.db3"

        ' --- Reiter, Gruppen, Zeilen ---
        d("Lenkung") = "Steering"
        d("Aufprall") = "Crash"
        d("Vibrationen") = "Vibration"
        d("Erweitert") = "Advanced"
        d("Rückstellung") = "Self-centering"
        d("Volle Kraft ab Einschlag") = "Full force from angle"
        d("Volle Kraft ab Tempo") = "Full force from speed"
        d("Ruhezone um die Mitte") = "Dead zone at center"
        d("Kraftkurve: Schwelle") = "Force curve: threshold"
        d("Kraftkurve: Krümmung") = "Force curve: curvature"
        d("Lenkwiderstand") = "Steering resistance"
        d("Stärke") = "Strength"
        d("Stützpunkt: Widerstand") = "Curve point: resistance"
        d("Stützpunkt: Tempo") = "Curve point: speed"
        d("Obergrenze") = "Upper limit"
        d("Aufprall-Effekt") = "Crash effect"
        d("Wellenform") = "Waveform"
        d("Frequenz") = "Frequency"
        d("Dauer") = "Duration"
        d("Richtungsruck") = "Directional jolt"
        d("Verlauf") = "Envelope"
        d("Anfangsstärke") = "Initial strength"
        d("Anstiegszeit") = "Attack time"
        d("Endstärke") = "Final strength"
        d("Ausklingzeit") = "Fade time"
        d("Fahrwerk (Bordstein, Rasen)") = "Suspension (curb, grass)"
        d("Fahrwerk-Effekt") = "Suspension effect"
        d("Ansprechschwelle") = "Trigger threshold"
        d("Motorstart") = "Engine start"
        d("Motorstart-Effekt") = "Engine start effect"
        d("Untergrund") = "Ground"
        d("Untergrund-Effekt") = "Ground effect"
        d("Richtungsdruck") = "Directional pressure"
        d("Langsamfahrt") = "Low speed"
        d("Langsamfahrt-Effekt") = "Low speed effect"
        d("Aktiv bis Tempo") = "Active up to speed"
        d("Startverzögerung") = "Start delay"
        d("Seitenkraft") = "Side force"
        d("Rückstellkraft insgesamt") = "Centering force"
        d("Winkel-Faktor") = "Angle factor"
        d("Tempo-Faktor") = "Speed factor"
        d("Gas-Faktor") = "Throttle factor"
        d("Freie Fahrt: Strafpunkte löschen") = "Free driving: clear penalty points"
        d("Freie Fahrt zurücksetzen") = "Reset free driving"

        ' --- Werte ---
        d("an") = "on"
        d("aus") = "off"
        d("Rechteck") = "Square"
        d("Sinus") = "Sine"
        d("Dreieck") = "Triangle"
        d("Sägezahn auf") = "Sawtooth up"
        d("Sägezahn ab") = "Sawtooth down"
        d("nicht vorhanden") = "not available"
        d("Datei: {0}") = "File: {0}"
        d("unterschiedlich: {0}") = "different: {0}"
        d("Änderung zurücknehmen") = "Revert this change"

        ' --- Erklärungen ---
        d("Lenkeinschlag, ab dem die volle Rückstellkraft anliegt. Kleiner = stärker." & vbCrLf &
          "0.1 = Original (ca. 45° toter Bereich), 0.02-0.05 = gut, 0 = Lenkrad schaukelt sich auf." & vbCrLf &
          "Unter 0.01 hilft etwas mehr Lenkwiderstand gegen das Pendeln.") =
            "Steering angle at which the full centering force is reached. Smaller = stronger." & vbCrLf &
            "0.1 = original (about 45° of dead range), 0.02-0.05 = good, 0 = the wheel starts to oscillate." & vbCrLf &
            "Below 0.01, a little more steering resistance helps against oscillation."
        d("Tempo, ab dem die volle Rückstellkraft erreicht ist. Original 30 oder 60.") = "Speed at which the full centering force is reached. Original: 30 or 60."
        d("Vermutung: Bereich um die Mitte ohne Kraft, könnte das Pendeln dämpfen.") = "Assumption: range around the center without force, might reduce oscillation."
        d("Ungeprüft: Schwelle, unter der die Seitenkraft nicht ausgegeben wird.") = "Untested: threshold below which no side force is sent."
        d("Ungeprüft: Krümmung der Kraftkurve. 1 = Original.") = "Untested: curvature of the force curve. 1 = original."
        d("An: Lenken im Stand deutlich schwerer, dämpft das Pendeln.") = "On: steering is much heavier at standstill, dampens oscillation."
        d("Stärke des Lenkwiderstands. Der Wert am Stützpunkt zieht im Verhältnis mit." & vbCrLf &
          "Im Stand macht die Höhe im Test keinen Unterschied, erst 0 schaltet ihn ab.") =
            "Strength of the steering resistance. The value at the curve point follows proportionally." & vbCrLf &
            "At standstill the amount made no difference in tests, only 0 turns it off."
        d("Lenkwiderstand beim Tempo des Stützpunkts.") = "Steering resistance at the speed of the curve point."
        d("Tempo, für das der Widerstand am Stützpunkt gilt.") = "Speed to which the resistance of the curve point applies."
        d("Obergrenze des Lenkwiderstands.") = "Upper limit of the steering resistance."
        d("Effekt bei einem Aufprall.") = "Effect when the car crashes."
        d("Wellenform. Rechteck fühlt sich am härtesten an.") = "Waveform. Square feels the hardest."
        d("Stärke. Anfangs- und Endstärke ziehen im Verhältnis mit. Über 10000 vermutlich wirkungslos.") = "Strength. Initial and final strength follow proportionally. Probably no effect above 10000."
        d("Frequenz. Das G29 setzt sehr hohe Frequenzen kaum um.") = "Frequency. The G29 hardly reproduces very high frequencies."
        d("Dauer. -1 = endlos (Original).") = "Duration. -1 = endless (original)."
        d("Vermutung: konstanter Druck in eine Richtung während des Effekts.") = "Assumption: constant pressure in one direction during the effect."
        d("Stärke zu Beginn des Effekts.") = "Strength at the beginning of the effect."
        d("Zeit von der Anfangsstärke bis zur eigentlichen Stärke.") = "Time from the initial strength to the main strength."
        d("Stärke am Ende des Effekts.") = "Strength at the end of the effect."
        d("Zeit, in der der Effekt auf die Endstärke ausklingt.") = "Time in which the effect fades to the final strength."
        d("Effekt bei Bordstein und Rasen.") = "Effect on curbs and grass."
        d("Stärke. Original 50000.") = "Strength. Original: 50000."
        d("Vermutung: Ansprechschwelle. Kleiner = reagiert schon auf kleine Stöße.") = "Assumption: trigger threshold. Smaller = reacts to smaller bumps."
        d("Dauer eines Stoßes.") = "Duration of one bump."
        d("Vibration beim Starten des Motors.") = "Vibration when the engine starts."
        d("Stärke. Original 2000, 20000 war spürbar stärker.") = "Strength. Original: 2000, 20000 was noticeably stronger."
        d("Frequenz. Original 20 Hz.") = "Frequency. Original: 20 Hz."
        d("Stärke zu Beginn.") = "Strength at the beginning."
        d("Anstiegszeit.") = "Attack time."
        d("Stärke am Ende.") = "Strength at the end."
        d("Ausklingzeit.") = "Fade time."
        d("Vibration durch den Untergrund. Ab Werk aus.") = "Vibration caused by the ground. Off by default."
        d("Stärke.") = "Strength."
        d("Frequenz. Original 1000 Hz, für das G29 vermutlich zu hoch.") = "Frequency. Original: 1000 Hz, probably too high for the G29."
        d("Vermutung: konstanter Druck in eine Richtung.") = "Assumption: constant pressure in one direction."
        d("Dauer.") = "Duration."
        d("Vibration bei langsamer Fahrt. Ab Werk aus.") = "Vibration at low speed. Off by default."
        d("Tempo, bis zu dem der Effekt läuft.") = "Speed up to which the effect is active."
        d("Verzögerung bis zum Beginn.") = "Delay before the effect starts."
        d("Rückstellkraft insgesamt. Aus = keine Rückstellung.") = "Centering force as a whole. Off = no self-centering."
        d("Mit 5 geht das Lenkrad bei einer Vollbremsung zurück. Wenig Einfluss auf die normale Rückstellung.") = "At 5, the wheel returns during emergency braking. Little influence on normal self-centering."
        d("Wie Winkel-Faktor.") = "Same as angle factor."
        d("Im Test ohne spürbare Wirkung.") = "No noticeable effect in tests."

        ' --- Meldungen ---
        d("Spielordner nicht gefunden. Bitte über ""Ordner..."" auswählen.") = "Game folder not found. Please select it with ""Folder..."""
        d("Ordner nicht lesbar: {0}") = "Cannot read folder: {0}"
        d("{0} Fahrzeuge mit Force Feedback gefunden.") = "{0} cars with force feedback found."
        d("{0} Änderungen sind noch nicht angewendet. Verwerfen?") = "{0} changes have not been applied yet. Discard them?"
        d("Datei nicht lesbar: {0}") = "Cannot read file: {0}"
        d("Aktuelles Auto von: {0}") = "Current car of: {0}"
        d("In diesem Ordner liegen keine Fahrzeuge: {0}") = "There are no cars in this folder: {0}"
        d("Der Pfad konnte nicht gemerkt werden: {0}") = "The path could not be saved: {0}"
        d("profiles.db3 nicht gefunden") = "profiles.db3 not found"
        d("Doppelklick wählt dieses Auto.") = "Double-click to select this car."
        d("(nicht gefunden)") = "(not found)"
        d("auswählen...") = "select..."
        d("{0}. Doppelklick, um die Datei auszuwählen.") = "{0}. Double-click to select the file."
        d("Keine Profildatenbank gefunden") = "No profile database found"
        d("{0} freie Fahrten mit zusammen {1} Strafpunkten") = "{0} free drives with {1} penalty points in total"
        d("Das Spiel läuft noch. Bitte erst beenden, dann zurücksetzen.") = "The game is still running. Please close it before resetting."
        d("Alle freien Fahrten von ""{0}"" mit ihren Strafpunkten löschen?") = "Delete all free drives of ""{0}"" including their penalty points?"
        d("Übungen, Prüfungen und Karriere bleiben erhalten. Die Datenbank wird vorher gesichert.") = "Exercises, exams and career are kept. The database is backed up first."
        d("Freie Fahrt von {0} zurückgesetzt. Sicherung: {1}") = "Free driving of {0} has been reset. Backup: {1}"
        d("Nicht zurückgesetzt: {0}") = "Not reset: {0}"
        d("Das Auto von {0} ({1}) hat keine FFB-Werte in diesem Ordner.") = "The car of {0} ({1}) has no FFB values in this folder."
        d("Änderungen verworfen, angezeigt wird wieder der Stand der Datei.") = "Changes discarded, showing the values from the file again."
        d("{0} Werte in alle {1} Fahrzeuge schreiben?") = "Write {0} values to all {1} cars?"
        d("geändert") = "changed"
        d("auf den vorherigen Stand gesetzt") = "set back to the previous state"
        d("auf das Original zurückgesetzt") = "restored to the original"
        d("Den Stand vor dem letzten Schreiben zurückholen?") = "Bring back the state before the last write?"
        d("Den gesicherten Originalstand wiederherstellen?") = "Restore the saved original?"
        d("Alle {0} Fahrzeuge, jedes mit seiner eigenen Sicherung") = "All {0} cars, each with its own backup"
        d("Noch nicht angewendete Änderungen gehen verloren.") = "Changes that have not been applied will be lost."
        d("Betrifft: {0}") = "Affects: {0}"
        d("Nichts geschrieben.") = "Nothing written."
        d("Keine Schreibrechte, bitte als Administrator starten.") = "No write permission, please run as administrator."
        d("1 Fahrzeug") = "1 car"
        d("{0} Fahrzeuge") = "{0} cars"
        d("{0} Fehler: {1}") = "{0} errors: {1}"
        d("Keine Änderung nötig, die Dateien haben diesen Stand schon.") = "No change needed, the files already have these values."
        d("Im Spiel die Fahrt neu starten.") = "Restart the drive in the game."
        d("{0}: Keine Abweichung vom gesicherten Original, es gibt nichts zu posten.") = "{0}: No difference from the saved original, there is nothing to post."
        d("Der Text enthält nur bereits angewendete Änderungen.") = "The text only contains changes that have already been applied."
        d("Text nicht erstellt: {0}") = "Text not created: {0}"
        d("Preset mit {0} Werten gespeichert.") = "Preset with {0} values saved."
        d("{0} fehlende oder unterschiedliche Werte ausgelassen.") = "{0} missing or differing values skipped."
        d("Preset geladen: Das Fahrzeug hat diese Werte schon.") = "Preset loaded: the car already has these values."
        d("Preset geladen: {0} Werte weichen ab. ""Anwenden"" schreibt sie.") = "Preset loaded: {0} values differ. ""Apply"" writes them."
        d("{0} gibt es in diesem Fahrzeug nicht.") = "{0} do not exist in this car."
        d("{0} unbekannt oder ungültig.") = "{0} unknown or invalid."
        d("Preset nicht gespeichert: {0}") = "Preset not saved: {0}"
        d("Preset nicht lesbar: {0}") = "Cannot read preset: {0}"
        d("Die Datei enthält kein Preset.") = "The file does not contain a preset."
        d("Die Datenbank wurde nicht sauber geschlossen. Bitte das Spiel einmal starten und beenden.") = "The database was not closed properly. Please start and close the game once."
        d("Dieses Windows enthält keine SQLite-Bibliothek.") = "This version of Windows does not include the SQLite library."
        d("{0}: SQLite-Fehler {1}.") = "{0}: SQLite error {1}."

        ' --- Text zum Posten ---
        d("Text zum Posten") = "Text for posting"
        d("Englisch") = "English"
        d("Kopieren") = "Copy"
        d("Schließen") = "Close"
        d("Der Text lässt sich hier noch ändern. Bitte das Lenkrad eintragen.") = "You can still edit the text here. Please fill in your wheel."
        d("In die Zwischenablage kopiert.") = "Copied to the clipboard."
        d("Die Zwischenablage ist gerade belegt, bitte noch einmal versuchen.") = "The clipboard is busy, please try again."
        d("City Car Driving - Force-Feedback-Einstellungen") = "City Car Driving - force feedback settings"
        d("Lenkrad: ") = "Wheel: "
        d("Force-Feedback-Stärke im Spiel: {0}") = "Force feedback strength in the game: {0}"
        d("Datei: City Car Driving\data\gamedata\cars\<Auto>\CarProperty.ini (vorher sichern, danach die Fahrt neu starten)") =
            "File: City Car Driving\data\gamedata\cars\<car>\CarProperty.ini (make a backup first, then restart the drive)"
        d("Erstellt mit CCD-FFB-Tuner {0}") = "Created with CCD-FFB-Tuner {0}"
        Return d
    End Function
End Module
