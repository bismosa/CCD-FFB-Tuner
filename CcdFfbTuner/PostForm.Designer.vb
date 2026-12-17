<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PostForm
    Inherits System.Windows.Forms.Form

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
        Me.txtPost = New System.Windows.Forms.TextBox()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.chkEnglish = New System.Windows.Forms.CheckBox()
        Me.btnCopy = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtPost
        '
        Me.txtPost.AcceptsReturn = True
        Me.txtPost.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPost.Font = New System.Drawing.Font("Consolas", 9.5!)
        Me.txtPost.Location = New System.Drawing.Point(12, 12)
        Me.txtPost.MaxLength = 0
        Me.txtPost.Multiline = True
        Me.txtPost.Name = "txtPost"
        Me.txtPost.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtPost.Size = New System.Drawing.Size(760, 440)
        Me.txtPost.TabIndex = 0
        Me.txtPost.WordWrap = False
        '
        'lblHint
        '
        Me.lblHint.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblHint.Location = New System.Drawing.Point(12, 458)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(760, 20)
        Me.lblHint.TabIndex = 1
        Me.lblHint.Text = "Der Text lässt sich hier noch ändern. Bitte das Lenkrad eintragen."
        '
        'chkEnglish
        '
        Me.chkEnglish.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.chkEnglish.Location = New System.Drawing.Point(12, 486)
        Me.chkEnglish.Name = "chkEnglish"
        Me.chkEnglish.Size = New System.Drawing.Size(120, 24)
        Me.chkEnglish.TabIndex = 2
        Me.chkEnglish.Text = "Englisch"
        Me.chkEnglish.UseVisualStyleBackColor = True
        '
        'btnCopy
        '
        Me.btnCopy.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCopy.Location = New System.Drawing.Point(546, 484)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.Size = New System.Drawing.Size(110, 30)
        Me.btnCopy.TabIndex = 3
        Me.btnCopy.Text = "Kopieren"
        Me.btnCopy.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(662, 484)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(110, 30)
        Me.btnClose.TabIndex = 4
        Me.btnClose.Text = "Schließen"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'PostForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(784, 526)
        Me.Controls.Add(Me.txtPost)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.chkEnglish)
        Me.Controls.Add(Me.btnCopy)
        Me.Controls.Add(Me.btnClose)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(480, 300)
        Me.Name = "PostForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Text zum Posten"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents txtPost As System.Windows.Forms.TextBox
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents chkEnglish As System.Windows.Forms.CheckBox
    Friend WithEvents btnCopy As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
