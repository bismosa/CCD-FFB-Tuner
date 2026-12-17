Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

''' <summary>
''' Eine Zeile mit Regler und Zahlenfeld, Auswahl oder Schalter, dazu der Stand in der Datei.
''' Geänderte Werte sind blau und fett und werden beim Anwenden geschrieben.
''' Im Designer genügt es, ParamKey und Caption zu setzen.
''' </summary>
Public Class ParamRow

    ''' <summary>Der Nutzer hat den Wert geändert oder die Änderung zurückgenommen.</summary>
    Public Event UserChanged As EventHandler

    Private _param As FfbParam
    Private _values As New List(Of String)
    Private _current As String
    Private _changed As Boolean
    Private _caption As String = "Parameter"
    Private _updating As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    <Category("FFB"), Description("Schlüssel aus FfbParams, z. B. ff_Crash_periodic.Magnitude"), DefaultValue("")>
    Public Property ParamKey As String = ""

    <Category("FFB"), Description("Beschriftung der Zeile"), DefaultValue("Parameter")>
    Public Property Caption As String
        Get
            Return _caption
        End Get
        Set(value As String)
            _caption = value
            lblCaption.Text = value
            chkOn.Text = value
        End Set
    End Property

    <Browsable(False)>
    Public ReadOnly Property Param As FfbParam
        Get
            Return _param
        End Get
    End Property

    ''' <summary>Geändert: Der Wert wird beim Anwenden geschrieben.</summary>
    <Browsable(False)>
    Public ReadOnly Property IsChanged As Boolean
        Get
            Return _changed
        End Get
    End Property

    ''' <summary>Die Änderung stammt vom Mitziehen mit einem anderen Regler.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IsLinkedChange As Boolean

    <Browsable(False)>
    Public ReadOnly Property IsMissing As Boolean
        Get
            Return _values.Count = 0
        End Get
    End Property

    ''' <summary>Einheitlicher Wert aus der Datei; Nothing, wenn er fehlt oder je Fahrzeug verschieden ist.</summary>
    <Browsable(False)>
    Public ReadOnly Property FileRaw As String
        Get
            Return If(_values.Count = 1, _values(0), Nothing)
        End Get
    End Property

    ''' <summary>Angezeigter Wert im Dateiformat; Nothing, wenn keiner feststeht.</summary>
    <Browsable(False)>
    Public ReadOnly Property CurrentRaw As String
        Get
            Return _current
        End Get
    End Property

    Public Sub BindParam()
        _param = FfbParams.Find(ParamKey)
        If _param Is Nothing Then Throw New InvalidOperationException("Unbekannter ParamKey '" & ParamKey & "' in " & Name)
        lblUnit.Text = _param.Unit
        trkValue.Visible = Not _param.IsChoice
        txtValue.Visible = Not _param.IsChoice
        cboValue.Visible = _param.IsChoice AndAlso Not _param.IsSwitch
        chkOn.Visible = _param.IsSwitch
        lblCaption.Visible = Not _param.IsSwitch
        ApplyLanguage()
    End Sub

    ''' <summary>Setzt alle Texte in der eingestellten Sprache. Wert und Änderung bleiben erhalten.</summary>
    Public Sub ApplyLanguage()
        If _param Is Nothing Then Return
        lblCaption.Text = T(_caption)
        chkOn.Text = T(_caption)
        tipHelp.SetToolTip(btnRevert, T("Änderung zurücknehmen"))
        Dim help = T(_param.Help) & vbCrLf & _param.Key
        For Each c In New Control() {chkOn, lblCaption, trkValue, txtValue, cboValue, lblFile}
            tipHelp.SetToolTip(c, help)
        Next
        If _param.IsChoice Then
            _updating = True
            cboValue.Items.Clear()
            cboValue.Items.AddRange(_param.Choices.Select(Function(c) CObj(T(c.Value))).ToArray())
            _updating = False
        End If
        ShowFileText()
        SetState(_current, _changed)
    End Sub

    Private Sub ShowFileText()
        If IsMissing Then
            lblFile.Text = T("nicht vorhanden")
        ElseIf _values.Count = 1 Then
            lblFile.Text = T("Datei: {0}", _param.FormatRaw(_values(0)))
        Else
            lblFile.Text = T("unterschiedlich: {0}", RangeText())
        End If
    End Sub

    ''' <summary>Zeigt den Stand aus der Datei (oder mehreren Dateien) und verwirft die Änderung.</summary>
    Public Sub ShowFile(values As IEnumerable(Of String))
        _values = New List(Of String)
        For Each v In values.Where(Function(x) x IsNot Nothing)
            If Not _values.Any(Function(x) FfbParam.SameValue(x, v)) Then _values.Add(v)
        Next
        Enabled = Not IsMissing
        ShowFileText()
        ResetToFile()
    End Sub

    Public Sub ResetToFile()
        IsLinkedChange = False
        SetState(FileRaw, False)
    End Sub

    ''' <summary>Setzt einen Wert und merkt ihn zum Schreiben vor.</summary>
    Public Sub SetPending(raw As String, linked As Boolean)
        If IsMissing Then Return
        IsLinkedChange = linked
        SetState(raw, Not FfbParam.SameValue(raw, FileRaw))
    End Sub

    Private Function RangeText() As String
        Dim numbers As New List(Of Double)
        For Each v In _values
            Dim d As Double
            If _param.IsChoice OrElse Not FfbParam.TryParseRaw(v, d) Then
                Return String.Join(", ", _values.Select(Function(x) _param.FormatRaw(x)))
            End If
            numbers.Add(_param.ToDisplay(d))
        Next
        Return _param.FormatRaw(_param.ToRaw(numbers.Min())) & " - " & _param.FormatRaw(_param.ToRaw(numbers.Max()))
    End Function

    Private Sub SetState(raw As String, changed As Boolean)
        _updating = True
        Try
            _current = raw
            _changed = changed
            btnRevert.Visible = changed
            For Each c In New Control() {lblCaption, chkOn}
                c.Font = New Font(Font, If(changed, FontStyle.Bold, FontStyle.Regular))
                c.ForeColor = If(changed, Color.FromArgb(0, 84, 166), SystemColors.ControlText)
            Next
            If _param.IsSwitch Then
                chkOn.CheckState = If(raw Is Nothing, CheckState.Indeterminate,
                    If(FfbParam.SameValue(raw, "true"), CheckState.Checked, CheckState.Unchecked))
            ElseIf _param.IsChoice Then
                cboValue.SelectedIndex = Array.FindIndex(_param.Choices, Function(c) FfbParam.SameValue(c.Key, raw))
            Else
                txtValue.Text = _param.FormatRaw(raw)
                Dim v As Double
                trkValue.Value = If(FfbParam.TryParseRaw(raw, v), SliderPosition(_param.ToDisplay(v)), 0)
            End If
        Finally
            _updating = False
        End Try
    End Sub

    Private Function SliderPosition(display As Double) As Integer
        Dim share = (display - _param.SliderMin) / (_param.SliderMax - _param.SliderMin)
        share = Math.Max(0, Math.Min(1, share))
        Return CInt(Math.Round(trkValue.Maximum * Math.Pow(share, 1 / _param.Curve)))
    End Function

    Private Sub UserSet(raw As String)
        IsLinkedChange = False
        ' Zurück auf dem Dateiwert ist keine Änderung mehr.
        SetState(raw, Not FfbParam.SameValue(raw, FileRaw))
        RaiseEvent UserChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub trkValue_ValueChanged(sender As Object, e As EventArgs) Handles trkValue.ValueChanged
        If _updating Then Return
        Dim position = trkValue.Value
        Dim share = Math.Pow(position / trkValue.Maximum, _param.Curve)
        Dim display = Math.Round(_param.SliderMin + share * (_param.SliderMax - _param.SliderMin), _param.Decimals)
        UserSet(_param.ToRaw(display))
        ' Durch das Runden würde der Regler sonst auf der alten Stelle kleben bleiben.
        _updating = True
        trkValue.Value = position
        _updating = False
    End Sub

    Private Sub cboValue_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboValue.SelectedIndexChanged
        If _updating OrElse cboValue.SelectedIndex < 0 Then Return
        UserSet(_param.Choices(cboValue.SelectedIndex).Key)
    End Sub

    ' AutoCheck ist aus: Aus "unterschiedlich" wird beim ersten Klick immer "an", danach wechselt es an/aus.
    Private Sub chkOn_Click(sender As Object, e As EventArgs) Handles chkOn.Click
        UserSet(If(FfbParam.SameValue(_current, "true"), "false", "true"))
    End Sub

    Private Sub btnRevert_Click(sender As Object, e As EventArgs) Handles btnRevert.Click
        ResetToFile()
        RaiseEvent UserChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub txtValue_KeyDown(sender As Object, e As KeyEventArgs) Handles txtValue.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True
        CommitText()
        txtValue.SelectAll()
    End Sub

    Private Sub txtValue_Leave(sender As Object, e As EventArgs) Handles txtValue.Leave
        CommitText()
    End Sub

    ''' <summary>Übernimmt die Eingabe. Komma und Punkt gelten beide als Dezimaltrennzeichen.</summary>
    Public Sub CommitText()
        If _param Is Nothing OrElse _param.IsChoice OrElse IsMissing Then Return
        Dim shown = _param.FormatRaw(_current)
        Dim input = txtValue.Text.Trim().Replace(","c, "."c)
        If input = shown Then Return
        Dim v As Double
        If FfbParam.TryParseRaw(input, v) AndAlso v >= _param.HardMin Then
            UserSet(_param.ToRaw(v))
        Else
            txtValue.Text = shown
            Media.SystemSounds.Beep.Play()
        End If
    End Sub

    ' Das Mausrad soll den Reiter rollen und nicht aus Versehen Werte verstellen.
    Private Sub IgnoreWheel(sender As Object, e As MouseEventArgs) Handles trkValue.MouseWheel, cboValue.MouseWheel
        Dim handled = TryCast(e, HandledMouseEventArgs)
        If handled IsNot Nothing Then handled.Handled = True
    End Sub
End Class
