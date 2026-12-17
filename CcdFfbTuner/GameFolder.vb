Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Text.RegularExpressions
Imports Microsoft.Win32

''' <summary>Findet den Ordner mit den Fahrzeugen und merkt sich die letzte Auswahl.</summary>
Public Module GameFolder

    Private ReadOnly SettingsFile As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CCD-FFB-Tuner", "ordner.txt")

    ''' <summary>
    ''' Nimmt den Spielordner oder direkt einen Ordner mit Fahrzeugen (z. B. eine Kopie).
    ''' Nothing, wenn dort keine Fahrzeuge liegen.
    ''' </summary>
    Public Function ResolveCarsFolder(folder As String) As String
        If String.IsNullOrWhiteSpace(folder) Then Return Nothing
        For Each candidate In {Path.Combine(folder, "data", "gamedata", "cars"), folder}
            If Directory.Exists(candidate) AndAlso
               Directory.GetDirectories(candidate).Any(Function(d) File.Exists(Path.Combine(d, CarFile.FileName))) Then
                Return candidate
            End If
        Next
        Return Nothing
    End Function

    Public Function FindCarsFolder() As String
        Try
            If File.Exists(SettingsFile) Then
                Dim saved = ResolveCarsFolder(File.ReadAllText(SettingsFile).Trim())
                If saved IsNot Nothing Then Return saved
            End If
            For Each library In SteamLibraries()
                Dim found = ResolveCarsFolder(Path.Combine(library, "steamapps", "common", "City Car Driving"))
                If found IsNot Nothing Then Return found
            Next
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                   TypeOf ex Is ArgumentException OrElse TypeOf ex Is Security.SecurityException
            ' Nicht lesbar: Der Nutzer wählt den Ordner selbst.
        End Try
        Return Nothing
    End Function

    Public Sub Remember(folder As String)
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile))
        File.WriteAllText(SettingsFile, folder)
    End Sub

    ''' <summary>Läuft ein Programm aus dem Spielordner? (Der Name der EXE spielt keine Rolle.)</summary>
    Public Function IsGameRunning(carsFolder As String) As Boolean
        Dim gameRoot As String = Nothing
        Dim tail = "\data\gamedata\cars"
        If carsFolder IsNot Nothing AndAlso carsFolder.TrimEnd("\"c).EndsWith(tail, StringComparison.OrdinalIgnoreCase) Then
            gameRoot = carsFolder.TrimEnd("\"c)
            gameRoot = gameRoot.Substring(0, gameRoot.Length - tail.Length) & "\"
        End If
        Dim ownId = Process.GetCurrentProcess().Id
        For Each p In Process.GetProcesses()
            Using p
                If p.Id = ownId Then Continue For
                Dim exe = ProcessPath(p.Id)
                If exe Is Nothing Then Continue For
                If exe.IndexOf("\steamapps\common\City Car Driving\", StringComparison.OrdinalIgnoreCase) >= 0 Then Return True
                If gameRoot IsNot Nothing AndAlso exe.StartsWith(gameRoot, StringComparison.OrdinalIgnoreCase) Then Return True
            End Using
        Next
        Return False
    End Function

    Private Function ProcessPath(id As Integer) As String
        Const QueryLimitedInformation As Integer = &H1000
        Dim handle = OpenProcess(QueryLimitedInformation, False, id)
        If handle = IntPtr.Zero Then Return Nothing
        Try
            Dim size = 2048
            Dim buffer As New StringBuilder(size)
            Return If(QueryFullProcessImageName(handle, 0, buffer, size), buffer.ToString(), Nothing)
        Finally
            CloseHandle(handle)
        End Try
    End Function

    <DllImport("kernel32.dll")>
    Private Function OpenProcess(access As Integer, inherit As Boolean, id As Integer) As IntPtr
    End Function
    <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
    Private Function QueryFullProcessImageName(process As IntPtr, flags As Integer, name As StringBuilder, ByRef size As Integer) As Boolean
    End Function
    <DllImport("kernel32.dll")>
    Private Function CloseHandle(handle As IntPtr) As Boolean
    End Function

    Private Function SteamLibraries() As List(Of String)
        Dim result As New List(Of String)
        Dim roots = {
            TryCast(Registry.GetValue("HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", Nothing), String),
            TryCast(Registry.GetValue("HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", Nothing), String)}
        For Each root In roots.Where(Function(r) Not String.IsNullOrEmpty(r))
            Dim steam = root.Replace("/", "\")
            result.Add(steam)
            Dim vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf")
            If File.Exists(vdf) Then
                For Each m As Match In Regex.Matches(File.ReadAllText(vdf), """path""\s+""([^""]+)""")
                    result.Add(m.Groups(1).Value.Replace("\\", "\"))
                Next
            End If
        Next
        Return result.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
    End Function
End Module
