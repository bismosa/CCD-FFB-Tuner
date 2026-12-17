Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text

''' <summary>Erzeugt einen Text mit allen gegenüber dem Original geänderten Werten, z. B. für ein Forum.</summary>
Public Module PostText

    ''' <param name="captions">Parameterschlüssel -> Beschriftung in der Oberfläche</param>
    ''' <param name="gameGain">FFB-Stärke im Spiel als Text, Nothing wenn unbekannt</param>
    ''' <returns>Nothing, wenn kein Fahrzeug geändert ist</returns>
    Public Function Build(cars As IEnumerable(Of CarFile), captions As IDictionary(Of String, String),
                          gameGain As String, version As String, english As Boolean) As String
        ' Autos mit denselben Änderungen zusammenfassen
        Dim groups = cars.
            Select(Function(c) New With {.Name = c.Name, .Body = CarBody(c, captions, english)}).
            Where(Function(x) x.Body IsNot Nothing).
            GroupBy(Function(x) x.Body).ToList()
        If groups.Count = 0 Then Return Nothing

        Dim sb As New StringBuilder()
        sb.AppendLine(TIn(english, "City Car Driving - Force-Feedback-Einstellungen"))
        sb.AppendLine(TIn(english, "Lenkrad: "))
        If gameGain IsNot Nothing Then sb.AppendLine(TIn(english, "Force-Feedback-Stärke im Spiel: {0}", gameGain))
        For Each g In groups
            sb.AppendLine()
            sb.AppendLine("== " & String.Join(", ", g.Select(Function(x) x.Name)) & " ==")
            sb.Append(g.Key)
        Next
        sb.AppendLine()
        sb.AppendLine(TIn(english, "Datei: City Car Driving\data\gamedata\cars\<Auto>\CarProperty.ini (vorher sichern, danach die Fahrt neu starten)"))
        sb.AppendLine(TIn(english, "Erstellt mit CCD-FFB-Tuner {0}", version))
        Return sb.ToString()
    End Function

    Private Function CarBody(car As CarFile, captions As IDictionary(Of String, String), english As Boolean) As String
        If Not File.Exists(car.OriginalPath) Then Return Nothing
        Dim original As New CarFile(car.OriginalPath)
        Dim changed = FfbParams.All.Where(
            Function(p) car.GetValue(p) IsNot Nothing AndAlso original.GetValue(p) IsNot Nothing AndAlso
                        Not FfbParam.SameValue(car.GetValue(p), original.GetValue(p))).ToList()
        If changed.Count = 0 Then Return Nothing

        Dim sb As New StringBuilder()
        For Each p In changed
            Dim caption As String = Nothing
            If Not captions.TryGetValue(p.Key, caption) Then caption = p.Key
            sb.AppendLine("- " & caption & ": " & Show(p, original.GetValue(p), english) & " -> " & Show(p, car.GetValue(p), english))
        Next
        sb.AppendLine()
        For Each key In changed.Select(Function(p) p.FileKey).Distinct()
            For Each line In car.GetLines(key)
                sb.AppendLine(line)
            Next
        Next
        Return sb.ToString()
    End Function

    Private Function Show(p As FfbParam, raw As String, english As Boolean) As String
        Return (p.FormatRaw(raw, english) & " " & p.Unit).Trim()
    End Function
End Module
