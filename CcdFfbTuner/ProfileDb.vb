Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text

''' <summary>Ein Spielerprofil aus der Datenbank des Spiels</summary>
Public Class PlayerProfile
    Public Property Name As String
    ''' <summary>Ordnername des gewählten Autos, z. B. "car01" (Schreibweise wie in der Datenbank)</summary>
    Public Property CarName As String
    Public Property FfbEnabled As Boolean
    ''' <summary>Gesamtstärke 0 bis 1; Nothing, wenn sie nicht gespeichert ist</summary>
    Public Property Gain As Double?

    ''' <summary>Anzahl der gespeicherten freien Fahrten und ihre Strafpunkte</summary>
    Public Property FreeDrives As Integer
    Public Property FreeDrivePoints As Integer

    Public ReadOnly Property FfbText As String
        Get
            If Not FfbEnabled Then Return T("aus")
            If Not Gain.HasValue Then Return T("an")
            Return Math.Round(Gain.Value * 100).ToString("0", CultureInfo.InvariantCulture) & " %"
        End Get
    End Property
End Class

''' <summary>
''' Liest die profiles.db3 des Spiels. Geschrieben wird nur in ResetFreeDrives.
''' Benutzt die in Windows 10/11 enthaltene SQLite-Bibliothek, daher kein externes Paket.
''' </summary>
Public Module ProfileDb
    Public Const FileName As String = "profiles.db3"

    Private ReadOnly SettingsFile As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CCD-FFB-Tuner", "profile.txt")

    ''' <summary>
    ''' Sucht die Datenbank: gemerkter Pfad, Dokumente\Forward Development, dann die Ordner
    ''' oberhalb der Fahrzeuge (für Kopien). Nothing, wenn nichts gefunden wird.
    ''' </summary>
    Public Function Find(carsFolder As String) As String
        Try
            If File.Exists(SettingsFile) Then
                Dim saved = File.ReadAllText(SettingsFile).Trim()
                If File.Exists(saved) Then Return saved
            End If
            Dim docs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Forward Development")
            If Directory.Exists(docs) Then
                Dim newest = Directory.GetFiles(docs, FileName, SearchOption.AllDirectories).
                    OrderByDescending(Function(f) File.GetLastWriteTimeUtc(f)).FirstOrDefault()
                If newest IsNot Nothing Then Return newest
            End If
            Dim folder = If(carsFolder Is Nothing, Nothing, New DirectoryInfo(carsFolder))
            While folder IsNot Nothing
                Dim candidate = Path.Combine(folder.FullName, FileName)
                If File.Exists(candidate) Then Return candidate
                folder = folder.Parent
            End While
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
            ' Nicht lesbar: Der Nutzer kann die Datei selbst auswählen.
        End Try
        Return Nothing
    End Function

    Public Sub Remember(file As String)
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile))
        IO.File.WriteAllText(SettingsFile, file)
    End Sub

    ''' <summary>Alle Profile, das zuletzt gefahrene zuerst. Wirft IOException, wenn die Datei nicht lesbar ist.</summary>
    Public Function Load(file As String) As List(Of PlayerProfile)
        Dim rows = Query(file,
            "SELECT p.Name," &
            " (SELECT Value FROM ProfileSettings s WHERE s.ProfileName=p.Name AND s.Name='CarName')," &
            " (SELECT Value FROM ProfileSettings s WHERE s.ProfileName=p.Name AND s.Name='Force Feedback:EnableForceFeedback')," &
            " (SELECT Value FROM ProfileSettings s WHERE s.ProfileName=p.Name AND s.Name='Force Feedback:ForceFeedbackGain')," &
            " (SELECT COUNT(*) FROM DriveSessions d WHERE d.Profile=p.Name AND " & FreeDrive & ")," &
            " (SELECT COALESCE(SUM(t.Score),0) FROM DriveStatistics t JOIN DriveSessions d ON d.GUID=t.Session" &
            "  WHERE d.Profile=p.Name AND " & FreeDrive & ")" &
            " FROM Profiles p ORDER BY (SELECT MAX(Date) FROM DriveSessions d WHERE d.Profile=p.Name) DESC, p.Name")
        Return rows.Select(
            Function(r)
                Dim gain As Double
                Return New PlayerProfile With {
                    .Name = r(0),
                    .CarName = If(r(1), "").Trim(""""c).Split("/"c).Last(),
                    .FfbEnabled = FfbParam.SameValue(r(2), "true"),
                    .FreeDrives = Integer.Parse(r(4), CultureInfo.InvariantCulture),
                    .FreeDrivePoints = CInt(Double.Parse(r(5), CultureInfo.InvariantCulture)),
                    .Gain = If(FfbParam.TryParseRaw(r(3), gain), gain, New Double?())}
            End Function).ToList()
    End Function

    ' So kennzeichnet das Spiel die Freie Fahrt. Der Name in der Datenbank hängt von der Sprache ab.
    Private Const FreeDrive As String = "d.Type='Unspecified' AND d.Status='NotApplicable'"

    ''' <summary>
    ''' Löscht alle freien Fahrten eines Profils samt Ereignissen. Vorher wird die Datenbank gesichert.
    ''' Das Spiel muss beendet sein.
    ''' </summary>
    ''' <returns>Pfad der Sicherung</returns>
    Public Function ResetFreeDrives(file As String, profileName As String) As String
        ' Schlägt fehl, solange ein anderes Programm die Datei offen hat.
        Using New FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
        End Using
        If IO.File.Exists(file & "-journal") OrElse IO.File.Exists(file & "-wal") Then
            Throw New IOException(T("Die Datenbank wurde nicht sauber geschlossen. Bitte das Spiel einmal starten und beenden."))
        End If
        Dim backup = file & ".sicherung-" & Date.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)
        IO.File.Copy(file, backup)

        Dim sessions = "(SELECT d.GUID FROM DriveSessions d WHERE d.Profile='" & profileName.Replace("'", "''") & "' AND " & FreeDrive & ")"
        Execute(file,
            "BEGIN IMMEDIATE",
            "DELETE FROM DriveStatistics WHERE Session IN " & sessions,
            "DELETE FROM DriveSessionScore WHERE Session IN " & sessions,
            "DELETE FROM DriveSessions WHERE GUID IN " & sessions,
            "COMMIT")
        Return backup
    End Function

