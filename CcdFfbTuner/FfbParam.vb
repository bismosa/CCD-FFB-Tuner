Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq

Public Enum DisplayUnit
    Plain
    ''' <summary>Datei: Periodendauer in Mikrosekunden, Anzeige: Hz</summary>
    Hertz
    ''' <summary>Datei: Mikrosekunden, Anzeige: Millisekunden (-1 = endlos)</summary>
    Millis
End Enum

''' <summary>
''' Beschreibt einen einstellbaren Wert: wo er in der Datei steht und wie er angezeigt wird.
''' "Raw" ist immer der Text aus der Datei, "Display" die Zahl in der Oberfläche.
''' </summary>
Public Class FfbParam
    ''' <summary>z. B. "ff_Crash_duration" oder "ff_Crash_periodic.Magnitude"</summary>
    Public Property Key As String
    Public Property Unit As String = ""
    Public Property Display As DisplayUnit = DisplayUnit.Plain
    Public Property SliderMin As Double
    Public Property SliderMax As Double
    ''' <summary>1 = gleichmäßig; größer = feinere Abstufung am unteren Ende</summary>
    Public Property Curve As Double = 1
    ''' <summary>Nachkommastellen, auf die der Regler rundet (Anzeigewert)</summary>
    Public Property Decimals As Integer
    ''' <summary>Kleinster Wert, der eingetippt werden darf. Nach oben ist alles erlaubt.</summary>
    Public Property HardMin As Double
    Public Property Help As String = ""
    ''' <summary>Auswahlwerte (Dateiwert, Anzeige). Nothing = Zahl mit Regler.</summary>
    Public Property Choices As KeyValuePair(Of String, String)()
    ''' <summary>Werte, die beim Ändern im Verhältnis mitziehen</summary>
    Public Property LinkedKeys As String() = New String() {}

    Public ReadOnly Property FileKey As String
        Get
            Return Key.Split("."c)(0)
        End Get
    End Property

    Public ReadOnly Property SubKey As String
        Get
            Dim parts = Key.Split("."c)
            Return If(parts.Length > 1, parts(1), Nothing)
        End Get
    End Property

    Public ReadOnly Property IsChoice As Boolean
        Get
            Return Choices IsNot Nothing
        End Get
    End Property

    ''' <summary>An/Aus-Schalter (true/false)</summary>
    Public ReadOnly Property IsSwitch As Boolean
        Get
            Return IsChoice AndAlso Choices(0).Key = "true"
        End Get
    End Property

    ''' <summary>Liest eine Zahl immer mit Punkt als Dezimaltrennzeichen.</summary>
    Public Shared Function TryParseRaw(text As String, ByRef value As Double) As Boolean
        Return Double.TryParse(text, NumberStyles.AllowLeadingSign Or NumberStyles.AllowDecimalPoint Or
                               NumberStyles.AllowLeadingWhite Or NumberStyles.AllowTrailingWhite,
                               CultureInfo.InvariantCulture, value)
    End Function

    Public Shared Function SameValue(a As String, b As String) As Boolean
        If a Is Nothing OrElse b Is Nothing Then Return a Is b
        Dim x, y As Double
        If TryParseRaw(a, x) AndAlso TryParseRaw(b, y) Then Return x = y
        Return String.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function IsValidRaw(raw As String) As Boolean
        If raw Is Nothing Then Return False
        If IsChoice Then Return Choices.Any(Function(c) SameValue(c.Key, raw))
        Dim v As Double
        If Not TryParseRaw(raw, v) Then Return False
        If Display = DisplayUnit.Hertz Then Return v > 0
        Return ToDisplay(v) >= HardMin
    End Function

    Public Function ToDisplay(raw As Double) As Double
        Select Case Display
            Case DisplayUnit.Hertz
                Return If(raw > 0, 1000000.0 / raw, 0)
            Case DisplayUnit.Millis
                Return If(raw < 0, -1, raw / 1000.0)
            Case Else
                Return raw
        End Select
    End Function

    Public Function ToRaw(displayValue As Double) As String
        Select Case Display
            Case DisplayUnit.Hertz
                Return Math.Max(1, Math.Round(1000000.0 / displayValue)).ToString("0", CultureInfo.InvariantCulture)
            Case DisplayUnit.Millis
                If displayValue < 0 Then Return "-1"
                Return Math.Round(displayValue * 1000.0).ToString("0", CultureInfo.InvariantCulture)
            Case Else
                Return displayValue.ToString("0.######", CultureInfo.InvariantCulture)
        End Select
    End Function

    ''' <summary>Anzeigetext ohne Einheit</summary>
    Public Function FormatRaw(raw As String) As String
        Return FormatRaw(raw, Lang.English)
    End Function

    Public Function FormatRaw(raw As String, english As Boolean) As String
        If raw Is Nothing Then Return ""
        If IsChoice Then
            For Each c In Choices
                If SameValue(c.Key, raw) Then Return TIn(english, c.Value)
            Next
            Return raw
        End If
        Dim v As Double
        If Not TryParseRaw(raw, v) Then Return raw
        Return ToDisplay(v).ToString(If(Display = DisplayUnit.Hertz, "0.##", "0.######"), CultureInfo.InvariantCulture)
    End Function
End Class

''' <summary>Alle einstellbaren Parameter. Wertebereiche der Regler sind geschätzt und hier anpassbar.</summary>
Public Module FfbParams

    Private ReadOnly OnOff As KeyValuePair(Of String, String)() = {
        New KeyValuePair(Of String, String)("true", "an"),
        New KeyValuePair(Of String, String)("false", "aus")}

    Private ReadOnly WaveForms As KeyValuePair(Of String, String)() = {
        New KeyValuePair(Of String, String)("0", "Rechteck"),
        New KeyValuePair(Of String, String)("1", "Sinus"),
        New KeyValuePair(Of String, String)("2", "Dreieck"),
        New KeyValuePair(Of String, String)("3", "Sägezahn auf"),
        New KeyValuePair(Of String, String)("4", "Sägezahn ab")}

    Public ReadOnly All As List(Of FfbParam) = Build()

    Public Function Find(key As String) As FfbParam
        Return All.FirstOrDefault(Function(p) p.Key = key)
    End Function

    Private Function Build() As List(Of FfbParam)
        Dim l As New List(Of FfbParam)

        ' --- Lenkung ---
        l.Add(Num("ff_SideForce_SteeringFactorLimit", 0, 1, 4, "", curve:=3,
            help:="Lenkeinschlag, ab dem die volle Rückstellkraft anliegt. Kleiner = stärker." & vbCrLf &
                  "0.1 = Original (ca. 45° toter Bereich), 0.02-0.05 = gut, 0 = Lenkrad schaukelt sich auf." & vbCrLf &
                  "Unter 0.01 hilft etwas mehr Lenkwiderstand gegen das Pendeln."))
        l.Add(Num("ff_SideForce_MaxSpeed", 1, 120, 0, "", curve:=1.5,
            help:="Tempo, ab dem die volle Rückstellkraft erreicht ist. Original 30 oder 60."))
        l.Add(Num("ff_SideForce_SteeringFactorDeadZone", 0, 0.2, 4, "", curve:=2,
            help:="Vermutung: Bereich um die Mitte ohne Kraft, könnte das Pendeln dämpfen."))
        l.Add(Num("ff_SideForce_Transformation.DeadZone", 0, 0.2, 4, "", curve:=2,
            help:="Ungeprüft: Schwelle, unter der die Seitenkraft nicht ausgegeben wird."))
        l.Add(Num("ff_SideForce_Transformation.Curvature", 0, 5, 2, "",
            help:="Ungeprüft: Krümmung der Kraftkurve. 1 = Original."))
        l.Add(Sw("ff_SteeringResistance_enabled", "An: Lenken im Stand deutlich schwerer, dämpft das Pendeln."))
        l.Add(Num("ff_SteeringResistanceAdd", 0, 1, 3, "", curve:=2,
            links:={"ff_SteeringResistancePoint.Resistance"},
            help:="Stärke des Lenkwiderstands. Der Wert am Stützpunkt zieht im Verhältnis mit." & vbCrLf &
                  "Im Stand macht die Höhe im Test keinen Unterschied, erst 0 schaltet ihn ab."))
        l.Add(Num("ff_SteeringResistancePoint.Resistance", 0, 1, 3, "", curve:=2,
            help:="Lenkwiderstand beim Tempo des Stützpunkts."))
        l.Add(Num("ff_SteeringResistancePoint.Speed", 0, 100, 1, "",
            help:="Tempo, für das der Widerstand am Stützpunkt gilt."))
        l.Add(Num("ff_SteeringResistanceMax", 0, 10000, 0, "", help:="Obergrenze des Lenkwiderstands."))

        ' --- Aufprall ---
        l.Add(Sw("ff_Crash_enabled", "Effekt bei einem Aufprall."))
        l.Add(New FfbParam With {.Key = "ff_Crash_periodic.type", .Choices = WaveForms,
              .Help = "Wellenform. Rechteck fühlt sich am härtesten an."})
        l.Add(Num("ff_Crash_periodic.Magnitude", 0, 10000, 0, "",
            links:={"ff_Crash_envelope.AttackLevel", "ff_Crash_envelope.FadeLevel"},
            help:="Stärke. Anfangs- und Endstärke ziehen im Verhältnis mit. Über 10000 vermutlich wirkungslos."))
        l.Add(Hz("ff_Crash_periodic.Period", 1, 100, "Frequenz. Das G29 setzt sehr hohe Frequenzen kaum um."))
        l.Add(Ms("ff_Crash_duration", 3000, "Dauer. -1 = endlos (Original).", endless:=True))
        l.Add(Num("ff_Crash_periodic.Offset", -10000, 10000, 0, "", hardMin:=-100000,
            help:="Vermutung: konstanter Druck in eine Richtung während des Effekts."))
        l.Add(Num("ff_Crash_envelope.AttackLevel", 0, 10000, 0, "", help:="Stärke zu Beginn des Effekts."))
        l.Add(Ms("ff_Crash_envelope.AttackTime", 1000, "Zeit von der Anfangsstärke bis zur eigentlichen Stärke."))
        l.Add(Num("ff_Crash_envelope.FadeLevel", 0, 10000, 0, "", help:="Stärke am Ende des Effekts."))
        l.Add(Ms("ff_Crash_envelope.FadeTime", 2000, "Zeit, in der der Effekt auf die Endstärke ausklingt."))

        ' --- Vibrationen: Fahrwerk ---
        l.Add(Sw("ff_SuspensionTrembling_enabled", "Effekt bei Bordstein und Rasen."))
        l.Add(Num("ff_SuspensionTrembling_magnitude_factor", 0, 300000, 0, "", curve:=1.5, help:="Stärke. Original 50000."))
        l.Add(Num("ff_SuspensionTrembling_delta", 0, 0.1, 4, "", curve:=2,
            help:="Vermutung: Ansprechschwelle. Kleiner = reagiert schon auf kleine Stöße."))
        l.Add(Ms("ff_SuspensionTrembling_duration", 1000, "Dauer eines Stoßes.", endless:=True))

        ' --- Motorstart ---
        l.Add(Sw("ff_StartEngine_enabled", "Vibration beim Starten des Motors."))
        l.Add(Num("ff_StartEngine_periodic.Magnitude", 0, 20000, 0, "", curve:=1.5,
            links:={"ff_StartEngine_envelope.AttackLevel", "ff_StartEngine_envelope.FadeLevel"},
            help:="Stärke. Original 2000, 20000 war spürbar stärker."))
        l.Add(Hz("ff_StartEngine_periodic.Period", 1, 100, "Frequenz. Original 20 Hz."))
        l.Add(Ms("ff_StartEngine_duration", 5000, "Dauer. -1 = endlos (Original).", endless:=True))
        l.Add(Num("ff_StartEngine_envelope.AttackLevel", 0, 10000, 0, "", help:="Stärke zu Beginn."))
        l.Add(Ms("ff_StartEngine_envelope.AttackTime", 5000, "Anstiegszeit."))
        l.Add(Num("ff_StartEngine_envelope.FadeLevel", 0, 10000, 0, "", help:="Stärke am Ende."))
        l.Add(Ms("ff_StartEngine_envelope.FadeTime", 10000, "Ausklingzeit."))

        ' --- Untergrund ---
        l.Add(Sw("ff_GroundTrembling_enabled", "Vibration durch den Untergrund. Ab Werk aus."))
        l.Add(Num("ff_GroundTrembling_periodic.Magnitude", 0, 10000, 0, "", help:="Stärke."))
        l.Add(Hz("ff_GroundTrembling_periodic.Period", 1, 1000, "Frequenz. Original 1000 Hz, für das G29 vermutlich zu hoch."))
        l.Add(Num("ff_GroundTrembling_periodic.Offset", -10000, 10000, 0, "", hardMin:=-100000,
            help:="Vermutung: konstanter Druck in eine Richtung."))
        l.Add(Ms("ff_GroundTrembling_duration", 1000, "Dauer.", endless:=True))

        ' --- Langsamfahrt ---
        l.Add(Sw("ff_LowSpeedTrembling_enabled", "Vibration bei langsamer Fahrt. Ab Werk aus."))
        l.Add(Num("ff_LowSpeedTrembling_periodic.Magnitude", 0, 10000, 0, "", help:="Stärke."))
        l.Add(Hz("ff_LowSpeedTrembling_periodic.Period", 1, 1000, "Frequenz. Original 1000 Hz, für das G29 vermutlich zu hoch."))
        l.Add(Num("ff_LowSpeedTrembling_EndOfLowSpeed", 0, 150, 0, "", help:="Tempo, bis zu dem der Effekt läuft."))
        l.Add(Ms("ff_LowSpeedTrembling_StartDelay", 10000, "Verzögerung bis zum Beginn."))

        ' --- Erweitert ---
        l.Add(Sw("ff_SideForce_enabled", "Rückstellkraft insgesamt. Aus = keine Rückstellung."))
        l.Add(Num("ff_SideForce_AngleFactor", 0, 10, 2, "", curve:=2,
            help:="Mit 5 geht das Lenkrad bei einer Vollbremsung zurück. Wenig Einfluss auf die normale Rückstellung."))
        l.Add(Num("ff_SideForce_SpeedFactor", 0, 10, 2, "", curve:=2, help:="Wie Winkel-Faktor."))
        l.Add(Num("ff_SideForce_GasFactor", 0, 10, 2, "", curve:=2, help:="Im Test ohne spürbare Wirkung."))

        Return l
    End Function

    Private Function Num(key As String, min As Double, max As Double, decimals As Integer, unit As String,
                         Optional curve As Double = 1, Optional hardMin As Double = 0,
                         Optional links As String() = Nothing, Optional help As String = "") As FfbParam
        Return New FfbParam With {.Key = key, .SliderMin = min, .SliderMax = max, .Decimals = decimals, .Unit = unit,
            .Curve = curve, .HardMin = hardMin, .Help = help, .LinkedKeys = If(links, New String() {})}
    End Function

    Private Function Hz(key As String, min As Double, max As Double, help As String) As FfbParam
        Return New FfbParam With {.Key = key, .SliderMin = min, .SliderMax = max, .Decimals = 1, .Unit = "Hz",
            .Curve = 2, .HardMin = 0.01, .Display = DisplayUnit.Hertz, .Help = help}
    End Function

    Private Function Ms(key As String, max As Double, help As String, Optional endless As Boolean = False) As FfbParam
        Dim min = If(endless, -1, 0)
        Return New FfbParam With {.Key = key, .SliderMin = min, .SliderMax = max, .Decimals = 0, .Unit = "ms",
            .Curve = 2, .HardMin = min, .Display = DisplayUnit.Millis, .Help = help}
    End Function

    Private Function Sw(key As String, help As String) As FfbParam
        Return New FfbParam With {.Key = key, .Choices = OnOff, .Help = help}
    End Function
End Module
