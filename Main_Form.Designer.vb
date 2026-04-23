<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Main_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main_Form))
        GroupBox7 = New GroupBox()
        cb_SoftStop = New CheckBox()
        cb_SMLC = New CheckBox()
        cb_XFault = New CheckBox()
        cb_Cmd = New CheckBox()
        cb_YFault = New CheckBox()
        GroupBox8 = New GroupBox()
        cb_Stow = New CheckBox()
        cb_Manual = New CheckBox()
        cb_Stop = New CheckBox()
        Label24 = New Label()
        cb_Demo = New CheckBox()
        cb_Track = New CheckBox()
        GroupBox1 = New GroupBox()
        cbSoftLoad = New CheckBox()
        cbSystemReady = New CheckBox()
        cb_YVel = New CheckBox()
        cb_Move = New CheckBox()
        cb_XVel = New CheckBox()
        UIUpdateTimer1Minute = New Timer(components)
        lstSatPassPred = New DoubleBufferedListView()
        ColumnHeader9 = New ColumnHeader()
        ColumnHeader10 = New ColumnHeader()
        ColumnHeader11 = New ColumnHeader()
        ColumnHeader12 = New ColumnHeader()
        ColumnHeader13 = New ColumnHeader()
        ColumnHeader14 = New ColumnHeader()
        ColumnHeader15 = New ColumnHeader()
        ColumnHeader16 = New ColumnHeader()
        lstSatCurrentUpcoming = New DoubleBufferedListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        ColumnHeader8 = New ColumnHeader()
        lstSatLibrary = New DoubleBufferedListView()
        ColumnHeader17 = New ColumnHeader()
        ColumnHeader18 = New ColumnHeader()
        ColumnHeader19 = New ColumnHeader()
        ColumnHeader20 = New ColumnHeader()
        ColumnHeader21 = New ColumnHeader()
        ColumnHeader22 = New ColumnHeader()
        ColumnHeader23 = New ColumnHeader()
        ColumnHeader24 = New ColumnHeader()
        UIUpdateTimer1Second = New Timer(components)
        tmrRun = New Timer(components)
        LblTCP_Sts = New Label()
        txtIpAddress = New TextBox()
        txtPort = New TextBox()
        BTN_Connect = New Button()
        gbConnect = New GroupBox()
        btnDisconnect = New Button()
        gbGPS = New GroupBox()
        GroupBox6 = New GroupBox()
        Label22 = New Label()
        tbSatAlt = New TextBox()
        tbSatLat = New TextBox()
        btnGeoPoint = New Button()
        Label28 = New Label()
        tbSatLon = New TextBox()
        Label21 = New Label()
        GroupBox5 = New GroupBox()
        Label36 = New Label()
        tbLocLat = New TextBox()
        tbLocLon = New TextBox()
        Label18 = New Label()
        btnGpsSend = New Button()
        Label10 = New Label()
        tbLocAlt = New TextBox()
        Label16 = New Label()
        GroupBox3 = New GroupBox()
        Label29 = New Label()
        tbPitch = New TextBox()
        tbYaw = New TextBox()
        btnSetIru = New Button()
        Label30 = New Label()
        Label31 = New Label()
        tbRoll = New TextBox()
        btnGpsClose = New Button()
        tbCommStatus = New Label()
        Label35 = New Label()
        btnComOpen = New Button()
        comboPorts = New ComboBox()
        GroupBox2 = New GroupBox()
        tbY_TrvlLim = New TextBox()
        Label102 = New Label()
        tbX_TrvlLim = New TextBox()
        Label103 = New Label()
        Label61 = New Label()
        Label68 = New Label()
        tbSatY_Vel = New TextBox()
        Label69 = New Label()
        Label63 = New Label()
        tbSatX_Vel = New TextBox()
        tbElOffRtn = New TextBox()
        tbAzOffRtn = New TextBox()
        Label64 = New Label()
        Label34 = New Label()
        txtAcuTime = New TextBox()
        tbY_Vel = New TextBox()
        Label19 = New Label()
        tbX_Vel = New TextBox()
        Label23 = New Label()
        tbTimeZone = New TextBox()
        Label17 = New Label()
        tbElCmd = New TextBox()
        Label5 = New Label()
        tbAzCmd = New TextBox()
        Label7 = New Label()
        lblGPS = New Label()
        lblSMLC = New Label()
        tbYawRtn = New TextBox()
        Label40 = New Label()
        Label49 = New Label()
        tbRollRtn = New TextBox()
        tbPitchRtn = New TextBox()
        Label50 = New Label()
        tbLonRtn = New TextBox()
        Label52 = New Label()
        Label53 = New Label()
        tbAltRtn = New TextBox()
        tbLatRtn = New TextBox()
        Label55 = New Label()
        tb_Y_CalcPos = New TextBox()
        Label51 = New Label()
        tb_X_CalcPos = New TextBox()
        Label54 = New Label()
        tb_X_Vel_Err = New TextBox()
        Label1 = New Label()
        tb_X_Pos_Err = New TextBox()
        Label2 = New Label()
        tb_Y_Vel_Err = New TextBox()
        Label3 = New Label()
        tb_Y_Pos_Err = New TextBox()
        Label4 = New Label()
        tb_XVel = New TextBox()
        Label33 = New Label()
        tb_XPos = New TextBox()
        Label37 = New Label()
        tb_YVel = New TextBox()
        Label38 = New Label()
        tb_YPos = New TextBox()
        Label39 = New Label()
        Label32 = New Label()
        tbCmd = New TextBox()
        tbCmdSts = New TextBox()
        Label14 = New Label()
        gbAntennaError = New GroupBox()
        TB2 = New TextBox()
        LB1 = New ListBox()
        btnErrorClose = New Button()
        lbAntMsg = New ListBox()
        tbDay = New TextBox()
        gbPointCmd = New GroupBox()
        btnSend_XY = New Button()
        btnCloseMe = New Button()
        tb_ElTrgt = New TextBox()
        tb_Y_Vel = New TextBox()
        Label13 = New Label()
        Label15 = New Label()
        tb_Y_Trgt = New TextBox()
        tb_AzTrgt = New TextBox()
        Label9 = New Label()
        Label12 = New Label()
        tb_X_Vel = New TextBox()
        Label8 = New Label()
        btnSend = New Button()
        tb_X_Trgt = New TextBox()
        Label11 = New Label()
        gbSats = New GroupBox()
        lblAutoTrack = New Label()
        lblInView = New Label()
        tbFileName = New TextBox()
        lblSatCnt = New Label()
        lblLastUpdate = New Label()
        btnOpenFile = New Button()
        btnUpcomming = New Button()
        btnLibrary = New Button()
        btnVisible = New Button()
        grpSatTelemetry = New GroupBox()
        grpSatInfo = New GroupBox()
        btnAutoTrck = New Button()
        btnStopTrackingSat = New Button()
        btnStartTrackingSat = New Button()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        lblSatName = New Label()
        lblSatID = New Label()
        dispAOSLOSTime = New Label()
        lblTopEpoc = New Label()
        lblSatDec = New Label()
        lblSatRange = New Label()
        lblSatVel = New Label()
        lblSatAOS = New Label()
        lblSatLOS = New Label()
        lblSatAZ = New Label()
        lblSatElev = New Label()
        lblSatAlt = New Label()
        lblSatRA = New Label()
        lstSatVisible = New DoubleBufferedListView()
        lstSatVisibleNames = New ColumnHeader()
        lstSatVisibleNORADID = New ColumnHeader()
        lstSatVisibleAOSLOSCountdown = New ColumnHeader()
        lstSatVisibleAOSTime = New ColumnHeader()
        lstSatVisibleLOSTime = New ColumnHeader()
        lstSatVisibleElevation = New ColumnHeader()
        lstSatVisibleMax = New ColumnHeader()
        lstSatVisibleMin = New ColumnHeader()
        btnPredict = New Button()
        gbImage = New GroupBox()
        GroupBox4 = New GroupBox()
        btnSunTrack = New Button()
        btnSmlc = New Button()
        btnGPS = New Button()
        btnLog = New Button()
        btnExit = New Button()
        btnMan = New Button()
        btnStop = New Button()
        btnTrack = New Button()
        btnRunTest = New Button()
        btnStow = New Button()
        stsStripLblLibrarySatCount = New ToolStripStatusLabel()
        stsStripLblLibraryLastUpdate = New ToolStripStatusLabel()
        lbAcuSats = New ListBox()
        btnDemoRun = New Button()
        Label25 = New Label()
        tb_X_Demo_Vel = New TextBox()
        Label20 = New Label()
        tb_Y_Demo_Vel = New TextBox()
        btnDemoExit = New Button()
        gbDemo = New GroupBox()
        tbDemoStopTime = New TextBox()
        tbDemoStartTime = New TextBox()
        Label84 = New Label()
        Label67 = New Label()
        tbDemoRound = New TextBox()
        Label48 = New Label()
        tbDemoStep = New TextBox()
        Label57 = New Label()
        btnDemoStop = New Button()
        gbLog = New GroupBox()
        tbLogSize = New TextBox()
        Label26 = New Label()
        btnViewLog = New Button()
        btnCloseLog = New Button()
        tbLogFile = New TextBox()
        Label27 = New Label()
        btnStartLog = New Button()
        picBox = New PictureBox()
        Button1 = New Button()
        gbSMLC = New GroupBox()
        Button2 = New Button()
        btnXY_Offsets = New Button()
        btnBBordnerOpen = New Button()
        btnTest = New Button()
        btnStep = New Button()
        btnInventory = New Button()
        btnSmlcSoftReset = New Button()
        btnAcu2SmlcCntrl = New Button()
        gbInventory = New GroupBox()
        Label56 = New Label()
        TextBox1 = New TextBox()
        GroupBox9 = New GroupBox()
        Label46 = New Label()
        tbSN = New TextBox()
        Label45 = New Label()
        tbVer = New TextBox()
        Label44 = New Label()
        tbYear = New TextBox()
        Label43 = New Label()
        tbMonth = New TextBox()
        Label42 = New Label()
        Label41 = New Label()
        btnReadInv = New Button()
        tbInvRead = New TextBox()
        btnExitInv = New Button()
        btnWriteInv = New Button()
        gbAZEL_Offsets_Set = New GroupBox()
        Label47 = New Label()
        tbSNR = New TextBox()
        btnElOff2Zero = New Button()
        btnAzOff2Zero = New Button()
        btnCW = New Button()
        btnCCW = New Button()
        btnDN = New Button()
        btnUP = New Button()
        Label58 = New Label()
        tbAzOff = New TextBox()
        Label59 = New Label()
        btnCloseStep = New Button()
        tbElOff = New TextBox()
        Label60 = New Label()
        tbAzStep = New TextBox()
        tbElStep = New TextBox()
        Label62 = New Label()
        gbXY_Offsets = New GroupBox()
        btnY_Pos = New Button()
        btnY_Neg = New Button()
        btnX_Pos = New Button()
        btnX_Neg = New Button()
        Label70 = New Label()
        tbX_Offset = New TextBox()
        Label71 = New Label()
        btnXY_Offsets_Exit = New Button()
        tbY_Offset = New TextBox()
        Label72 = New Label()
        tbX_Step = New TextBox()
        tbY_Step = New TextBox()
        Label73 = New Label()
        gbBBordner = New GroupBox()
        btnBbSave = New Button()
        btnBbRqst = New Button()
        Label82 = New Label()
        Label83 = New Label()
        Label80 = New Label()
        Label81 = New Label()
        Label79 = New Label()
        Label78 = New Label()
        tbElB2_Old = New TextBox()
        tbAzB2_Old = New TextBox()
        tbElB_Old = New TextBox()
        tbAzB_Old = New TextBox()
        tbElA_Old = New TextBox()
        tbAzA_Old = New TextBox()
        btnBB_Send = New Button()
        btnBB_Close = New Button()
        tbElA = New TextBox()
        tbElB2 = New TextBox()
        Label65 = New Label()
        Label66 = New Label()
        tbElB = New TextBox()
        tbAzA = New TextBox()
        Label74 = New Label()
        Label75 = New Label()
        tbAzB2 = New TextBox()
        Label76 = New Label()
        tbAzB = New TextBox()
        Label77 = New Label()
        gbRate = New GroupBox()
        tbRateOld = New TextBox()
        Label6 = New Label()
        btnSendRate = New Button()
        btnCloseRate = New Button()
        tbRateNew = New TextBox()
        Label86 = New Label()
        gbTest = New GroupBox()
        btnWatchDog = New Button()
        tbElP = New TextBox()
        Label100 = New Label()
        tbAzP = New TextBox()
        Label101 = New Label()
        Label99 = New Label()
        tbMS = New TextBox()
        Label97 = New Label()
        tbM = New TextBox()
        tbS = New TextBox()
        Label98 = New Label()
        Label95 = New Label()
        tbY = New TextBox()
        tbH = New TextBox()
        Label96 = New Label()
        tbYA = New TextBox()
        Label93 = New Label()
        tbXA = New TextBox()
        Label94 = New Label()
        cbMode = New ComboBox()
        Label92 = New Label()
        Label85 = New Label()
        btnTestSend = New Button()
        btnTestClose = New Button()
        tbMon = New TextBox()
        tbYV = New TextBox()
        Label87 = New Label()
        tbYP = New TextBox()
        tbD = New TextBox()
        Label88 = New Label()
        Label89 = New Label()
        tbXV = New TextBox()
        Label90 = New Label()
        tbXP = New TextBox()
        Label91 = New Label()
        GroupBox7.SuspendLayout()
        GroupBox8.SuspendLayout()
        GroupBox1.SuspendLayout()
        gbConnect.SuspendLayout()
        gbGPS.SuspendLayout()
        GroupBox6.SuspendLayout()
        GroupBox5.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
        gbAntennaError.SuspendLayout()
        gbPointCmd.SuspendLayout()
        gbSats.SuspendLayout()
        grpSatTelemetry.SuspendLayout()
        grpSatInfo.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        GroupBox4.SuspendLayout()
        gbDemo.SuspendLayout()
        gbLog.SuspendLayout()
        CType(picBox, ComponentModel.ISupportInitialize).BeginInit()
        gbSMLC.SuspendLayout()
        gbInventory.SuspendLayout()
        GroupBox9.SuspendLayout()
        gbAZEL_Offsets_Set.SuspendLayout()
        gbXY_Offsets.SuspendLayout()
        gbBBordner.SuspendLayout()
        gbRate.SuspendLayout()
        gbTest.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox7
        ' 
        GroupBox7.BackColor = SystemColors.ActiveCaptionText
        GroupBox7.Controls.Add(cb_SoftStop)
        GroupBox7.Controls.Add(cb_SMLC)
        GroupBox7.Controls.Add(cb_XFault)
        GroupBox7.Controls.Add(cb_Cmd)
        GroupBox7.Controls.Add(cb_YFault)
        GroupBox7.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        GroupBox7.ForeColor = SystemColors.ButtonHighlight
        GroupBox7.Location = New Point(320, 197)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Size = New Size(143, 163)
        GroupBox7.TabIndex = 59
        GroupBox7.TabStop = False
        GroupBox7.Text = "Errors"
        ' 
        ' cb_SoftStop
        ' 
        cb_SoftStop.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_SoftStop.CheckAlign = ContentAlignment.MiddleRight
        cb_SoftStop.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_SoftStop.ForeColor = SystemColors.HighlightText
        cb_SoftStop.Location = New Point(14, 132)
        cb_SoftStop.Name = "cb_SoftStop"
        cb_SoftStop.Size = New Size(117, 22)
        cb_SoftStop.TabIndex = 41
        cb_SoftStop.Text = "Soft Stop"
        cb_SoftStop.TextAlign = ContentAlignment.MiddleCenter
        cb_SoftStop.UseVisualStyleBackColor = False
        ' 
        ' cb_SMLC
        ' 
        cb_SMLC.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_SMLC.CheckAlign = ContentAlignment.MiddleRight
        cb_SMLC.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_SMLC.ForeColor = SystemColors.HighlightText
        cb_SMLC.Location = New Point(14, 22)
        cb_SMLC.Name = "cb_SMLC"
        cb_SMLC.Size = New Size(117, 22)
        cb_SMLC.TabIndex = 40
        cb_SMLC.Text = "ANT Err"
        cb_SMLC.TextAlign = ContentAlignment.MiddleCenter
        cb_SMLC.UseVisualStyleBackColor = False
        ' 
        ' cb_XFault
        ' 
        cb_XFault.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_XFault.CheckAlign = ContentAlignment.MiddleRight
        cb_XFault.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_XFault.ForeColor = SystemColors.HighlightText
        cb_XFault.Location = New Point(14, 76)
        cb_XFault.Name = "cb_XFault"
        cb_XFault.Size = New Size(117, 22)
        cb_XFault.TabIndex = 30
        cb_XFault.Text = "X Axis Fault"
        cb_XFault.TextAlign = ContentAlignment.MiddleCenter
        cb_XFault.UseVisualStyleBackColor = False
        ' 
        ' cb_Cmd
        ' 
        cb_Cmd.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Cmd.CheckAlign = ContentAlignment.MiddleRight
        cb_Cmd.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Cmd.ForeColor = SystemColors.HighlightText
        cb_Cmd.Location = New Point(14, 49)
        cb_Cmd.Name = "cb_Cmd"
        cb_Cmd.Size = New Size(117, 22)
        cb_Cmd.TabIndex = 33
        cb_Cmd.Text = "Cmd Err"
        cb_Cmd.TextAlign = ContentAlignment.MiddleCenter
        cb_Cmd.UseVisualStyleBackColor = False
        ' 
        ' cb_YFault
        ' 
        cb_YFault.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_YFault.CheckAlign = ContentAlignment.MiddleRight
        cb_YFault.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_YFault.ForeColor = SystemColors.HighlightText
        cb_YFault.Location = New Point(14, 104)
        cb_YFault.Name = "cb_YFault"
        cb_YFault.Size = New Size(117, 22)
        cb_YFault.TabIndex = 36
        cb_YFault.Text = "Y Axis Fault"
        cb_YFault.TextAlign = ContentAlignment.MiddleCenter
        cb_YFault.UseVisualStyleBackColor = False
        ' 
        ' GroupBox8
        ' 
        GroupBox8.BackColor = SystemColors.ActiveCaptionText
        GroupBox8.Controls.Add(cb_Stow)
        GroupBox8.Controls.Add(cb_Manual)
        GroupBox8.Controls.Add(cb_Stop)
        GroupBox8.Controls.Add(Label24)
        GroupBox8.Controls.Add(cb_Demo)
        GroupBox8.Controls.Add(cb_Track)
        GroupBox8.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        GroupBox8.ForeColor = SystemColors.ButtonHighlight
        GroupBox8.Location = New Point(164, 197)
        GroupBox8.Name = "GroupBox8"
        GroupBox8.Size = New Size(150, 163)
        GroupBox8.TabIndex = 59
        GroupBox8.TabStop = False
        GroupBox8.Text = "Active Mode"
        ' 
        ' cb_Stow
        ' 
        cb_Stow.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Stow.CheckAlign = ContentAlignment.MiddleRight
        cb_Stow.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Stow.ForeColor = SystemColors.HighlightText
        cb_Stow.Location = New Point(19, 132)
        cb_Stow.Name = "cb_Stow"
        cb_Stow.Size = New Size(115, 22)
        cb_Stow.TabIndex = 44
        cb_Stow.Text = "Stow"
        cb_Stow.TextAlign = ContentAlignment.MiddleCenter
        cb_Stow.UseVisualStyleBackColor = False
        ' 
        ' cb_Manual
        ' 
        cb_Manual.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Manual.CheckAlign = ContentAlignment.MiddleRight
        cb_Manual.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Manual.ForeColor = SystemColors.HighlightText
        cb_Manual.Location = New Point(18, 20)
        cb_Manual.Name = "cb_Manual"
        cb_Manual.Size = New Size(116, 22)
        cb_Manual.TabIndex = 34
        cb_Manual.Text = "Man Point"
        cb_Manual.TextAlign = ContentAlignment.MiddleCenter
        cb_Manual.UseVisualStyleBackColor = False
        ' 
        ' cb_Stop
        ' 
        cb_Stop.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Stop.CheckAlign = ContentAlignment.MiddleRight
        cb_Stop.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Stop.ForeColor = SystemColors.HighlightText
        cb_Stop.Location = New Point(18, 75)
        cb_Stop.Name = "cb_Stop"
        cb_Stop.Size = New Size(115, 22)
        cb_Stop.TabIndex = 41
        cb_Stop.Text = "Standby"
        cb_Stop.TextAlign = ContentAlignment.MiddleCenter
        cb_Stop.UseVisualStyleBackColor = False
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(-135, 126)
        Label24.Name = "Label24"
        Label24.Size = New Size(78, 16)
        Label24.TabIndex = 89
        Label24.Text = "X CmdPos"
        ' 
        ' cb_Demo
        ' 
        cb_Demo.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Demo.CheckAlign = ContentAlignment.MiddleRight
        cb_Demo.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Demo.ForeColor = SystemColors.HighlightText
        cb_Demo.Location = New Point(18, 103)
        cb_Demo.Name = "cb_Demo"
        cb_Demo.Size = New Size(115, 22)
        cb_Demo.TabIndex = 43
        cb_Demo.Text = "Demo"
        cb_Demo.TextAlign = ContentAlignment.MiddleCenter
        cb_Demo.UseVisualStyleBackColor = False
        ' 
        ' cb_Track
        ' 
        cb_Track.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Track.CheckAlign = ContentAlignment.MiddleRight
        cb_Track.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Track.ForeColor = SystemColors.HighlightText
        cb_Track.Location = New Point(18, 48)
        cb_Track.Name = "cb_Track"
        cb_Track.Size = New Size(115, 22)
        cb_Track.TabIndex = 42
        cb_Track.Text = "Tracking"
        cb_Track.TextAlign = ContentAlignment.MiddleCenter
        cb_Track.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveCaptionText
        GroupBox1.Controls.Add(cbSoftLoad)
        GroupBox1.Controls.Add(cbSystemReady)
        GroupBox1.Controls.Add(cb_YVel)
        GroupBox1.Controls.Add(cb_Move)
        GroupBox1.Controls.Add(cb_XVel)
        GroupBox1.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        GroupBox1.ForeColor = SystemColors.ButtonHighlight
        GroupBox1.Location = New Point(8, 197)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(150, 163)
        GroupBox1.TabIndex = 58
        GroupBox1.TabStop = False
        GroupBox1.Text = "System Status"
        ' 
        ' cbSoftLoad
        ' 
        cbSoftLoad.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cbSoftLoad.CheckAlign = ContentAlignment.MiddleRight
        cbSoftLoad.Font = New Font("Microsoft Sans Serif", 11.25F)
        cbSoftLoad.ForeColor = SystemColors.ButtonHighlight
        cbSoftLoad.Location = New Point(12, 132)
        cbSoftLoad.Name = "cbSoftLoad"
        cbSoftLoad.Size = New Size(124, 22)
        cbSoftLoad.TabIndex = 36
        cbSoftLoad.Text = "Loading"
        cbSoftLoad.TextAlign = ContentAlignment.MiddleCenter
        cbSoftLoad.UseVisualStyleBackColor = False
        ' 
        ' cbSystemReady
        ' 
        cbSystemReady.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cbSystemReady.CheckAlign = ContentAlignment.MiddleRight
        cbSystemReady.Font = New Font("Microsoft Sans Serif", 11.25F)
        cbSystemReady.ForeColor = SystemColors.ButtonHighlight
        cbSystemReady.Location = New Point(12, 22)
        cbSystemReady.Name = "cbSystemReady"
        cbSystemReady.Size = New Size(124, 22)
        cbSystemReady.TabIndex = 29
        cbSystemReady.Text = "Ready"
        cbSystemReady.TextAlign = ContentAlignment.MiddleCenter
        cbSystemReady.UseVisualStyleBackColor = False
        ' 
        ' cb_YVel
        ' 
        cb_YVel.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_YVel.CheckAlign = ContentAlignment.MiddleRight
        cb_YVel.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_YVel.ForeColor = SystemColors.ButtonHighlight
        cb_YVel.Location = New Point(12, 104)
        cb_YVel.Name = "cb_YVel"
        cb_YVel.Size = New Size(124, 22)
        cb_YVel.TabIndex = 31
        cb_YVel.Text = "Y Moving"
        cb_YVel.TextAlign = ContentAlignment.MiddleCenter
        cb_YVel.UseVisualStyleBackColor = False
        ' 
        ' cb_Move
        ' 
        cb_Move.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_Move.CheckAlign = ContentAlignment.MiddleRight
        cb_Move.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_Move.ForeColor = SystemColors.ButtonHighlight
        cb_Move.Location = New Point(12, 49)
        cb_Move.Name = "cb_Move"
        cb_Move.Size = New Size(124, 22)
        cb_Move.TabIndex = 32
        cb_Move.Text = "Stopped"
        cb_Move.TextAlign = ContentAlignment.MiddleCenter
        cb_Move.UseVisualStyleBackColor = False
        ' 
        ' cb_XVel
        ' 
        cb_XVel.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        cb_XVel.CheckAlign = ContentAlignment.MiddleRight
        cb_XVel.Font = New Font("Microsoft Sans Serif", 11.25F)
        cb_XVel.ForeColor = SystemColors.ButtonHighlight
        cb_XVel.Location = New Point(12, 76)
        cb_XVel.Name = "cb_XVel"
        cb_XVel.Size = New Size(124, 22)
        cb_XVel.TabIndex = 35
        cb_XVel.Text = "X Moving"
        cb_XVel.TextAlign = ContentAlignment.MiddleCenter
        cb_XVel.UseVisualStyleBackColor = False
        ' 
        ' UIUpdateTimer1Minute
        ' 
        UIUpdateTimer1Minute.Interval = 1000
        ' 
        ' lstSatPassPred
        ' 
        lstSatPassPred.BackColor = SystemColors.Desktop
        lstSatPassPred.Columns.AddRange(New ColumnHeader() {ColumnHeader9, ColumnHeader10, ColumnHeader11, ColumnHeader12, ColumnHeader13, ColumnHeader14, ColumnHeader15, ColumnHeader16})
        lstSatPassPred.Font = New Font("Arial", 6.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstSatPassPred.FullRowSelect = True
        lstSatPassPred.Location = New Point(5000, 21)
        lstSatPassPred.Margin = New Padding(2, 3, 2, 3)
        lstSatPassPred.MultiSelect = False
        lstSatPassPred.Name = "lstSatPassPred"
        lstSatPassPred.Size = New Size(651, 240)
        lstSatPassPred.TabIndex = 3
        lstSatPassPred.UseCompatibleStateImageBehavior = False
        lstSatPassPred.View = View.Details
        lstSatPassPred.Visible = False
        ' 
        ' ColumnHeader9
        ' 
        ColumnHeader9.Text = "Name"
        ' 
        ' ColumnHeader10
        ' 
        ColumnHeader10.Text = "NORAD ID"
        ' 
        ' ColumnHeader11
        ' 
        ColumnHeader11.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader12
        ' 
        ColumnHeader12.Text = "AOS Time :"
        ColumnHeader12.Width = 76
        ' 
        ' ColumnHeader13
        ' 
        ColumnHeader13.Text = "LOS Time : "
        ColumnHeader13.Width = 76
        ' 
        ' ColumnHeader14
        ' 
        ColumnHeader14.Text = "Elevation"
        ColumnHeader14.Width = 59
        ' 
        ' ColumnHeader15
        ' 
        ColumnHeader15.Text = "Max"
        ColumnHeader15.Width = 33
        ' 
        ' ColumnHeader16
        ' 
        ColumnHeader16.Text = "Min"
        ColumnHeader16.Width = 32
        ' 
        ' lstSatCurrentUpcoming
        ' 
        lstSatCurrentUpcoming.BackColor = SystemColors.Desktop
        lstSatCurrentUpcoming.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5, ColumnHeader6, ColumnHeader7, ColumnHeader8})
        lstSatCurrentUpcoming.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstSatCurrentUpcoming.ForeColor = SystemColors.HighlightText
        lstSatCurrentUpcoming.FullRowSelect = True
        lstSatCurrentUpcoming.Location = New Point(476, 12)
        lstSatCurrentUpcoming.Margin = New Padding(2, 3, 2, 3)
        lstSatCurrentUpcoming.MultiSelect = False
        lstSatCurrentUpcoming.Name = "lstSatCurrentUpcoming"
        lstSatCurrentUpcoming.Size = New Size(868, 275)
        lstSatCurrentUpcoming.TabIndex = 3
        lstSatCurrentUpcoming.UseCompatibleStateImageBehavior = False
        lstSatCurrentUpcoming.View = View.Details
        lstSatCurrentUpcoming.Visible = False
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "Name"
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "NORAD ID"
        ColumnHeader2.Width = 50
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "AOS Time :"
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "LOS Time : "
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "Elevation"
        ColumnHeader6.Width = 40
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "Max"
        ColumnHeader7.Width = 40
        ' 
        ' ColumnHeader8
        ' 
        ColumnHeader8.Text = "Min"
        ColumnHeader8.Width = 40
        ' 
        ' lstSatLibrary
        ' 
        lstSatLibrary.AutoArrange = False
        lstSatLibrary.BackColor = SystemColors.Desktop
        lstSatLibrary.Columns.AddRange(New ColumnHeader() {ColumnHeader17, ColumnHeader18, ColumnHeader19, ColumnHeader20, ColumnHeader21, ColumnHeader22, ColumnHeader23, ColumnHeader24})
        lstSatLibrary.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstSatLibrary.ForeColor = SystemColors.HighlightText
        lstSatLibrary.FullRowSelect = True
        lstSatLibrary.LabelEdit = True
        lstSatLibrary.Location = New Point(478, 12)
        lstSatLibrary.Margin = New Padding(2, 3, 2, 3)
        lstSatLibrary.MultiSelect = False
        lstSatLibrary.Name = "lstSatLibrary"
        lstSatLibrary.Size = New Size(866, 275)
        lstSatLibrary.TabIndex = 3
        lstSatLibrary.UseCompatibleStateImageBehavior = False
        lstSatLibrary.View = View.Details
        ' 
        ' ColumnHeader17
        ' 
        ColumnHeader17.Text = "Name"
        ColumnHeader17.Width = 70
        ' 
        ' ColumnHeader18
        ' 
        ColumnHeader18.Text = "NORAD ID"
        ' 
        ' ColumnHeader19
        ' 
        ColumnHeader19.Text = "AOS/LOS Countdown"
        ' 
        ' ColumnHeader20
        ' 
        ColumnHeader20.Text = "AOS Time :"
        ColumnHeader20.Width = 70
        ' 
        ' ColumnHeader21
        ' 
        ColumnHeader21.Text = "LOS Time : "
        ColumnHeader21.Width = 70
        ' 
        ' ColumnHeader22
        ' 
        ColumnHeader22.Text = "Elevation"
        ColumnHeader22.Width = 40
        ' 
        ' ColumnHeader23
        ' 
        ColumnHeader23.Text = "Max"
        ColumnHeader23.Width = 40
        ' 
        ' ColumnHeader24
        ' 
        ColumnHeader24.Text = "Min"
        ColumnHeader24.Width = 40
        ' 
        ' UIUpdateTimer1Second
        ' 
        ' 
        ' tmrRun
        ' 
        tmrRun.Enabled = True
        tmrRun.Interval = 500
        ' 
        ' LblTCP_Sts
        ' 
        LblTCP_Sts.BackColor = SystemColors.Desktop
        LblTCP_Sts.ForeColor = SystemColors.HighlightText
        LblTCP_Sts.Location = New Point(242, 18)
        LblTCP_Sts.Name = "LblTCP_Sts"
        LblTCP_Sts.Size = New Size(219, 28)
        LblTCP_Sts.TabIndex = 27
        LblTCP_Sts.Text = "NOT CONNECTED"
        LblTCP_Sts.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtIpAddress
        ' 
        txtIpAddress.BackColor = SystemColors.Desktop
        txtIpAddress.ForeColor = SystemColors.HighlightText
        txtIpAddress.Location = New Point(16, 21)
        txtIpAddress.Name = "txtIpAddress"
        txtIpAddress.Size = New Size(122, 25)
        txtIpAddress.TabIndex = 25
        txtIpAddress.Text = "192.168.0.11"
        txtIpAddress.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtPort
        ' 
        txtPort.BackColor = SystemColors.Desktop
        txtPort.ForeColor = SystemColors.HighlightText
        txtPort.Location = New Point(151, 21)
        txtPort.Name = "txtPort"
        txtPort.Size = New Size(72, 25)
        txtPort.TabIndex = 26
        txtPort.Text = "54321"
        txtPort.TextAlign = HorizontalAlignment.Center
        ' 
        ' BTN_Connect
        ' 
        BTN_Connect.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        BTN_Connect.FlatStyle = FlatStyle.Flat
        BTN_Connect.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        BTN_Connect.ForeColor = SystemColors.HighlightText
        BTN_Connect.Location = New Point(242, 53)
        BTN_Connect.Name = "BTN_Connect"
        BTN_Connect.Size = New Size(213, 31)
        BTN_Connect.TabIndex = 14
        BTN_Connect.Text = "CONNECT"
        BTN_Connect.UseVisualStyleBackColor = False
        ' 
        ' gbConnect
        ' 
        gbConnect.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbConnect.Controls.Add(btnDisconnect)
        gbConnect.Controls.Add(LblTCP_Sts)
        gbConnect.Controls.Add(txtIpAddress)
        gbConnect.Controls.Add(txtPort)
        gbConnect.Controls.Add(BTN_Connect)
        gbConnect.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbConnect.ForeColor = SystemColors.HighlightText
        gbConnect.Location = New Point(1, 784)
        gbConnect.Name = "gbConnect"
        gbConnect.Size = New Size(467, 95)
        gbConnect.TabIndex = 31
        gbConnect.TabStop = False
        gbConnect.Text = "ACU CONNECTION"
        ' 
        ' btnDisconnect
        ' 
        btnDisconnect.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnDisconnect.Enabled = False
        btnDisconnect.FlatStyle = FlatStyle.Flat
        btnDisconnect.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnDisconnect.ForeColor = SystemColors.HighlightText
        btnDisconnect.Location = New Point(17, 53)
        btnDisconnect.Name = "btnDisconnect"
        btnDisconnect.Size = New Size(206, 31)
        btnDisconnect.TabIndex = 29
        btnDisconnect.Text = "DISCONNECT"
        btnDisconnect.UseVisualStyleBackColor = False
        ' 
        ' gbGPS
        ' 
        gbGPS.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbGPS.Controls.Add(GroupBox6)
        gbGPS.Controls.Add(GroupBox5)
        gbGPS.Controls.Add(GroupBox3)
        gbGPS.Controls.Add(btnGpsClose)
        gbGPS.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbGPS.ForeColor = SystemColors.HighlightText
        gbGPS.Location = New Point(477, 678)
        gbGPS.Name = "gbGPS"
        gbGPS.Size = New Size(552, 208)
        gbGPS.TabIndex = 90
        gbGPS.TabStop = False
        gbGPS.Text = "LOC/SAT/IRU OFFSETS"
        gbGPS.Visible = False
        ' 
        ' GroupBox6
        ' 
        GroupBox6.Controls.Add(Label22)
        GroupBox6.Controls.Add(tbSatAlt)
        GroupBox6.Controls.Add(tbSatLat)
        GroupBox6.Controls.Add(btnGeoPoint)
        GroupBox6.Controls.Add(Label28)
        GroupBox6.Controls.Add(tbSatLon)
        GroupBox6.Controls.Add(Label21)
        GroupBox6.ForeColor = SystemColors.HighlightText
        GroupBox6.Location = New Point(204, 17)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Size = New Size(187, 146)
        GroupBox6.TabIndex = 99
        GroupBox6.TabStop = False
        GroupBox6.Text = "GEO SATELLITE"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(22, 19)
        Label22.Name = "Label22"
        Label22.Size = New Size(58, 19)
        Label22.TabIndex = 10
        Label22.Text = "SatLat"
        ' 
        ' tbSatAlt
        ' 
        tbSatAlt.BackColor = SystemColors.Desktop
        tbSatAlt.BorderStyle = BorderStyle.None
        tbSatAlt.ForeColor = SystemColors.HighlightText
        tbSatAlt.Location = New Point(99, 73)
        tbSatAlt.Name = "tbSatAlt"
        tbSatAlt.Size = New Size(70, 19)
        tbSatAlt.TabIndex = 13
        tbSatAlt.Text = "35786"
        tbSatAlt.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbSatLat
        ' 
        tbSatLat.BackColor = SystemColors.Desktop
        tbSatLat.BorderStyle = BorderStyle.None
        tbSatLat.ForeColor = SystemColors.HighlightText
        tbSatLat.Location = New Point(99, 19)
        tbSatLat.Name = "tbSatLat"
        tbSatLat.Size = New Size(70, 19)
        tbSatLat.TabIndex = 11
        tbSatLat.Text = "0.0"
        tbSatLat.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnGeoPoint
        ' 
        btnGeoPoint.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnGeoPoint.FlatStyle = FlatStyle.Flat
        btnGeoPoint.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnGeoPoint.ForeColor = SystemColors.HighlightText
        btnGeoPoint.Location = New Point(38, 108)
        btnGeoPoint.Name = "btnGeoPoint"
        btnGeoPoint.Size = New Size(113, 27)
        btnGeoPoint.TabIndex = 91
        btnGeoPoint.Text = "POINT"
        btnGeoPoint.UseVisualStyleBackColor = False
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Location = New Point(6, 73)
        Label28.Name = "Label28"
        Label28.Size = New Size(87, 19)
        Label28.TabIndex = 12
        Label28.Text = "SatAlt(km)"
        ' 
        ' tbSatLon
        ' 
        tbSatLon.BackColor = SystemColors.Desktop
        tbSatLon.BorderStyle = BorderStyle.None
        tbSatLon.ForeColor = SystemColors.HighlightText
        tbSatLon.Location = New Point(100, 45)
        tbSatLon.Name = "tbSatLon"
        tbSatLon.Size = New Size(70, 19)
        tbSatLon.TabIndex = 9
        tbSatLon.Text = "-119.0"
        tbSatLon.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(21, 45)
        Label21.Name = "Label21"
        Label21.Size = New Size(64, 19)
        Label21.TabIndex = 8
        Label21.Text = "SatLon"
        ' 
        ' GroupBox5
        ' 
        GroupBox5.Controls.Add(Label36)
        GroupBox5.Controls.Add(tbLocLat)
        GroupBox5.Controls.Add(tbLocLon)
        GroupBox5.Controls.Add(Label18)
        GroupBox5.Controls.Add(btnGpsSend)
        GroupBox5.Controls.Add(Label10)
        GroupBox5.Controls.Add(tbLocAlt)
        GroupBox5.Controls.Add(Label16)
        GroupBox5.ForeColor = SystemColors.HighlightText
        GroupBox5.Location = New Point(18, 17)
        GroupBox5.Name = "GroupBox5"
        GroupBox5.Size = New Size(175, 146)
        GroupBox5.TabIndex = 99
        GroupBox5.TabStop = False
        GroupBox5.Text = "GPS"
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Location = New Point(22, 19)
        Label36.Name = "Label36"
        Label36.Size = New Size(62, 19)
        Label36.TabIndex = 90
        Label36.Text = "LocLat"
        ' 
        ' tbLocLat
        ' 
        tbLocLat.BackColor = SystemColors.Desktop
        tbLocLat.BorderStyle = BorderStyle.None
        tbLocLat.ForeColor = SystemColors.HighlightText
        tbLocLat.Location = New Point(96, 19)
        tbLocLat.Name = "tbLocLat"
        tbLocLat.Size = New Size(78, 19)
        tbLocLat.TabIndex = 4
        tbLocLat.Text = "34.28"
        tbLocLat.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbLocLon
        ' 
        tbLocLon.BackColor = SystemColors.Desktop
        tbLocLon.BorderStyle = BorderStyle.None
        tbLocLon.ForeColor = SystemColors.HighlightText
        tbLocLon.Location = New Point(96, 45)
        tbLocLon.Name = "tbLocLon"
        tbLocLon.Size = New Size(78, 19)
        tbLocLon.TabIndex = 2
        tbLocLon.Text = "-118.497"
        tbLocLon.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(6, 73)
        Label18.Name = "Label18"
        Label18.Size = New Size(91, 19)
        Label18.TabIndex = 6
        Label18.Text = "LocAlt(km)"
        ' 
        ' btnGpsSend
        ' 
        btnGpsSend.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnGpsSend.FlatStyle = FlatStyle.Flat
        btnGpsSend.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnGpsSend.ForeColor = SystemColors.HighlightText
        btnGpsSend.Location = New Point(29, 108)
        btnGpsSend.Name = "btnGpsSend"
        btnGpsSend.Size = New Size(113, 27)
        btnGpsSend.TabIndex = 89
        btnGpsSend.Text = "SEND GPS"
        btnGpsSend.UseVisualStyleBackColor = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(23, 45)
        Label10.Name = "Label10"
        Label10.Size = New Size(68, 19)
        Label10.TabIndex = 1
        Label10.Text = "LocLon"
        ' 
        ' tbLocAlt
        ' 
        tbLocAlt.BackColor = SystemColors.Desktop
        tbLocAlt.BorderStyle = BorderStyle.None
        tbLocAlt.ForeColor = SystemColors.HighlightText
        tbLocAlt.Location = New Point(96, 73)
        tbLocAlt.Name = "tbLocAlt"
        tbLocAlt.Size = New Size(78, 19)
        tbLocAlt.TabIndex = 7
        tbLocAlt.Text = "0.220"
        tbLocAlt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(29, 45)
        Label16.Name = "Label16"
        Label16.Size = New Size(62, 19)
        Label16.TabIndex = 3
        Label16.Text = "LocLat"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label29)
        GroupBox3.Controls.Add(tbPitch)
        GroupBox3.Controls.Add(tbYaw)
        GroupBox3.Controls.Add(btnSetIru)
        GroupBox3.Controls.Add(Label30)
        GroupBox3.Controls.Add(Label31)
        GroupBox3.Controls.Add(tbRoll)
        GroupBox3.ForeColor = SystemColors.HighlightText
        GroupBox3.Location = New Point(402, 17)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(138, 146)
        GroupBox3.TabIndex = 98
        GroupBox3.TabStop = False
        GroupBox3.Text = "IRU"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Location = New Point(15, 19)
        Label29.Name = "Label29"
        Label29.Size = New Size(40, 19)
        Label29.TabIndex = 14
        Label29.Text = "Yaw"
        ' 
        ' tbPitch
        ' 
        tbPitch.BackColor = SystemColors.Desktop
        tbPitch.BorderStyle = BorderStyle.None
        tbPitch.ForeColor = SystemColors.HighlightText
        tbPitch.Location = New Point(64, 45)
        tbPitch.Name = "tbPitch"
        tbPitch.Size = New Size(66, 19)
        tbPitch.TabIndex = 17
        tbPitch.Text = "0.0"
        tbPitch.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbYaw
        ' 
        tbYaw.BackColor = SystemColors.Desktop
        tbYaw.BorderStyle = BorderStyle.None
        tbYaw.ForeColor = SystemColors.HighlightText
        tbYaw.Location = New Point(63, 19)
        tbYaw.Name = "tbYaw"
        tbYaw.Size = New Size(67, 19)
        tbYaw.TabIndex = 15
        tbYaw.Text = "0.0"
        tbYaw.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnSetIru
        ' 
        btnSetIru.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSetIru.FlatStyle = FlatStyle.Flat
        btnSetIru.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSetIru.ForeColor = SystemColors.HighlightText
        btnSetIru.Location = New Point(17, 108)
        btnSetIru.Name = "btnSetIru"
        btnSetIru.Size = New Size(113, 27)
        btnSetIru.TabIndex = 92
        btnSetIru.Text = "SEND IRU"
        btnSetIru.UseVisualStyleBackColor = False
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Location = New Point(7, 45)
        Label30.Name = "Label30"
        Label30.Size = New Size(48, 19)
        Label30.TabIndex = 16
        Label30.Text = "Pitch"
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Location = New Point(16, 73)
        Label31.Name = "Label31"
        Label31.Size = New Size(39, 19)
        Label31.TabIndex = 18
        Label31.Text = "Roll"
        ' 
        ' tbRoll
        ' 
        tbRoll.BackColor = SystemColors.Desktop
        tbRoll.BorderStyle = BorderStyle.None
        tbRoll.ForeColor = SystemColors.HighlightText
        tbRoll.Location = New Point(63, 73)
        tbRoll.Name = "tbRoll"
        tbRoll.Size = New Size(67, 19)
        tbRoll.TabIndex = 19
        tbRoll.Text = "0.0"
        tbRoll.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnGpsClose
        ' 
        btnGpsClose.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnGpsClose.FlatStyle = FlatStyle.Flat
        btnGpsClose.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnGpsClose.ForeColor = SystemColors.HighlightText
        btnGpsClose.Location = New Point(242, 171)
        btnGpsClose.Name = "btnGpsClose"
        btnGpsClose.Size = New Size(113, 27)
        btnGpsClose.TabIndex = 90
        btnGpsClose.Text = "CLOSE"
        btnGpsClose.UseVisualStyleBackColor = False
        ' 
        ' tbCommStatus
        ' 
        tbCommStatus.BackColor = SystemColors.ActiveCaptionText
        tbCommStatus.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        tbCommStatus.ForeColor = SystemColors.ButtonHighlight
        tbCommStatus.Location = New Point(12220, 577)
        tbCommStatus.Name = "tbCommStatus"
        tbCommStatus.Size = New Size(135, 22)
        tbCommStatus.TabIndex = 88
        tbCommStatus.Text = "CLOSED"
        tbCommStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.BackColor = SystemColors.ActiveCaptionText
        Label35.ForeColor = SystemColors.ButtonHighlight
        Label35.Location = New Point(12120, 536)
        Label35.Name = "Label35"
        Label35.Size = New Size(27, 12)
        Label35.TabIndex = 81
        Label35.Text = "Port#"
        ' 
        ' btnComOpen
        ' 
        btnComOpen.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnComOpen.FlatStyle = FlatStyle.Flat
        btnComOpen.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnComOpen.ForeColor = SystemColors.HighlightText
        btnComOpen.Location = New Point(12220, 618)
        btnComOpen.Name = "btnComOpen"
        btnComOpen.Size = New Size(135, 31)
        btnComOpen.TabIndex = 80
        btnComOpen.Text = "OPEN"
        btnComOpen.UseVisualStyleBackColor = False
        ' 
        ' comboPorts
        ' 
        comboPorts.BackColor = SystemColors.Desktop
        comboPorts.FlatStyle = FlatStyle.Flat
        comboPorts.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        comboPorts.ForeColor = SystemColors.HighlightText
        comboPorts.FormattingEnabled = True
        comboPorts.Location = New Point(12680, 536)
        comboPorts.Name = "comboPorts"
        comboPorts.Size = New Size(89, 26)
        comboPorts.TabIndex = 85
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        GroupBox2.Controls.Add(tbY_TrvlLim)
        GroupBox2.Controls.Add(Label102)
        GroupBox2.Controls.Add(tbX_TrvlLim)
        GroupBox2.Controls.Add(Label103)
        GroupBox2.Controls.Add(Label61)
        GroupBox2.Controls.Add(Label68)
        GroupBox2.Controls.Add(tbSatY_Vel)
        GroupBox2.Controls.Add(Label69)
        GroupBox2.Controls.Add(Label63)
        GroupBox2.Controls.Add(tbSatX_Vel)
        GroupBox2.Controls.Add(tbElOffRtn)
        GroupBox2.Controls.Add(tbAzOffRtn)
        GroupBox2.Controls.Add(Label64)
        GroupBox2.Controls.Add(Label34)
        GroupBox2.Controls.Add(txtAcuTime)
        GroupBox2.Controls.Add(tbY_Vel)
        GroupBox2.Controls.Add(Label19)
        GroupBox2.Controls.Add(tbX_Vel)
        GroupBox2.Controls.Add(Label23)
        GroupBox2.Controls.Add(tbTimeZone)
        GroupBox2.Controls.Add(Label17)
        GroupBox2.Controls.Add(tbElCmd)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(tbAzCmd)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(GroupBox7)
        GroupBox2.Controls.Add(lblGPS)
        GroupBox2.Controls.Add(lblSMLC)
        GroupBox2.Controls.Add(GroupBox8)
        GroupBox2.Controls.Add(tbYawRtn)
        GroupBox2.Controls.Add(Label40)
        GroupBox2.Controls.Add(Label49)
        GroupBox2.Controls.Add(GroupBox1)
        GroupBox2.Controls.Add(tbRollRtn)
        GroupBox2.Controls.Add(tbPitchRtn)
        GroupBox2.Controls.Add(Label50)
        GroupBox2.Controls.Add(tbLonRtn)
        GroupBox2.Controls.Add(Label52)
        GroupBox2.Controls.Add(Label53)
        GroupBox2.Controls.Add(tbAltRtn)
        GroupBox2.Controls.Add(tbLatRtn)
        GroupBox2.Controls.Add(Label55)
        GroupBox2.Controls.Add(tb_Y_CalcPos)
        GroupBox2.Controls.Add(Label51)
        GroupBox2.Controls.Add(tb_X_CalcPos)
        GroupBox2.Controls.Add(Label54)
        GroupBox2.Controls.Add(tb_X_Vel_Err)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(tb_X_Pos_Err)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(tb_Y_Vel_Err)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(tb_Y_Pos_Err)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(tb_XVel)
        GroupBox2.Controls.Add(Label33)
        GroupBox2.Controls.Add(tb_XPos)
        GroupBox2.Controls.Add(Label37)
        GroupBox2.Controls.Add(tb_YVel)
        GroupBox2.Controls.Add(Label38)
        GroupBox2.Controls.Add(tb_YPos)
        GroupBox2.Controls.Add(Label39)
        GroupBox2.Font = New Font("Arial", 12F, FontStyle.Bold)
        GroupBox2.ForeColor = SystemColors.ButtonHighlight
        GroupBox2.Location = New Point(4, 4)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(467, 655)
        GroupBox2.TabIndex = 60
        GroupBox2.TabStop = False
        GroupBox2.Text = "ACU STATUS"
        ' 
        ' tbY_TrvlLim
        ' 
        tbY_TrvlLim.BackColor = SystemColors.ActiveCaptionText
        tbY_TrvlLim.BorderStyle = BorderStyle.None
        tbY_TrvlLim.ForeColor = SystemColors.HighlightText
        tbY_TrvlLim.Location = New Point(383, 477)
        tbY_TrvlLim.Name = "tbY_TrvlLim"
        tbY_TrvlLim.Size = New Size(79, 19)
        tbY_TrvlLim.TabIndex = 112
        tbY_TrvlLim.Text = "0.0"
        tbY_TrvlLim.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label102
        ' 
        Label102.AutoSize = True
        Label102.Location = New Point(282, 477)
        Label102.Name = "Label102"
        Label102.Size = New Size(83, 19)
        Label102.TabIndex = 111
        Label102.Text = "Y Trvl Lim"
        ' 
        ' tbX_TrvlLim
        ' 
        tbX_TrvlLim.BackColor = SystemColors.ActiveCaptionText
        tbX_TrvlLim.BorderStyle = BorderStyle.None
        tbX_TrvlLim.ForeColor = SystemColors.HighlightText
        tbX_TrvlLim.Location = New Point(146, 475)
        tbX_TrvlLim.Name = "tbX_TrvlLim"
        tbX_TrvlLim.Size = New Size(79, 19)
        tbX_TrvlLim.TabIndex = 110
        tbX_TrvlLim.Text = "0.0"
        tbX_TrvlLim.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label103
        ' 
        Label103.AutoSize = True
        Label103.Location = New Point(48, 477)
        Label103.Name = "Label103"
        Label103.Size = New Size(84, 19)
        Label103.TabIndex = 109
        Label103.Text = "X Trv lLim"
        ' 
        ' Label61
        ' 
        Label61.AutoSize = True
        Label61.Font = New Font("Arial", 12F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label61.Location = New Point(21, 605)
        Label61.Name = "Label61"
        Label61.Size = New Size(166, 19)
        Label61.TabIndex = 104
        Label61.Text = "ANTENNA OFFSETS"
        ' 
        ' Label68
        ' 
        Label68.AutoSize = True
        Label68.Location = New Point(60, 451)
        Label68.Name = "Label68"
        Label68.Size = New Size(72, 19)
        Label68.TabIndex = 105
        Label68.Text = "X SatVel"
        ' 
        ' tbSatY_Vel
        ' 
        tbSatY_Vel.BackColor = SystemColors.ActiveCaptionText
        tbSatY_Vel.BorderStyle = BorderStyle.None
        tbSatY_Vel.ForeColor = SystemColors.HighlightText
        tbSatY_Vel.Location = New Point(383, 451)
        tbSatY_Vel.Name = "tbSatY_Vel"
        tbSatY_Vel.Size = New Size(79, 19)
        tbSatY_Vel.TabIndex = 108
        tbSatY_Vel.Text = "0.0"
        tbSatY_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label69
        ' 
        Label69.AutoSize = True
        Label69.Location = New Point(294, 451)
        Label69.Name = "Label69"
        Label69.Size = New Size(71, 19)
        Label69.TabIndex = 107
        Label69.Text = "Y SatVel"
        ' 
        ' Label63
        ' 
        Label63.AutoSize = True
        Label63.Location = New Point(247, 607)
        Label63.Name = "Label63"
        Label63.Size = New Size(29, 19)
        Label63.TabIndex = 100
        Label63.Text = "AZ"
        ' 
        ' tbSatX_Vel
        ' 
        tbSatX_Vel.BackColor = SystemColors.ActiveCaptionText
        tbSatX_Vel.BorderStyle = BorderStyle.None
        tbSatX_Vel.ForeColor = SystemColors.HighlightText
        tbSatX_Vel.Location = New Point(148, 451)
        tbSatX_Vel.Name = "tbSatX_Vel"
        tbSatX_Vel.Size = New Size(77, 19)
        tbSatX_Vel.TabIndex = 106
        tbSatX_Vel.Text = "0.0"
        tbSatX_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElOffRtn
        ' 
        tbElOffRtn.BackColor = SystemColors.ActiveCaptionText
        tbElOffRtn.BorderStyle = BorderStyle.None
        tbElOffRtn.ForeColor = SystemColors.HighlightText
        tbElOffRtn.Location = New Point(392, 607)
        tbElOffRtn.Name = "tbElOffRtn"
        tbElOffRtn.Size = New Size(70, 19)
        tbElOffRtn.TabIndex = 103
        tbElOffRtn.Text = "0.0"
        tbElOffRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzOffRtn
        ' 
        tbAzOffRtn.BackColor = SystemColors.ActiveCaptionText
        tbAzOffRtn.BorderStyle = BorderStyle.None
        tbAzOffRtn.ForeColor = SystemColors.HighlightText
        tbAzOffRtn.Location = New Point(281, 607)
        tbAzOffRtn.Name = "tbAzOffRtn"
        tbAzOffRtn.Size = New Size(69, 19)
        tbAzOffRtn.TabIndex = 101
        tbAzOffRtn.Text = "0.0"
        tbAzOffRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label64
        ' 
        Label64.AutoSize = True
        Label64.Location = New Point(356, 607)
        Label64.Name = "Label64"
        Label64.Size = New Size(30, 19)
        Label64.TabIndex = 102
        Label64.Text = "EL"
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.Location = New Point(13, 548)
        Label34.Name = "Label34"
        Label34.Size = New Size(43, 19)
        Label34.TabIndex = 99
        Label34.Text = "UTC"
        ' 
        ' txtAcuTime
        ' 
        txtAcuTime.BackColor = SystemColors.ActiveCaptionText
        txtAcuTime.BorderStyle = BorderStyle.None
        txtAcuTime.ForeColor = SystemColors.HighlightText
        txtAcuTime.Location = New Point(73, 548)
        txtAcuTime.Name = "txtAcuTime"
        txtAcuTime.Size = New Size(210, 19)
        txtAcuTime.TabIndex = 94
        txtAcuTime.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbY_Vel
        ' 
        tbY_Vel.BackColor = SystemColors.ActiveCaptionText
        tbY_Vel.BorderStyle = BorderStyle.None
        tbY_Vel.ForeColor = SystemColors.HighlightText
        tbY_Vel.Location = New Point(383, 425)
        tbY_Vel.Name = "tbY_Vel"
        tbY_Vel.Size = New Size(79, 19)
        tbY_Vel.TabIndex = 92
        tbY_Vel.Text = "0.0"
        tbY_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(283, 428)
        Label19.Name = "Label19"
        Label19.Size = New Size(82, 19)
        Label19.TabIndex = 91
        Label19.Text = "Y CmdVel"
        ' 
        ' tbX_Vel
        ' 
        tbX_Vel.BackColor = SystemColors.ActiveCaptionText
        tbX_Vel.BorderStyle = BorderStyle.None
        tbX_Vel.ForeColor = SystemColors.HighlightText
        tbX_Vel.Location = New Point(146, 423)
        tbX_Vel.Name = "tbX_Vel"
        tbX_Vel.Size = New Size(79, 19)
        tbX_Vel.TabIndex = 90
        tbX_Vel.Text = "0.0"
        tbX_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(49, 425)
        Label23.Name = "Label23"
        Label23.Size = New Size(83, 19)
        Label23.TabIndex = 89
        Label23.Text = "X CmdVel"
        ' 
        ' tbTimeZone
        ' 
        tbTimeZone.BackColor = SystemColors.ActiveCaptionText
        tbTimeZone.BorderStyle = BorderStyle.None
        tbTimeZone.ForeColor = SystemColors.HighlightText
        tbTimeZone.Location = New Point(379, 546)
        tbTimeZone.Name = "tbTimeZone"
        tbTimeZone.Size = New Size(79, 19)
        tbTimeZone.TabIndex = 88
        tbTimeZone.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(307, 543)
        Label17.Name = "Label17"
        Label17.Size = New Size(58, 19)
        Label17.TabIndex = 87
        Label17.Text = " Offset"
        ' 
        ' tbElCmd
        ' 
        tbElCmd.BackColor = SystemColors.ActiveCaptionText
        tbElCmd.BorderStyle = BorderStyle.None
        tbElCmd.ForeColor = SystemColors.HighlightText
        tbElCmd.Location = New Point(383, 375)
        tbElCmd.Name = "tbElCmd"
        tbElCmd.Size = New Size(79, 19)
        tbElCmd.TabIndex = 86
        tbElCmd.Text = "0.0"
        tbElCmd.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(265, 378)
        Label5.Name = "Label5"
        Label5.Size = New Size(100, 19)
        Label5.TabIndex = 85
        Label5.Text = "EL CmdPos"
        ' 
        ' tbAzCmd
        ' 
        tbAzCmd.BackColor = SystemColors.ActiveCaptionText
        tbAzCmd.BorderStyle = BorderStyle.None
        tbAzCmd.ForeColor = SystemColors.HighlightText
        tbAzCmd.Location = New Point(146, 373)
        tbAzCmd.Name = "tbAzCmd"
        tbAzCmd.Size = New Size(79, 19)
        tbAzCmd.TabIndex = 84
        tbAzCmd.Text = "0.0"
        tbAzCmd.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(33, 375)
        Label7.Name = "Label7"
        Label7.Size = New Size(99, 19)
        Label7.TabIndex = 83
        Label7.Text = "AZ CmdPos"
        ' 
        ' lblGPS
        ' 
        lblGPS.AutoSize = True
        lblGPS.Font = New Font("Arial", 12F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        lblGPS.Location = New Point(246, 32)
        lblGPS.Name = "lblGPS"
        lblGPS.Size = New Size(189, 19)
        lblGPS.TabIndex = 81
        lblGPS.Text = "GPS NOT CONNECTED"
        ' 
        ' lblSMLC
        ' 
        lblSMLC.AutoSize = True
        lblSMLC.Font = New Font("Arial", 12F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        lblSMLC.Location = New Point(8, 32)
        lblSMLC.Name = "lblSMLC"
        lblSMLC.Size = New Size(233, 19)
        lblSMLC.TabIndex = 80
        lblSMLC.Text = "ANTENNA NOT CONNECTED"
        ' 
        ' tbYawRtn
        ' 
        tbYawRtn.BackColor = SystemColors.ActiveCaptionText
        tbYawRtn.BorderStyle = BorderStyle.None
        tbYawRtn.ForeColor = SystemColors.HighlightText
        tbYawRtn.Location = New Point(65, 577)
        tbYawRtn.Name = "tbYawRtn"
        tbYawRtn.Size = New Size(80, 19)
        tbYawRtn.TabIndex = 71
        tbYawRtn.Text = "0.0"
        tbYawRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label40
        ' 
        Label40.AutoSize = True
        Label40.Location = New Point(19, 577)
        Label40.Name = "Label40"
        Label40.Size = New Size(40, 19)
        Label40.TabIndex = 70
        Label40.Text = "Yaw"
        ' 
        ' Label49
        ' 
        Label49.AutoSize = True
        Label49.Location = New Point(165, 577)
        Label49.Name = "Label49"
        Label49.Size = New Size(48, 19)
        Label49.TabIndex = 72
        Label49.Text = "Pitch"
        ' 
        ' tbRollRtn
        ' 
        tbRollRtn.BackColor = SystemColors.ActiveCaptionText
        tbRollRtn.BorderStyle = BorderStyle.None
        tbRollRtn.ForeColor = SystemColors.HighlightText
        tbRollRtn.Location = New Point(380, 577)
        tbRollRtn.Name = "tbRollRtn"
        tbRollRtn.Size = New Size(70, 19)
        tbRollRtn.TabIndex = 75
        tbRollRtn.Text = "0.0"
        tbRollRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbPitchRtn
        ' 
        tbPitchRtn.BackColor = SystemColors.ActiveCaptionText
        tbPitchRtn.BorderStyle = BorderStyle.None
        tbPitchRtn.ForeColor = SystemColors.HighlightText
        tbPitchRtn.Location = New Point(219, 577)
        tbPitchRtn.Name = "tbPitchRtn"
        tbPitchRtn.Size = New Size(69, 19)
        tbPitchRtn.TabIndex = 73
        tbPitchRtn.Text = "0.0"
        tbPitchRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label50
        ' 
        Label50.AutoSize = True
        Label50.Location = New Point(335, 577)
        Label50.Name = "Label50"
        Label50.Size = New Size(39, 19)
        Label50.TabIndex = 74
        Label50.Text = "Roll"
        ' 
        ' tbLonRtn
        ' 
        tbLonRtn.BackColor = SystemColors.ActiveCaptionText
        tbLonRtn.BorderStyle = BorderStyle.None
        tbLonRtn.ForeColor = SystemColors.HighlightText
        tbLonRtn.Location = New Point(83, 517)
        tbLonRtn.Name = "tbLonRtn"
        tbLonRtn.Size = New Size(59, 19)
        tbLonRtn.TabIndex = 65
        tbLonRtn.Text = "0.00"
        tbLonRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label52
        ' 
        Label52.AutoSize = True
        Label52.Location = New Point(13, 517)
        Label52.Name = "Label52"
        Label52.Size = New Size(68, 19)
        Label52.TabIndex = 64
        Label52.Text = "LocLon"
        ' 
        ' Label53
        ' 
        Label53.AutoSize = True
        Label53.Location = New Point(148, 517)
        Label53.Name = "Label53"
        Label53.Size = New Size(62, 19)
        Label53.TabIndex = 66
        Label53.Text = "LocLat"
        ' 
        ' tbAltRtn
        ' 
        tbAltRtn.BackColor = SystemColors.ActiveCaptionText
        tbAltRtn.BorderStyle = BorderStyle.None
        tbAltRtn.ForeColor = SystemColors.HighlightText
        tbAltRtn.Location = New Point(379, 517)
        tbAltRtn.Name = "tbAltRtn"
        tbAltRtn.Size = New Size(79, 19)
        tbAltRtn.TabIndex = 69
        tbAltRtn.Text = "0.00"
        tbAltRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbLatRtn
        ' 
        tbLatRtn.BackColor = SystemColors.ActiveCaptionText
        tbLatRtn.BorderStyle = BorderStyle.None
        tbLatRtn.ForeColor = SystemColors.HighlightText
        tbLatRtn.Location = New Point(214, 517)
        tbLatRtn.Name = "tbLatRtn"
        tbLatRtn.Size = New Size(69, 19)
        tbLatRtn.TabIndex = 67
        tbLatRtn.Text = "0.00"
        tbLatRtn.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label55
        ' 
        Label55.AutoSize = True
        Label55.Location = New Point(281, 517)
        Label55.Name = "Label55"
        Label55.Size = New Size(91, 19)
        Label55.TabIndex = 68
        Label55.Text = "LocAlt(km)"
        ' 
        ' tb_Y_CalcPos
        ' 
        tb_Y_CalcPos.BackColor = SystemColors.ActiveCaptionText
        tb_Y_CalcPos.BorderStyle = BorderStyle.None
        tb_Y_CalcPos.ForeColor = SystemColors.HighlightText
        tb_Y_CalcPos.Location = New Point(383, 400)
        tb_Y_CalcPos.Name = "tb_Y_CalcPos"
        tb_Y_CalcPos.Size = New Size(79, 19)
        tb_Y_CalcPos.TabIndex = 63
        tb_Y_CalcPos.Text = "0.0"
        tb_Y_CalcPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label51
        ' 
        Label51.AutoSize = True
        Label51.Location = New Point(276, 403)
        Label51.Name = "Label51"
        Label51.Size = New Size(89, 19)
        Label51.TabIndex = 62
        Label51.Text = "Y CmdPos"
        ' 
        ' tb_X_CalcPos
        ' 
        tb_X_CalcPos.BackColor = SystemColors.ActiveCaptionText
        tb_X_CalcPos.BorderStyle = BorderStyle.None
        tb_X_CalcPos.ForeColor = SystemColors.HighlightText
        tb_X_CalcPos.Location = New Point(146, 398)
        tb_X_CalcPos.Name = "tb_X_CalcPos"
        tb_X_CalcPos.Size = New Size(79, 19)
        tb_X_CalcPos.TabIndex = 59
        tb_X_CalcPos.Text = "80.0"
        tb_X_CalcPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label54
        ' 
        Label54.AutoSize = True
        Label54.Location = New Point(42, 400)
        Label54.Name = "Label54"
        Label54.Size = New Size(90, 19)
        Label54.TabIndex = 58
        Label54.Text = "X CmdPos"
        ' 
        ' tb_X_Vel_Err
        ' 
        tb_X_Vel_Err.BackColor = SystemColors.ActiveCaptionText
        tb_X_Vel_Err.BorderStyle = BorderStyle.None
        tb_X_Vel_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_X_Vel_Err.ForeColor = SystemColors.HighlightText
        tb_X_Vel_Err.Location = New Point(385, 100)
        tb_X_Vel_Err.Name = "tb_X_Vel_Err"
        tb_X_Vel_Err.Size = New Size(79, 19)
        tb_X_Vel_Err.TabIndex = 32
        tb_X_Vel_Err.Text = "0.0"
        tb_X_Vel_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label1.Location = New Point(278, 103)
        Label1.Name = "Label1"
        Label1.Size = New Size(78, 19)
        Label1.TabIndex = 31
        Label1.Text = "X Vel  Err"
        ' 
        ' tb_X_Pos_Err
        ' 
        tb_X_Pos_Err.BackColor = SystemColors.ActiveCaptionText
        tb_X_Pos_Err.BorderStyle = BorderStyle.None
        tb_X_Pos_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_X_Pos_Err.ForeColor = SystemColors.HighlightText
        tb_X_Pos_Err.Location = New Point(385, 69)
        tb_X_Pos_Err.Name = "tb_X_Pos_Err"
        tb_X_Pos_Err.Size = New Size(79, 19)
        tb_X_Pos_Err.TabIndex = 30
        tb_X_Pos_Err.Text = "0.0"
        tb_X_Pos_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label2.Location = New Point(275, 71)
        Label2.Name = "Label2"
        Label2.Size = New Size(81, 19)
        Label2.TabIndex = 29
        Label2.Text = "X Pos Err"
        ' 
        ' tb_Y_Vel_Err
        ' 
        tb_Y_Vel_Err.BackColor = SystemColors.ActiveCaptionText
        tb_Y_Vel_Err.BorderStyle = BorderStyle.None
        tb_Y_Vel_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_Y_Vel_Err.ForeColor = SystemColors.HighlightText
        tb_Y_Vel_Err.Location = New Point(385, 165)
        tb_Y_Vel_Err.Name = "tb_Y_Vel_Err"
        tb_Y_Vel_Err.Size = New Size(79, 19)
        tb_Y_Vel_Err.TabIndex = 28
        tb_Y_Vel_Err.Text = "0.0"
        tb_Y_Vel_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label3.Location = New Point(283, 168)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 19)
        Label3.TabIndex = 27
        Label3.Text = "Y Vel Err"
        ' 
        ' tb_Y_Pos_Err
        ' 
        tb_Y_Pos_Err.BackColor = SystemColors.ActiveCaptionText
        tb_Y_Pos_Err.BorderStyle = BorderStyle.None
        tb_Y_Pos_Err.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_Y_Pos_Err.ForeColor = SystemColors.HighlightText
        tb_Y_Pos_Err.Location = New Point(385, 132)
        tb_Y_Pos_Err.Name = "tb_Y_Pos_Err"
        tb_Y_Pos_Err.Size = New Size(79, 19)
        tb_Y_Pos_Err.TabIndex = 26
        tb_Y_Pos_Err.Text = "0.0"
        tb_Y_Pos_Err.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label4.Location = New Point(276, 135)
        Label4.Name = "Label4"
        Label4.Size = New Size(80, 19)
        Label4.TabIndex = 25
        Label4.Text = "Y Pos Err"
        ' 
        ' tb_XVel
        ' 
        tb_XVel.BackColor = SystemColors.ActiveCaptionText
        tb_XVel.BorderStyle = BorderStyle.None
        tb_XVel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_XVel.ForeColor = SystemColors.HighlightText
        tb_XVel.Location = New Point(144, 100)
        tb_XVel.Name = "tb_XVel"
        tb_XVel.Size = New Size(79, 19)
        tb_XVel.TabIndex = 24
        tb_XVel.Text = "0.0"
        tb_XVel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label33.Location = New Point(16, 103)
        Label33.Name = "Label33"
        Label33.Size = New Size(99, 19)
        Label33.TabIndex = 23
        Label33.Text = "XActualSpd"
        ' 
        ' tb_XPos
        ' 
        tb_XPos.BackColor = SystemColors.ActiveCaptionText
        tb_XPos.BorderStyle = BorderStyle.None
        tb_XPos.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_XPos.ForeColor = SystemColors.HighlightText
        tb_XPos.Location = New Point(144, 69)
        tb_XPos.Name = "tb_XPos"
        tb_XPos.Size = New Size(79, 19)
        tb_XPos.TabIndex = 22
        tb_XPos.Text = "0.0"
        tb_XPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label37.Location = New Point(17, 71)
        Label37.Name = "Label37"
        Label37.Size = New Size(98, 19)
        Label37.TabIndex = 21
        Label37.Text = "XActualPos"
        ' 
        ' tb_YVel
        ' 
        tb_YVel.BackColor = SystemColors.ActiveCaptionText
        tb_YVel.BorderStyle = BorderStyle.None
        tb_YVel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_YVel.ForeColor = SystemColors.HighlightText
        tb_YVel.Location = New Point(144, 165)
        tb_YVel.Name = "tb_YVel"
        tb_YVel.Size = New Size(79, 19)
        tb_YVel.TabIndex = 16
        tb_YVel.Text = "0.0"
        tb_YVel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label38
        ' 
        Label38.AutoSize = True
        Label38.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label38.Location = New Point(18, 168)
        Label38.Name = "Label38"
        Label38.Size = New Size(97, 19)
        Label38.TabIndex = 15
        Label38.Text = "YActualSpd"
        ' 
        ' tb_YPos
        ' 
        tb_YPos.BackColor = SystemColors.ActiveCaptionText
        tb_YPos.BorderStyle = BorderStyle.None
        tb_YPos.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_YPos.ForeColor = SystemColors.HighlightText
        tb_YPos.Location = New Point(144, 132)
        tb_YPos.Name = "tb_YPos"
        tb_YPos.Size = New Size(79, 19)
        tb_YPos.TabIndex = 9
        tb_YPos.Text = "0.0"
        tb_YPos.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label39
        ' 
        Label39.AutoSize = True
        Label39.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label39.Location = New Point(19, 135)
        Label39.Name = "Label39"
        Label39.Size = New Size(96, 19)
        Label39.TabIndex = 8
        Label39.Text = "YActualPos"
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Location = New Point(1395, 169)
        Label32.Name = "Label32"
        Label32.Size = New Size(25, 12)
        Label32.TabIndex = 98
        Label32.Text = "Cmd"
        ' 
        ' tbCmd
        ' 
        tbCmd.BackColor = SystemColors.ActiveCaptionText
        tbCmd.BorderStyle = BorderStyle.None
        tbCmd.ForeColor = SystemColors.HighlightText
        tbCmd.Location = New Point(1449, 168)
        tbCmd.Name = "tbCmd"
        tbCmd.Size = New Size(223, 11)
        tbCmd.TabIndex = 97
        tbCmd.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbCmdSts
        ' 
        tbCmdSts.BackColor = SystemColors.ActiveCaptionText
        tbCmdSts.BorderStyle = BorderStyle.None
        tbCmdSts.ForeColor = SystemColors.HighlightText
        tbCmdSts.Location = New Point(1763, 169)
        tbCmdSts.Name = "tbCmdSts"
        tbCmdSts.Size = New Size(78, 11)
        tbCmdSts.TabIndex = 96
        tbCmdSts.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(1678, 168)
        Label14.Name = "Label14"
        Label14.Size = New Size(42, 12)
        Label14.TabIndex = 95
        Label14.Text = "Cmd Sts"
        ' 
        ' gbAntennaError
        ' 
        gbAntennaError.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbAntennaError.Controls.Add(TB2)
        gbAntennaError.Controls.Add(LB1)
        gbAntennaError.Controls.Add(btnErrorClose)
        gbAntennaError.Controls.Add(lbAntMsg)
        gbAntennaError.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbAntennaError.ForeColor = SystemColors.HighlightText
        gbAntennaError.Location = New Point(1039, 291)
        gbAntennaError.Name = "gbAntennaError"
        gbAntennaError.Size = New Size(305, 589)
        gbAntennaError.TabIndex = 97
        gbAntennaError.TabStop = False
        gbAntennaError.Text = "SMLC MESSAGES"
        ' 
        ' TB2
        ' 
        TB2.BackColor = SystemColors.ActiveCaptionText
        TB2.BorderStyle = BorderStyle.None
        TB2.ForeColor = SystemColors.HighlightText
        TB2.Location = New Point(15, 505)
        TB2.Name = "TB2"
        TB2.Size = New Size(283, 18)
        TB2.TabIndex = 102
        TB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' LB1
        ' 
        LB1.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        LB1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LB1.ForeColor = Color.Red
        LB1.FormattingEnabled = True
        LB1.ItemHeight = 18
        LB1.Location = New Point(1006, 18)
        LB1.Name = "LB1"
        LB1.Size = New Size(293, 508)
        LB1.TabIndex = 98
        ' 
        ' btnErrorClose
        ' 
        btnErrorClose.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnErrorClose.FlatStyle = FlatStyle.Flat
        btnErrorClose.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnErrorClose.ForeColor = SystemColors.HighlightText
        btnErrorClose.Location = New Point(61, 546)
        btnErrorClose.Name = "btnErrorClose"
        btnErrorClose.Size = New Size(184, 30)
        btnErrorClose.TabIndex = 96
        btnErrorClose.Text = "CLEAR"
        btnErrorClose.UseVisualStyleBackColor = False
        ' 
        ' lbAntMsg
        ' 
        lbAntMsg.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        lbAntMsg.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbAntMsg.ForeColor = Color.Red
        lbAntMsg.FormattingEnabled = True
        lbAntMsg.ItemHeight = 18
        lbAntMsg.Location = New Point(5, 18)
        lbAntMsg.Name = "lbAntMsg"
        lbAntMsg.Size = New Size(293, 508)
        lbAntMsg.TabIndex = 97
        ' 
        ' tbDay
        ' 
        tbDay.BackColor = SystemColors.ActiveCaptionText
        tbDay.BorderStyle = BorderStyle.None
        tbDay.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbDay.ForeColor = SystemColors.HighlightText
        tbDay.Location = New Point(72, 26)
        tbDay.Multiline = True
        tbDay.Name = "tbDay"
        tbDay.Size = New Size(51, 20)
        tbDay.TabIndex = 100
        tbDay.Text = "DD"
        tbDay.TextAlign = HorizontalAlignment.Center
        ' 
        ' gbPointCmd
        ' 
        gbPointCmd.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbPointCmd.Controls.Add(btnSend_XY)
        gbPointCmd.Controls.Add(btnCloseMe)
        gbPointCmd.Controls.Add(tb_ElTrgt)
        gbPointCmd.Controls.Add(tb_Y_Vel)
        gbPointCmd.Controls.Add(Label13)
        gbPointCmd.Controls.Add(Label15)
        gbPointCmd.Controls.Add(tb_Y_Trgt)
        gbPointCmd.Controls.Add(tb_AzTrgt)
        gbPointCmd.Controls.Add(Label9)
        gbPointCmd.Controls.Add(Label12)
        gbPointCmd.Controls.Add(tb_X_Vel)
        gbPointCmd.Controls.Add(Label8)
        gbPointCmd.Controls.Add(btnSend)
        gbPointCmd.Controls.Add(tb_X_Trgt)
        gbPointCmd.Controls.Add(Label11)
        gbPointCmd.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbPointCmd.ForeColor = SystemColors.HighlightText
        gbPointCmd.Location = New Point(4770, 668)
        gbPointCmd.Name = "gbPointCmd"
        gbPointCmd.Size = New Size(553, 207)
        gbPointCmd.TabIndex = 61
        gbPointCmd.TabStop = False
        gbPointCmd.Text = "MANUAL POINT COMMAND"
        gbPointCmd.Visible = False
        ' 
        ' btnSend_XY
        ' 
        btnSend_XY.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSend_XY.FlatStyle = FlatStyle.Flat
        btnSend_XY.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSend_XY.ForeColor = SystemColors.HighlightText
        btnSend_XY.Location = New Point(210, 165)
        btnSend_XY.Name = "btnSend_XY"
        btnSend_XY.Size = New Size(138, 31)
        btnSend_XY.TabIndex = 59
        btnSend_XY.Text = "SEND X/Y"
        btnSend_XY.UseVisualStyleBackColor = False
        ' 
        ' btnCloseMe
        ' 
        btnCloseMe.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCloseMe.FlatStyle = FlatStyle.Flat
        btnCloseMe.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnCloseMe.ForeColor = SystemColors.HighlightText
        btnCloseMe.Location = New Point(387, 166)
        btnCloseMe.Name = "btnCloseMe"
        btnCloseMe.Size = New Size(138, 31)
        btnCloseMe.TabIndex = 58
        btnCloseMe.Text = "CLOSE"
        btnCloseMe.UseVisualStyleBackColor = False
        ' 
        ' tb_ElTrgt
        ' 
        tb_ElTrgt.BackColor = SystemColors.Desktop
        tb_ElTrgt.BorderStyle = BorderStyle.None
        tb_ElTrgt.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_ElTrgt.ForeColor = SystemColors.HighlightText
        tb_ElTrgt.Location = New Point(100, 110)
        tb_ElTrgt.Name = "tb_ElTrgt"
        tb_ElTrgt.Size = New Size(89, 20)
        tb_ElTrgt.TabIndex = 24
        tb_ElTrgt.Text = "0.0"
        tb_ElTrgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' tb_Y_Vel
        ' 
        tb_Y_Vel.BackColor = SystemColors.Desktop
        tb_Y_Vel.BorderStyle = BorderStyle.None
        tb_Y_Vel.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_Y_Vel.ForeColor = SystemColors.HighlightText
        tb_Y_Vel.Location = New Point(470, 110)
        tb_Y_Vel.Name = "tb_Y_Vel"
        tb_Y_Vel.Size = New Size(70, 20)
        tb_Y_Vel.TabIndex = 20
        tb_Y_Vel.Text = "10.0"
        tb_Y_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label13.Location = New Point(28, 110)
        Label13.Name = "Label13"
        Label13.Size = New Size(56, 19)
        Label13.TabIndex = 23
        Label13.Text = "Ant El"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label15.Location = New Point(407, 110)
        Label15.Name = "Label15"
        Label15.Size = New Size(47, 19)
        Label15.TabIndex = 19
        Label15.Text = "Vel Y"
        ' 
        ' tb_Y_Trgt
        ' 
        tb_Y_Trgt.BackColor = SystemColors.Desktop
        tb_Y_Trgt.BorderStyle = BorderStyle.None
        tb_Y_Trgt.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_Y_Trgt.ForeColor = SystemColors.HighlightText
        tb_Y_Trgt.Location = New Point(285, 110)
        tb_Y_Trgt.Name = "tb_Y_Trgt"
        tb_Y_Trgt.Size = New Size(75, 20)
        tb_Y_Trgt.TabIndex = 18
        tb_Y_Trgt.Text = "0.0"
        tb_Y_Trgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' tb_AzTrgt
        ' 
        tb_AzTrgt.BackColor = SystemColors.Desktop
        tb_AzTrgt.BorderStyle = BorderStyle.None
        tb_AzTrgt.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_AzTrgt.ForeColor = SystemColors.HighlightText
        tb_AzTrgt.Location = New Point(100, 66)
        tb_AzTrgt.Name = "tb_AzTrgt"
        tb_AzTrgt.Size = New Size(89, 20)
        tb_AzTrgt.TabIndex = 22
        tb_AzTrgt.Text = "0.0"
        tb_AzTrgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label9.Location = New Point(212, 110)
        Label9.Name = "Label9"
        Label9.Size = New Size(51, 19)
        Label9.TabIndex = 17
        Label9.Text = "Ant Y"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label12.Location = New Point(25, 66)
        Label12.Name = "Label12"
        Label12.Size = New Size(60, 19)
        Label12.TabIndex = 21
        Label12.Text = "Ant Az"
        ' 
        ' tb_X_Vel
        ' 
        tb_X_Vel.BackColor = SystemColors.Desktop
        tb_X_Vel.BorderStyle = BorderStyle.None
        tb_X_Vel.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_X_Vel.ForeColor = SystemColors.HighlightText
        tb_X_Vel.Location = New Point(470, 66)
        tb_X_Vel.Name = "tb_X_Vel"
        tb_X_Vel.Size = New Size(70, 20)
        tb_X_Vel.TabIndex = 16
        tb_X_Vel.Text = "10.0"
        tb_X_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label8.Location = New Point(405, 66)
        Label8.Name = "Label8"
        Label8.Size = New Size(48, 19)
        Label8.TabIndex = 15
        Label8.Text = "Vel X"
        ' 
        ' btnSend
        ' 
        btnSend.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSend.FlatStyle = FlatStyle.Flat
        btnSend.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSend.ForeColor = SystemColors.HighlightText
        btnSend.Location = New Point(38, 165)
        btnSend.Name = "btnSend"
        btnSend.Size = New Size(138, 31)
        btnSend.TabIndex = 14
        btnSend.Text = "SEND AZ/EL"
        btnSend.UseVisualStyleBackColor = False
        ' 
        ' tb_X_Trgt
        ' 
        tb_X_Trgt.BackColor = SystemColors.Desktop
        tb_X_Trgt.BorderStyle = BorderStyle.None
        tb_X_Trgt.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tb_X_Trgt.ForeColor = SystemColors.HighlightText
        tb_X_Trgt.Location = New Point(285, 66)
        tb_X_Trgt.Name = "tb_X_Trgt"
        tb_X_Trgt.Size = New Size(75, 20)
        tb_X_Trgt.TabIndex = 9
        tb_X_Trgt.Text = "0.0"
        tb_X_Trgt.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label11.Location = New Point(210, 66)
        Label11.Name = "Label11"
        Label11.Size = New Size(52, 19)
        Label11.TabIndex = 8
        Label11.Text = "Ant X"
        ' 
        ' gbSats
        ' 
        gbSats.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbSats.Controls.Add(lblAutoTrack)
        gbSats.Controls.Add(lblInView)
        gbSats.Controls.Add(tbFileName)
        gbSats.Controls.Add(lblSatCnt)
        gbSats.Controls.Add(lstSatPassPred)
        gbSats.Controls.Add(lblLastUpdate)
        gbSats.Controls.Add(btnOpenFile)
        gbSats.Controls.Add(btnUpcomming)
        gbSats.Controls.Add(btnLibrary)
        gbSats.Controls.Add(btnVisible)
        gbSats.Controls.Add(grpSatTelemetry)
        gbSats.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbSats.ForeColor = SystemColors.HighlightText
        gbSats.Location = New Point(477, 291)
        gbSats.Name = "gbSats"
        gbSats.Size = New Size(556, 367)
        gbSats.TabIndex = 79
        gbSats.TabStop = False
        gbSats.Text = "SATELLITES DATA"
        ' 
        ' lblAutoTrack
        ' 
        lblAutoTrack.AutoSize = True
        lblAutoTrack.ForeColor = Color.Yellow
        lblAutoTrack.Location = New Point(287, 107)
        lblAutoTrack.Name = "lblAutoTrack"
        lblAutoTrack.Size = New Size(263, 19)
        lblAutoTrack.TabIndex = 92
        lblAutoTrack.Text = "AUTO TRACKING IN PROGRESS!"
        lblAutoTrack.Visible = False
        ' 
        ' lblInView
        ' 
        lblInView.AutoSize = True
        lblInView.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInView.Location = New Point(375, 22)
        lblInView.Name = "lblInView"
        lblInView.Size = New Size(95, 16)
        lblInView.TabIndex = 91
        lblInView.Text = "In View Count: "
        ' 
        ' tbFileName
        ' 
        tbFileName.BackColor = SystemColors.ActiveCaptionText
        tbFileName.BorderStyle = BorderStyle.None
        tbFileName.Font = New Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbFileName.ForeColor = SystemColors.HighlightText
        tbFileName.Location = New Point(287, 60)
        tbFileName.Name = "tbFileName"
        tbFileName.Size = New Size(254, 14)
        tbFileName.TabIndex = 90
        tbFileName.Text = "No file selected"
        tbFileName.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblSatCnt
        ' 
        lblSatCnt.AutoSize = True
        lblSatCnt.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSatCnt.Location = New Point(224, 22)
        lblSatCnt.Name = "lblSatCnt"
        lblSatCnt.Size = New Size(100, 16)
        lblSatCnt.TabIndex = 76
        lblSatCnt.Text = "Satellite Count: "
        ' 
        ' lblLastUpdate
        ' 
        lblLastUpdate.AutoSize = True
        lblLastUpdate.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLastUpdate.Location = New Point(4, 22)
        lblLastUpdate.Name = "lblLastUpdate"
        lblLastUpdate.Size = New Size(81, 16)
        lblLastUpdate.TabIndex = 75
        lblLastUpdate.Text = "LastUpdate: "
        ' 
        ' btnOpenFile
        ' 
        btnOpenFile.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnOpenFile.FlatStyle = FlatStyle.Flat
        btnOpenFile.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnOpenFile.ForeColor = SystemColors.HighlightText
        btnOpenFile.Location = New Point(287, 152)
        btnOpenFile.Name = "btnOpenFile"
        btnOpenFile.Size = New Size(254, 42)
        btnOpenFile.TabIndex = 61
        btnOpenFile.Text = "OPEN TLE FILE"
        btnOpenFile.UseVisualStyleBackColor = False
        ' 
        ' btnUpcomming
        ' 
        btnUpcomming.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnUpcomming.Enabled = False
        btnUpcomming.FlatStyle = FlatStyle.Flat
        btnUpcomming.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnUpcomming.ForeColor = SystemColors.HighlightText
        btnUpcomming.Location = New Point(287, 311)
        btnUpcomming.Name = "btnUpcomming"
        btnUpcomming.Size = New Size(254, 42)
        btnUpcomming.TabIndex = 59
        btnUpcomming.Text = "CURRENT AND UPCOMING"
        btnUpcomming.UseVisualStyleBackColor = False
        ' 
        ' btnLibrary
        ' 
        btnLibrary.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnLibrary.Enabled = False
        btnLibrary.FlatStyle = FlatStyle.Flat
        btnLibrary.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnLibrary.ForeColor = SystemColors.ControlLightLight
        btnLibrary.Location = New Point(287, 207)
        btnLibrary.Name = "btnLibrary"
        btnLibrary.Size = New Size(254, 42)
        btnLibrary.TabIndex = 58
        btnLibrary.Text = "CONSTELLATION LIBRARY"
        btnLibrary.UseVisualStyleBackColor = False
        ' 
        ' btnVisible
        ' 
        btnVisible.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnVisible.Enabled = False
        btnVisible.FlatStyle = FlatStyle.Flat
        btnVisible.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnVisible.ForeColor = SystemColors.HighlightText
        btnVisible.Location = New Point(287, 259)
        btnVisible.Name = "btnVisible"
        btnVisible.Size = New Size(254, 42)
        btnVisible.TabIndex = 53
        btnVisible.Text = "CURRENT VISIBLE "
        btnVisible.UseVisualStyleBackColor = False
        ' 
        ' grpSatTelemetry
        ' 
        grpSatTelemetry.BackColor = SystemColors.Desktop
        grpSatTelemetry.Controls.Add(grpSatInfo)
        grpSatTelemetry.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpSatTelemetry.ForeColor = SystemColors.HighlightText
        grpSatTelemetry.Location = New Point(10, 44)
        grpSatTelemetry.Name = "grpSatTelemetry"
        grpSatTelemetry.Size = New Size(263, 311)
        grpSatTelemetry.TabIndex = 8
        grpSatTelemetry.TabStop = False
        grpSatTelemetry.Text = "Satellite Telemetry : "
        ' 
        ' grpSatInfo
        ' 
        grpSatInfo.BackColor = SystemColors.ControlDarkDark
        grpSatInfo.Controls.Add(btnAutoTrck)
        grpSatInfo.Controls.Add(btnStopTrackingSat)
        grpSatInfo.Controls.Add(btnStartTrackingSat)
        grpSatInfo.Controls.Add(FlowLayoutPanel1)
        grpSatInfo.Dock = DockStyle.Top
        grpSatInfo.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grpSatInfo.ForeColor = SystemColors.HighlightText
        grpSatInfo.Location = New Point(3, 18)
        grpSatInfo.Name = "grpSatInfo"
        grpSatInfo.Size = New Size(257, 287)
        grpSatInfo.TabIndex = 5
        grpSatInfo.TabStop = False
        grpSatInfo.Text = "Tracking Satellite Info : "
        ' 
        ' btnAutoTrck
        ' 
        btnAutoTrck.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnAutoTrck.FlatStyle = FlatStyle.Flat
        btnAutoTrck.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnAutoTrck.ForeColor = SystemColors.HighlightText
        btnAutoTrck.Location = New Point(93, 247)
        btnAutoTrck.Name = "btnAutoTrck"
        btnAutoTrck.Size = New Size(66, 33)
        btnAutoTrck.TabIndex = 3
        btnAutoTrck.Text = "AUTO"
        btnAutoTrck.UseVisualStyleBackColor = False
        ' 
        ' btnStopTrackingSat
        ' 
        btnStopTrackingSat.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStopTrackingSat.Enabled = False
        btnStopTrackingSat.FlatStyle = FlatStyle.Flat
        btnStopTrackingSat.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnStopTrackingSat.ForeColor = SystemColors.HighlightText
        btnStopTrackingSat.Location = New Point(179, 247)
        btnStopTrackingSat.Name = "btnStopTrackingSat"
        btnStopTrackingSat.Size = New Size(66, 33)
        btnStopTrackingSat.TabIndex = 2
        btnStopTrackingSat.Text = "STOP"
        btnStopTrackingSat.UseVisualStyleBackColor = False
        ' 
        ' btnStartTrackingSat
        ' 
        btnStartTrackingSat.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStartTrackingSat.FlatStyle = FlatStyle.Flat
        btnStartTrackingSat.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnStartTrackingSat.ForeColor = SystemColors.HighlightText
        btnStartTrackingSat.Location = New Point(9, 247)
        btnStartTrackingSat.Name = "btnStartTrackingSat"
        btnStartTrackingSat.Size = New Size(66, 33)
        btnStartTrackingSat.TabIndex = 1
        btnStartTrackingSat.Text = "START"
        btnStartTrackingSat.UseVisualStyleBackColor = False
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.BackColor = SystemColors.Desktop
        FlowLayoutPanel1.Controls.Add(lblSatName)
        FlowLayoutPanel1.Controls.Add(lblSatID)
        FlowLayoutPanel1.Controls.Add(dispAOSLOSTime)
        FlowLayoutPanel1.Controls.Add(lblTopEpoc)
        FlowLayoutPanel1.Controls.Add(lblSatDec)
        FlowLayoutPanel1.Controls.Add(lblSatRange)
        FlowLayoutPanel1.Controls.Add(lblSatVel)
        FlowLayoutPanel1.Controls.Add(lblSatAOS)
        FlowLayoutPanel1.Controls.Add(lblSatLOS)
        FlowLayoutPanel1.Controls.Add(lblSatAZ)
        FlowLayoutPanel1.Controls.Add(lblSatElev)
        FlowLayoutPanel1.Controls.Add(lblSatAlt)
        FlowLayoutPanel1.Dock = DockStyle.Top
        FlowLayoutPanel1.FlowDirection = FlowDirection.TopDown
        FlowLayoutPanel1.Font = New Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FlowLayoutPanel1.ForeColor = SystemColors.HighlightText
        FlowLayoutPanel1.Location = New Point(3, 18)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(251, 223)
        FlowLayoutPanel1.TabIndex = 0
        ' 
        ' lblSatName
        ' 
        lblSatName.AutoSize = True
        lblSatName.Font = New Font("Arial", 9F)
        lblSatName.ImeMode = ImeMode.NoControl
        lblSatName.Location = New Point(3, 0)
        lblSatName.Name = "lblSatName"
        lblSatName.Size = New Size(97, 15)
        lblSatName.TabIndex = 11
        lblSatName.Text = "Satellite Name : "
        ' 
        ' lblSatID
        ' 
        lblSatID.AutoSize = True
        lblSatID.Font = New Font("Arial", 9F)
        lblSatID.ImeMode = ImeMode.NoControl
        lblSatID.Location = New Point(3, 15)
        lblSatID.Name = "lblSatID"
        lblSatID.Size = New Size(74, 15)
        lblSatID.TabIndex = 13
        lblSatID.Text = "NORAD ID : "
        ' 
        ' dispAOSLOSTime
        ' 
        dispAOSLOSTime.AutoSize = True
        dispAOSLOSTime.Font = New Font("Arial", 9F)
        dispAOSLOSTime.ImeMode = ImeMode.NoControl
        dispAOSLOSTime.Location = New Point(3, 30)
        dispAOSLOSTime.Name = "dispAOSLOSTime"
        dispAOSLOSTime.Size = New Size(98, 15)
        dispAOSLOSTime.TabIndex = 14
        dispAOSLOSTime.Text = "Until AOS : 00:00"
        ' 
        ' lblTopEpoc
        ' 
        lblTopEpoc.AutoSize = True
        lblTopEpoc.Font = New Font("Arial", 9F)
        lblTopEpoc.ImeMode = ImeMode.NoControl
        lblTopEpoc.Location = New Point(3, 45)
        lblTopEpoc.Name = "lblTopEpoc"
        lblTopEpoc.Size = New Size(68, 15)
        lblTopEpoc.TabIndex = 12
        lblTopEpoc.Text = "T +Epoch : "
        ' 
        ' lblSatDec
        ' 
        lblSatDec.AutoSize = True
        lblSatDec.Font = New Font("Arial", 9F)
        lblSatDec.ImeMode = ImeMode.NoControl
        lblSatDec.Location = New Point(3, 60)
        lblSatDec.Name = "lblSatDec"
        lblSatDec.Size = New Size(42, 15)
        lblSatDec.TabIndex = 9
        lblSatDec.Text = "DEC : "
        ' 
        ' lblSatRange
        ' 
        lblSatRange.AutoSize = True
        lblSatRange.Font = New Font("Arial", 9F)
        lblSatRange.ImeMode = ImeMode.NoControl
        lblSatRange.Location = New Point(3, 75)
        lblSatRange.Name = "lblSatRange"
        lblSatRange.Size = New Size(53, 15)
        lblSatRange.TabIndex = 5
        lblSatRange.Text = "Range : "
        ' 
        ' lblSatVel
        ' 
        lblSatVel.AutoSize = True
        lblSatVel.Font = New Font("Arial", 9F)
        lblSatVel.ImeMode = ImeMode.NoControl
        lblSatVel.Location = New Point(3, 90)
        lblSatVel.Name = "lblSatVel"
        lblSatVel.Size = New Size(56, 15)
        lblSatVel.TabIndex = 4
        lblSatVel.Text = "Velocity : "
        ' 
        ' lblSatAOS
        ' 
        lblSatAOS.AutoSize = True
        lblSatAOS.Font = New Font("Arial", 9F)
        lblSatAOS.ImeMode = ImeMode.NoControl
        lblSatAOS.Location = New Point(3, 105)
        lblSatAOS.Name = "lblSatAOS"
        lblSatAOS.Size = New Size(40, 15)
        lblSatAOS.TabIndex = 3
        lblSatAOS.Text = "AOS : "
        ' 
        ' lblSatLOS
        ' 
        lblSatLOS.AutoSize = True
        lblSatLOS.Font = New Font("Arial", 9F)
        lblSatLOS.ImeMode = ImeMode.NoControl
        lblSatLOS.Location = New Point(3, 120)
        lblSatLOS.Name = "lblSatLOS"
        lblSatLOS.Size = New Size(40, 15)
        lblSatLOS.TabIndex = 2
        lblSatLOS.Text = "LOS : "
        ' 
        ' lblSatAZ
        ' 
        lblSatAZ.AutoSize = True
        lblSatAZ.Font = New Font("Arial", 9F)
        lblSatAZ.ImeMode = ImeMode.NoControl
        lblSatAZ.Location = New Point(3, 135)
        lblSatAZ.Name = "lblSatAZ"
        lblSatAZ.Size = New Size(30, 15)
        lblSatAZ.TabIndex = 16
        lblSatAZ.Text = "AZ : "
        ' 
        ' lblSatElev
        ' 
        lblSatElev.AutoSize = True
        lblSatElev.Font = New Font("Arial", 9F)
        lblSatElev.ImeMode = ImeMode.NoControl
        lblSatElev.Location = New Point(3, 150)
        lblSatElev.Name = "lblSatElev"
        lblSatElev.Size = New Size(31, 15)
        lblSatElev.TabIndex = 17
        lblSatElev.Text = "EL : "
        ' 
        ' lblSatAlt
        ' 
        lblSatAlt.AutoSize = True
        lblSatAlt.Font = New Font("Arial", 9F)
        lblSatAlt.ImeMode = ImeMode.NoControl
        lblSatAlt.Location = New Point(3, 165)
        lblSatAlt.Name = "lblSatAlt"
        lblSatAlt.Size = New Size(36, 15)
        lblSatAlt.TabIndex = 18
        lblSatAlt.Text = "ALT : "
        ' 
        ' lblSatRA
        ' 
        lblSatRA.AutoSize = True
        lblSatRA.Font = New Font("Arial", 9F)
        lblSatRA.ImeMode = ImeMode.NoControl
        lblSatRA.Location = New Point(3, 60)
        lblSatRA.Name = "lblSatRA"
        lblSatRA.Size = New Size(31, 15)
        lblSatRA.TabIndex = 10
        lblSatRA.Text = "RA : "
        ' 
        ' lstSatVisible
        ' 
        lstSatVisible.BackColor = SystemColors.ControlDarkDark
        lstSatVisible.BorderStyle = BorderStyle.None
        lstSatVisible.Columns.AddRange(New ColumnHeader() {lstSatVisibleNames, lstSatVisibleNORADID, lstSatVisibleAOSLOSCountdown, lstSatVisibleAOSTime, lstSatVisibleLOSTime, lstSatVisibleElevation, lstSatVisibleMax, lstSatVisibleMin})
        lstSatVisible.Font = New Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstSatVisible.ForeColor = SystemColors.HighlightText
        lstSatVisible.FullRowSelect = True
        lstSatVisible.Location = New Point(478, 12)
        lstSatVisible.Margin = New Padding(2, 3, 2, 3)
        lstSatVisible.MultiSelect = False
        lstSatVisible.Name = "lstSatVisible"
        lstSatVisible.Size = New Size(866, 273)
        lstSatVisible.TabIndex = 89
        lstSatVisible.UseCompatibleStateImageBehavior = False
        lstSatVisible.View = View.Details
        lstSatVisible.Visible = False
        ' 
        ' lstSatVisibleNames
        ' 
        lstSatVisibleNames.Text = "Name"
        lstSatVisibleNames.Width = 40
        ' 
        ' lstSatVisibleNORADID
        ' 
        lstSatVisibleNORADID.Text = "NORAD ID"
        lstSatVisibleNORADID.Width = 40
        ' 
        ' lstSatVisibleAOSLOSCountdown
        ' 
        lstSatVisibleAOSLOSCountdown.Text = "AOS/LOS Countdown"
        ' 
        ' lstSatVisibleAOSTime
        ' 
        lstSatVisibleAOSTime.Text = "AOS Time :"
        lstSatVisibleAOSTime.Width = 55
        ' 
        ' lstSatVisibleLOSTime
        ' 
        lstSatVisibleLOSTime.Text = "LOS Time : "
        lstSatVisibleLOSTime.Width = 55
        ' 
        ' lstSatVisibleElevation
        ' 
        lstSatVisibleElevation.Text = "Elevation"
        lstSatVisibleElevation.Width = 30
        ' 
        ' lstSatVisibleMax
        ' 
        lstSatVisibleMax.Text = "Max"
        lstSatVisibleMax.Width = 33
        ' 
        ' lstSatVisibleMin
        ' 
        lstSatVisibleMin.Text = "Min"
        lstSatVisibleMin.Width = 32
        ' 
        ' btnPredict
        ' 
        btnPredict.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnPredict.Enabled = False
        btnPredict.FlatStyle = FlatStyle.Flat
        btnPredict.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnPredict.ForeColor = SystemColors.HighlightText
        btnPredict.Location = New Point(13980, 608)
        btnPredict.Name = "btnPredict"
        btnPredict.Size = New Size(254, 42)
        btnPredict.TabIndex = 60
        btnPredict.Text = "PASS PREDICTIONS"
        btnPredict.UseVisualStyleBackColor = False
        ' 
        ' gbImage
        ' 
        gbImage.BackColor = SystemColors.GradientInactiveCaption
        gbImage.BackgroundImage = CType(resources.GetObject("gbImage.BackgroundImage"), Image)
        gbImage.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbImage.Location = New Point(6720, 832)
        gbImage.Name = "gbImage"
        gbImage.Size = New Size(507, 498)
        gbImage.TabIndex = 87
        gbImage.TabStop = False
        gbImage.Visible = False
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        GroupBox4.Controls.Add(btnSunTrack)
        GroupBox4.Controls.Add(btnSmlc)
        GroupBox4.Controls.Add(btnGPS)
        GroupBox4.Controls.Add(btnLog)
        GroupBox4.Controls.Add(btnExit)
        GroupBox4.Controls.Add(btnMan)
        GroupBox4.Controls.Add(btnStop)
        GroupBox4.Controls.Add(btnTrack)
        GroupBox4.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox4.ForeColor = SystemColors.HighlightText
        GroupBox4.Location = New Point(4, 669)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(467, 107)
        GroupBox4.TabIndex = 88
        GroupBox4.TabStop = False
        GroupBox4.Text = "GUI COMMAND"
        ' 
        ' btnSunTrack
        ' 
        btnSunTrack.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSunTrack.FlatStyle = FlatStyle.Flat
        btnSunTrack.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSunTrack.ForeColor = SystemColors.HighlightText
        btnSunTrack.Location = New Point(123, 66)
        btnSunTrack.Name = "btnSunTrack"
        btnSunTrack.Size = New Size(108, 30)
        btnSunTrack.TabIndex = 65
        btnSunTrack.Text = "SUNTRK"
        btnSunTrack.UseVisualStyleBackColor = False
        ' 
        ' btnSmlc
        ' 
        btnSmlc.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSmlc.FlatStyle = FlatStyle.Flat
        btnSmlc.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSmlc.ForeColor = SystemColors.HighlightText
        btnSmlc.Location = New Point(371, 25)
        btnSmlc.Name = "btnSmlc"
        btnSmlc.Size = New Size(96, 30)
        btnSmlc.TabIndex = 64
        btnSmlc.Text = "ANTENNA"
        btnSmlc.UseVisualStyleBackColor = False
        ' 
        ' btnGPS
        ' 
        btnGPS.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnGPS.FlatStyle = FlatStyle.Flat
        btnGPS.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnGPS.ForeColor = SystemColors.HighlightText
        btnGPS.Location = New Point(6, 69)
        btnGPS.Name = "btnGPS"
        btnGPS.Size = New Size(104, 27)
        btnGPS.TabIndex = 62
        btnGPS.Text = "LOC/SAT/IRU"
        btnGPS.UseVisualStyleBackColor = False
        ' 
        ' btnLog
        ' 
        btnLog.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnLog.FlatStyle = FlatStyle.Flat
        btnLog.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnLog.ForeColor = SystemColors.HighlightText
        btnLog.Location = New Point(242, 69)
        btnLog.Name = "btnLog"
        btnLog.Size = New Size(119, 27)
        btnLog.TabIndex = 61
        btnLog.Text = " LOG DATA"
        btnLog.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Silver
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnExit.ForeColor = SystemColors.Desktop
        btnExit.Location = New Point(370, 69)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(90, 27)
        btnExit.TabIndex = 53
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnMan
        ' 
        btnMan.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnMan.FlatStyle = FlatStyle.Flat
        btnMan.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnMan.ForeColor = SystemColors.HighlightText
        btnMan.Location = New Point(6, 25)
        btnMan.Name = "btnMan"
        btnMan.Size = New Size(106, 30)
        btnMan.TabIndex = 49
        btnMan.Text = "POINT"
        btnMan.UseVisualStyleBackColor = False
        ' 
        ' btnStop
        ' 
        btnStop.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStop.FlatStyle = FlatStyle.Flat
        btnStop.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnStop.ForeColor = SystemColors.HighlightText
        btnStop.Location = New Point(242, 25)
        btnStop.Name = "btnStop"
        btnStop.Size = New Size(119, 30)
        btnStop.TabIndex = 51
        btnStop.Text = "STANDBY"
        btnStop.UseVisualStyleBackColor = False
        ' 
        ' btnTrack
        ' 
        btnTrack.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnTrack.FlatStyle = FlatStyle.Flat
        btnTrack.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTrack.ForeColor = SystemColors.HighlightText
        btnTrack.Location = New Point(123, 25)
        btnTrack.Name = "btnTrack"
        btnTrack.Size = New Size(108, 30)
        btnTrack.TabIndex = 50
        btnTrack.Text = "TRACK"
        btnTrack.UseVisualStyleBackColor = False
        ' 
        ' btnRunTest
        ' 
        btnRunTest.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnRunTest.FlatStyle = FlatStyle.Flat
        btnRunTest.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnRunTest.ForeColor = SystemColors.HighlightText
        btnRunTest.Location = New Point(19, 120)
        btnRunTest.Name = "btnRunTest"
        btnRunTest.Size = New Size(158, 27)
        btnRunTest.TabIndex = 63
        btnRunTest.Text = "DEMO"
        btnRunTest.UseVisualStyleBackColor = False
        ' 
        ' btnStow
        ' 
        btnStow.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStow.FlatStyle = FlatStyle.Flat
        btnStow.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnStow.ForeColor = SystemColors.HighlightText
        btnStow.Location = New Point(197, 74)
        btnStow.Name = "btnStow"
        btnStow.Size = New Size(158, 30)
        btnStow.TabIndex = 60
        btnStow.Text = "STOW"
        btnStow.UseVisualStyleBackColor = False
        ' 
        ' stsStripLblLibrarySatCount
        ' 
        stsStripLblLibrarySatCount.Name = "stsStripLblLibrarySatCount"
        stsStripLblLibrarySatCount.Size = New Size(23, 23)
        ' 
        ' stsStripLblLibraryLastUpdate
        ' 
        stsStripLblLibraryLastUpdate.Name = "stsStripLblLibraryLastUpdate"
        stsStripLblLibraryLastUpdate.Size = New Size(85, 17)
        stsStripLblLibraryLastUpdate.Text = "Last Updated : "
        ' 
        ' lbAcuSats
        ' 
        lbAcuSats.FormattingEnabled = True
        lbAcuSats.ItemHeight = 12
        lbAcuSats.Location = New Point(18970, 28)
        lbAcuSats.Name = "lbAcuSats"
        lbAcuSats.Size = New Size(534, 184)
        lbAcuSats.TabIndex = 91
        lbAcuSats.Visible = False
        ' 
        ' btnDemoRun
        ' 
        btnDemoRun.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnDemoRun.FlatStyle = FlatStyle.Flat
        btnDemoRun.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnDemoRun.ForeColor = SystemColors.HighlightText
        btnDemoRun.Location = New Point(395, 173)
        btnDemoRun.Name = "btnDemoRun"
        btnDemoRun.Size = New Size(138, 24)
        btnDemoRun.TabIndex = 14
        btnDemoRun.Text = "RUN DEMO"
        btnDemoRun.UseVisualStyleBackColor = False
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label25.Location = New Point(22, 117)
        Label25.Name = "Label25"
        Label25.Size = New Size(169, 19)
        Label25.TabIndex = 15
        Label25.Text = "X Axis Demo Velocity"
        ' 
        ' tb_X_Demo_Vel
        ' 
        tb_X_Demo_Vel.BackColor = SystemColors.Desktop
        tb_X_Demo_Vel.BorderStyle = BorderStyle.None
        tb_X_Demo_Vel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_X_Demo_Vel.ForeColor = SystemColors.HighlightText
        tb_X_Demo_Vel.Location = New Point(201, 118)
        tb_X_Demo_Vel.Name = "tb_X_Demo_Vel"
        tb_X_Demo_Vel.Size = New Size(70, 19)
        tb_X_Demo_Vel.TabIndex = 16
        tb_X_Demo_Vel.Text = "5.0"
        tb_X_Demo_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label20.Location = New Point(290, 117)
        Label20.Name = "Label20"
        Label20.Size = New Size(168, 19)
        Label20.TabIndex = 19
        Label20.Text = "Y Axis Demo Velocity"
        ' 
        ' tb_Y_Demo_Vel
        ' 
        tb_Y_Demo_Vel.BackColor = SystemColors.Desktop
        tb_Y_Demo_Vel.BorderStyle = BorderStyle.None
        tb_Y_Demo_Vel.Font = New Font("Arial", 12F, FontStyle.Bold)
        tb_Y_Demo_Vel.ForeColor = SystemColors.HighlightText
        tb_Y_Demo_Vel.Location = New Point(468, 118)
        tb_Y_Demo_Vel.Name = "tb_Y_Demo_Vel"
        tb_Y_Demo_Vel.Size = New Size(70, 19)
        tb_Y_Demo_Vel.TabIndex = 20
        tb_Y_Demo_Vel.Text = "5.0"
        tb_Y_Demo_Vel.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnDemoExit
        ' 
        btnDemoExit.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnDemoExit.FlatStyle = FlatStyle.Flat
        btnDemoExit.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnDemoExit.ForeColor = SystemColors.HighlightText
        btnDemoExit.Location = New Point(17, 173)
        btnDemoExit.Name = "btnDemoExit"
        btnDemoExit.Size = New Size(138, 24)
        btnDemoExit.TabIndex = 58
        btnDemoExit.Text = "CLOSE"
        btnDemoExit.UseVisualStyleBackColor = False
        ' 
        ' gbDemo
        ' 
        gbDemo.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbDemo.Controls.Add(tbDemoStopTime)
        gbDemo.Controls.Add(tbDemoStartTime)
        gbDemo.Controls.Add(Label84)
        gbDemo.Controls.Add(Label67)
        gbDemo.Controls.Add(tbDemoRound)
        gbDemo.Controls.Add(Label48)
        gbDemo.Controls.Add(tbDemoStep)
        gbDemo.Controls.Add(Label57)
        gbDemo.Controls.Add(btnDemoStop)
        gbDemo.Controls.Add(btnDemoExit)
        gbDemo.Controls.Add(tb_Y_Demo_Vel)
        gbDemo.Controls.Add(Label20)
        gbDemo.Controls.Add(tb_X_Demo_Vel)
        gbDemo.Controls.Add(Label25)
        gbDemo.Controls.Add(btnDemoRun)
        gbDemo.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbDemo.ForeColor = SystemColors.HighlightText
        gbDemo.Location = New Point(4770, 667)
        gbDemo.Name = "gbDemo"
        gbDemo.Size = New Size(553, 208)
        gbDemo.TabIndex = 93
        gbDemo.TabStop = False
        gbDemo.Text = "SET DEMO VELOCIYIES"
        gbDemo.Visible = False
        ' 
        ' tbDemoStopTime
        ' 
        tbDemoStopTime.BackColor = SystemColors.ActiveCaptionText
        tbDemoStopTime.BorderStyle = BorderStyle.None
        tbDemoStopTime.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        tbDemoStopTime.ForeColor = SystemColors.HighlightText
        tbDemoStopTime.Location = New Point(436, 38)
        tbDemoStopTime.Multiline = True
        tbDemoStopTime.Name = "tbDemoStopTime"
        tbDemoStopTime.Size = New Size(97, 22)
        tbDemoStopTime.TabIndex = 122
        tbDemoStopTime.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbDemoStartTime
        ' 
        tbDemoStartTime.BackColor = SystemColors.ActiveCaptionText
        tbDemoStartTime.BorderStyle = BorderStyle.None
        tbDemoStartTime.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        tbDemoStartTime.ForeColor = SystemColors.HighlightText
        tbDemoStartTime.Location = New Point(132, 38)
        tbDemoStartTime.Multiline = True
        tbDemoStartTime.Name = "tbDemoStartTime"
        tbDemoStartTime.Size = New Size(97, 22)
        tbDemoStartTime.TabIndex = 120
        tbDemoStartTime.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label84
        ' 
        Label84.AutoSize = True
        Label84.Location = New Point(326, 38)
        Label84.Name = "Label84"
        Label84.Size = New Size(91, 18)
        Label84.TabIndex = 121
        Label84.Text = "STOP TIME"
        ' 
        ' Label67
        ' 
        Label67.AutoSize = True
        Label67.Location = New Point(22, 38)
        Label67.Name = "Label67"
        Label67.Size = New Size(98, 18)
        Label67.TabIndex = 119
        Label67.Text = "START TIME"
        ' 
        ' tbDemoRound
        ' 
        tbDemoRound.BackColor = SystemColors.ActiveCaptionText
        tbDemoRound.BorderStyle = BorderStyle.None
        tbDemoRound.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        tbDemoRound.ForeColor = SystemColors.HighlightText
        tbDemoRound.Location = New Point(330, 77)
        tbDemoRound.Multiline = True
        tbDemoRound.Name = "tbDemoRound"
        tbDemoRound.Size = New Size(51, 22)
        tbDemoRound.TabIndex = 118
        tbDemoRound.Text = "0"
        tbDemoRound.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label48
        ' 
        Label48.AutoSize = True
        Label48.Location = New Point(260, 77)
        Label48.Name = "Label48"
        Label48.Size = New Size(64, 18)
        Label48.TabIndex = 117
        Label48.Text = "ROUND"
        ' 
        ' tbDemoStep
        ' 
        tbDemoStep.BackColor = SystemColors.ActiveCaptionText
        tbDemoStep.BorderStyle = BorderStyle.None
        tbDemoStep.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        tbDemoStep.ForeColor = SystemColors.HighlightText
        tbDemoStep.Location = New Point(179, 77)
        tbDemoStep.Multiline = True
        tbDemoStep.Name = "tbDemoStep"
        tbDemoStep.Size = New Size(51, 22)
        tbDemoStep.TabIndex = 116
        tbDemoStep.Text = "0"
        tbDemoStep.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label57
        ' 
        Label57.AutoSize = True
        Label57.Location = New Point(124, 77)
        Label57.Name = "Label57"
        Label57.Size = New Size(48, 18)
        Label57.TabIndex = 115
        Label57.Text = "STEP"
        ' 
        ' btnDemoStop
        ' 
        btnDemoStop.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnDemoStop.FlatStyle = FlatStyle.Flat
        btnDemoStop.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnDemoStop.ForeColor = SystemColors.HighlightText
        btnDemoStop.Location = New Point(206, 173)
        btnDemoStop.Name = "btnDemoStop"
        btnDemoStop.Size = New Size(138, 24)
        btnDemoStop.TabIndex = 59
        btnDemoStop.Text = "STOP DEMO"
        btnDemoStop.UseVisualStyleBackColor = False
        ' 
        ' gbLog
        ' 
        gbLog.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        gbLog.Controls.Add(tbLogSize)
        gbLog.Controls.Add(Label26)
        gbLog.Controls.Add(btnViewLog)
        gbLog.Controls.Add(btnCloseLog)
        gbLog.Controls.Add(tbLogFile)
        gbLog.Controls.Add(Label27)
        gbLog.Controls.Add(btnStartLog)
        gbLog.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbLog.ForeColor = SystemColors.HighlightText
        gbLog.Location = New Point(4800, 672)
        gbLog.Name = "gbLog"
        gbLog.Size = New Size(553, 207)
        gbLog.TabIndex = 94
        gbLog.TabStop = False
        gbLog.Text = "ACU DATA LOGGING"
        gbLog.Visible = False
        ' 
        ' tbLogSize
        ' 
        tbLogSize.BackColor = SystemColors.Desktop
        tbLogSize.BorderStyle = BorderStyle.None
        tbLogSize.ForeColor = SystemColors.HighlightText
        tbLogSize.Location = New Point(290, 87)
        tbLogSize.Name = "tbLogSize"
        tbLogSize.Size = New Size(80, 19)
        tbLogSize.TabIndex = 61
        tbLogSize.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(238, 87)
        Label26.Name = "Label26"
        Label26.Size = New Size(30, 19)
        Label26.TabIndex = 60
        Label26.Text = "kB"
        ' 
        ' btnViewLog
        ' 
        btnViewLog.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnViewLog.FlatStyle = FlatStyle.Flat
        btnViewLog.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnViewLog.ForeColor = SystemColors.HighlightText
        btnViewLog.Location = New Point(201, 167)
        btnViewLog.Name = "btnViewLog"
        btnViewLog.Size = New Size(138, 30)
        btnViewLog.TabIndex = 59
        btnViewLog.Text = "VIEW LOG"
        btnViewLog.UseVisualStyleBackColor = False
        ' 
        ' btnCloseLog
        ' 
        btnCloseLog.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCloseLog.FlatStyle = FlatStyle.Flat
        btnCloseLog.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnCloseLog.ForeColor = SystemColors.HighlightText
        btnCloseLog.Location = New Point(34, 167)
        btnCloseLog.Name = "btnCloseLog"
        btnCloseLog.Size = New Size(138, 30)
        btnCloseLog.TabIndex = 58
        btnCloseLog.Text = "CLOSE"
        btnCloseLog.UseVisualStyleBackColor = False
        ' 
        ' tbLogFile
        ' 
        tbLogFile.BackColor = SystemColors.Desktop
        tbLogFile.BorderStyle = BorderStyle.None
        tbLogFile.ForeColor = SystemColors.HighlightText
        tbLogFile.Location = New Point(151, 41)
        tbLogFile.Name = "tbLogFile"
        tbLogFile.Size = New Size(374, 19)
        tbLogFile.TabIndex = 20
        tbLogFile.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(6, 41)
        Label27.Name = "Label27"
        Label27.Size = New Size(141, 19)
        Label27.TabIndex = 19
        Label27.Text = "Log File Location"
        ' 
        ' btnStartLog
        ' 
        btnStartLog.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStartLog.FlatStyle = FlatStyle.Flat
        btnStartLog.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btnStartLog.ForeColor = SystemColors.HighlightText
        btnStartLog.Location = New Point(370, 164)
        btnStartLog.Name = "btnStartLog"
        btnStartLog.Size = New Size(138, 30)
        btnStartLog.TabIndex = 14
        btnStartLog.Text = "START LOG"
        btnStartLog.UseVisualStyleBackColor = False
        ' 
        ' picBox
        ' 
        picBox.BackgroundImage = CType(resources.GetObject("picBox.BackgroundImage"), Image)
        picBox.BackgroundImageLayout = ImageLayout.Center
        picBox.Location = New Point(477, 671)
        picBox.Name = "picBox"
        picBox.Size = New Size(556, 209)
        picBox.TabIndex = 95
        picBox.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Button1.ForeColor = SystemColors.HighlightText
        Button1.Location = New Point(187, 169)
        Button1.Name = "Button1"
        Button1.Size = New Size(184, 30)
        Button1.TabIndex = 58
        Button1.Text = "CLOSE"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' gbSMLC
        ' 
        gbSMLC.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbSMLC.Controls.Add(Button2)
        gbSMLC.Controls.Add(btnXY_Offsets)
        gbSMLC.Controls.Add(btnBBordnerOpen)
        gbSMLC.Controls.Add(btnTest)
        gbSMLC.Controls.Add(btnStep)
        gbSMLC.Controls.Add(btnRunTest)
        gbSMLC.Controls.Add(btnInventory)
        gbSMLC.Controls.Add(btnSmlcSoftReset)
        gbSMLC.Controls.Add(btnAcu2SmlcCntrl)
        gbSMLC.Controls.Add(Button1)
        gbSMLC.Controls.Add(btnStow)
        gbSMLC.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbSMLC.ForeColor = SystemColors.HighlightText
        gbSMLC.Location = New Point(4770, 669)
        gbSMLC.Name = "gbSMLC"
        gbSMLC.Size = New Size(553, 207)
        gbSMLC.TabIndex = 96
        gbSMLC.TabStop = False
        gbSMLC.Text = "SMLC CONTROL"
        gbSMLC.Visible = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Button2.ForeColor = SystemColors.HighlightText
        Button2.Location = New Point(468, 167)
        Button2.Name = "Button2"
        Button2.Size = New Size(66, 30)
        Button2.TabIndex = 68
        Button2.Text = "CHART"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' btnXY_Offsets
        ' 
        btnXY_Offsets.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnXY_Offsets.FlatStyle = FlatStyle.Flat
        btnXY_Offsets.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnXY_Offsets.ForeColor = SystemColors.HighlightText
        btnXY_Offsets.Location = New Point(376, 118)
        btnXY_Offsets.Name = "btnXY_Offsets"
        btnXY_Offsets.Size = New Size(158, 30)
        btnXY_Offsets.TabIndex = 67
        btnXY_Offsets.Text = "X/Y OFFSETS"
        btnXY_Offsets.UseVisualStyleBackColor = False
        ' 
        ' btnBBordnerOpen
        ' 
        btnBBordnerOpen.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnBBordnerOpen.FlatStyle = FlatStyle.Flat
        btnBBordnerOpen.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBBordnerOpen.ForeColor = SystemColors.HighlightText
        btnBBordnerOpen.Location = New Point(376, 30)
        btnBBordnerOpen.Name = "btnBBordnerOpen"
        btnBBordnerOpen.Size = New Size(158, 30)
        btnBBordnerOpen.TabIndex = 66
        btnBBordnerOpen.Text = "TUNING"
        btnBBordnerOpen.UseVisualStyleBackColor = False
        ' 
        ' btnTest
        ' 
        btnTest.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnTest.FlatStyle = FlatStyle.Flat
        btnTest.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTest.ForeColor = SystemColors.HighlightText
        btnTest.Location = New Point(376, 74)
        btnTest.Name = "btnTest"
        btnTest.Size = New Size(158, 30)
        btnTest.TabIndex = 65
        btnTest.Text = "ICD TEST"
        btnTest.UseVisualStyleBackColor = False
        ' 
        ' btnStep
        ' 
        btnStep.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnStep.FlatStyle = FlatStyle.Flat
        btnStep.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnStep.ForeColor = SystemColors.HighlightText
        btnStep.Location = New Point(197, 118)
        btnStep.Name = "btnStep"
        btnStep.Size = New Size(158, 30)
        btnStep.TabIndex = 64
        btnStep.Text = "AZ/EL OFFSETS"
        btnStep.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnInventory.ForeColor = SystemColors.HighlightText
        btnInventory.Location = New Point(197, 30)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(158, 30)
        btnInventory.TabIndex = 63
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' btnSmlcSoftReset
        ' 
        btnSmlcSoftReset.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSmlcSoftReset.FlatStyle = FlatStyle.Flat
        btnSmlcSoftReset.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSmlcSoftReset.ForeColor = SystemColors.HighlightText
        btnSmlcSoftReset.Location = New Point(19, 30)
        btnSmlcSoftReset.Name = "btnSmlcSoftReset"
        btnSmlcSoftReset.Size = New Size(158, 30)
        btnSmlcSoftReset.TabIndex = 62
        btnSmlcSoftReset.Text = "ANT SOFT ENABLE"
        btnSmlcSoftReset.UseVisualStyleBackColor = False
        ' 
        ' btnAcu2SmlcCntrl
        ' 
        btnAcu2SmlcCntrl.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnAcu2SmlcCntrl.FlatStyle = FlatStyle.Flat
        btnAcu2SmlcCntrl.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnAcu2SmlcCntrl.ForeColor = SystemColors.HighlightText
        btnAcu2SmlcCntrl.Location = New Point(19, 75)
        btnAcu2SmlcCntrl.Name = "btnAcu2SmlcCntrl"
        btnAcu2SmlcCntrl.Size = New Size(158, 30)
        btnAcu2SmlcCntrl.TabIndex = 61
        btnAcu2SmlcCntrl.Text = "ACU TO WEB CNRL"
        btnAcu2SmlcCntrl.UseVisualStyleBackColor = False
        ' 
        ' gbInventory
        ' 
        gbInventory.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbInventory.Controls.Add(Label56)
        gbInventory.Controls.Add(TextBox1)
        gbInventory.Controls.Add(GroupBox9)
        gbInventory.Controls.Add(Label41)
        gbInventory.Controls.Add(btnReadInv)
        gbInventory.Controls.Add(tbInvRead)
        gbInventory.Controls.Add(btnExitInv)
        gbInventory.Controls.Add(btnWriteInv)
        gbInventory.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbInventory.ForeColor = SystemColors.HighlightText
        gbInventory.Location = New Point(4770, 669)
        gbInventory.Name = "gbInventory"
        gbInventory.Size = New Size(553, 210)
        gbInventory.TabIndex = 98
        gbInventory.TabStop = False
        gbInventory.Text = "INVENTORY"
        gbInventory.Visible = False
        ' 
        ' Label56
        ' 
        Label56.AutoSize = True
        Label56.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label56.ForeColor = Color.White
        Label56.Location = New Point(74, 85)
        Label56.Name = "Label56"
        Label56.Size = New Size(76, 19)
        Label56.TabIndex = 105
        Label56.Text = "FORMAT"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = SystemColors.ActiveCaptionText
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Enabled = False
        TextBox1.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1.ForeColor = SystemColors.HighlightText
        TextBox1.Location = New Point(17, 109)
        TextBox1.Margin = New Padding(3, 6, 3, 3)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(213, 24)
        TextBox1.TabIndex = 104
        TextBox1.Text = "REL. DATE_REL.NUM_ACU SN"
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' GroupBox9
        ' 
        GroupBox9.Controls.Add(Label46)
        GroupBox9.Controls.Add(tbSN)
        GroupBox9.Controls.Add(Label45)
        GroupBox9.Controls.Add(tbVer)
        GroupBox9.Controls.Add(Label44)
        GroupBox9.Controls.Add(tbYear)
        GroupBox9.Controls.Add(Label43)
        GroupBox9.Controls.Add(tbMonth)
        GroupBox9.Controls.Add(Label42)
        GroupBox9.Controls.Add(tbDay)
        GroupBox9.ForeColor = SystemColors.HighlightText
        GroupBox9.Location = New Point(236, 25)
        GroupBox9.Name = "GroupBox9"
        GroupBox9.Size = New Size(297, 116)
        GroupBox9.TabIndex = 103
        GroupBox9.TabStop = False
        GroupBox9.Text = "NEW INVENTORY"
        ' 
        ' Label46
        ' 
        Label46.AutoSize = True
        Label46.Location = New Point(152, 55)
        Label46.Name = "Label46"
        Label46.Size = New Size(64, 18)
        Label46.TabIndex = 109
        Label46.Text = "ACU SN"
        ' 
        ' tbSN
        ' 
        tbSN.BackColor = SystemColors.ActiveCaptionText
        tbSN.BorderStyle = BorderStyle.None
        tbSN.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbSN.ForeColor = SystemColors.HighlightText
        tbSN.Location = New Point(224, 53)
        tbSN.Multiline = True
        tbSN.Name = "tbSN"
        tbSN.Size = New Size(51, 20)
        tbSN.TabIndex = 108
        tbSN.Text = "000"
        tbSN.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label45
        ' 
        Label45.AutoSize = True
        Label45.Location = New Point(152, 26)
        Label45.Name = "Label45"
        Label45.Size = New Size(66, 18)
        Label45.TabIndex = 107
        Label45.Text = "Release"
        ' 
        ' tbVer
        ' 
        tbVer.BackColor = SystemColors.ActiveCaptionText
        tbVer.BorderStyle = BorderStyle.None
        tbVer.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbVer.ForeColor = SystemColors.HighlightText
        tbVer.Location = New Point(224, 24)
        tbVer.Multiline = True
        tbVer.Name = "tbVer"
        tbVer.Size = New Size(51, 20)
        tbVer.TabIndex = 106
        tbVer.Text = "000"
        tbVer.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label44
        ' 
        Label44.AutoSize = True
        Label44.Location = New Point(15, 80)
        Label44.Name = "Label44"
        Label44.Size = New Size(40, 18)
        Label44.TabIndex = 105
        Label44.Text = "Year"
        ' 
        ' tbYear
        ' 
        tbYear.BackColor = SystemColors.ActiveCaptionText
        tbYear.BorderStyle = BorderStyle.None
        tbYear.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbYear.ForeColor = SystemColors.HighlightText
        tbYear.Location = New Point(72, 82)
        tbYear.Multiline = True
        tbYear.Name = "tbYear"
        tbYear.Size = New Size(51, 20)
        tbYear.TabIndex = 104
        tbYear.Text = "YY"
        tbYear.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label43
        ' 
        Label43.AutoSize = True
        Label43.Location = New Point(15, 52)
        Label43.Name = "Label43"
        Label43.Size = New Size(53, 18)
        Label43.TabIndex = 103
        Label43.Text = "Month"
        ' 
        ' tbMonth
        ' 
        tbMonth.BackColor = SystemColors.ActiveCaptionText
        tbMonth.BorderStyle = BorderStyle.None
        tbMonth.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbMonth.ForeColor = SystemColors.HighlightText
        tbMonth.Location = New Point(72, 54)
        tbMonth.Multiline = True
        tbMonth.Name = "tbMonth"
        tbMonth.Size = New Size(51, 20)
        tbMonth.TabIndex = 102
        tbMonth.Text = "MM"
        tbMonth.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label42
        ' 
        Label42.AutoSize = True
        Label42.Location = New Point(15, 24)
        Label42.Name = "Label42"
        Label42.Size = New Size(34, 18)
        Label42.TabIndex = 101
        Label42.Text = "Day"
        ' 
        ' Label41
        ' 
        Label41.AutoSize = True
        Label41.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label41.ForeColor = Color.White
        Label41.Location = New Point(62, 30)
        Label41.Name = "Label41"
        Label41.Size = New Size(90, 19)
        Label41.TabIndex = 101
        Label41.Text = "CURRENT"
        ' 
        ' btnReadInv
        ' 
        btnReadInv.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnReadInv.FlatStyle = FlatStyle.Flat
        btnReadInv.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnReadInv.ForeColor = SystemColors.HighlightText
        btnReadInv.Location = New Point(34, 169)
        btnReadInv.Name = "btnReadInv"
        btnReadInv.Size = New Size(154, 30)
        btnReadInv.TabIndex = 99
        btnReadInv.Text = "READ"
        btnReadInv.UseVisualStyleBackColor = False
        ' 
        ' tbInvRead
        ' 
        tbInvRead.BackColor = SystemColors.ActiveCaptionText
        tbInvRead.BorderStyle = BorderStyle.None
        tbInvRead.Enabled = False
        tbInvRead.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbInvRead.ForeColor = SystemColors.HighlightText
        tbInvRead.Location = New Point(17, 50)
        tbInvRead.Margin = New Padding(3, 6, 3, 3)
        tbInvRead.Multiline = True
        tbInvRead.Name = "tbInvRead"
        tbInvRead.Size = New Size(198, 24)
        tbInvRead.TabIndex = 98
        tbInvRead.Text = "CURRENT INVENTORY"
        tbInvRead.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnExitInv
        ' 
        btnExitInv.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnExitInv.FlatStyle = FlatStyle.Flat
        btnExitInv.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnExitInv.ForeColor = SystemColors.HighlightText
        btnExitInv.Location = New Point(207, 169)
        btnExitInv.Name = "btnExitInv"
        btnExitInv.Size = New Size(154, 30)
        btnExitInv.TabIndex = 58
        btnExitInv.Text = "CLOSE"
        btnExitInv.UseVisualStyleBackColor = False
        ' 
        ' btnWriteInv
        ' 
        btnWriteInv.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnWriteInv.FlatStyle = FlatStyle.Flat
        btnWriteInv.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnWriteInv.ForeColor = SystemColors.HighlightText
        btnWriteInv.Location = New Point(379, 169)
        btnWriteInv.Name = "btnWriteInv"
        btnWriteInv.Size = New Size(154, 30)
        btnWriteInv.TabIndex = 60
        btnWriteInv.Text = "WRITE"
        btnWriteInv.UseVisualStyleBackColor = False
        ' 
        ' gbAZEL_Offsets_Set
        ' 
        gbAZEL_Offsets_Set.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbAZEL_Offsets_Set.Controls.Add(Label47)
        gbAZEL_Offsets_Set.Controls.Add(tbSNR)
        gbAZEL_Offsets_Set.Controls.Add(btnElOff2Zero)
        gbAZEL_Offsets_Set.Controls.Add(btnAzOff2Zero)
        gbAZEL_Offsets_Set.Controls.Add(btnCW)
        gbAZEL_Offsets_Set.Controls.Add(btnCCW)
        gbAZEL_Offsets_Set.Controls.Add(btnDN)
        gbAZEL_Offsets_Set.Controls.Add(btnUP)
        gbAZEL_Offsets_Set.Controls.Add(Label58)
        gbAZEL_Offsets_Set.Controls.Add(tbAzOff)
        gbAZEL_Offsets_Set.Controls.Add(Label59)
        gbAZEL_Offsets_Set.Controls.Add(btnCloseStep)
        gbAZEL_Offsets_Set.Controls.Add(tbElOff)
        gbAZEL_Offsets_Set.Controls.Add(Label60)
        gbAZEL_Offsets_Set.Controls.Add(tbAzStep)
        gbAZEL_Offsets_Set.Controls.Add(tbElStep)
        gbAZEL_Offsets_Set.Controls.Add(Label62)
        gbAZEL_Offsets_Set.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbAZEL_Offsets_Set.ForeColor = SystemColors.HighlightText
        gbAZEL_Offsets_Set.Location = New Point(4770, 671)
        gbAZEL_Offsets_Set.Name = "gbAZEL_Offsets_Set"
        gbAZEL_Offsets_Set.Size = New Size(536, 209)
        gbAZEL_Offsets_Set.TabIndex = 99
        gbAZEL_Offsets_Set.TabStop = False
        gbAZEL_Offsets_Set.Text = "AZ/EL OFFSETS SET"
        gbAZEL_Offsets_Set.Visible = False
        ' 
        ' Label47
        ' 
        Label47.AutoSize = True
        Label47.Location = New Point(14, 122)
        Label47.Name = "Label47"
        Label47.Size = New Size(40, 18)
        Label47.TabIndex = 117
        Label47.Text = "SNR"
        ' 
        ' tbSNR
        ' 
        tbSNR.BackColor = SystemColors.ActiveCaptionText
        tbSNR.BorderStyle = BorderStyle.None
        tbSNR.Font = New Font("Arial", 12F, FontStyle.Bold)
        tbSNR.ForeColor = SystemColors.HighlightText
        tbSNR.Location = New Point(62, 121)
        tbSNR.Multiline = True
        tbSNR.Name = "tbSNR"
        tbSNR.Size = New Size(73, 20)
        tbSNR.TabIndex = 116
        tbSNR.Text = "00.00"
        tbSNR.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnElOff2Zero
        ' 
        btnElOff2Zero.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnElOff2Zero.FlatStyle = FlatStyle.Flat
        btnElOff2Zero.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnElOff2Zero.ForeColor = SystemColors.HighlightText
        btnElOff2Zero.Location = New Point(376, 166)
        btnElOff2Zero.Name = "btnElOff2Zero"
        btnElOff2Zero.Size = New Size(131, 30)
        btnElOff2Zero.TabIndex = 115
        btnElOff2Zero.Text = "SET EL OFF to 0.0"
        btnElOff2Zero.UseVisualStyleBackColor = False
        ' 
        ' btnAzOff2Zero
        ' 
        btnAzOff2Zero.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnAzOff2Zero.FlatStyle = FlatStyle.Flat
        btnAzOff2Zero.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnAzOff2Zero.ForeColor = SystemColors.HighlightText
        btnAzOff2Zero.Location = New Point(28, 166)
        btnAzOff2Zero.Name = "btnAzOff2Zero"
        btnAzOff2Zero.Size = New Size(131, 30)
        btnAzOff2Zero.TabIndex = 114
        btnAzOff2Zero.Text = "SET AZ OFF to 0.0"
        btnAzOff2Zero.UseVisualStyleBackColor = False
        ' 
        ' btnCW
        ' 
        btnCW.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCW.FlatStyle = FlatStyle.Flat
        btnCW.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnCW.ForeColor = SystemColors.HighlightText
        btnCW.Location = New Point(318, 85)
        btnCW.Name = "btnCW"
        btnCW.Size = New Size(66, 30)
        btnCW.TabIndex = 113
        btnCW.Text = "CW"
        btnCW.UseVisualStyleBackColor = False
        ' 
        ' btnCCW
        ' 
        btnCCW.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCCW.FlatStyle = FlatStyle.Flat
        btnCCW.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnCCW.ForeColor = SystemColors.HighlightText
        btnCCW.Location = New Point(164, 85)
        btnCCW.Name = "btnCCW"
        btnCCW.Size = New Size(64, 30)
        btnCCW.TabIndex = 112
        btnCCW.Text = "CCW"
        btnCCW.UseVisualStyleBackColor = False
        ' 
        ' btnDN
        ' 
        btnDN.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnDN.FlatStyle = FlatStyle.Flat
        btnDN.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnDN.ForeColor = SystemColors.HighlightText
        btnDN.Location = New Point(249, 116)
        btnDN.Name = "btnDN"
        btnDN.Size = New Size(43, 30)
        btnDN.TabIndex = 111
        btnDN.Text = "DN"
        btnDN.UseVisualStyleBackColor = False
        ' 
        ' btnUP
        ' 
        btnUP.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnUP.FlatStyle = FlatStyle.Flat
        btnUP.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnUP.ForeColor = SystemColors.HighlightText
        btnUP.Location = New Point(251, 51)
        btnUP.Name = "btnUP"
        btnUP.Size = New Size(43, 30)
        btnUP.TabIndex = 110
        btnUP.Text = "UP"
        btnUP.UseVisualStyleBackColor = False
        ' 
        ' Label58
        ' 
        Label58.AutoSize = True
        Label58.Location = New Point(9, 53)
        Label58.Name = "Label58"
        Label58.Size = New Size(89, 18)
        Label58.TabIndex = 109
        Label58.Text = "AZ OFFSET"
        ' 
        ' tbAzOff
        ' 
        tbAzOff.BackColor = SystemColors.ActiveCaptionText
        tbAzOff.BorderStyle = BorderStyle.None
        tbAzOff.Font = New Font("Arial", 12F, FontStyle.Bold)
        tbAzOff.ForeColor = SystemColors.HighlightText
        tbAzOff.Location = New Point(104, 52)
        tbAzOff.Multiline = True
        tbAzOff.Name = "tbAzOff"
        tbAzOff.Size = New Size(73, 20)
        tbAzOff.TabIndex = 108
        tbAzOff.Text = "00.00"
        tbAzOff.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label59
        ' 
        Label59.AutoSize = True
        Label59.Location = New Point(368, 56)
        Label59.Name = "Label59"
        Label59.Size = New Size(91, 18)
        Label59.TabIndex = 107
        Label59.Text = "EL OFFSET"
        ' 
        ' btnCloseStep
        ' 
        btnCloseStep.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCloseStep.FlatStyle = FlatStyle.Flat
        btnCloseStep.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnCloseStep.ForeColor = SystemColors.HighlightText
        btnCloseStep.Location = New Point(202, 166)
        btnCloseStep.Name = "btnCloseStep"
        btnCloseStep.Size = New Size(131, 30)
        btnCloseStep.TabIndex = 58
        btnCloseStep.Text = "CLOSE"
        btnCloseStep.UseVisualStyleBackColor = False
        ' 
        ' tbElOff
        ' 
        tbElOff.BackColor = SystemColors.ActiveCaptionText
        tbElOff.BorderStyle = BorderStyle.None
        tbElOff.Font = New Font("Arial", 12F, FontStyle.Bold)
        tbElOff.ForeColor = SystemColors.HighlightText
        tbElOff.Location = New Point(465, 56)
        tbElOff.Multiline = True
        tbElOff.Name = "tbElOff"
        tbElOff.Size = New Size(61, 20)
        tbElOff.TabIndex = 106
        tbElOff.Text = "000"
        tbElOff.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label60
        ' 
        Label60.AutoSize = True
        Label60.Location = New Point(352, 18)
        Label60.Name = "Label60"
        Label60.Size = New Size(107, 18)
        Label60.TabIndex = 105
        Label60.Text = "EL STEP SIZE"
        ' 
        ' tbAzStep
        ' 
        tbAzStep.BackColor = SystemColors.ActiveCaptionText
        tbAzStep.BorderStyle = BorderStyle.None
        tbAzStep.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbAzStep.ForeColor = SystemColors.HighlightText
        tbAzStep.Location = New Point(137, 23)
        tbAzStep.Multiline = True
        tbAzStep.Name = "tbAzStep"
        tbAzStep.Size = New Size(62, 20)
        tbAzStep.TabIndex = 100
        tbAzStep.Text = "1.0"
        tbAzStep.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElStep
        ' 
        tbElStep.BackColor = SystemColors.ActiveCaptionText
        tbElStep.BorderStyle = BorderStyle.None
        tbElStep.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbElStep.ForeColor = SystemColors.HighlightText
        tbElStep.Location = New Point(465, 19)
        tbElStep.Multiline = True
        tbElStep.Name = "tbElStep"
        tbElStep.Size = New Size(65, 22)
        tbElStep.TabIndex = 104
        tbElStep.Text = "1.0"
        tbElStep.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label62
        ' 
        Label62.AutoSize = True
        Label62.Location = New Point(14, 23)
        Label62.Name = "Label62"
        Label62.Size = New Size(105, 18)
        Label62.TabIndex = 101
        Label62.Text = "AZ STEP SIZE"
        ' 
        ' gbXY_Offsets
        ' 
        gbXY_Offsets.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbXY_Offsets.Controls.Add(btnY_Pos)
        gbXY_Offsets.Controls.Add(btnY_Neg)
        gbXY_Offsets.Controls.Add(btnX_Pos)
        gbXY_Offsets.Controls.Add(btnX_Neg)
        gbXY_Offsets.Controls.Add(Label70)
        gbXY_Offsets.Controls.Add(tbX_Offset)
        gbXY_Offsets.Controls.Add(Label71)
        gbXY_Offsets.Controls.Add(btnXY_Offsets_Exit)
        gbXY_Offsets.Controls.Add(tbY_Offset)
        gbXY_Offsets.Controls.Add(Label72)
        gbXY_Offsets.Controls.Add(tbX_Step)
        gbXY_Offsets.Controls.Add(tbY_Step)
        gbXY_Offsets.Controls.Add(Label73)
        gbXY_Offsets.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbXY_Offsets.ForeColor = SystemColors.HighlightText
        gbXY_Offsets.Location = New Point(4770, 671)
        gbXY_Offsets.Name = "gbXY_Offsets"
        gbXY_Offsets.Size = New Size(536, 209)
        gbXY_Offsets.TabIndex = 100
        gbXY_Offsets.TabStop = False
        gbXY_Offsets.Text = "X/Y OFFSETS SET"
        gbXY_Offsets.Visible = False
        ' 
        ' btnY_Pos
        ' 
        btnY_Pos.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnY_Pos.FlatStyle = FlatStyle.Flat
        btnY_Pos.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnY_Pos.ForeColor = SystemColors.HighlightText
        btnY_Pos.Location = New Point(295, 112)
        btnY_Pos.Name = "btnY_Pos"
        btnY_Pos.Size = New Size(66, 30)
        btnY_Pos.TabIndex = 115
        btnY_Pos.Text = "Y +"
        btnY_Pos.UseVisualStyleBackColor = False
        ' 
        ' btnY_Neg
        ' 
        btnY_Neg.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnY_Neg.FlatStyle = FlatStyle.Flat
        btnY_Neg.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnY_Neg.ForeColor = SystemColors.HighlightText
        btnY_Neg.Location = New Point(207, 112)
        btnY_Neg.Name = "btnY_Neg"
        btnY_Neg.Size = New Size(64, 30)
        btnY_Neg.TabIndex = 114
        btnY_Neg.Text = "Y -"
        btnY_Neg.UseVisualStyleBackColor = False
        ' 
        ' btnX_Pos
        ' 
        btnX_Pos.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnX_Pos.FlatStyle = FlatStyle.Flat
        btnX_Pos.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnX_Pos.ForeColor = SystemColors.HighlightText
        btnX_Pos.Location = New Point(295, 67)
        btnX_Pos.Name = "btnX_Pos"
        btnX_Pos.Size = New Size(66, 30)
        btnX_Pos.TabIndex = 113
        btnX_Pos.Text = "X +"
        btnX_Pos.UseVisualStyleBackColor = False
        ' 
        ' btnX_Neg
        ' 
        btnX_Neg.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnX_Neg.FlatStyle = FlatStyle.Flat
        btnX_Neg.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnX_Neg.ForeColor = SystemColors.HighlightText
        btnX_Neg.Location = New Point(207, 67)
        btnX_Neg.Name = "btnX_Neg"
        btnX_Neg.Size = New Size(64, 30)
        btnX_Neg.TabIndex = 112
        btnX_Neg.Text = "X -"
        btnX_Neg.UseVisualStyleBackColor = False
        ' 
        ' Label70
        ' 
        Label70.AutoSize = True
        Label70.Location = New Point(33, 50)
        Label70.Name = "Label70"
        Label70.Size = New Size(82, 18)
        Label70.TabIndex = 109
        Label70.Text = "X OFFSET"
        ' 
        ' tbX_Offset
        ' 
        tbX_Offset.BackColor = SystemColors.ActiveCaptionText
        tbX_Offset.BorderStyle = BorderStyle.None
        tbX_Offset.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbX_Offset.ForeColor = SystemColors.HighlightText
        tbX_Offset.Location = New Point(126, 48)
        tbX_Offset.Multiline = True
        tbX_Offset.Name = "tbX_Offset"
        tbX_Offset.Size = New Size(51, 20)
        tbX_Offset.TabIndex = 108
        tbX_Offset.Text = "000"
        tbX_Offset.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label71
        ' 
        Label71.AutoSize = True
        Label71.Location = New Point(393, 54)
        Label71.Name = "Label71"
        Label71.Size = New Size(82, 18)
        Label71.TabIndex = 107
        Label71.Text = "Y OFFSET"
        ' 
        ' btnXY_Offsets_Exit
        ' 
        btnXY_Offsets_Exit.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnXY_Offsets_Exit.FlatStyle = FlatStyle.Flat
        btnXY_Offsets_Exit.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnXY_Offsets_Exit.ForeColor = SystemColors.HighlightText
        btnXY_Offsets_Exit.Location = New Point(207, 169)
        btnXY_Offsets_Exit.Name = "btnXY_Offsets_Exit"
        btnXY_Offsets_Exit.Size = New Size(154, 30)
        btnXY_Offsets_Exit.TabIndex = 58
        btnXY_Offsets_Exit.Text = "CLOSE"
        btnXY_Offsets_Exit.UseVisualStyleBackColor = False
        ' 
        ' tbY_Offset
        ' 
        tbY_Offset.BackColor = SystemColors.ActiveCaptionText
        tbY_Offset.BorderStyle = BorderStyle.None
        tbY_Offset.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbY_Offset.ForeColor = SystemColors.HighlightText
        tbY_Offset.Location = New Point(479, 54)
        tbY_Offset.Multiline = True
        tbY_Offset.Name = "tbY_Offset"
        tbY_Offset.Size = New Size(51, 20)
        tbY_Offset.TabIndex = 106
        tbY_Offset.Text = "000"
        tbY_Offset.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label72
        ' 
        Label72.AutoSize = True
        Label72.Location = New Point(377, 19)
        Label72.Name = "Label72"
        Label72.Size = New Size(98, 18)
        Label72.TabIndex = 105
        Label72.Text = "Y STEP SIZE"
        ' 
        ' tbX_Step
        ' 
        tbX_Step.BackColor = SystemColors.ActiveCaptionText
        tbX_Step.BorderStyle = BorderStyle.None
        tbX_Step.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbX_Step.ForeColor = SystemColors.HighlightText
        tbX_Step.Location = New Point(125, 23)
        tbX_Step.Multiline = True
        tbX_Step.Name = "tbX_Step"
        tbX_Step.Size = New Size(51, 20)
        tbX_Step.TabIndex = 100
        tbX_Step.Text = "1.0"
        tbX_Step.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbY_Step
        ' 
        tbY_Step.BackColor = SystemColors.ActiveCaptionText
        tbY_Step.BorderStyle = BorderStyle.None
        tbY_Step.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tbY_Step.ForeColor = SystemColors.HighlightText
        tbY_Step.Location = New Point(479, 19)
        tbY_Step.Multiline = True
        tbY_Step.Name = "tbY_Step"
        tbY_Step.Size = New Size(51, 22)
        tbY_Step.TabIndex = 104
        tbY_Step.Text = "1.0"
        tbY_Step.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label73
        ' 
        Label73.AutoSize = True
        Label73.Location = New Point(14, 23)
        Label73.Name = "Label73"
        Label73.Size = New Size(98, 18)
        Label73.TabIndex = 101
        Label73.Text = "X STEP SIZE"
        ' 
        ' gbBBordner
        ' 
        gbBBordner.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbBBordner.Controls.Add(btnBbSave)
        gbBBordner.Controls.Add(btnBbRqst)
        gbBBordner.Controls.Add(Label82)
        gbBBordner.Controls.Add(Label83)
        gbBBordner.Controls.Add(Label80)
        gbBBordner.Controls.Add(Label81)
        gbBBordner.Controls.Add(Label79)
        gbBBordner.Controls.Add(Label78)
        gbBBordner.Controls.Add(tbElB2_Old)
        gbBBordner.Controls.Add(tbAzB2_Old)
        gbBBordner.Controls.Add(tbElB_Old)
        gbBBordner.Controls.Add(tbAzB_Old)
        gbBBordner.Controls.Add(tbElA_Old)
        gbBBordner.Controls.Add(tbAzA_Old)
        gbBBordner.Controls.Add(btnBB_Send)
        gbBBordner.Controls.Add(btnBB_Close)
        gbBBordner.Controls.Add(tbElA)
        gbBBordner.Controls.Add(tbElB2)
        gbBBordner.Controls.Add(Label65)
        gbBBordner.Controls.Add(Label66)
        gbBBordner.Controls.Add(tbElB)
        gbBBordner.Controls.Add(tbAzA)
        gbBBordner.Controls.Add(Label74)
        gbBBordner.Controls.Add(Label75)
        gbBBordner.Controls.Add(tbAzB2)
        gbBBordner.Controls.Add(Label76)
        gbBBordner.Controls.Add(tbAzB)
        gbBBordner.Controls.Add(Label77)
        gbBBordner.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbBBordner.ForeColor = SystemColors.HighlightText
        gbBBordner.Location = New Point(4770, 669)
        gbBBordner.Name = "gbBBordner"
        gbBBordner.Size = New Size(553, 211)
        gbBBordner.TabIndex = 101
        gbBBordner.TabStop = False
        gbBBordner.Text = "BBORDNER TUNING"
        gbBBordner.Visible = False
        ' 
        ' btnBbSave
        ' 
        btnBbSave.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnBbSave.FlatStyle = FlatStyle.Flat
        btnBbSave.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBbSave.ForeColor = SystemColors.HighlightText
        btnBbSave.Location = New Point(295, 171)
        btnBbSave.Name = "btnBbSave"
        btnBbSave.Size = New Size(100, 30)
        btnBbSave.TabIndex = 73
        btnBbSave.Text = "SEND+SAVE"
        btnBbSave.UseVisualStyleBackColor = False
        ' 
        ' btnBbRqst
        ' 
        btnBbRqst.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnBbRqst.FlatStyle = FlatStyle.Flat
        btnBbRqst.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBbRqst.ForeColor = SystemColors.HighlightText
        btnBbRqst.Location = New Point(9, 171)
        btnBbRqst.Name = "btnBbRqst"
        btnBbRqst.Size = New Size(100, 30)
        btnBbRqst.TabIndex = 72
        btnBbRqst.Text = "REQUEST"
        btnBbRqst.UseVisualStyleBackColor = False
        ' 
        ' Label82
        ' 
        Label82.AutoSize = True
        Label82.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label82.Location = New Point(451, 32)
        Label82.Name = "Label82"
        Label82.Size = New Size(37, 16)
        Label82.TabIndex = 71
        Label82.Text = "NEW"
        ' 
        ' Label83
        ' 
        Label83.AutoSize = True
        Label83.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label83.Location = New Point(504, 32)
        Label83.Name = "Label83"
        Label83.Size = New Size(34, 16)
        Label83.TabIndex = 70
        Label83.Text = "OLD"
        ' 
        ' Label80
        ' 
        Label80.AutoSize = True
        Label80.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label80.Location = New Point(259, 32)
        Label80.Name = "Label80"
        Label80.Size = New Size(37, 16)
        Label80.TabIndex = 69
        Label80.Text = "NEW"
        ' 
        ' Label81
        ' 
        Label81.AutoSize = True
        Label81.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label81.Location = New Point(312, 32)
        Label81.Name = "Label81"
        Label81.Size = New Size(34, 16)
        Label81.TabIndex = 68
        Label81.Text = "OLD"
        ' 
        ' Label79
        ' 
        Label79.AutoSize = True
        Label79.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label79.Location = New Point(85, 31)
        Label79.Name = "Label79"
        Label79.Size = New Size(37, 16)
        Label79.TabIndex = 67
        Label79.Text = "NEW"
        ' 
        ' Label78
        ' 
        Label78.AutoSize = True
        Label78.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label78.Location = New Point(131, 31)
        Label78.Name = "Label78"
        Label78.Size = New Size(34, 16)
        Label78.TabIndex = 66
        Label78.Text = "OLD"
        ' 
        ' tbElB2_Old
        ' 
        tbElB2_Old.BackColor = SystemColors.Desktop
        tbElB2_Old.BorderStyle = BorderStyle.None
        tbElB2_Old.Enabled = False
        tbElB2_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElB2_Old.ForeColor = SystemColors.HighlightText
        tbElB2_Old.Location = New Point(501, 102)
        tbElB2_Old.Name = "tbElB2_Old"
        tbElB2_Old.Size = New Size(40, 20)
        tbElB2_Old.TabIndex = 65
        tbElB2_Old.Text = "0.0"
        tbElB2_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB2_Old
        ' 
        tbAzB2_Old.BackColor = SystemColors.Desktop
        tbAzB2_Old.BorderStyle = BorderStyle.None
        tbAzB2_Old.Enabled = False
        tbAzB2_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzB2_Old.ForeColor = SystemColors.HighlightText
        tbAzB2_Old.Location = New Point(501, 60)
        tbAzB2_Old.Name = "tbAzB2_Old"
        tbAzB2_Old.Size = New Size(40, 20)
        tbAzB2_Old.TabIndex = 64
        tbAzB2_Old.Text = "0.0"
        tbAzB2_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB_Old
        ' 
        tbElB_Old.BackColor = SystemColors.Desktop
        tbElB_Old.BorderStyle = BorderStyle.None
        tbElB_Old.Enabled = False
        tbElB_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElB_Old.ForeColor = SystemColors.HighlightText
        tbElB_Old.Location = New Point(306, 101)
        tbElB_Old.Name = "tbElB_Old"
        tbElB_Old.Size = New Size(40, 20)
        tbElB_Old.TabIndex = 63
        tbElB_Old.Text = "0.0"
        tbElB_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzB_Old
        ' 
        tbAzB_Old.BackColor = SystemColors.Desktop
        tbAzB_Old.BorderStyle = BorderStyle.None
        tbAzB_Old.Enabled = False
        tbAzB_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzB_Old.ForeColor = SystemColors.HighlightText
        tbAzB_Old.Location = New Point(306, 60)
        tbAzB_Old.Name = "tbAzB_Old"
        tbAzB_Old.Size = New Size(40, 20)
        tbAzB_Old.TabIndex = 62
        tbAzB_Old.Text = "0.0"
        tbAzB_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElA_Old
        ' 
        tbElA_Old.BackColor = SystemColors.Desktop
        tbElA_Old.BorderStyle = BorderStyle.None
        tbElA_Old.Enabled = False
        tbElA_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElA_Old.ForeColor = SystemColors.HighlightText
        tbElA_Old.Location = New Point(128, 103)
        tbElA_Old.Name = "tbElA_Old"
        tbElA_Old.Size = New Size(40, 20)
        tbElA_Old.TabIndex = 61
        tbElA_Old.Text = "0.0"
        tbElA_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzA_Old
        ' 
        tbAzA_Old.BackColor = SystemColors.Desktop
        tbAzA_Old.BorderStyle = BorderStyle.None
        tbAzA_Old.Enabled = False
        tbAzA_Old.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzA_Old.ForeColor = SystemColors.HighlightText
        tbAzA_Old.Location = New Point(128, 60)
        tbAzA_Old.Name = "tbAzA_Old"
        tbAzA_Old.Size = New Size(40, 20)
        tbAzA_Old.TabIndex = 60
        tbAzA_Old.Text = "0.0"
        tbAzA_Old.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnBB_Send
        ' 
        btnBB_Send.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnBB_Send.FlatStyle = FlatStyle.Flat
        btnBB_Send.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBB_Send.ForeColor = SystemColors.HighlightText
        btnBB_Send.Location = New Point(438, 171)
        btnBB_Send.Name = "btnBB_Send"
        btnBB_Send.Size = New Size(100, 30)
        btnBB_Send.TabIndex = 59
        btnBB_Send.Text = "SEND "
        btnBB_Send.UseVisualStyleBackColor = False
        ' 
        ' btnBB_Close
        ' 
        btnBB_Close.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnBB_Close.FlatStyle = FlatStyle.Flat
        btnBB_Close.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnBB_Close.ForeColor = SystemColors.HighlightText
        btnBB_Close.Location = New Point(152, 171)
        btnBB_Close.Name = "btnBB_Close"
        btnBB_Close.Size = New Size(100, 30)
        btnBB_Close.TabIndex = 58
        btnBB_Close.Text = "CLOSE"
        btnBB_Close.UseVisualStyleBackColor = False
        ' 
        ' tbElA
        ' 
        tbElA.BackColor = SystemColors.Desktop
        tbElA.BorderStyle = BorderStyle.None
        tbElA.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElA.ForeColor = SystemColors.HighlightText
        tbElA.Location = New Point(82, 103)
        tbElA.Name = "tbElA"
        tbElA.Size = New Size(40, 20)
        tbElA.TabIndex = 24
        tbElA.Text = "0.0"
        tbElA.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbElB2
        ' 
        tbElB2.BackColor = SystemColors.Desktop
        tbElB2.BorderStyle = BorderStyle.None
        tbElB2.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElB2.ForeColor = SystemColors.HighlightText
        tbElB2.Location = New Point(451, 103)
        tbElB2.Name = "tbElB2"
        tbElB2.Size = New Size(40, 20)
        tbElB2.TabIndex = 20
        tbElB2.Text = "0.0"
        tbElB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label65
        ' 
        Label65.AutoSize = True
        Label65.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label65.Location = New Point(10, 103)
        Label65.Name = "Label65"
        Label65.Size = New Size(72, 19)
        Label65.TabIndex = 23
        Label65.Text = "El Alpha"
        ' 
        ' Label66
        ' 
        Label66.AutoSize = True
        Label66.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label66.Location = New Point(370, 103)
        Label66.Name = "Label66"
        Label66.Size = New Size(79, 19)
        Label66.TabIndex = 19
        Label66.Text = "El Beta 2"
        ' 
        ' tbElB
        ' 
        tbElB.BackColor = SystemColors.Desktop
        tbElB.BorderStyle = BorderStyle.None
        tbElB.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElB.ForeColor = SystemColors.HighlightText
        tbElB.Location = New Point(256, 103)
        tbElB.Name = "tbElB"
        tbElB.Size = New Size(40, 20)
        tbElB.TabIndex = 18
        tbElB.Text = "0.0"
        tbElB.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbAzA
        ' 
        tbAzA.BackColor = SystemColors.Desktop
        tbAzA.BorderStyle = BorderStyle.None
        tbAzA.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzA.ForeColor = SystemColors.HighlightText
        tbAzA.Location = New Point(82, 60)
        tbAzA.Name = "tbAzA"
        tbAzA.Size = New Size(40, 20)
        tbAzA.TabIndex = 22
        tbAzA.Text = "0.0"
        tbAzA.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label74
        ' 
        Label74.AutoSize = True
        Label74.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label74.Location = New Point(184, 103)
        Label74.Name = "Label74"
        Label74.Size = New Size(65, 19)
        Label74.TabIndex = 17
        Label74.Text = "El Beta"
        ' 
        ' Label75
        ' 
        Label75.AutoSize = True
        Label75.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label75.Location = New Point(7, 60)
        Label75.Name = "Label75"
        Label75.Size = New Size(77, 19)
        Label75.TabIndex = 21
        Label75.Text = "Az Alpha"
        ' 
        ' tbAzB2
        ' 
        tbAzB2.BackColor = SystemColors.Desktop
        tbAzB2.BorderStyle = BorderStyle.None
        tbAzB2.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzB2.ForeColor = SystemColors.HighlightText
        tbAzB2.Location = New Point(451, 60)
        tbAzB2.Name = "tbAzB2"
        tbAzB2.Size = New Size(40, 20)
        tbAzB2.TabIndex = 16
        tbAzB2.Text = "0.0"
        tbAzB2.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label76
        ' 
        Label76.AutoSize = True
        Label76.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label76.Location = New Point(364, 60)
        Label76.Name = "Label76"
        Label76.Size = New Size(84, 19)
        Label76.TabIndex = 15
        Label76.Text = "Az Beta 2"
        ' 
        ' tbAzB
        ' 
        tbAzB.BackColor = SystemColors.Desktop
        tbAzB.BorderStyle = BorderStyle.None
        tbAzB.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzB.ForeColor = SystemColors.HighlightText
        tbAzB.Location = New Point(256, 60)
        tbAzB.Name = "tbAzB"
        tbAzB.Size = New Size(40, 20)
        tbAzB.TabIndex = 9
        tbAzB.Text = "0.0"
        tbAzB.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label77
        ' 
        Label77.AutoSize = True
        Label77.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label77.Location = New Point(182, 60)
        Label77.Name = "Label77"
        Label77.Size = New Size(70, 19)
        Label77.TabIndex = 8
        Label77.Text = "Az Beta"
        ' 
        ' gbRate
        ' 
        gbRate.BackColor = Color.FromArgb(CByte(35), CByte(35), CByte(35))
        gbRate.Controls.Add(tbRateOld)
        gbRate.Controls.Add(Label6)
        gbRate.Controls.Add(btnSendRate)
        gbRate.Controls.Add(btnCloseRate)
        gbRate.Controls.Add(tbRateNew)
        gbRate.Controls.Add(Label86)
        gbRate.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbRate.ForeColor = SystemColors.HighlightText
        gbRate.Location = New Point(4770, 667)
        gbRate.Name = "gbRate"
        gbRate.Size = New Size(553, 207)
        gbRate.TabIndex = 102
        gbRate.TabStop = False
        gbRate.Text = "TRACKING ACU/SMLC UPDATE RATE"
        gbRate.Visible = False
        ' 
        ' tbRateOld
        ' 
        tbRateOld.BackColor = SystemColors.Desktop
        tbRateOld.BorderStyle = BorderStyle.None
        tbRateOld.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbRateOld.ForeColor = SystemColors.HighlightText
        tbRateOld.Location = New Point(355, 53)
        tbRateOld.Name = "tbRateOld"
        tbRateOld.Size = New Size(75, 25)
        tbRateOld.TabIndex = 61
        tbRateOld.Text = "0"
        tbRateOld.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label6.Location = New Point(27, 53)
        Label6.Name = "Label6"
        Label6.Size = New Size(267, 19)
        Label6.TabIndex = 60
        Label6.Text = "CURRENT UPDATE RATE (msec)"
        ' 
        ' btnSendRate
        ' 
        btnSendRate.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnSendRate.FlatStyle = FlatStyle.Flat
        btnSendRate.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnSendRate.ForeColor = SystemColors.HighlightText
        btnSendRate.Location = New Point(325, 150)
        btnSendRate.Name = "btnSendRate"
        btnSendRate.Size = New Size(138, 31)
        btnSendRate.TabIndex = 59
        btnSendRate.Text = "SEND"
        btnSendRate.UseVisualStyleBackColor = False
        ' 
        ' btnCloseRate
        ' 
        btnCloseRate.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnCloseRate.FlatStyle = FlatStyle.Flat
        btnCloseRate.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnCloseRate.ForeColor = SystemColors.HighlightText
        btnCloseRate.Location = New Point(68, 150)
        btnCloseRate.Name = "btnCloseRate"
        btnCloseRate.Size = New Size(138, 31)
        btnCloseRate.TabIndex = 58
        btnCloseRate.Text = "CLOSE"
        btnCloseRate.UseVisualStyleBackColor = False
        ' 
        ' tbRateNew
        ' 
        tbRateNew.BackColor = SystemColors.Desktop
        tbRateNew.BorderStyle = BorderStyle.None
        tbRateNew.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        tbRateNew.ForeColor = SystemColors.HighlightText
        tbRateNew.Location = New Point(355, 87)
        tbRateNew.Name = "tbRateNew"
        tbRateNew.Size = New Size(75, 25)
        tbRateNew.TabIndex = 9
        tbRateNew.Text = "1000"
        tbRateNew.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label86
        ' 
        Label86.AutoSize = True
        Label86.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label86.Location = New Point(41, 87)
        Label86.Name = "Label86"
        Label86.Size = New Size(300, 19)
        Label86.TabIndex = 8
        Label86.Text = "NEW UPDATE RATE (100-5000 msec)"
        ' 
        ' gbTest
        ' 
        gbTest.BackColor = Color.DimGray
        gbTest.Controls.Add(btnWatchDog)
        gbTest.Controls.Add(tbElP)
        gbTest.Controls.Add(Label100)
        gbTest.Controls.Add(tbAzP)
        gbTest.Controls.Add(Label101)
        gbTest.Controls.Add(Label99)
        gbTest.Controls.Add(tbMS)
        gbTest.Controls.Add(Label97)
        gbTest.Controls.Add(tbM)
        gbTest.Controls.Add(tbS)
        gbTest.Controls.Add(Label98)
        gbTest.Controls.Add(Label95)
        gbTest.Controls.Add(tbY)
        gbTest.Controls.Add(tbH)
        gbTest.Controls.Add(Label96)
        gbTest.Controls.Add(tbYA)
        gbTest.Controls.Add(Label93)
        gbTest.Controls.Add(tbXA)
        gbTest.Controls.Add(Label94)
        gbTest.Controls.Add(cbMode)
        gbTest.Controls.Add(Label92)
        gbTest.Controls.Add(Label85)
        gbTest.Controls.Add(btnTestSend)
        gbTest.Controls.Add(btnTestClose)
        gbTest.Controls.Add(tbMon)
        gbTest.Controls.Add(tbYV)
        gbTest.Controls.Add(Label87)
        gbTest.Controls.Add(tbYP)
        gbTest.Controls.Add(tbD)
        gbTest.Controls.Add(Label88)
        gbTest.Controls.Add(Label89)
        gbTest.Controls.Add(tbXV)
        gbTest.Controls.Add(Label90)
        gbTest.Controls.Add(tbXP)
        gbTest.Controls.Add(Label91)
        gbTest.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        gbTest.ForeColor = SystemColors.HighlightText
        gbTest.Location = New Point(4770, 669)
        gbTest.Name = "gbTest"
        gbTest.Size = New Size(553, 207)
        gbTest.TabIndex = 98
        gbTest.TabStop = False
        gbTest.Text = "TEST COMMAND"
        gbTest.Visible = False
        ' 
        ' btnWatchDog
        ' 
        btnWatchDog.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnWatchDog.FlatStyle = FlatStyle.Flat
        btnWatchDog.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnWatchDog.ForeColor = SystemColors.HighlightText
        btnWatchDog.Location = New Point(381, 168)
        btnWatchDog.Name = "btnWatchDog"
        btnWatchDog.Size = New Size(138, 31)
        btnWatchDog.TabIndex = 105
        btnWatchDog.Text = "Kill Watchdog"
        btnWatchDog.UseVisualStyleBackColor = False
        ' 
        ' tbElP
        ' 
        tbElP.BackColor = SystemColors.Desktop
        tbElP.BorderStyle = BorderStyle.None
        tbElP.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbElP.ForeColor = SystemColors.HighlightText
        tbElP.Location = New Point(475, 124)
        tbElP.Name = "tbElP"
        tbElP.Size = New Size(54, 20)
        tbElP.TabIndex = 104
        tbElP.Text = "0.0"
        tbElP.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label100
        ' 
        Label100.AutoSize = True
        Label100.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label100.Location = New Point(417, 125)
        Label100.Name = "Label100"
        Label100.Size = New Size(56, 19)
        Label100.TabIndex = 103
        Label100.Text = "Ant El"
        ' 
        ' tbAzP
        ' 
        tbAzP.BackColor = SystemColors.Desktop
        tbAzP.BorderStyle = BorderStyle.None
        tbAzP.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbAzP.ForeColor = SystemColors.HighlightText
        tbAzP.Location = New Point(478, 92)
        tbAzP.Name = "tbAzP"
        tbAzP.Size = New Size(54, 20)
        tbAzP.TabIndex = 102
        tbAzP.Text = "0.0"
        tbAzP.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label101
        ' 
        Label101.AutoSize = True
        Label101.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label101.Location = New Point(417, 93)
        Label101.Name = "Label101"
        Label101.Size = New Size(60, 19)
        Label101.TabIndex = 101
        Label101.Text = "Ant Az"
        ' 
        ' Label99
        ' 
        Label99.AutoSize = True
        Label99.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label99.Location = New Point(452, 57)
        Label99.Name = "Label99"
        Label99.Size = New Size(33, 19)
        Label99.TabIndex = 100
        Label99.Text = "MS"
        ' 
        ' tbMS
        ' 
        tbMS.BackColor = SystemColors.Desktop
        tbMS.BorderStyle = BorderStyle.None
        tbMS.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbMS.ForeColor = SystemColors.HighlightText
        tbMS.Location = New Point(491, 56)
        tbMS.Name = "tbMS"
        tbMS.Size = New Size(31, 20)
        tbMS.TabIndex = 99
        tbMS.Text = "45"
        tbMS.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label97
        ' 
        Label97.AutoSize = True
        Label97.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label97.Location = New Point(381, 58)
        Label97.Name = "Label97"
        Label97.Size = New Size(20, 19)
        Label97.TabIndex = 97
        Label97.Text = "S"
        ' 
        ' tbM
        ' 
        tbM.BackColor = SystemColors.Desktop
        tbM.BorderStyle = BorderStyle.None
        tbM.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbM.ForeColor = SystemColors.HighlightText
        tbM.Location = New Point(332, 57)
        tbM.Name = "tbM"
        tbM.Size = New Size(41, 20)
        tbM.TabIndex = 98
        tbM.Text = "45"
        tbM.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbS
        ' 
        tbS.BackColor = SystemColors.Desktop
        tbS.BorderStyle = BorderStyle.None
        tbS.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbS.ForeColor = SystemColors.HighlightText
        tbS.Location = New Point(407, 57)
        tbS.Name = "tbS"
        tbS.Size = New Size(31, 20)
        tbS.TabIndex = 96
        tbS.Text = "30"
        tbS.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label98
        ' 
        Label98.AutoSize = True
        Label98.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label98.Location = New Point(305, 58)
        Label98.Name = "Label98"
        Label98.Size = New Size(22, 19)
        Label98.TabIndex = 95
        Label98.Text = "M"
        ' 
        ' Label95
        ' 
        Label95.AutoSize = True
        Label95.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label95.Location = New Point(247, 58)
        Label95.Name = "Label95"
        Label95.Size = New Size(21, 19)
        Label95.TabIndex = 93
        Label95.Text = "H"
        ' 
        ' tbY
        ' 
        tbY.BackColor = SystemColors.Desktop
        tbY.BorderStyle = BorderStyle.None
        tbY.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbY.ForeColor = SystemColors.HighlightText
        tbY.Location = New Point(190, 58)
        tbY.Name = "tbY"
        tbY.Size = New Size(50, 20)
        tbY.TabIndex = 94
        tbY.Text = "2025"
        tbY.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbH
        ' 
        tbH.BackColor = SystemColors.Desktop
        tbH.BorderStyle = BorderStyle.None
        tbH.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbH.ForeColor = SystemColors.HighlightText
        tbH.Location = New Point(269, 57)
        tbH.Name = "tbH"
        tbH.Size = New Size(30, 20)
        tbH.TabIndex = 92
        tbH.Text = "23"
        tbH.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label96
        ' 
        Label96.AutoSize = True
        Label96.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label96.Location = New Point(168, 57)
        Label96.Name = "Label96"
        Label96.Size = New Size(19, 19)
        Label96.TabIndex = 91
        Label96.Text = "Y"
        ' 
        ' tbYA
        ' 
        tbYA.BackColor = SystemColors.Desktop
        tbYA.BorderStyle = BorderStyle.None
        tbYA.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbYA.ForeColor = SystemColors.HighlightText
        tbYA.Location = New Point(329, 123)
        tbYA.Name = "tbYA"
        tbYA.Size = New Size(54, 20)
        tbYA.TabIndex = 90
        tbYA.Text = "10.0"
        tbYA.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label93
        ' 
        Label93.AutoSize = True
        Label93.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label93.Location = New Point(261, 124)
        Label93.Name = "Label93"
        Label93.Size = New Size(66, 19)
        Label93.TabIndex = 89
        Label93.Text = "Accel Y"
        ' 
        ' tbXA
        ' 
        tbXA.BackColor = SystemColors.Desktop
        tbXA.BorderStyle = BorderStyle.None
        tbXA.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbXA.ForeColor = SystemColors.HighlightText
        tbXA.Location = New Point(332, 91)
        tbXA.Name = "tbXA"
        tbXA.Size = New Size(54, 20)
        tbXA.TabIndex = 88
        tbXA.Text = "10.0"
        tbXA.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label94
        ' 
        Label94.AutoSize = True
        Label94.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label94.Location = New Point(261, 92)
        Label94.Name = "Label94"
        Label94.Size = New Size(67, 19)
        Label94.TabIndex = 87
        Label94.Text = "Accel X"
        ' 
        ' cbMode
        ' 
        cbMode.Anchor = AnchorStyles.Top
        cbMode.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cbMode.FormattingEnabled = True
        cbMode.Location = New Point(244, 23)
        cbMode.Name = "cbMode"
        cbMode.Size = New Size(170, 23)
        cbMode.TabIndex = 86
        ' 
        ' Label92
        ' 
        Label92.AutoSize = True
        Label92.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label92.Location = New Point(114, 25)
        Label92.Name = "Label92"
        Label92.Size = New Size(121, 19)
        Label92.TabIndex = 60
        Label92.Text = "Antenna Mode"
        ' 
        ' Label85
        ' 
        Label85.AutoSize = True
        Label85.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label85.Location = New Point(95, 58)
        Label85.Name = "Label85"
        Label85.Size = New Size(21, 19)
        Label85.TabIndex = 23
        Label85.Text = "D"
        ' 
        ' btnTestSend
        ' 
        btnTestSend.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnTestSend.FlatStyle = FlatStyle.Flat
        btnTestSend.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTestSend.ForeColor = SystemColors.HighlightText
        btnTestSend.Location = New Point(47, 166)
        btnTestSend.Name = "btnTestSend"
        btnTestSend.Size = New Size(138, 31)
        btnTestSend.TabIndex = 59
        btnTestSend.Text = "SEND CMD"
        btnTestSend.UseVisualStyleBackColor = False
        ' 
        ' btnTestClose
        ' 
        btnTestClose.BackColor = Color.FromArgb(CByte(69), CByte(69), CByte(69))
        btnTestClose.FlatStyle = FlatStyle.Flat
        btnTestClose.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btnTestClose.ForeColor = SystemColors.HighlightText
        btnTestClose.Location = New Point(210, 168)
        btnTestClose.Name = "btnTestClose"
        btnTestClose.Size = New Size(138, 31)
        btnTestClose.TabIndex = 58
        btnTestClose.Text = "CLOSE"
        btnTestClose.UseVisualStyleBackColor = False
        ' 
        ' tbMon
        ' 
        tbMon.BackColor = SystemColors.Desktop
        tbMon.BorderStyle = BorderStyle.None
        tbMon.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbMon.ForeColor = SystemColors.HighlightText
        tbMon.Location = New Point(39, 57)
        tbMon.Name = "tbMon"
        tbMon.Size = New Size(45, 20)
        tbMon.TabIndex = 24
        tbMon.Text = "12"
        tbMon.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbYV
        ' 
        tbYV.BackColor = SystemColors.Desktop
        tbYV.BorderStyle = BorderStyle.None
        tbYV.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbYV.ForeColor = SystemColors.HighlightText
        tbYV.Location = New Point(198, 123)
        tbYV.Name = "tbYV"
        tbYV.Size = New Size(54, 20)
        tbYV.TabIndex = 20
        tbYV.Text = "10.0"
        tbYV.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label87
        ' 
        Label87.AutoSize = True
        Label87.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label87.Location = New Point(147, 124)
        Label87.Name = "Label87"
        Label87.Size = New Size(47, 19)
        Label87.TabIndex = 19
        Label87.Text = "Vel Y"
        ' 
        ' tbYP
        ' 
        tbYP.BackColor = SystemColors.Desktop
        tbYP.BorderStyle = BorderStyle.None
        tbYP.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbYP.ForeColor = SystemColors.HighlightText
        tbYP.Location = New Point(68, 123)
        tbYP.Name = "tbYP"
        tbYP.Size = New Size(59, 20)
        tbYP.TabIndex = 18
        tbYP.Text = "0.0"
        tbYP.TextAlign = HorizontalAlignment.Center
        ' 
        ' tbD
        ' 
        tbD.BackColor = SystemColors.Desktop
        tbD.BorderStyle = BorderStyle.None
        tbD.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbD.ForeColor = SystemColors.HighlightText
        tbD.Location = New Point(118, 57)
        tbD.Name = "tbD"
        tbD.Size = New Size(41, 20)
        tbD.TabIndex = 22
        tbD.Text = "31"
        tbD.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label88
        ' 
        Label88.AutoSize = True
        Label88.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label88.Location = New Point(10, 124)
        Label88.Name = "Label88"
        Label88.Size = New Size(51, 19)
        Label88.TabIndex = 17
        Label88.Text = "Ant Y"
        ' 
        ' Label89
        ' 
        Label89.AutoSize = True
        Label89.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label89.Location = New Point(13, 58)
        Label89.Name = "Label89"
        Label89.Size = New Size(22, 19)
        Label89.TabIndex = 21
        Label89.Text = "M"
        ' 
        ' tbXV
        ' 
        tbXV.BackColor = SystemColors.Desktop
        tbXV.BorderStyle = BorderStyle.None
        tbXV.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbXV.ForeColor = SystemColors.HighlightText
        tbXV.Location = New Point(201, 91)
        tbXV.Name = "tbXV"
        tbXV.Size = New Size(54, 20)
        tbXV.TabIndex = 16
        tbXV.Text = "10.0"
        tbXV.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label90
        ' 
        Label90.AutoSize = True
        Label90.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label90.Location = New Point(147, 92)
        Label90.Name = "Label90"
        Label90.Size = New Size(48, 19)
        Label90.TabIndex = 15
        Label90.Text = "Vel X"
        ' 
        ' tbXP
        ' 
        tbXP.BackColor = SystemColors.Desktop
        tbXP.BorderStyle = BorderStyle.None
        tbXP.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        tbXP.ForeColor = SystemColors.HighlightText
        tbXP.Location = New Point(71, 91)
        tbXP.Name = "tbXP"
        tbXP.Size = New Size(59, 20)
        tbXP.TabIndex = 9
        tbXP.Text = "0.0"
        tbXP.TextAlign = HorizontalAlignment.Center
        ' 
        ' Label91
        ' 
        Label91.AutoSize = True
        Label91.Font = New Font("Arial", 12.75F, FontStyle.Bold)
        Label91.Location = New Point(11, 92)
        Label91.Name = "Label91"
        Label91.Size = New Size(52, 19)
        Label91.TabIndex = 8
        Label91.Text = "Ant X"
        ' 
        ' Main_Form
        ' 
        AutoScaleDimensions = New SizeF(5F, 12F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        ClientSize = New Size(1349, 887)
        Controls.Add(gbTest)
        Controls.Add(gbRate)
        Controls.Add(gbBBordner)
        Controls.Add(gbXY_Offsets)
        Controls.Add(gbAZEL_Offsets_Set)
        Controls.Add(gbInventory)
        Controls.Add(lstSatCurrentUpcoming)
        Controls.Add(lstSatVisible)
        Controls.Add(Label32)
        Controls.Add(gbAntennaError)
        Controls.Add(tbCmd)
        Controls.Add(tbCmdSts)
        Controls.Add(gbSMLC)
        Controls.Add(Label14)
        Controls.Add(gbLog)
        Controls.Add(gbDemo)
        Controls.Add(tbCommStatus)
        Controls.Add(btnPredict)
        Controls.Add(lbAcuSats)
        Controls.Add(Label35)
        Controls.Add(gbPointCmd)
        Controls.Add(btnComOpen)
        Controls.Add(gbGPS)
        Controls.Add(lstSatLibrary)
        Controls.Add(GroupBox4)
        Controls.Add(gbImage)
        Controls.Add(gbSats)
        Controls.Add(gbConnect)
        Controls.Add(GroupBox2)
        Controls.Add(comboPorts)
        Controls.Add(picBox)
        Font = New Font("Arial", 6.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(2, 3, 2, 3)
        MinimumSize = New Size(800, 600)
        Name = "Main_Form"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterScreen
        Text = """ESA-Y Graphical User Interface (GUI) Ver.29 10.18.2025"""
        GroupBox7.ResumeLayout(False)
        GroupBox8.ResumeLayout(False)
        GroupBox8.PerformLayout()
        GroupBox1.ResumeLayout(False)
        gbConnect.ResumeLayout(False)
        gbConnect.PerformLayout()
        gbGPS.ResumeLayout(False)
        GroupBox6.ResumeLayout(False)
        GroupBox6.PerformLayout()
        GroupBox5.ResumeLayout(False)
        GroupBox5.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        gbAntennaError.ResumeLayout(False)
        gbAntennaError.PerformLayout()
        gbPointCmd.ResumeLayout(False)
        gbPointCmd.PerformLayout()
        gbSats.ResumeLayout(False)
        gbSats.PerformLayout()
        grpSatTelemetry.ResumeLayout(False)
        grpSatInfo.ResumeLayout(False)
        FlowLayoutPanel1.ResumeLayout(False)
        FlowLayoutPanel1.PerformLayout()
        GroupBox4.ResumeLayout(False)
        gbDemo.ResumeLayout(False)
        gbDemo.PerformLayout()
        gbLog.ResumeLayout(False)
        gbLog.PerformLayout()
        CType(picBox, ComponentModel.ISupportInitialize).EndInit()
        gbSMLC.ResumeLayout(False)
        gbInventory.ResumeLayout(False)
        gbInventory.PerformLayout()
        GroupBox9.ResumeLayout(False)
        GroupBox9.PerformLayout()
        gbAZEL_Offsets_Set.ResumeLayout(False)
        gbAZEL_Offsets_Set.PerformLayout()
        gbXY_Offsets.ResumeLayout(False)
        gbXY_Offsets.PerformLayout()
        gbBBordner.ResumeLayout(False)
        gbBBordner.PerformLayout()
        gbRate.ResumeLayout(False)
        gbRate.PerformLayout()
        gbTest.ResumeLayout(False)
        gbTest.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Public WithEvents lblDispValAntStateIndex As Label
    Friend WithEvents UIUpdateTimer1Minute As Timer
    Friend WithEvents lstSatPassPred As DoubleBufferedListView
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents ColumnHeader13 As ColumnHeader
    Friend WithEvents ColumnHeader14 As ColumnHeader
    Friend WithEvents ColumnHeader15 As ColumnHeader
    Friend WithEvents ColumnHeader16 As ColumnHeader
    Friend WithEvents lstSatCurrentUpcoming As DoubleBufferedListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents lstSatLibrary As DoubleBufferedListView
    Friend WithEvents ColumnHeader17 As ColumnHeader
    Friend WithEvents ColumnHeader18 As ColumnHeader
    Friend WithEvents ColumnHeader19 As ColumnHeader
    Friend WithEvents ColumnHeader20 As ColumnHeader
    Friend WithEvents ColumnHeader21 As ColumnHeader
    Friend WithEvents ColumnHeader22 As ColumnHeader
    Friend WithEvents ColumnHeader23 As ColumnHeader
    Friend WithEvents ColumnHeader24 As ColumnHeader
    Friend WithEvents UIUpdateTimer1Second As Timer
    Friend WithEvents tmrRun As Timer
    Friend WithEvents LblTCP_Sts As Label
    Friend WithEvents txtIpAddress As TextBox
    Friend WithEvents txtPort As TextBox
    Friend WithEvents BTN_Connect As Button
    Friend WithEvents gbConnect As GroupBox
    Friend WithEvents btnDisconnect As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents cb_Stow As CheckBox
    Friend WithEvents cb_Manual As CheckBox
    Friend WithEvents cb_Stop As CheckBox
    Friend WithEvents cb_Demo As CheckBox
    Friend WithEvents cb_Track As CheckBox
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents cb_SoftStop As CheckBox
    Friend WithEvents cb_SMLC As CheckBox
    Friend WithEvents cb_XFault As CheckBox
    Friend WithEvents cb_Cmd As CheckBox
    Friend WithEvents cb_YFault As CheckBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbSoftLoad As CheckBox
    Friend WithEvents cbSystemReady As CheckBox
    Friend WithEvents cb_YVel As CheckBox
    Friend WithEvents cb_Move As CheckBox
    Friend WithEvents cb_XVel As CheckBox
    Friend WithEvents tb_XVel As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents tb_XPos As TextBox
    Friend WithEvents Label37 As Label
    Friend WithEvents tb_YVel As TextBox
    Friend WithEvents Label38 As Label
    Friend WithEvents tb_YPos As TextBox
    Friend WithEvents Label39 As Label
    Friend WithEvents gbPointCmd As GroupBox
    Friend WithEvents tb_ElTrgt As TextBox
    Friend WithEvents tb_Y_Vel As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents tb_Y_Trgt As TextBox
    Friend WithEvents tb_AzTrgt As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents tb_X_Vel As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnSend As Button
    Friend WithEvents tb_X_Trgt As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents tbYaw As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents tbRoll As TextBox
    Friend WithEvents tbPitch As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents tbSatLon As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents tbSatAlt As TextBox
    Friend WithEvents tbSatLat As TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents tbLocLon As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents tbLocAlt As TextBox
    Friend WithEvents tbLocLat As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents gbSats As GroupBox
    Friend WithEvents btnLibrary As Button
    Friend WithEvents btnVisible As Button
    Friend WithEvents tb_X_Vel_Err As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents tb_X_Pos_Err As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents tb_Y_Vel_Err As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents tb_Y_Pos_Err As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents comboPorts As ComboBox
    Friend WithEvents btnComOpen As Button
    Friend WithEvents Label35 As Label
    Friend WithEvents gbImage As GroupBox
    Friend WithEvents tb_Y_CalcPos As TextBox
    Friend WithEvents Label51 As Label
    Friend WithEvents tb_X_CalcPos As TextBox
    Friend WithEvents Label54 As Label
    Friend WithEvents tbYawRtn As TextBox
    Friend WithEvents Label40 As Label
    Friend WithEvents Label49 As Label
    Friend WithEvents tbRollRtn As TextBox
    Friend WithEvents tbPitchRtn As TextBox
    Friend WithEvents Label50 As Label
    Friend WithEvents tbLonRtn As TextBox
    Friend WithEvents Label52 As Label
    Friend WithEvents Label53 As Label
    Friend WithEvents tbAltRtn As TextBox
    Friend WithEvents tbLatRtn As TextBox
    Friend WithEvents Label55 As Label
    Friend WithEvents lblGPS As Label
    Friend WithEvents lblSMLC As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents btnRunTest As Button
    Friend WithEvents btnGPS As Button
    Friend WithEvents btnLog As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnStow As Button
    Friend WithEvents btnMan As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents btnTrack As Button
    Friend WithEvents lstSatVisible As DoubleBufferedListView
    Friend WithEvents lstSatVisibleNames As ColumnHeader
    Friend WithEvents lstSatVisibleNORADID As ColumnHeader
    Friend WithEvents lstSatVisibleAOSLOSCountdown As ColumnHeader
    Friend WithEvents lstSatVisibleAOSTime As ColumnHeader
    Friend WithEvents lstSatVisibleLOSTime As ColumnHeader
    Friend WithEvents lstSatVisibleElevation As ColumnHeader
    Friend WithEvents lstSatVisibleMax As ColumnHeader
    Friend WithEvents lstSatVisibleMin As ColumnHeader
    Friend WithEvents btnPredict As Button
    Friend WithEvents btnUpcomming As Button
    Friend WithEvents btnOpenFile As Button
    Friend WithEvents lblLastUpdate As Label
    Friend WithEvents stsStripLblLibrarySatCount As ToolStripStatusLabel
    Friend WithEvents stsStripLblLibraryLastUpdate As ToolStripStatusLabel
    Friend WithEvents lblSatCnt As Label
    Friend WithEvents btnCloseMe As Button
    Friend WithEvents tbCommStatus As Label
    Friend WithEvents gbGPS As GroupBox
    Friend WithEvents btnGeoPoint As Button
    Friend WithEvents btnGpsClose As Button
    Friend WithEvents btnGpsSend As Button
    Friend WithEvents tbElCmd As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents tbAzCmd As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents tbFileName As TextBox
    Friend WithEvents lbAcuSats As ListBox
    Friend WithEvents grpSatTelemetry As GroupBox
    Friend WithEvents grpSatInfo As GroupBox
    Friend WithEvents btnStopTrackingSat As Button
    Friend WithEvents btnStartTrackingSat As Button
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents lblSatName As Label
    Friend WithEvents lblSatID As Label
    Friend WithEvents dispAOSLOSTime As Label
    Friend WithEvents lblTopEpoc As Label
    Friend WithEvents lblSatRA As Label
    Friend WithEvents lblSatDec As Label
    Friend WithEvents lblSatRange As Label
    Friend WithEvents lblSatVel As Label
    Friend WithEvents lblSatAOS As Label
    Friend WithEvents lblSatLOS As Label
    Friend WithEvents lblSatAZ As Label
    Friend WithEvents lblSatElev As Label
    Friend WithEvents tbTimeZone As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents btnDemoRun As Button
    Friend WithEvents Label25 As Label
    Friend WithEvents tb_X_Demo_Vel As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents tb_Y_Demo_Vel As TextBox
    Friend WithEvents btnDemoExit As Button
    Friend WithEvents gbDemo As GroupBox
    Friend WithEvents Label24 As Label
    Friend WithEvents tbY_Vel As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents tbX_Vel As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents btnDemoStop As Button
    Friend WithEvents gbLog As GroupBox
    Friend WithEvents btnViewLog As Button
    Friend WithEvents btnCloseLog As Button
    Friend WithEvents tbLogFile As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents btnStartLog As Button
    Friend WithEvents tbLogSize As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents btnSetIru As Button
    Friend WithEvents txtAcuTime As TextBox
    Friend WithEvents picBox As PictureBox
    Friend WithEvents tbCmd As TextBox
    Friend WithEvents tbCmdSts As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents btnSmlc As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents gbSMLC As GroupBox
    Friend WithEvents btnSmlcSoftReset As Button
    Friend WithEvents btnAcu2SmlcCntrl As Button
    Friend WithEvents gbAntennaError As GroupBox
    Friend WithEvents btnErrorClose As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents Label36 As Label
    Friend WithEvents lbAntMsg As ListBox
    Friend WithEvents btnInventory As Button
    Friend WithEvents gbInventory As GroupBox
    Friend WithEvents btnExitInv As Button
    Friend WithEvents btnWriteInv As Button
    Friend WithEvents tbInvRead As TextBox
    Friend WithEvents btnReadInv As Button
    Friend WithEvents Label41 As Label
    Friend WithEvents tbDay As TextBox
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents Label44 As Label
    Friend WithEvents tbYear As TextBox
    Friend WithEvents Label43 As Label
    Friend WithEvents tbMonth As TextBox
    Friend WithEvents Label42 As Label
    Friend WithEvents Label46 As Label
    Friend WithEvents tbSN As TextBox
    Friend WithEvents Label45 As Label
    Friend WithEvents tbVer As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label56 As Label
    Friend WithEvents gbAZEL_Offsets_Set As GroupBox
    Friend WithEvents Label58 As Label
    Friend WithEvents tbAzOff As TextBox
    Friend WithEvents Label59 As Label
    Friend WithEvents btnCloseStep As Button
    Friend WithEvents tbElOff As TextBox
    Friend WithEvents Label60 As Label
    Friend WithEvents tbAzStep As TextBox
    Friend WithEvents tbElStep As TextBox
    Friend WithEvents Label62 As Label
    Friend WithEvents btnCW As Button
    Friend WithEvents btnCCW As Button
    Friend WithEvents btnDN As Button
    Friend WithEvents btnUP As Button
    Friend WithEvents btnStep As Button
    Friend WithEvents lblInView As Label
    Friend WithEvents btnSend_XY As Button
    Friend WithEvents tbDemoStep As TextBox
    Friend WithEvents Label57 As Label
    Friend WithEvents Label61 As Label
    Friend WithEvents Label63 As Label
    Friend WithEvents tbElOffRtn As TextBox
    Friend WithEvents tbAzOffRtn As TextBox
    Friend WithEvents Label64 As Label
    Friend WithEvents btnSunTrack As Button
    Friend WithEvents Label68 As Label
    Friend WithEvents tbSatY_Vel As TextBox
    Friend WithEvents tbSatX_Vel As TextBox
    Friend WithEvents Label69 As Label
    Friend WithEvents btnXY_Offsets As Button
    Friend WithEvents btnBBordnerOpen As Button
    Friend WithEvents btnTest As Button
    Friend WithEvents gbXY_Offsets As GroupBox
    Friend WithEvents btnX_Pos As Button
    Friend WithEvents btnX_Neg As Button
    Friend WithEvents Label70 As Label
    Friend WithEvents tbX_Offset As TextBox
    Friend WithEvents Label71 As Label
    Friend WithEvents btnXY_Offsets_Exit As Button
    Friend WithEvents tbY_Offset As TextBox
    Friend WithEvents Label72 As Label
    Friend WithEvents tbX_Step As TextBox
    Friend WithEvents tbY_Step As TextBox
    Friend WithEvents Label73 As Label
    Friend WithEvents btnElOff2Zero As Button
    Friend WithEvents btnAzOff2Zero As Button
    Friend WithEvents gbBBordner As GroupBox
    Friend WithEvents btnBB_Send As Button
    Friend WithEvents btnBB_Close As Button
    Friend WithEvents tbElA As TextBox
    Friend WithEvents tbElB2 As TextBox
    Friend WithEvents Label65 As Label
    Friend WithEvents Label66 As Label
    Friend WithEvents tbElB As TextBox
    Friend WithEvents tbAzA As TextBox
    Friend WithEvents Label74 As Label
    Friend WithEvents Label75 As Label
    Friend WithEvents tbAzB2 As TextBox
    Friend WithEvents Label76 As Label
    Friend WithEvents tbAzB As TextBox
    Friend WithEvents Label77 As Label
    Friend WithEvents tbElA_Old As TextBox
    Friend WithEvents tbAzA_Old As TextBox
    Friend WithEvents Label82 As Label
    Friend WithEvents Label83 As Label
    Friend WithEvents Label80 As Label
    Friend WithEvents Label81 As Label
    Friend WithEvents Label79 As Label
    Friend WithEvents Label78 As Label
    Friend WithEvents tbElB2_Old As TextBox
    Friend WithEvents tbAzB2_Old As TextBox
    Friend WithEvents tbElB_Old As TextBox
    Friend WithEvents tbAzB_Old As TextBox
    Friend WithEvents btnBbRqst As Button
    Friend WithEvents btnBbSave As Button
    Friend WithEvents btnY_Pos As Button
    Friend WithEvents btnY_Neg As Button
    Friend WithEvents Label47 As Label
    Friend WithEvents tbSNR As TextBox
    Friend WithEvents lblSatAlt As Label
    Friend WithEvents gbRate As GroupBox
    Friend WithEvents btnSendRate As Button
    Friend WithEvents btnCloseRate As Button
    Friend WithEvents tbRateNew As TextBox
    Friend WithEvents Label86 As Label
    Friend WithEvents tbRateOld As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents tbDemoStartTime As TextBox
    Friend WithEvents Label67 As Label
    Friend WithEvents tbDemoRound As TextBox
    Friend WithEvents Label48 As Label
    Friend WithEvents tbDemoStopTime As TextBox
    Friend WithEvents Label84 As Label
    Friend WithEvents gbTest As GroupBox
    Friend WithEvents Label92 As Label
    Friend WithEvents btnTestSend As Button
    Friend WithEvents btnTestClose As Button
    Friend WithEvents tbMon As TextBox
    Friend WithEvents tbYV As TextBox
    Friend WithEvents Label85 As Label
    Friend WithEvents Label87 As Label
    Friend WithEvents tbYP As TextBox
    Friend WithEvents tbD As TextBox
    Friend WithEvents Label88 As Label
    Friend WithEvents Label89 As Label
    Friend WithEvents tbXV As TextBox
    Friend WithEvents Label90 As Label
    Friend WithEvents tbXP As TextBox
    Friend WithEvents Label91 As Label
    Friend WithEvents cbMode As ComboBox
    Friend WithEvents tbYA As TextBox
    Friend WithEvents Label93 As Label
    Friend WithEvents tbXA As TextBox
    Friend WithEvents Label94 As Label
    Friend WithEvents Label99 As Label
    Friend WithEvents tbMS As TextBox
    Friend WithEvents Label97 As Label
    Friend WithEvents tbM As TextBox
    Friend WithEvents tbS As TextBox
    Friend WithEvents Label98 As Label
    Friend WithEvents Label95 As Label
    Friend WithEvents tbY As TextBox
    Friend WithEvents tbH As TextBox
    Friend WithEvents Label96 As Label
    Friend WithEvents tbElP As TextBox
    Friend WithEvents Label100 As Label
    Friend WithEvents tbAzP As TextBox
    Friend WithEvents Label101 As Label
    Friend WithEvents btnAutoTrck As Button
    Friend WithEvents tbY_TrvlLim As TextBox
    Friend WithEvents Label102 As Label
    Friend WithEvents tbX_TrvlLim As TextBox
    Friend WithEvents Label103 As Label
    Friend WithEvents lblAutoTrack As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents TB2 As TextBox
    Friend WithEvents LB1 As ListBox
    Friend WithEvents btnWatchDog As Button
End Class
