Imports System.Runtime.InteropServices
Imports System.Windows.Forms

''' <summary>Zeigt den Text zum Posten. Er lässt sich vor dem Kopieren bearbeiten.</summary>
Public Class PostForm
    Private ReadOnly _build As Func(Of Boolean, String)

    Public Sub New()
        Me.New(Function(english) "")
    End Sub

    ''' <param name="build">Erzeugt den Text; True = Englisch</param>
    Public Sub New(build As Func(Of Boolean, String))
        InitializeComponent()
        Text = T(Text)
        Lang.Apply(Me)
        _build = build
        chkEnglish.Checked = Lang.English
        txtPost.Text = _build(chkEnglish.Checked)
        txtPost.Select(0, 0)
    End Sub

    Private Sub chkEnglish_CheckedChanged(sender As Object, e As EventArgs) Handles chkEnglish.CheckedChanged
        If _build IsNot Nothing Then txtPost.Text = _build(chkEnglish.Checked)
    End Sub

    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        If txtPost.TextLength = 0 Then Return
        Try
            Clipboard.SetText(txtPost.Text)
            lblHint.Text = T("In die Zwischenablage kopiert.")
        Catch ex As ExternalException
            lblHint.Text = T("Die Zwischenablage ist gerade belegt, bitte noch einmal versuchen.")
        End Try
    End Sub
End Class