#Region "SQLite"
    Private Const Lib3 As String = "winsqlite3.dll"
    Private Const OpenReadOnly As Integer = 1
    Private Const OpenReadWrite As Integer = 2
    Private Const ResultRow As Integer = 100
    Private Const ResultDone As Integer = 101

    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_open_v2(file As Byte(), ByRef db As IntPtr, flags As Integer, vfs As IntPtr) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_busy_timeout(db As IntPtr, ms As Integer) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_prepare_v2(db As IntPtr, sql As Byte(), length As Integer, ByRef stmt As IntPtr, tail As IntPtr) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_step(stmt As IntPtr) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_column_count(stmt As IntPtr) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_column_text(stmt As IntPtr, column As Integer) As IntPtr
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_column_bytes(stmt As IntPtr, column As Integer) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_finalize(stmt As IntPtr) As Integer
    End Function
    <DllImport(Lib3, CallingConvention:=CallingConvention.StdCall)>
    Private Function sqlite3_close(db As IntPtr) As Integer
    End Function

    Public Function Query(file As String, sql As String) As List(Of String())
        Dim db As IntPtr
        Try
            Check(sqlite3_open_v2(Utf8(file), db, OpenReadOnly, IntPtr.Zero))
            sqlite3_busy_timeout(db, 300)
            Return Run(db, sql)
        Catch ex As DllNotFoundException
            Throw New IOException(T("Dieses Windows enthält keine SQLite-Bibliothek."), ex)
        Finally
            If db <> IntPtr.Zero Then sqlite3_close(db)
        End Try
    End Function

    ''' <summary>Führt die Befehle auf einer Verbindung aus. Bei einem Fehler verwirft das Schließen eine offene Transaktion.</summary>
    Private Sub Execute(file As String, ParamArray commands As String())
        Dim db As IntPtr
        Try
            Check(sqlite3_open_v2(Utf8(file), db, OpenReadWrite, IntPtr.Zero))
            For Each statement As String In commands
                Run(db, statement)
            Next
        Finally
            If db <> IntPtr.Zero Then sqlite3_close(db)
        End Try
    End Sub

    Private Function Run(db As IntPtr, sql As String) As List(Of String())
        Dim result As New List(Of String())
        Dim stmt As IntPtr
        Try
            Check(sqlite3_prepare_v2(db, Utf8(sql), -1, stmt, IntPtr.Zero))
            Dim code = sqlite3_step(stmt)
            While code = ResultRow
                Dim row(sqlite3_column_count(stmt) - 1) As String
                For i = 0 To row.Length - 1
                    Dim text = sqlite3_column_text(stmt, i)
                    If text = IntPtr.Zero Then Continue For
                    Dim bytes(sqlite3_column_bytes(stmt, i) - 1) As Byte
                    Marshal.Copy(text, bytes, 0, bytes.Length)
                    row(i) = Encoding.UTF8.GetString(bytes)
                Next
                result.Add(row)
                code = sqlite3_step(stmt)
            End While
            If code <> ResultDone Then Check(code)
        Finally
            If stmt <> IntPtr.Zero Then sqlite3_finalize(stmt)
        End Try
        Return result
    End Function

    Private Function Utf8(text As String) As Byte()
        Return Encoding.UTF8.GetBytes(text & ControlChars.NullChar)
    End Function

    Private Sub Check(code As Integer)
        If code <> 0 Then Throw New IOException(T("{0}: SQLite-Fehler {1}.", FileName, code))
    End Sub
#End Region
End Module
