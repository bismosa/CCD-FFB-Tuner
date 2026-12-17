Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' Die CarProperty.ini eines Fahrzeugs. Liest und schreibt als Latin-1, damit jedes Byte
''' (auch kyrillische Kommentare) erhalten bleibt, und ersetzt nur die Werte selbst.
''' </summary>
Public Class CarFile
    Public Const FileName As String = "CarProperty.ini"
    Private Shared ReadOnly Latin1 As Encoding = Encoding.GetEncoding(28591)

    Public ReadOnly Property Path As String
    Public ReadOnly Property Name As String
    Public Property Text As String

    Public Sub New(path As String)
        Me.Path = path
        Name = New DirectoryInfo(IO.Path.GetDirectoryName(path)).Name
        Reload()
    End Sub

    Public ReadOnly Property OriginalPath As String
        Get
            Return Path & ".ffb-original"
        End Get
    End Property

    Public ReadOnly Property PreviousPath As String
        Get
            Return Path & ".ffb-vorher"
        End Get
    End Property

    Public Sub Reload()
        Text = ReadText(Path)
    End Sub

    Public ReadOnly Property HasFfb As Boolean
        Get
            Return Regex.IsMatch(Text, "^[ \t]*ff_SideForce_enabled[ \t]*=", RegexOptions.Multiline Or RegexOptions.IgnoreCase)
        End Get
    End Property

    ''' <summary>True, wenn die Datei vom gesicherten Original abweicht</summary>
    Public ReadOnly Property IsChanged As Boolean
        Get
            Return File.Exists(OriginalPath) AndAlso ReadText(OriginalPath) <> Text
        End Get
    End Property

    ''' <summary>Wert als Dateitext, Nothing wenn der Schlüssel fehlt. Bei mehreren Zeilen zählt die erste.</summary>
    Public Function GetValue(p As FfbParam) As String
        Dim m = Pattern(p).Match(Text)
        Return If(m.Success, m.Groups("val").Value, Nothing)
    End Function

    ''' <summary>Alle Zeilen eines Schlüssels, wie sie in der Datei stehen</summary>
    Public Function GetLines(fileKey As String) As List(Of String)
        Return Regex.Matches(Text, "^[ \t]*" & Regex.Escape(fileKey) & "[ \t]*=[^\r\n]*", RegexOptions.Multiline Or RegexOptions.IgnoreCase).
            Cast(Of Match)().Select(Function(m) m.Value.Trim()).ToList()
    End Function

    ''' <summary>Ersetzt einen Wert. Fehlende Schlüssel und zahlenmäßig gleiche Werte bleiben unberührt.</summary>
    Public Shared Function SetValue(text As String, p As FfbParam, raw As String) As String
        Dim matches = Pattern(p).Matches(text).Cast(Of Match)().ToList()
        If matches.Count = 0 Then Return text

        ' Mehrere Stützpunkte bilden eine Kurve: im Verhältnis zum ersten verschieben, nicht gleichsetzen.
        Dim firstOld, target As Double
        Dim isCurve = matches.Count > 1 AndAlso p.FileKey = "ff_SteeringResistancePoint" AndAlso
            FfbParam.TryParseRaw(matches(0).Groups("val").Value, firstOld) AndAlso FfbParam.TryParseRaw(raw, target)

        Dim result As New StringBuilder(text)
        For i = matches.Count - 1 To 0 Step -1
            Dim g = matches(i).Groups("val")
            Dim newRaw = raw
            Dim old As Double
            If isCurve AndAlso i > 0 Then
                If firstOld = 0 OrElse Not FfbParam.TryParseRaw(g.Value, old) Then Continue For
                newRaw = (old * target / firstOld).ToString("0.######", CultureInfo.InvariantCulture)
            End If
            If FfbParam.SameValue(g.Value, newRaw) Then Continue For
            result.Remove(g.Index, g.Length).Insert(g.Index, newRaw)
        Next
        Return result.ToString()
    End Function

    ''' <summary>Schreibt die Werte, vorher wird gesichert. False, wenn sich nichts geändert hat.</summary>
    Public Function Apply(changes As IEnumerable(Of KeyValuePair(Of FfbParam, String))) As Boolean
        Reload() ' Handänderungen seit dem Einlesen nicht überschreiben
        Dim newText = Text
        For Each c In changes
            newText = SetValue(newText, c.Key, c.Value)
        Next
        Return ReplaceContent(newText)
    End Function

    ''' <summary>Tauscht aktuellen und vorherigen Stand.</summary>
    Public Function Undo() As Boolean
        If Not File.Exists(PreviousPath) Then Return False
        Reload()
        Return ReplaceContent(ReadText(PreviousPath))
    End Function

    Public Function RestoreOriginal() As Boolean
        If Not File.Exists(OriginalPath) Then Return False
        Reload()
        Return ReplaceContent(ReadText(OriginalPath))
    End Function

    Private Function ReplaceContent(newText As String) As Boolean
        If newText = Text Then Return False
        If Not File.Exists(OriginalPath) Then File.WriteAllBytes(OriginalPath, Latin1.GetBytes(Text))
        File.WriteAllBytes(PreviousPath, Latin1.GetBytes(Text))
        File.WriteAllBytes(Path, Latin1.GetBytes(newText))
        Text = newText
        Return True
    End Function

    Private Shared Function ReadText(path As String) As String
        Return Latin1.GetString(File.ReadAllBytes(path))
    End Function

    Private Shared Function Pattern(p As FfbParam) As Regex
        Dim head = "^[ \t]*" & Regex.Escape(p.FileKey) & "[ \t]*=[ \t]*"
        Dim body = If(p.SubKey Is Nothing,
            "(?<val>[^\s#;]+)",
            "\((?:[^\r\n)]*?[\s,])?" & Regex.Escape(p.SubKey) & "[ \t]*=[ \t]*(?<val>[^\s,)]+)")
        Return New Regex(head & body, RegexOptions.Multiline Or RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
    End Function

    ''' <summary>Alle FFB-Fahrzeuge eines Ordners, nach Nummer sortiert</summary>
    Public Shared Function LoadAll(carsFolder As String) As List(Of CarFile)
        Return Directory.GetDirectories(carsFolder).
            Select(Function(d) IO.Path.Combine(d, FileName)).
            Where(Function(f) File.Exists(f)).
            Select(Function(f) New CarFile(f)).
            Where(Function(c) c.HasFfb).
            OrderBy(Function(c) Regex.Replace(c.Name, "\d+", Function(m) m.Value.PadLeft(8, "0"c)),
                    StringComparer.OrdinalIgnoreCase).
            ToList()
    End Function
End Class
