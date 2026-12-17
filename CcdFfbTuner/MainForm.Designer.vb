<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.lblCar = New System.Windows.Forms.Label()
        Me.cboCar = New System.Windows.Forms.ComboBox()
        Me.txtFolder = New System.Windows.Forms.TextBox()
        Me.btnFolder = New System.Windows.Forms.Button()
        Me.colCar = New System.Windows.Forms.ColumnHeader()
        Me.colLimit = New System.Windows.Forms.ColumnHeader()
        Me.colSpeed = New System.Windows.Forms.ColumnHeader()
        Me.colResistance = New System.Windows.Forms.ColumnHeader()
        Me.colCrash = New System.Windows.Forms.ColumnHeader()
        Me.lstCars = New System.Windows.Forms.ListView()
        Me.colProfile = New System.Windows.Forms.ColumnHeader()
        Me.colProfileCar = New System.Windows.Forms.ColumnHeader()
        Me.colProfileFfb = New System.Windows.Forms.ColumnHeader()
        Me.lstProfiles = New System.Windows.Forms.ListView()
        Me.dlgProfiles = New System.Windows.Forms.OpenFileDialog()
        Me.grpFreeDrive = New System.Windows.Forms.GroupBox()
        Me.cboLanguage = New System.Windows.Forms.ComboBox()
        Me.cboProfile = New System.Windows.Forms.ComboBox()
        Me.lblFreeDrive = New System.Windows.Forms.Label()
        Me.btnResetFree = New System.Windows.Forms.Button()
        Me.btnPost = New System.Windows.Forms.Button()
        Me.lblVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.tabSteering = New System.Windows.Forms.TabPage()
        Me.grpCentering = New System.Windows.Forms.GroupBox()
        Me.rowSideForceSteeringFactorLimit = New CcdFfbTuner.ParamRow()
        Me.rowSideForceMaxSpeed = New CcdFfbTuner.ParamRow()
        Me.rowSideForceSteeringFactorDeadZone = New CcdFfbTuner.ParamRow()
        Me.rowSideForceTransformationDeadZone = New CcdFfbTuner.ParamRow()
        Me.rowSideForceTransformationCurvature = New CcdFfbTuner.ParamRow()
        Me.grpResistance = New System.Windows.Forms.GroupBox()
        Me.rowSteeringResistanceEnabled = New CcdFfbTuner.ParamRow()
        Me.rowSteeringResistanceAdd = New CcdFfbTuner.ParamRow()
        Me.rowSteeringResistancePointResistance = New CcdFfbTuner.ParamRow()
        Me.rowSteeringResistancePointSpeed = New CcdFfbTuner.ParamRow()
        Me.rowSteeringResistanceMax = New CcdFfbTuner.ParamRow()
        Me.tabCrash = New System.Windows.Forms.TabPage()
        Me.grpCrash = New System.Windows.Forms.GroupBox()
        Me.rowCrashEnabled = New CcdFfbTuner.ParamRow()
        Me.rowCrashPeriodicType = New CcdFfbTuner.ParamRow()
        Me.rowCrashPeriodicMagnitude = New CcdFfbTuner.ParamRow()
        Me.rowCrashPeriodicPeriod = New CcdFfbTuner.ParamRow()
        Me.rowCrashDuration = New CcdFfbTuner.ParamRow()
        Me.rowCrashPeriodicOffset = New CcdFfbTuner.ParamRow()
        Me.grpCrashEnvelope = New System.Windows.Forms.GroupBox()
        Me.rowCrashEnvelopeAttackLevel = New CcdFfbTuner.ParamRow()
        Me.rowCrashEnvelopeAttackTime = New CcdFfbTuner.ParamRow()
        Me.rowCrashEnvelopeFadeLevel = New CcdFfbTuner.ParamRow()
        Me.rowCrashEnvelopeFadeTime = New CcdFfbTuner.ParamRow()
        Me.tabVibration = New System.Windows.Forms.TabPage()
        Me.grpSuspension = New System.Windows.Forms.GroupBox()
        Me.rowSuspensionTremblingEnabled = New CcdFfbTuner.ParamRow()
        Me.rowSuspensionTremblingMagnitudeFactor = New CcdFfbTuner.ParamRow()
        Me.rowSuspensionTremblingDelta = New CcdFfbTuner.ParamRow()
        Me.rowSuspensionTremblingDuration = New CcdFfbTuner.ParamRow()
        Me.grpEngine = New System.Windows.Forms.GroupBox()
        Me.rowStartEngineEnabled = New CcdFfbTuner.ParamRow()
        Me.rowStartEnginePeriodicMagnitude = New CcdFfbTuner.ParamRow()
        Me.rowStartEnginePeriodicPeriod = New CcdFfbTuner.ParamRow()
        Me.rowStartEngineDuration = New CcdFfbTuner.ParamRow()
        Me.rowStartEngineEnvelopeAttackLevel = New CcdFfbTuner.ParamRow()
        Me.rowStartEngineEnvelopeAttackTime = New CcdFfbTuner.ParamRow()
        Me.rowStartEngineEnvelopeFadeLevel = New CcdFfbTuner.ParamRow()
        Me.rowStartEngineEnvelopeFadeTime = New CcdFfbTuner.ParamRow()
        Me.grpGround = New System.Windows.Forms.GroupBox()
        Me.rowGroundTremblingEnabled = New CcdFfbTuner.ParamRow()
        Me.rowGroundTremblingPeriodicMagnitude = New CcdFfbTuner.ParamRow()
        Me.rowGroundTremblingPeriodicPeriod = New CcdFfbTuner.ParamRow()
        Me.rowGroundTremblingPeriodicOffset = New CcdFfbTuner.ParamRow()
        Me.rowGroundTremblingDuration = New CcdFfbTuner.ParamRow()
        Me.grpLowSpeed = New System.Windows.Forms.GroupBox()
        Me.rowLowSpeedTremblingEnabled = New CcdFfbTuner.ParamRow()
        Me.rowLowSpeedTremblingPeriodicMagnitude = New CcdFfbTuner.ParamRow()
        Me.rowLowSpeedTremblingPeriodicPeriod = New CcdFfbTuner.ParamRow()
        Me.rowLowSpeedTremblingEndOfLowSpeed = New CcdFfbTuner.ParamRow()
        Me.rowLowSpeedTremblingStartDelay = New CcdFfbTuner.ParamRow()
        Me.tabAdvanced = New System.Windows.Forms.TabPage()
        Me.grpSideForce = New System.Windows.Forms.GroupBox()
        Me.rowSideForceEnabled = New CcdFfbTuner.ParamRow()
        Me.rowSideForceAngleFactor = New CcdFfbTuner.ParamRow()
        Me.rowSideForceSpeedFactor = New CcdFfbTuner.ParamRow()
        Me.rowSideForceGasFactor = New CcdFfbTuner.ParamRow()
        Me.btnPresetLoad = New System.Windows.Forms.Button()
        Me.btnPresetSave = New System.Windows.Forms.Button()
        Me.btnOriginal = New System.Windows.Forms.Button()
        Me.btnUndo = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.stsMain = New System.Windows.Forms.StatusStrip()
        Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.dlgFolder = New System.Windows.Forms.FolderBrowserDialog()
        Me.dlgOpen = New System.Windows.Forms.OpenFileDialog()
        Me.dlgSave = New System.Windows.Forms.SaveFileDialog()
        Me.tabMain.SuspendLayout()
        Me.tabSteering.SuspendLayout()
        Me.grpCentering.SuspendLayout()
        Me.grpResistance.SuspendLayout()
        Me.tabCrash.SuspendLayout()
        Me.grpCrash.SuspendLayout()
        Me.grpCrashEnvelope.SuspendLayout()
        Me.tabVibration.SuspendLayout()
        Me.grpSuspension.SuspendLayout()
        Me.grpEngine.SuspendLayout()
        Me.grpGround.SuspendLayout()
        Me.grpLowSpeed.SuspendLayout()
        Me.tabAdvanced.SuspendLayout()
        Me.grpSideForce.SuspendLayout()
        Me.stsMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblCar
        '
        Me.lblCar.Location = New System.Drawing.Point(12, 12)
        Me.lblCar.Name = "lblCar"
        Me.lblCar.Size = New System.Drawing.Size(60, 24)
        Me.lblCar.TabIndex = 0
        Me.lblCar.Text = "Fahrzeug"
        Me.lblCar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cboCar
        '
        Me.cboCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCar.Location = New System.Drawing.Point(76, 12)
        Me.cboCar.MaxDropDownItems = 32
        Me.cboCar.Name = "cboCar"
        Me.cboCar.Size = New System.Drawing.Size(168, 23)
        Me.cboCar.TabIndex = 1
        '
        'txtFolder
        '
        Me.txtFolder.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFolder.Location = New System.Drawing.Point(364, 12)
        Me.txtFolder.Name = "txtFolder"
        Me.txtFolder.ReadOnly = True
        Me.txtFolder.Size = New System.Drawing.Size(644, 23)
        Me.txtFolder.TabIndex = 2
        '
        'btnFolder
        '
        Me.btnFolder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFolder.Location = New System.Drawing.Point(1014, 11)
        Me.btnFolder.Name = "btnFolder"
        Me.btnFolder.Size = New System.Drawing.Size(90, 25)
        Me.btnFolder.TabIndex = 3
        Me.btnFolder.Text = "Ordner..."
        Me.btnFolder.UseVisualStyleBackColor = True
        '
        'colCar
        '
        Me.colCar.Text = "Auto"
        Me.colCar.Width = 74
        '
        'colLimit
        '
        Me.colLimit.Text = "Einschlag"
        Me.colLimit.Width = 68
        '
        'colSpeed
        '
        Me.colSpeed.Text = "Tempo"
        Me.colSpeed.Width = 54
        '
        'colResistance
        '
        Me.colResistance.Text = "Widerst."
        Me.colResistance.Width = 60
        '
        'colCrash
        '
        Me.colCrash.Text = "Aufprall"
        Me.colCrash.Width = 62
        '
        'lstCars
        '
        Me.lstCars.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lstCars.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colCar, Me.colLimit, Me.colSpeed, Me.colResistance, Me.colCrash})
        Me.lstCars.FullRowSelect = True
        Me.lstCars.HideSelection = False
        Me.lstCars.Location = New System.Drawing.Point(12, 152)
        Me.lstCars.MultiSelect = False
        Me.lstCars.Name = "lstCars"
        Me.lstCars.ShowItemToolTips = True
        Me.lstCars.Size = New System.Drawing.Size(342, 454)
        Me.lstCars.TabIndex = 4
        Me.lstCars.UseCompatibleStateImageBehavior = False
        Me.lstCars.View = System.Windows.Forms.View.Details
        '
        'colProfile
        '
        Me.colProfile.Text = "Profil"
        Me.colProfile.Width = 142
        '
        'colProfileCar
        '
        Me.colProfileCar.Text = "Aktuelles Auto"
        Me.colProfileCar.Width = 96
        '
        'colProfileFfb
        '
        Me.colProfileFfb.Text = "FFB-Stärke"
        Me.colProfileFfb.Width = 80
        '
        'lstProfiles
        '
        Me.lstProfiles.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colProfile, Me.colProfileCar, Me.colProfileFfb})
        Me.lstProfiles.FullRowSelect = True
        Me.lstProfiles.HideSelection = True
        Me.lstProfiles.Location = New System.Drawing.Point(12, 46)
        Me.lstProfiles.MultiSelect = False
        Me.lstProfiles.Name = "lstProfiles"
        Me.lstProfiles.ShowItemToolTips = True
        Me.lstProfiles.Size = New System.Drawing.Size(342, 98)
        Me.lstProfiles.TabIndex = 4
        Me.lstProfiles.UseCompatibleStateImageBehavior = False
        Me.lstProfiles.View = System.Windows.Forms.View.Details
        '
        'cboLanguage
        '
        Me.cboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLanguage.Items.AddRange(New Object() {"Deutsch", "English"})
        Me.cboLanguage.Location = New System.Drawing.Point(264, 12)
        Me.cboLanguage.Name = "cboLanguage"
        Me.cboLanguage.Size = New System.Drawing.Size(90, 23)
        Me.cboLanguage.TabIndex = 13
        '
        'grpFreeDrive
        '
        Me.grpFreeDrive.Controls.Add(Me.cboProfile)
        Me.grpFreeDrive.Controls.Add(Me.lblFreeDrive)
        Me.grpFreeDrive.Controls.Add(Me.btnResetFree)
        Me.grpFreeDrive.Location = New System.Drawing.Point(8, 164)
        Me.grpFreeDrive.Name = "grpFreeDrive"
        Me.grpFreeDrive.Size = New System.Drawing.Size(700, 66)
        Me.grpFreeDrive.TabIndex = 1
        Me.grpFreeDrive.TabStop = False
        Me.grpFreeDrive.Text = "Freie Fahrt: Strafpunkte löschen"
        '
        'cboProfile
        '
        Me.cboProfile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProfile.Location = New System.Drawing.Point(10, 27)
        Me.cboProfile.Name = "cboProfile"
        Me.cboProfile.Size = New System.Drawing.Size(168, 23)
        Me.cboProfile.TabIndex = 0
        '
        'lblFreeDrive
        '
        Me.lblFreeDrive.Location = New System.Drawing.Point(190, 26)
        Me.lblFreeDrive.Name = "lblFreeDrive"
        Me.lblFreeDrive.Size = New System.Drawing.Size(320, 24)
        Me.lblFreeDrive.TabIndex = 1
        Me.lblFreeDrive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnResetFree
        '
        Me.btnResetFree.Location = New System.Drawing.Point(520, 23)
        Me.btnResetFree.Name = "btnResetFree"
        Me.btnResetFree.Size = New System.Drawing.Size(170, 30)
        Me.btnResetFree.TabIndex = 2
        Me.btnResetFree.Text = "Freie Fahrt zurücksetzen"
        Me.btnResetFree.UseVisualStyleBackColor = True
        '
        'btnPost
        '
        Me.btnPost.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPost.Location = New System.Drawing.Point(706, 616)
        Me.btnPost.Name = "btnPost"
        Me.btnPost.Size = New System.Drawing.Size(130, 30)
        Me.btnPost.TabIndex = 9
        Me.btnPost.Text = "Text zum Posten..."
        Me.btnPost.UseVisualStyleBackColor = True
        '
        'lblVersion
        '
        Me.lblVersion.ForeColor = System.Drawing.SystemColors.GrayText
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(46, 19)
        Me.lblVersion.Text = "Version"
        '
        'dlgProfiles
        '
        Me.dlgProfiles.Filter = "Profildatenbank (profiles.db3)|profiles.db3"
        Me.dlgProfiles.Title = "Profildatenbank des Spiels auswählen"
        '
        'tabMain
        '
        Me.tabMain.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabMain.Controls.Add(Me.tabSteering)
        Me.tabMain.Controls.Add(Me.tabCrash)
        Me.tabMain.Controls.Add(Me.tabVibration)
        Me.tabMain.Controls.Add(Me.tabAdvanced)
        Me.tabMain.Location = New System.Drawing.Point(364, 46)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.Size = New System.Drawing.Size(740, 560)
        Me.tabMain.TabIndex = 5
        '
        'tabSteering
        '
        Me.tabSteering.AutoScroll = True
        Me.tabSteering.Controls.Add(Me.grpCentering)
        Me.tabSteering.Controls.Add(Me.grpResistance)
        Me.tabSteering.Location = New System.Drawing.Point(4, 24)
        Me.tabSteering.Name = "tabSteering"
        Me.tabSteering.Size = New System.Drawing.Size(732, 532)
        Me.tabSteering.TabIndex = 0
        Me.tabSteering.Text = "Lenkung"
        Me.tabSteering.UseVisualStyleBackColor = True
        '
        'grpCentering
        '
        Me.grpCentering.Controls.Add(Me.rowSideForceSteeringFactorLimit)
        Me.grpCentering.Controls.Add(Me.rowSideForceMaxSpeed)
        Me.grpCentering.Controls.Add(Me.rowSideForceSteeringFactorDeadZone)
        Me.grpCentering.Controls.Add(Me.rowSideForceTransformationDeadZone)
        Me.grpCentering.Controls.Add(Me.rowSideForceTransformationCurvature)
        Me.grpCentering.Location = New System.Drawing.Point(8, 8)
        Me.grpCentering.Name = "grpCentering"
        Me.grpCentering.Size = New System.Drawing.Size(700, 178)
        Me.grpCentering.TabIndex = 0
        Me.grpCentering.TabStop = False
        Me.grpCentering.Text = "Rückstellung"
        '
        'rowSideForceSteeringFactorLimit
        '
        Me.rowSideForceSteeringFactorLimit.Caption = "Volle Kraft ab Einschlag"
        Me.rowSideForceSteeringFactorLimit.Location = New System.Drawing.Point(6, 20)
        Me.rowSideForceSteeringFactorLimit.Name = "rowSideForceSteeringFactorLimit"
        Me.rowSideForceSteeringFactorLimit.ParamKey = "ff_SideForce_SteeringFactorLimit"
        Me.rowSideForceSteeringFactorLimit.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceSteeringFactorLimit.TabIndex = 0
        '
        'rowSideForceMaxSpeed
        '
        Me.rowSideForceMaxSpeed.Caption = "Volle Kraft ab Tempo"
        Me.rowSideForceMaxSpeed.Location = New System.Drawing.Point(6, 50)
        Me.rowSideForceMaxSpeed.Name = "rowSideForceMaxSpeed"
        Me.rowSideForceMaxSpeed.ParamKey = "ff_SideForce_MaxSpeed"
        Me.rowSideForceMaxSpeed.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceMaxSpeed.TabIndex = 1
        '
        'rowSideForceSteeringFactorDeadZone
        '
        Me.rowSideForceSteeringFactorDeadZone.Caption = "Ruhezone um die Mitte"
        Me.rowSideForceSteeringFactorDeadZone.Location = New System.Drawing.Point(6, 80)
        Me.rowSideForceSteeringFactorDeadZone.Name = "rowSideForceSteeringFactorDeadZone"
        Me.rowSideForceSteeringFactorDeadZone.ParamKey = "ff_SideForce_SteeringFactorDeadZone"
        Me.rowSideForceSteeringFactorDeadZone.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceSteeringFactorDeadZone.TabIndex = 2
        '
        'rowSideForceTransformationDeadZone
        '
        Me.rowSideForceTransformationDeadZone.Caption = "Kraftkurve: Schwelle"
        Me.rowSideForceTransformationDeadZone.Location = New System.Drawing.Point(6, 110)
        Me.rowSideForceTransformationDeadZone.Name = "rowSideForceTransformationDeadZone"
        Me.rowSideForceTransformationDeadZone.ParamKey = "ff_SideForce_Transformation.DeadZone"
        Me.rowSideForceTransformationDeadZone.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceTransformationDeadZone.TabIndex = 3
        '
        'rowSideForceTransformationCurvature
        '
        Me.rowSideForceTransformationCurvature.Caption = "Kraftkurve: Krümmung"
        Me.rowSideForceTransformationCurvature.Location = New System.Drawing.Point(6, 140)
        Me.rowSideForceTransformationCurvature.Name = "rowSideForceTransformationCurvature"
        Me.rowSideForceTransformationCurvature.ParamKey = "ff_SideForce_Transformation.Curvature"
        Me.rowSideForceTransformationCurvature.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceTransformationCurvature.TabIndex = 4
        '
        'grpResistance
        '
        Me.grpResistance.Controls.Add(Me.rowSteeringResistanceEnabled)
        Me.grpResistance.Controls.Add(Me.rowSteeringResistanceAdd)
        Me.grpResistance.Controls.Add(Me.rowSteeringResistancePointResistance)
        Me.grpResistance.Controls.Add(Me.rowSteeringResistancePointSpeed)
        Me.grpResistance.Controls.Add(Me.rowSteeringResistanceMax)
        Me.grpResistance.Location = New System.Drawing.Point(8, 194)
        Me.grpResistance.Name = "grpResistance"
        Me.grpResistance.Size = New System.Drawing.Size(700, 178)
        Me.grpResistance.TabIndex = 1
        Me.grpResistance.TabStop = False
        Me.grpResistance.Text = "Lenkwiderstand"
        '
        'rowSteeringResistanceEnabled
        '
        Me.rowSteeringResistanceEnabled.Caption = "Lenkwiderstand"
        Me.rowSteeringResistanceEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowSteeringResistanceEnabled.Name = "rowSteeringResistanceEnabled"
        Me.rowSteeringResistanceEnabled.ParamKey = "ff_SteeringResistance_enabled"
        Me.rowSteeringResistanceEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowSteeringResistanceEnabled.TabIndex = 0
        '
        'rowSteeringResistanceAdd
        '
        Me.rowSteeringResistanceAdd.Caption = "Stärke"
        Me.rowSteeringResistanceAdd.Location = New System.Drawing.Point(6, 50)
        Me.rowSteeringResistanceAdd.Name = "rowSteeringResistanceAdd"
        Me.rowSteeringResistanceAdd.ParamKey = "ff_SteeringResistanceAdd"
        Me.rowSteeringResistanceAdd.Size = New System.Drawing.Size(688, 30)
        Me.rowSteeringResistanceAdd.TabIndex = 1
        '
        'rowSteeringResistancePointResistance
        '
        Me.rowSteeringResistancePointResistance.Caption = "Stützpunkt: Widerstand"
        Me.rowSteeringResistancePointResistance.Location = New System.Drawing.Point(6, 80)
        Me.rowSteeringResistancePointResistance.Name = "rowSteeringResistancePointResistance"
        Me.rowSteeringResistancePointResistance.ParamKey = "ff_SteeringResistancePoint.Resistance"
        Me.rowSteeringResistancePointResistance.Size = New System.Drawing.Size(688, 30)
        Me.rowSteeringResistancePointResistance.TabIndex = 2
        '
        'rowSteeringResistancePointSpeed
        '
        Me.rowSteeringResistancePointSpeed.Caption = "Stützpunkt: Tempo"
        Me.rowSteeringResistancePointSpeed.Location = New System.Drawing.Point(6, 110)
        Me.rowSteeringResistancePointSpeed.Name = "rowSteeringResistancePointSpeed"
        Me.rowSteeringResistancePointSpeed.ParamKey = "ff_SteeringResistancePoint.Speed"
        Me.rowSteeringResistancePointSpeed.Size = New System.Drawing.Size(688, 30)
        Me.rowSteeringResistancePointSpeed.TabIndex = 3
        '
        'rowSteeringResistanceMax
        '
        Me.rowSteeringResistanceMax.Caption = "Obergrenze"
        Me.rowSteeringResistanceMax.Location = New System.Drawing.Point(6, 140)
        Me.rowSteeringResistanceMax.Name = "rowSteeringResistanceMax"
        Me.rowSteeringResistanceMax.ParamKey = "ff_SteeringResistanceMax"
        Me.rowSteeringResistanceMax.Size = New System.Drawing.Size(688, 30)
        Me.rowSteeringResistanceMax.TabIndex = 4
        '
        'tabCrash
        '
        Me.tabCrash.AutoScroll = True
        Me.tabCrash.Controls.Add(Me.grpCrash)
        Me.tabCrash.Controls.Add(Me.grpCrashEnvelope)
        Me.tabCrash.Location = New System.Drawing.Point(4, 24)
        Me.tabCrash.Name = "tabCrash"
        Me.tabCrash.Size = New System.Drawing.Size(732, 532)
        Me.tabCrash.TabIndex = 1
        Me.tabCrash.Text = "Aufprall"
        Me.tabCrash.UseVisualStyleBackColor = True
        '
        'grpCrash
        '
        Me.grpCrash.Controls.Add(Me.rowCrashEnabled)
        Me.grpCrash.Controls.Add(Me.rowCrashPeriodicType)
        Me.grpCrash.Controls.Add(Me.rowCrashPeriodicMagnitude)
        Me.grpCrash.Controls.Add(Me.rowCrashPeriodicPeriod)
        Me.grpCrash.Controls.Add(Me.rowCrashDuration)
        Me.grpCrash.Controls.Add(Me.rowCrashPeriodicOffset)
        Me.grpCrash.Location = New System.Drawing.Point(8, 8)
        Me.grpCrash.Name = "grpCrash"
        Me.grpCrash.Size = New System.Drawing.Size(700, 208)
        Me.grpCrash.TabIndex = 0
        Me.grpCrash.TabStop = False
        Me.grpCrash.Text = "Aufprall"
        '
        'rowCrashEnabled
        '
        Me.rowCrashEnabled.Caption = "Aufprall-Effekt"
        Me.rowCrashEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowCrashEnabled.Name = "rowCrashEnabled"
        Me.rowCrashEnabled.ParamKey = "ff_Crash_enabled"
        Me.rowCrashEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashEnabled.TabIndex = 0
        '
        'rowCrashPeriodicType
        '
        Me.rowCrashPeriodicType.Caption = "Wellenform"
        Me.rowCrashPeriodicType.Location = New System.Drawing.Point(6, 50)
        Me.rowCrashPeriodicType.Name = "rowCrashPeriodicType"
        Me.rowCrashPeriodicType.ParamKey = "ff_Crash_periodic.type"
        Me.rowCrashPeriodicType.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashPeriodicType.TabIndex = 1
        '
        'rowCrashPeriodicMagnitude
        '
        Me.rowCrashPeriodicMagnitude.Caption = "Stärke"
        Me.rowCrashPeriodicMagnitude.Location = New System.Drawing.Point(6, 80)
        Me.rowCrashPeriodicMagnitude.Name = "rowCrashPeriodicMagnitude"
        Me.rowCrashPeriodicMagnitude.ParamKey = "ff_Crash_periodic.Magnitude"
        Me.rowCrashPeriodicMagnitude.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashPeriodicMagnitude.TabIndex = 2
        '
        'rowCrashPeriodicPeriod
        '
        Me.rowCrashPeriodicPeriod.Caption = "Frequenz"
        Me.rowCrashPeriodicPeriod.Location = New System.Drawing.Point(6, 110)
        Me.rowCrashPeriodicPeriod.Name = "rowCrashPeriodicPeriod"
        Me.rowCrashPeriodicPeriod.ParamKey = "ff_Crash_periodic.Period"
        Me.rowCrashPeriodicPeriod.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashPeriodicPeriod.TabIndex = 3
        '
        'rowCrashDuration
        '
        Me.rowCrashDuration.Caption = "Dauer"
        Me.rowCrashDuration.Location = New System.Drawing.Point(6, 140)
        Me.rowCrashDuration.Name = "rowCrashDuration"
        Me.rowCrashDuration.ParamKey = "ff_Crash_duration"
        Me.rowCrashDuration.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashDuration.TabIndex = 4
        '
        'rowCrashPeriodicOffset
        '
        Me.rowCrashPeriodicOffset.Caption = "Richtungsruck"
        Me.rowCrashPeriodicOffset.Location = New System.Drawing.Point(6, 170)
        Me.rowCrashPeriodicOffset.Name = "rowCrashPeriodicOffset"
        Me.rowCrashPeriodicOffset.ParamKey = "ff_Crash_periodic.Offset"
        Me.rowCrashPeriodicOffset.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashPeriodicOffset.TabIndex = 5
        '
        'grpCrashEnvelope
        '
        Me.grpCrashEnvelope.Controls.Add(Me.rowCrashEnvelopeAttackLevel)
        Me.grpCrashEnvelope.Controls.Add(Me.rowCrashEnvelopeAttackTime)
        Me.grpCrashEnvelope.Controls.Add(Me.rowCrashEnvelopeFadeLevel)
        Me.grpCrashEnvelope.Controls.Add(Me.rowCrashEnvelopeFadeTime)
        Me.grpCrashEnvelope.Location = New System.Drawing.Point(8, 224)
        Me.grpCrashEnvelope.Name = "grpCrashEnvelope"
        Me.grpCrashEnvelope.Size = New System.Drawing.Size(700, 148)
        Me.grpCrashEnvelope.TabIndex = 1
        Me.grpCrashEnvelope.TabStop = False
        Me.grpCrashEnvelope.Text = "Verlauf"
        '
        'rowCrashEnvelopeAttackLevel
        '
        Me.rowCrashEnvelopeAttackLevel.Caption = "Anfangsstärke"
        Me.rowCrashEnvelopeAttackLevel.Location = New System.Drawing.Point(6, 20)
        Me.rowCrashEnvelopeAttackLevel.Name = "rowCrashEnvelopeAttackLevel"
        Me.rowCrashEnvelopeAttackLevel.ParamKey = "ff_Crash_envelope.AttackLevel"
        Me.rowCrashEnvelopeAttackLevel.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashEnvelopeAttackLevel.TabIndex = 0
        '
        'rowCrashEnvelopeAttackTime
        '
        Me.rowCrashEnvelopeAttackTime.Caption = "Anstiegszeit"
        Me.rowCrashEnvelopeAttackTime.Location = New System.Drawing.Point(6, 50)
        Me.rowCrashEnvelopeAttackTime.Name = "rowCrashEnvelopeAttackTime"
        Me.rowCrashEnvelopeAttackTime.ParamKey = "ff_Crash_envelope.AttackTime"
        Me.rowCrashEnvelopeAttackTime.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashEnvelopeAttackTime.TabIndex = 1
        '
        'rowCrashEnvelopeFadeLevel
        '
        Me.rowCrashEnvelopeFadeLevel.Caption = "Endstärke"
        Me.rowCrashEnvelopeFadeLevel.Location = New System.Drawing.Point(6, 80)
        Me.rowCrashEnvelopeFadeLevel.Name = "rowCrashEnvelopeFadeLevel"
        Me.rowCrashEnvelopeFadeLevel.ParamKey = "ff_Crash_envelope.FadeLevel"
        Me.rowCrashEnvelopeFadeLevel.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashEnvelopeFadeLevel.TabIndex = 2
        '
        'rowCrashEnvelopeFadeTime
        '
        Me.rowCrashEnvelopeFadeTime.Caption = "Ausklingzeit"
        Me.rowCrashEnvelopeFadeTime.Location = New System.Drawing.Point(6, 110)
        Me.rowCrashEnvelopeFadeTime.Name = "rowCrashEnvelopeFadeTime"
        Me.rowCrashEnvelopeFadeTime.ParamKey = "ff_Crash_envelope.FadeTime"
        Me.rowCrashEnvelopeFadeTime.Size = New System.Drawing.Size(688, 30)
        Me.rowCrashEnvelopeFadeTime.TabIndex = 3
        '
        'tabVibration
        '
        Me.tabVibration.AutoScroll = True
        Me.tabVibration.Controls.Add(Me.grpSuspension)
        Me.tabVibration.Controls.Add(Me.grpEngine)
        Me.tabVibration.Controls.Add(Me.grpGround)
        Me.tabVibration.Controls.Add(Me.grpLowSpeed)
        Me.tabVibration.Location = New System.Drawing.Point(4, 24)
        Me.tabVibration.Name = "tabVibration"
        Me.tabVibration.Size = New System.Drawing.Size(732, 532)
        Me.tabVibration.TabIndex = 2
        Me.tabVibration.Text = "Vibrationen"
        Me.tabVibration.UseVisualStyleBackColor = True
        '
        'grpSuspension
        '
        Me.grpSuspension.Controls.Add(Me.rowSuspensionTremblingEnabled)
        Me.grpSuspension.Controls.Add(Me.rowSuspensionTremblingMagnitudeFactor)
        Me.grpSuspension.Controls.Add(Me.rowSuspensionTremblingDelta)
        Me.grpSuspension.Controls.Add(Me.rowSuspensionTremblingDuration)
        Me.grpSuspension.Location = New System.Drawing.Point(8, 8)
        Me.grpSuspension.Name = "grpSuspension"
        Me.grpSuspension.Size = New System.Drawing.Size(700, 148)
        Me.grpSuspension.TabIndex = 0
        Me.grpSuspension.TabStop = False
        Me.grpSuspension.Text = "Fahrwerk (Bordstein, Rasen)"
        '
        'rowSuspensionTremblingEnabled
        '
        Me.rowSuspensionTremblingEnabled.Caption = "Fahrwerk-Effekt"
        Me.rowSuspensionTremblingEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowSuspensionTremblingEnabled.Name = "rowSuspensionTremblingEnabled"
        Me.rowSuspensionTremblingEnabled.ParamKey = "ff_SuspensionTrembling_enabled"
        Me.rowSuspensionTremblingEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowSuspensionTremblingEnabled.TabIndex = 0
        '
        'rowSuspensionTremblingMagnitudeFactor
        '
        Me.rowSuspensionTremblingMagnitudeFactor.Caption = "Stärke"
        Me.rowSuspensionTremblingMagnitudeFactor.Location = New System.Drawing.Point(6, 50)
        Me.rowSuspensionTremblingMagnitudeFactor.Name = "rowSuspensionTremblingMagnitudeFactor"
        Me.rowSuspensionTremblingMagnitudeFactor.ParamKey = "ff_SuspensionTrembling_magnitude_factor"
        Me.rowSuspensionTremblingMagnitudeFactor.Size = New System.Drawing.Size(688, 30)
        Me.rowSuspensionTremblingMagnitudeFactor.TabIndex = 1
        '
        'rowSuspensionTremblingDelta
        '
        Me.rowSuspensionTremblingDelta.Caption = "Ansprechschwelle"
        Me.rowSuspensionTremblingDelta.Location = New System.Drawing.Point(6, 80)
        Me.rowSuspensionTremblingDelta.Name = "rowSuspensionTremblingDelta"
        Me.rowSuspensionTremblingDelta.ParamKey = "ff_SuspensionTrembling_delta"
        Me.rowSuspensionTremblingDelta.Size = New System.Drawing.Size(688, 30)
        Me.rowSuspensionTremblingDelta.TabIndex = 2
        '
        'rowSuspensionTremblingDuration
        '
        Me.rowSuspensionTremblingDuration.Caption = "Dauer"
        Me.rowSuspensionTremblingDuration.Location = New System.Drawing.Point(6, 110)
        Me.rowSuspensionTremblingDuration.Name = "rowSuspensionTremblingDuration"
        Me.rowSuspensionTremblingDuration.ParamKey = "ff_SuspensionTrembling_duration"
        Me.rowSuspensionTremblingDuration.Size = New System.Drawing.Size(688, 30)
        Me.rowSuspensionTremblingDuration.TabIndex = 3
        '
        'grpEngine
        '
        Me.grpEngine.Controls.Add(Me.rowStartEngineEnabled)
        Me.grpEngine.Controls.Add(Me.rowStartEnginePeriodicMagnitude)
        Me.grpEngine.Controls.Add(Me.rowStartEnginePeriodicPeriod)
        Me.grpEngine.Controls.Add(Me.rowStartEngineDuration)
        Me.grpEngine.Controls.Add(Me.rowStartEngineEnvelopeAttackLevel)
        Me.grpEngine.Controls.Add(Me.rowStartEngineEnvelopeAttackTime)
        Me.grpEngine.Controls.Add(Me.rowStartEngineEnvelopeFadeLevel)
        Me.grpEngine.Controls.Add(Me.rowStartEngineEnvelopeFadeTime)
        Me.grpEngine.Location = New System.Drawing.Point(8, 164)
        Me.grpEngine.Name = "grpEngine"
        Me.grpEngine.Size = New System.Drawing.Size(700, 268)
        Me.grpEngine.TabIndex = 1
        Me.grpEngine.TabStop = False
        Me.grpEngine.Text = "Motorstart"
        '
        'rowStartEngineEnabled
        '
        Me.rowStartEngineEnabled.Caption = "Motorstart-Effekt"
        Me.rowStartEngineEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowStartEngineEnabled.Name = "rowStartEngineEnabled"
        Me.rowStartEngineEnabled.ParamKey = "ff_StartEngine_enabled"
        Me.rowStartEngineEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineEnabled.TabIndex = 0
        '
        'rowStartEnginePeriodicMagnitude
        '
        Me.rowStartEnginePeriodicMagnitude.Caption = "Stärke"
        Me.rowStartEnginePeriodicMagnitude.Location = New System.Drawing.Point(6, 50)
        Me.rowStartEnginePeriodicMagnitude.Name = "rowStartEnginePeriodicMagnitude"
        Me.rowStartEnginePeriodicMagnitude.ParamKey = "ff_StartEngine_periodic.Magnitude"
        Me.rowStartEnginePeriodicMagnitude.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEnginePeriodicMagnitude.TabIndex = 1
        '
        'rowStartEnginePeriodicPeriod
        '
        Me.rowStartEnginePeriodicPeriod.Caption = "Frequenz"
        Me.rowStartEnginePeriodicPeriod.Location = New System.Drawing.Point(6, 80)
        Me.rowStartEnginePeriodicPeriod.Name = "rowStartEnginePeriodicPeriod"
        Me.rowStartEnginePeriodicPeriod.ParamKey = "ff_StartEngine_periodic.Period"
        Me.rowStartEnginePeriodicPeriod.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEnginePeriodicPeriod.TabIndex = 2
        '
        'rowStartEngineDuration
        '
        Me.rowStartEngineDuration.Caption = "Dauer"
        Me.rowStartEngineDuration.Location = New System.Drawing.Point(6, 110)
        Me.rowStartEngineDuration.Name = "rowStartEngineDuration"
        Me.rowStartEngineDuration.ParamKey = "ff_StartEngine_duration"
        Me.rowStartEngineDuration.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineDuration.TabIndex = 3
        '
        'rowStartEngineEnvelopeAttackLevel
        '
        Me.rowStartEngineEnvelopeAttackLevel.Caption = "Anfangsstärke"
        Me.rowStartEngineEnvelopeAttackLevel.Location = New System.Drawing.Point(6, 140)
        Me.rowStartEngineEnvelopeAttackLevel.Name = "rowStartEngineEnvelopeAttackLevel"
        Me.rowStartEngineEnvelopeAttackLevel.ParamKey = "ff_StartEngine_envelope.AttackLevel"
        Me.rowStartEngineEnvelopeAttackLevel.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineEnvelopeAttackLevel.TabIndex = 4
        '
        'rowStartEngineEnvelopeAttackTime
        '
        Me.rowStartEngineEnvelopeAttackTime.Caption = "Anstiegszeit"
        Me.rowStartEngineEnvelopeAttackTime.Location = New System.Drawing.Point(6, 170)
        Me.rowStartEngineEnvelopeAttackTime.Name = "rowStartEngineEnvelopeAttackTime"
        Me.rowStartEngineEnvelopeAttackTime.ParamKey = "ff_StartEngine_envelope.AttackTime"
        Me.rowStartEngineEnvelopeAttackTime.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineEnvelopeAttackTime.TabIndex = 5
        '
        'rowStartEngineEnvelopeFadeLevel
        '
        Me.rowStartEngineEnvelopeFadeLevel.Caption = "Endstärke"
        Me.rowStartEngineEnvelopeFadeLevel.Location = New System.Drawing.Point(6, 200)
        Me.rowStartEngineEnvelopeFadeLevel.Name = "rowStartEngineEnvelopeFadeLevel"
        Me.rowStartEngineEnvelopeFadeLevel.ParamKey = "ff_StartEngine_envelope.FadeLevel"
        Me.rowStartEngineEnvelopeFadeLevel.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineEnvelopeFadeLevel.TabIndex = 6
        '
        'rowStartEngineEnvelopeFadeTime
        '
        Me.rowStartEngineEnvelopeFadeTime.Caption = "Ausklingzeit"
        Me.rowStartEngineEnvelopeFadeTime.Location = New System.Drawing.Point(6, 230)
        Me.rowStartEngineEnvelopeFadeTime.Name = "rowStartEngineEnvelopeFadeTime"
        Me.rowStartEngineEnvelopeFadeTime.ParamKey = "ff_StartEngine_envelope.FadeTime"
        Me.rowStartEngineEnvelopeFadeTime.Size = New System.Drawing.Size(688, 30)
        Me.rowStartEngineEnvelopeFadeTime.TabIndex = 7
        '
        'grpGround
        '
        Me.grpGround.Controls.Add(Me.rowGroundTremblingEnabled)
        Me.grpGround.Controls.Add(Me.rowGroundTremblingPeriodicMagnitude)
        Me.grpGround.Controls.Add(Me.rowGroundTremblingPeriodicPeriod)
        Me.grpGround.Controls.Add(Me.rowGroundTremblingPeriodicOffset)
        Me.grpGround.Controls.Add(Me.rowGroundTremblingDuration)
        Me.grpGround.Location = New System.Drawing.Point(8, 440)
        Me.grpGround.Name = "grpGround"
        Me.grpGround.Size = New System.Drawing.Size(700, 178)
        Me.grpGround.TabIndex = 2
        Me.grpGround.TabStop = False
        Me.grpGround.Text = "Untergrund"
        '
        'rowGroundTremblingEnabled
        '
        Me.rowGroundTremblingEnabled.Caption = "Untergrund-Effekt"
        Me.rowGroundTremblingEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowGroundTremblingEnabled.Name = "rowGroundTremblingEnabled"
        Me.rowGroundTremblingEnabled.ParamKey = "ff_GroundTrembling_enabled"
        Me.rowGroundTremblingEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowGroundTremblingEnabled.TabIndex = 0
        '
        'rowGroundTremblingPeriodicMagnitude
        '
        Me.rowGroundTremblingPeriodicMagnitude.Caption = "Stärke"
        Me.rowGroundTremblingPeriodicMagnitude.Location = New System.Drawing.Point(6, 50)
        Me.rowGroundTremblingPeriodicMagnitude.Name = "rowGroundTremblingPeriodicMagnitude"
        Me.rowGroundTremblingPeriodicMagnitude.ParamKey = "ff_GroundTrembling_periodic.Magnitude"
        Me.rowGroundTremblingPeriodicMagnitude.Size = New System.Drawing.Size(688, 30)
        Me.rowGroundTremblingPeriodicMagnitude.TabIndex = 1
        '
        'rowGroundTremblingPeriodicPeriod
        '
        Me.rowGroundTremblingPeriodicPeriod.Caption = "Frequenz"
        Me.rowGroundTremblingPeriodicPeriod.Location = New System.Drawing.Point(6, 80)
        Me.rowGroundTremblingPeriodicPeriod.Name = "rowGroundTremblingPeriodicPeriod"
        Me.rowGroundTremblingPeriodicPeriod.ParamKey = "ff_GroundTrembling_periodic.Period"
        Me.rowGroundTremblingPeriodicPeriod.Size = New System.Drawing.Size(688, 30)
        Me.rowGroundTremblingPeriodicPeriod.TabIndex = 2
        '
        'rowGroundTremblingPeriodicOffset
        '
        Me.rowGroundTremblingPeriodicOffset.Caption = "Richtungsdruck"
        Me.rowGroundTremblingPeriodicOffset.Location = New System.Drawing.Point(6, 110)
        Me.rowGroundTremblingPeriodicOffset.Name = "rowGroundTremblingPeriodicOffset"
        Me.rowGroundTremblingPeriodicOffset.ParamKey = "ff_GroundTrembling_periodic.Offset"
        Me.rowGroundTremblingPeriodicOffset.Size = New System.Drawing.Size(688, 30)
        Me.rowGroundTremblingPeriodicOffset.TabIndex = 3
        '
        'rowGroundTremblingDuration
        '
        Me.rowGroundTremblingDuration.Caption = "Dauer"
        Me.rowGroundTremblingDuration.Location = New System.Drawing.Point(6, 140)
        Me.rowGroundTremblingDuration.Name = "rowGroundTremblingDuration"
        Me.rowGroundTremblingDuration.ParamKey = "ff_GroundTrembling_duration"
        Me.rowGroundTremblingDuration.Size = New System.Drawing.Size(688, 30)
        Me.rowGroundTremblingDuration.TabIndex = 4
        '
        'grpLowSpeed
        '
        Me.grpLowSpeed.Controls.Add(Me.rowLowSpeedTremblingEnabled)
        Me.grpLowSpeed.Controls.Add(Me.rowLowSpeedTremblingPeriodicMagnitude)
        Me.grpLowSpeed.Controls.Add(Me.rowLowSpeedTremblingPeriodicPeriod)
        Me.grpLowSpeed.Controls.Add(Me.rowLowSpeedTremblingEndOfLowSpeed)
        Me.grpLowSpeed.Controls.Add(Me.rowLowSpeedTremblingStartDelay)
        Me.grpLowSpeed.Location = New System.Drawing.Point(8, 626)
        Me.grpLowSpeed.Name = "grpLowSpeed"
        Me.grpLowSpeed.Size = New System.Drawing.Size(700, 178)
        Me.grpLowSpeed.TabIndex = 3
        Me.grpLowSpeed.TabStop = False
        Me.grpLowSpeed.Text = "Langsamfahrt"
        '
        'rowLowSpeedTremblingEnabled
        '
        Me.rowLowSpeedTremblingEnabled.Caption = "Langsamfahrt-Effekt"
        Me.rowLowSpeedTremblingEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowLowSpeedTremblingEnabled.Name = "rowLowSpeedTremblingEnabled"
        Me.rowLowSpeedTremblingEnabled.ParamKey = "ff_LowSpeedTrembling_enabled"
        Me.rowLowSpeedTremblingEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowLowSpeedTremblingEnabled.TabIndex = 0
        '
        'rowLowSpeedTremblingPeriodicMagnitude
        '
        Me.rowLowSpeedTremblingPeriodicMagnitude.Caption = "Stärke"
        Me.rowLowSpeedTremblingPeriodicMagnitude.Location = New System.Drawing.Point(6, 50)
        Me.rowLowSpeedTremblingPeriodicMagnitude.Name = "rowLowSpeedTremblingPeriodicMagnitude"
        Me.rowLowSpeedTremblingPeriodicMagnitude.ParamKey = "ff_LowSpeedTrembling_periodic.Magnitude"
        Me.rowLowSpeedTremblingPeriodicMagnitude.Size = New System.Drawing.Size(688, 30)
        Me.rowLowSpeedTremblingPeriodicMagnitude.TabIndex = 1
        '
        'rowLowSpeedTremblingPeriodicPeriod
        '
        Me.rowLowSpeedTremblingPeriodicPeriod.Caption = "Frequenz"
        Me.rowLowSpeedTremblingPeriodicPeriod.Location = New System.Drawing.Point(6, 80)
        Me.rowLowSpeedTremblingPeriodicPeriod.Name = "rowLowSpeedTremblingPeriodicPeriod"
        Me.rowLowSpeedTremblingPeriodicPeriod.ParamKey = "ff_LowSpeedTrembling_periodic.Period"
        Me.rowLowSpeedTremblingPeriodicPeriod.Size = New System.Drawing.Size(688, 30)
        Me.rowLowSpeedTremblingPeriodicPeriod.TabIndex = 2
        '
        'rowLowSpeedTremblingEndOfLowSpeed
        '
        Me.rowLowSpeedTremblingEndOfLowSpeed.Caption = "Aktiv bis Tempo"
        Me.rowLowSpeedTremblingEndOfLowSpeed.Location = New System.Drawing.Point(6, 110)
        Me.rowLowSpeedTremblingEndOfLowSpeed.Name = "rowLowSpeedTremblingEndOfLowSpeed"
        Me.rowLowSpeedTremblingEndOfLowSpeed.ParamKey = "ff_LowSpeedTrembling_EndOfLowSpeed"
        Me.rowLowSpeedTremblingEndOfLowSpeed.Size = New System.Drawing.Size(688, 30)
        Me.rowLowSpeedTremblingEndOfLowSpeed.TabIndex = 3
        '
        'rowLowSpeedTremblingStartDelay
        '
        Me.rowLowSpeedTremblingStartDelay.Caption = "Startverzögerung"
        Me.rowLowSpeedTremblingStartDelay.Location = New System.Drawing.Point(6, 140)
        Me.rowLowSpeedTremblingStartDelay.Name = "rowLowSpeedTremblingStartDelay"
        Me.rowLowSpeedTremblingStartDelay.ParamKey = "ff_LowSpeedTrembling_StartDelay"
        Me.rowLowSpeedTremblingStartDelay.Size = New System.Drawing.Size(688, 30)
        Me.rowLowSpeedTremblingStartDelay.TabIndex = 4
        '
        'tabAdvanced
        '
        Me.tabAdvanced.AutoScroll = True
        Me.tabAdvanced.Controls.Add(Me.grpSideForce)
        Me.tabAdvanced.Controls.Add(Me.grpFreeDrive)
        Me.tabAdvanced.Location = New System.Drawing.Point(4, 24)
        Me.tabAdvanced.Name = "tabAdvanced"
        Me.tabAdvanced.Size = New System.Drawing.Size(732, 532)
        Me.tabAdvanced.TabIndex = 3
        Me.tabAdvanced.Text = "Erweitert"
        Me.tabAdvanced.UseVisualStyleBackColor = True
        '
        'grpSideForce
        '
        Me.grpSideForce.Controls.Add(Me.rowSideForceEnabled)
        Me.grpSideForce.Controls.Add(Me.rowSideForceAngleFactor)
        Me.grpSideForce.Controls.Add(Me.rowSideForceSpeedFactor)
        Me.grpSideForce.Controls.Add(Me.rowSideForceGasFactor)
        Me.grpSideForce.Location = New System.Drawing.Point(8, 8)
        Me.grpSideForce.Name = "grpSideForce"
        Me.grpSideForce.Size = New System.Drawing.Size(700, 148)
        Me.grpSideForce.TabIndex = 0
        Me.grpSideForce.TabStop = False
        Me.grpSideForce.Text = "Seitenkraft"
        '
        'rowSideForceEnabled
        '
        Me.rowSideForceEnabled.Caption = "Rückstellkraft insgesamt"
        Me.rowSideForceEnabled.Location = New System.Drawing.Point(6, 20)
        Me.rowSideForceEnabled.Name = "rowSideForceEnabled"
        Me.rowSideForceEnabled.ParamKey = "ff_SideForce_enabled"
        Me.rowSideForceEnabled.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceEnabled.TabIndex = 0
        '
        'rowSideForceAngleFactor
        '
        Me.rowSideForceAngleFactor.Caption = "Winkel-Faktor"
        Me.rowSideForceAngleFactor.Location = New System.Drawing.Point(6, 50)
        Me.rowSideForceAngleFactor.Name = "rowSideForceAngleFactor"
        Me.rowSideForceAngleFactor.ParamKey = "ff_SideForce_AngleFactor"
        Me.rowSideForceAngleFactor.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceAngleFactor.TabIndex = 1
        '
        'rowSideForceSpeedFactor
        '
        Me.rowSideForceSpeedFactor.Caption = "Tempo-Faktor"
        Me.rowSideForceSpeedFactor.Location = New System.Drawing.Point(6, 80)
        Me.rowSideForceSpeedFactor.Name = "rowSideForceSpeedFactor"
        Me.rowSideForceSpeedFactor.ParamKey = "ff_SideForce_SpeedFactor"
        Me.rowSideForceSpeedFactor.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceSpeedFactor.TabIndex = 2
        '
        'rowSideForceGasFactor
        '
        Me.rowSideForceGasFactor.Caption = "Gas-Faktor"
        Me.rowSideForceGasFactor.Location = New System.Drawing.Point(6, 110)
        Me.rowSideForceGasFactor.Name = "rowSideForceGasFactor"
        Me.rowSideForceGasFactor.ParamKey = "ff_SideForce_GasFactor"
        Me.rowSideForceGasFactor.Size = New System.Drawing.Size(688, 30)
        Me.rowSideForceGasFactor.TabIndex = 3
        '
        'btnPresetLoad
        '
        Me.btnPresetLoad.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPresetLoad.Location = New System.Drawing.Point(12, 616)
        Me.btnPresetLoad.Name = "btnPresetLoad"
        Me.btnPresetLoad.Size = New System.Drawing.Size(120, 30)
        Me.btnPresetLoad.TabIndex = 6
        Me.btnPresetLoad.Text = "Preset laden..."
        Me.btnPresetLoad.UseVisualStyleBackColor = True
        '
        'btnPresetSave
        '
        Me.btnPresetSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnPresetSave.Location = New System.Drawing.Point(138, 616)
        Me.btnPresetSave.Name = "btnPresetSave"
        Me.btnPresetSave.Size = New System.Drawing.Size(130, 30)
        Me.btnPresetSave.TabIndex = 7
        Me.btnPresetSave.Text = "Preset speichern..."
        Me.btnPresetSave.UseVisualStyleBackColor = True
        '
        'btnOriginal
        '
        Me.btnOriginal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnOriginal.Location = New System.Drawing.Point(364, 616)
        Me.btnOriginal.Name = "btnOriginal"
        Me.btnOriginal.Size = New System.Drawing.Size(170, 30)
        Me.btnOriginal.TabIndex = 8
        Me.btnOriginal.Text = "Original wiederherstellen"
        Me.btnOriginal.UseVisualStyleBackColor = True
        '
        'btnUndo
        '
        Me.btnUndo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnUndo.Location = New System.Drawing.Point(540, 616)
        Me.btnUndo.Name = "btnUndo"
        Me.btnUndo.Size = New System.Drawing.Size(160, 30)
        Me.btnUndo.TabIndex = 9
        Me.btnUndo.Text = "Letzte Änderung zurück"
        Me.btnUndo.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReset.Location = New System.Drawing.Point(842, 616)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(120, 30)
        Me.btnReset.TabIndex = 10
        Me.btnReset.Text = "Alle verwerfen"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnApply
        '
        Me.btnApply.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnApply.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnApply.Location = New System.Drawing.Point(968, 616)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(136, 30)
        Me.btnApply.TabIndex = 11
        Me.btnApply.Text = "Anwenden"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'stsMain
        '
        Me.stsMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus, Me.lblVersion})
        Me.stsMain.Location = New System.Drawing.Point(0, 656)
        Me.stsMain.Name = "stsMain"
        Me.stsMain.Size = New System.Drawing.Size(1116, 24)
        Me.stsMain.TabIndex = 12
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(1101, 19)
        Me.lblStatus.Spring = True
        Me.lblStatus.Text = "Bereit"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dlgFolder
        '
        Me.dlgFolder.Description = "Spielordner von City Car Driving (oder ein Ordner mit Fahrzeugen)"
        Me.dlgFolder.ShowNewFolderButton = False
        '
        'dlgOpen
        '
        Me.dlgOpen.Filter = "Preset (*.json)|*.json"
        Me.dlgOpen.Title = "Preset laden"
        '
        'dlgSave
        '
        Me.dlgSave.DefaultExt = "json"
        Me.dlgSave.Filter = "Preset (*.json)|*.json"
        Me.dlgSave.Title = "Preset speichern"
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1116, 680)
        Me.Controls.Add(Me.lblCar)
        Me.Controls.Add(Me.cboCar)
        Me.Controls.Add(Me.cboLanguage)
        Me.Controls.Add(Me.txtFolder)
        Me.Controls.Add(Me.btnFolder)
        Me.Controls.Add(Me.lstProfiles)
        Me.Controls.Add(Me.lstCars)
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.btnPresetLoad)
        Me.Controls.Add(Me.btnPresetSave)
        Me.Controls.Add(Me.btnOriginal)
        Me.Controls.Add(Me.btnUndo)
        Me.Controls.Add(Me.btnPost)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnApply)
        Me.Controls.Add(Me.stsMain)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(1132, 480)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CCD-FFB-Tuner"
        Me.stsMain.ResumeLayout(False)
        Me.grpSideForce.ResumeLayout(False)
        Me.tabAdvanced.ResumeLayout(False)
        Me.grpLowSpeed.ResumeLayout(False)
        Me.grpGround.ResumeLayout(False)
        Me.grpEngine.ResumeLayout(False)
        Me.grpSuspension.ResumeLayout(False)
        Me.tabVibration.ResumeLayout(False)
        Me.grpCrashEnvelope.ResumeLayout(False)
        Me.grpCrash.ResumeLayout(False)
        Me.tabCrash.ResumeLayout(False)
        Me.grpResistance.ResumeLayout(False)
        Me.grpCentering.ResumeLayout(False)
        Me.tabSteering.ResumeLayout(False)
        Me.tabMain.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblCar As System.Windows.Forms.Label
    Friend WithEvents cboCar As System.Windows.Forms.ComboBox
    Friend WithEvents txtFolder As System.Windows.Forms.TextBox
    Friend WithEvents btnFolder As System.Windows.Forms.Button
    Friend WithEvents colCar As System.Windows.Forms.ColumnHeader
    Friend WithEvents colLimit As System.Windows.Forms.ColumnHeader
    Friend WithEvents colSpeed As System.Windows.Forms.ColumnHeader
    Friend WithEvents colResistance As System.Windows.Forms.ColumnHeader
    Friend WithEvents colCrash As System.Windows.Forms.ColumnHeader
    Friend WithEvents lstCars As System.Windows.Forms.ListView
    Friend WithEvents colProfile As System.Windows.Forms.ColumnHeader
    Friend WithEvents colProfileCar As System.Windows.Forms.ColumnHeader
    Friend WithEvents colProfileFfb As System.Windows.Forms.ColumnHeader
    Friend WithEvents lstProfiles As System.Windows.Forms.ListView
    Friend WithEvents dlgProfiles As System.Windows.Forms.OpenFileDialog
    Friend WithEvents grpFreeDrive As System.Windows.Forms.GroupBox
    Friend WithEvents cboLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents cboProfile As System.Windows.Forms.ComboBox
    Friend WithEvents lblFreeDrive As System.Windows.Forms.Label
    Friend WithEvents btnResetFree As System.Windows.Forms.Button
    Friend WithEvents btnPost As System.Windows.Forms.Button
    Friend WithEvents lblVersion As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tabMain As System.Windows.Forms.TabControl
    Friend WithEvents tabSteering As System.Windows.Forms.TabPage
    Friend WithEvents grpCentering As System.Windows.Forms.GroupBox
    Friend WithEvents rowSideForceSteeringFactorLimit As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceMaxSpeed As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceSteeringFactorDeadZone As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceTransformationDeadZone As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceTransformationCurvature As CcdFfbTuner.ParamRow
    Friend WithEvents grpResistance As System.Windows.Forms.GroupBox
    Friend WithEvents rowSteeringResistanceEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowSteeringResistanceAdd As CcdFfbTuner.ParamRow
    Friend WithEvents rowSteeringResistancePointResistance As CcdFfbTuner.ParamRow
    Friend WithEvents rowSteeringResistancePointSpeed As CcdFfbTuner.ParamRow
    Friend WithEvents rowSteeringResistanceMax As CcdFfbTuner.ParamRow
    Friend WithEvents tabCrash As System.Windows.Forms.TabPage
    Friend WithEvents grpCrash As System.Windows.Forms.GroupBox
    Friend WithEvents rowCrashEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashPeriodicType As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashPeriodicMagnitude As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashPeriodicPeriod As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashDuration As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashPeriodicOffset As CcdFfbTuner.ParamRow
    Friend WithEvents grpCrashEnvelope As System.Windows.Forms.GroupBox
    Friend WithEvents rowCrashEnvelopeAttackLevel As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashEnvelopeAttackTime As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashEnvelopeFadeLevel As CcdFfbTuner.ParamRow
    Friend WithEvents rowCrashEnvelopeFadeTime As CcdFfbTuner.ParamRow
    Friend WithEvents tabVibration As System.Windows.Forms.TabPage
    Friend WithEvents grpSuspension As System.Windows.Forms.GroupBox
    Friend WithEvents rowSuspensionTremblingEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowSuspensionTremblingMagnitudeFactor As CcdFfbTuner.ParamRow
    Friend WithEvents rowSuspensionTremblingDelta As CcdFfbTuner.ParamRow
    Friend WithEvents rowSuspensionTremblingDuration As CcdFfbTuner.ParamRow
    Friend WithEvents grpEngine As System.Windows.Forms.GroupBox
    Friend WithEvents rowStartEngineEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEnginePeriodicMagnitude As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEnginePeriodicPeriod As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEngineDuration As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEngineEnvelopeAttackLevel As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEngineEnvelopeAttackTime As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEngineEnvelopeFadeLevel As CcdFfbTuner.ParamRow
    Friend WithEvents rowStartEngineEnvelopeFadeTime As CcdFfbTuner.ParamRow
    Friend WithEvents grpGround As System.Windows.Forms.GroupBox
    Friend WithEvents rowGroundTremblingEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowGroundTremblingPeriodicMagnitude As CcdFfbTuner.ParamRow
    Friend WithEvents rowGroundTremblingPeriodicPeriod As CcdFfbTuner.ParamRow
    Friend WithEvents rowGroundTremblingPeriodicOffset As CcdFfbTuner.ParamRow
    Friend WithEvents rowGroundTremblingDuration As CcdFfbTuner.ParamRow
    Friend WithEvents grpLowSpeed As System.Windows.Forms.GroupBox
    Friend WithEvents rowLowSpeedTremblingEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowLowSpeedTremblingPeriodicMagnitude As CcdFfbTuner.ParamRow
    Friend WithEvents rowLowSpeedTremblingPeriodicPeriod As CcdFfbTuner.ParamRow
    Friend WithEvents rowLowSpeedTremblingEndOfLowSpeed As CcdFfbTuner.ParamRow
    Friend WithEvents rowLowSpeedTremblingStartDelay As CcdFfbTuner.ParamRow
    Friend WithEvents tabAdvanced As System.Windows.Forms.TabPage
    Friend WithEvents grpSideForce As System.Windows.Forms.GroupBox
    Friend WithEvents rowSideForceEnabled As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceAngleFactor As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceSpeedFactor As CcdFfbTuner.ParamRow
    Friend WithEvents rowSideForceGasFactor As CcdFfbTuner.ParamRow
    Friend WithEvents btnPresetLoad As System.Windows.Forms.Button
    Friend WithEvents btnPresetSave As System.Windows.Forms.Button
    Friend WithEvents btnOriginal As System.Windows.Forms.Button
    Friend WithEvents btnUndo As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents btnApply As System.Windows.Forms.Button
    Friend WithEvents stsMain As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents dlgFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents dlgOpen As System.Windows.Forms.OpenFileDialog
    Friend WithEvents dlgSave As System.Windows.Forms.SaveFileDialog
End Class