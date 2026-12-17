Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Web.Script.Serialization

''' <summary>Presets als JSON: Parameterschlüssel -> Wert, wie er in der Datei steht.</summary>
Public Module Preset

    Public Sub Save(path As String, values As IEnumerable(Of KeyValuePair(Of FfbParam, String)))
        Dim js As New JavaScriptSerializer()
        Dim lines = values.Select(Function(v) "  " & js.Serialize(v.Key.Key) & ": " & js.Serialize(v.Value))
        File.WriteAllText(path, "{" & vbCrLf & String.Join("," & vbCrLf, lines) & vbCrLf & "}" & vbCrLf, New UTF8Encoding(False))
    End Sub

    ''' <summary>Liest ein Preset. Unbekannte Schlüssel und ungültige Werte landen in <paramref name="ignored"/>.</summary>
    Public Function Load(path As String, ignored As List(Of String)) As Dictionary(Of FfbParam, String)
        Dim data = TryCast(New JavaScriptSerializer().DeserializeObject(File.ReadAllText(path)), Dictionary(Of String, Object))
        If data Is Nothing Then Throw New InvalidDataException(T("Die Datei enthält kein Preset."))
        Dim result As New Dictionary(Of FfbParam, String)
        For Each entry In data
            Dim p = FfbParams.Find(entry.Key)
            Dim raw = Convert.ToString(entry.Value, Globalization.CultureInfo.InvariantCulture).Trim()
            If p IsNot Nothing AndAlso p.IsValidRaw(raw) Then result(p) = raw Else ignored.Add(entry.Key)
        Next
        Return result
    End Function
End Module
