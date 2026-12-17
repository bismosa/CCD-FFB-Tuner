<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ParamRow
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.chkOn = New System.Windows.Forms.CheckBox()
        Me.lblCaption = New System.Windows.Forms.Label()
        Me.btnRevert = New System.Windows.Forms.Button()
        Me.trkValue = New System.Windows.Forms.TrackBar()
        Me.cboValue = New System.Windows.Forms.ComboBox()
        Me.txtValue = New System.Windows.Forms.TextBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.lblFile = New System.Windows.Forms.Label()
        Me.tipHelp = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.trkValue, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chkOn
        '
        Me.chkOn.AutoCheck = False
        Me.chkOn.Location = New System.Drawing.Point(6, 3)
        Me.chkOn.Name = "chkOn"
        Me.chkOn.Size = New System.Drawing.Size(172, 24)
        Me.chkOn.TabIndex = 0
        Me.chkOn.Text = "Parameter"
        Me.chkOn.UseVisualStyleBackColor = True
        Me.chkOn.Visible = False
        '
        'lblCaption
        '
        Me.lblCaption.Location = New System.Drawing.Point(3, 3)
        Me.lblCaption.Name = "lblCaption"
        Me.lblCaption.Size = New System.Drawing.Size(172, 24)
        Me.lblCaption.TabIndex = 6
        Me.lblCaption.Text = "Parameter"
        Me.lblCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnRevert
        '
        Me.btnRevert.FlatAppearance.BorderSize = 0
        Me.btnRevert.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRevert.Location = New System.Drawing.Point(178, 3)
        Me.btnRevert.Name = "btnRevert"
        Me.btnRevert.Size = New System.Drawing.Size(24, 24)
        Me.btnRevert.TabIndex = 7
        Me.btnRevert.Text = "↺"
        Me.btnRevert.UseVisualStyleBackColor = True
        Me.btnRevert.Visible = False
        '
        'trkValue
        '
        Me.trkValue.AutoSize = False
        Me.trkValue.LargeChange = 50
        Me.trkValue.Location = New System.Drawing.Point(202, 3)
        Me.trkValue.Maximum = 1000
        Me.trkValue.Name = "trkValue"
        Me.trkValue.Size = New System.Drawing.Size(210, 24)
        Me.trkValue.TabIndex = 1
        Me.trkValue.TickStyle = System.Windows.Forms.TickStyle.None
        '
        'cboValue
        '
        Me.cboValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboValue.Location = New System.Drawing.Point(210, 3)
        Me.cboValue.Name = "cboValue"
        Me.cboValue.Size = New System.Drawing.Size(130, 23)
        Me.cboValue.TabIndex = 2
        Me.cboValue.Visible = False
        '
        'txtValue
        '
        Me.txtValue.Location = New System.Drawing.Point(416, 3)
        Me.txtValue.Name = "txtValue"
        Me.txtValue.Size = New System.Drawing.Size(64, 23)
        Me.txtValue.TabIndex = 3
        Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblUnit
        '
        Me.lblUnit.Location = New System.Drawing.Point(482, 3)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(28, 23)
        Me.lblUnit.TabIndex = 4
        Me.lblUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblFile
        '
        Me.lblFile.ForeColor = System.Drawing.SystemColors.GrayText
        Me.lblFile.Location = New System.Drawing.Point(512, 3)
        Me.lblFile.Name = "lblFile"
        Me.lblFile.Size = New System.Drawing.Size(172, 23)
        Me.lblFile.TabIndex = 5
        Me.lblFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tipHelp
        '
        Me.tipHelp.AutoPopDelay = 20000
        Me.tipHelp.InitialDelay = 400
        Me.tipHelp.ReshowDelay = 100
        '
        'ParamRow
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.Controls.Add(Me.chkOn)
        Me.Controls.Add(Me.lblCaption)
        Me.Controls.Add(Me.btnRevert)
        Me.Controls.Add(Me.trkValue)
        Me.Controls.Add(Me.cboValue)
        Me.Controls.Add(Me.txtValue)
        Me.Controls.Add(Me.lblUnit)
        Me.Controls.Add(Me.lblFile)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "ParamRow"
        Me.Size = New System.Drawing.Size(688, 30)
        CType(Me.trkValue, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents chkOn As System.Windows.Forms.CheckBox
    Friend WithEvents lblCaption As System.Windows.Forms.Label
    Friend WithEvents btnRevert As System.Windows.Forms.Button
    Friend WithEvents trkValue As System.Windows.Forms.TrackBar
    Friend WithEvents cboValue As System.Windows.Forms.ComboBox
    Friend WithEvents txtValue As System.Windows.Forms.TextBox
    Friend WithEvents lblUnit As System.Windows.Forms.Label
    Friend WithEvents lblFile As System.Windows.Forms.Label
    Friend WithEvents tipHelp As System.Windows.Forms.ToolTip
End Class
