<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Main
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
                WorkThreadStopped.Dispose()
                M230.Dispose()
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
        Me.TabControlMain = New System.Windows.Forms.TabControl()
        Me.TabPageAutoWork = New System.Windows.Forms.TabPage()
        Me.rtxtLogAutoMode = New System.Windows.Forms.RichTextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.chkLogAutoScroll = New System.Windows.Forms.CheckBox()
        Me.cmdStop = New System.Windows.Forms.Button()
        Me.cmdStart = New System.Windows.Forms.Button()
        Me.StatusStripPacketMode = New System.Windows.Forms.StatusStrip()
        Me.PacketModeProgressBar = New System.Windows.Forms.ToolStripProgressBar()
        Me.tslblElapsedTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TabPageConfig = New System.Windows.Forms.TabPage()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.cmdHungUp = New System.Windows.Forms.Button()
        Me.cmdDialUp = New System.Windows.Forms.Button()
        Me.rtxtLogManualMode = New System.Windows.Forms.RichTextBox()
        Me.gBoxMeterSettings = New System.Windows.Forms.GroupBox()
        Me.cmdReadAll = New System.Windows.Forms.Button()
        Me.cmdChangePassword = New System.Windows.Forms.Button()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.cmdSaveSysTimeoutCoeff = New System.Windows.Forms.Button()
        Me.txtSysTimeoutCoeff = New System.Windows.Forms.TextBox()
        Me.lblSysTimeoutCoeff = New System.Windows.Forms.Label()
        Me.txtDateOfManufacture = New System.Windows.Forms.TextBox()
        Me.lblDateOfManufacture = New System.Windows.Forms.Label()
        Me.chkSavePhoneNumberOnExit = New System.Windows.Forms.CheckBox()
        Me.lblPhoneNumber = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.cboAccessLevel = New System.Windows.Forms.ComboBox()
        Me.lblAccessLevel = New System.Windows.Forms.Label()
        Me.txtSeralNumber = New System.Windows.Forms.TextBox()
        Me.lblSeralNumber = New System.Windows.Forms.Label()
        Me.lblMeterID = New System.Windows.Forms.Label()
        Me.numupMeterNetAddr = New System.Windows.Forms.NumericUpDown()
        Me.TabPageSettings = New System.Windows.Forms.TabPage()
        Me.gBoxConnection = New System.Windows.Forms.GroupBox()
        Me.gBoxOther = New System.Windows.Forms.GroupBox()
        Me.txtChannelDelay = New System.Windows.Forms.TextBox()
        Me.lblChannelDelay = New System.Windows.Forms.Label()
        Me.gBoxLAN = New System.Windows.Forms.GroupBox()
        Me.txtIPPort = New System.Windows.Forms.TextBox()
        Me.lblIPPort = New System.Windows.Forms.Label()
        Me.txtIP = New System.Windows.Forms.TextBox()
        Me.lblIP = New System.Windows.Forms.Label()
        Me.gBoxInterface = New System.Windows.Forms.GroupBox()
        Me.rButtonRawTCP = New System.Windows.Forms.RadioButton()
        Me.rButtonCAN = New System.Windows.Forms.RadioButton()
        Me.rButtonRS = New System.Windows.Forms.RadioButton()
        Me.gBoxSerialPort = New System.Windows.Forms.GroupBox()
        Me.txtModemInitString = New System.Windows.Forms.TextBox()
        Me.lblModemInitString = New System.Windows.Forms.Label()
        Me.chkUseModem = New System.Windows.Forms.CheckBox()
        Me.lblFlowControl = New System.Windows.Forms.Label()
        Me.cboFlowControl = New System.Windows.Forms.ComboBox()
        Me.lblStopBits = New System.Windows.Forms.Label()
        Me.cboStopBits = New System.Windows.Forms.ComboBox()
        Me.lblParity = New System.Windows.Forms.Label()
        Me.cboParity = New System.Windows.Forms.ComboBox()
        Me.lblDataBits = New System.Windows.Forms.Label()
        Me.cboDataBits = New System.Windows.Forms.ComboBox()
        Me.lblBaudRate = New System.Windows.Forms.Label()
        Me.cboBaudRate = New System.Windows.Forms.ComboBox()
        Me.cboPortName = New System.Windows.Forms.ComboBox()
        Me.lblPort = New System.Windows.Forms.Label()
        Me.CommandPanel = New System.Windows.Forms.Panel()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.gBoxDataSource = New System.Windows.Forms.GroupBox()
        Me.cmdCreateConnection = New System.Windows.Forms.Button()
        Me.txtConnectionString = New System.Windows.Forms.TextBox()
        Me.rButtonDatabase = New System.Windows.Forms.RadioButton()
        Me.cmdSelectFile = New System.Windows.Forms.Button()
        Me.txtFilePath = New System.Windows.Forms.TextBox()
        Me.rButtonFile = New System.Windows.Forms.RadioButton()
        Me.TabControlMain.SuspendLayout()
        Me.TabPageAutoWork.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.StatusStripPacketMode.SuspendLayout()
        Me.TabPageConfig.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.gBoxMeterSettings.SuspendLayout()
        CType(Me.numupMeterNetAddr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPageSettings.SuspendLayout()
        Me.gBoxConnection.SuspendLayout()
        Me.gBoxOther.SuspendLayout()
        Me.gBoxLAN.SuspendLayout()
        Me.gBoxInterface.SuspendLayout()
        Me.gBoxSerialPort.SuspendLayout()
        Me.CommandPanel.SuspendLayout()
        Me.gBoxDataSource.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.TabPageAutoWork)
        Me.TabControlMain.Controls.Add(Me.TabPageConfig)
        Me.TabControlMain.Controls.Add(Me.TabPageSettings)
        Me.TabControlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControlMain.Location = New System.Drawing.Point(0, 0)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(566, 574)
        Me.TabControlMain.TabIndex = 2
        '
        'TabPageAutoWork
        '
        Me.TabPageAutoWork.Controls.Add(Me.rtxtLogAutoMode)
        Me.TabPageAutoWork.Controls.Add(Me.Panel1)
        Me.TabPageAutoWork.Controls.Add(Me.StatusStripPacketMode)
        Me.TabPageAutoWork.Location = New System.Drawing.Point(4, 22)
        Me.TabPageAutoWork.Name = "TabPageAutoWork"
        Me.TabPageAutoWork.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageAutoWork.Size = New System.Drawing.Size(558, 548)
        Me.TabPageAutoWork.TabIndex = 0
        Me.TabPageAutoWork.Text = "Пакетный режим"
        Me.TabPageAutoWork.UseVisualStyleBackColor = True
        '
        'rtxtLogAutoMode
        '
        Me.rtxtLogAutoMode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rtxtLogAutoMode.Location = New System.Drawing.Point(3, 3)
        Me.rtxtLogAutoMode.Name = "rtxtLogAutoMode"
        Me.rtxtLogAutoMode.Size = New System.Drawing.Size(552, 481)
        Me.rtxtLogAutoMode.TabIndex = 7
        Me.rtxtLogAutoMode.Text = ""
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.Controls.Add(Me.ProgressBar1)
        Me.Panel1.Controls.Add(Me.chkLogAutoScroll)
        Me.Panel1.Controls.Add(Me.cmdStop)
        Me.Panel1.Controls.Add(Me.cmdStart)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(3, 484)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(552, 61)
        Me.Panel1.TabIndex = 6
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ProgressBar1.Location = New System.Drawing.Point(0, 0)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(552, 23)
        Me.ProgressBar1.Step = 1
        Me.ProgressBar1.TabIndex = 3
        '
        'chkLogAutoScroll
        '
        Me.chkLogAutoScroll.AutoSize = True
        Me.chkLogAutoScroll.Checked = True
        Me.chkLogAutoScroll.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkLogAutoScroll.Location = New System.Drawing.Point(238, 33)
        Me.chkLogAutoScroll.Name = "chkLogAutoScroll"
        Me.chkLogAutoScroll.Size = New System.Drawing.Size(128, 17)
        Me.chkLogAutoScroll.TabIndex = 2
        Me.chkLogAutoScroll.Text = "Автопрокрутка лога"
        Me.chkLogAutoScroll.UseVisualStyleBackColor = True
        '
        'cmdStop
        '
        Me.cmdStop.Enabled = False
        Me.cmdStop.Location = New System.Drawing.Point(86, 29)
        Me.cmdStop.Name = "cmdStop"
        Me.cmdStop.Size = New System.Drawing.Size(75, 23)
        Me.cmdStop.TabIndex = 1
        Me.cmdStop.Text = "СТОП"
        Me.cmdStop.UseVisualStyleBackColor = True
        '
        'cmdStart
        '
        Me.cmdStart.Location = New System.Drawing.Point(5, 29)
        Me.cmdStart.Name = "cmdStart"
        Me.cmdStart.Size = New System.Drawing.Size(75, 23)
        Me.cmdStart.TabIndex = 0
        Me.cmdStart.Text = "СТАРТ"
        Me.cmdStart.UseVisualStyleBackColor = True
        '
        'StatusStripPacketMode
        '
        Me.StatusStripPacketMode.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PacketModeProgressBar, Me.tslblElapsedTime, Me.ToolStripStatusLabel1, Me.ToolStripStatusLabel2, Me.ToolStripStatusLabel3})
        Me.StatusStripPacketMode.Location = New System.Drawing.Point(3, 511)
        Me.StatusStripPacketMode.Name = "StatusStripPacketMode"
        Me.StatusStripPacketMode.Size = New System.Drawing.Size(512, 22)
        Me.StatusStripPacketMode.TabIndex = 5
        Me.StatusStripPacketMode.Text = "StatusStrip1"
        Me.StatusStripPacketMode.Visible = False
        '
        'PacketModeProgressBar
        '
        Me.PacketModeProgressBar.AutoSize = False
        Me.PacketModeProgressBar.Name = "PacketModeProgressBar"
        Me.PacketModeProgressBar.Size = New System.Drawing.Size(156, 16)
        '
        'tslblElapsedTime
        '
        Me.tslblElapsedTime.Name = "tslblElapsedTime"
        Me.tslblElapsedTime.Size = New System.Drawing.Size(97, 17)
        Me.tslblElapsedTime.Text = "Времени прошло: "
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(51, 17)
        Me.ToolStripStatusLabel1.Text = "00:00:00"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(113, 17)
        Me.ToolStripStatusLabel2.Text = "Осталось примерно: "
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(51, 17)
        Me.ToolStripStatusLabel3.Text = "00:00:00"
        '
        'TabPageConfig
        '
        Me.TabPageConfig.Controls.Add(Me.SplitContainer1)
        Me.TabPageConfig.Controls.Add(Me.gBoxMeterSettings)
        Me.TabPageConfig.Location = New System.Drawing.Point(4, 22)
        Me.TabPageConfig.Name = "TabPageConfig"
        Me.TabPageConfig.Size = New System.Drawing.Size(558, 548)
        Me.TabPageConfig.TabIndex = 2
        Me.TabPageConfig.Text = "Конфигуратор"
        Me.TabPageConfig.UseVisualStyleBackColor = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 177)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.cmdHungUp)
        Me.SplitContainer1.Panel1.Controls.Add(Me.cmdDialUp)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.rtxtLogManualMode)
        Me.SplitContainer1.Size = New System.Drawing.Size(558, 371)
        Me.SplitContainer1.SplitterDistance = 31
        Me.SplitContainer1.TabIndex = 6
        '
        'cmdHungUp
        '
        Me.cmdHungUp.Enabled = False
        Me.cmdHungUp.Location = New System.Drawing.Point(313, 3)
        Me.cmdHungUp.Name = "cmdHungUp"
        Me.cmdHungUp.Size = New System.Drawing.Size(229, 23)
        Me.cmdHungUp.TabIndex = 7
        Me.cmdHungUp.Text = "Положить трубку"
        Me.cmdHungUp.UseVisualStyleBackColor = True
        '
        'cmdDialUp
        '
        Me.cmdDialUp.Location = New System.Drawing.Point(11, 3)
        Me.cmdDialUp.Name = "cmdDialUp"
        Me.cmdDialUp.Size = New System.Drawing.Size(239, 23)
        Me.cmdDialUp.TabIndex = 6
        Me.cmdDialUp.Text = "Соединиться с удаленным модемом"
        Me.cmdDialUp.UseVisualStyleBackColor = True
        '
        'rtxtLogManualMode
        '
        Me.rtxtLogManualMode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rtxtLogManualMode.Location = New System.Drawing.Point(0, 0)
        Me.rtxtLogManualMode.Name = "rtxtLogManualMode"
        Me.rtxtLogManualMode.Size = New System.Drawing.Size(558, 336)
        Me.rtxtLogManualMode.TabIndex = 0
        Me.rtxtLogManualMode.Text = ""
        '
        'gBoxMeterSettings
        '
        Me.gBoxMeterSettings.Controls.Add(Me.cmdReadAll)
        Me.gBoxMeterSettings.Controls.Add(Me.cmdChangePassword)
        Me.gBoxMeterSettings.Controls.Add(Me.txtPhoneNumber)
        Me.gBoxMeterSettings.Controls.Add(Me.cmdSaveSysTimeoutCoeff)
        Me.gBoxMeterSettings.Controls.Add(Me.txtSysTimeoutCoeff)
        Me.gBoxMeterSettings.Controls.Add(Me.lblSysTimeoutCoeff)
        Me.gBoxMeterSettings.Controls.Add(Me.txtDateOfManufacture)
        Me.gBoxMeterSettings.Controls.Add(Me.lblDateOfManufacture)
        Me.gBoxMeterSettings.Controls.Add(Me.chkSavePhoneNumberOnExit)
        Me.gBoxMeterSettings.Controls.Add(Me.lblPhoneNumber)
        Me.gBoxMeterSettings.Controls.Add(Me.txtPassword)
        Me.gBoxMeterSettings.Controls.Add(Me.lblPassword)
        Me.gBoxMeterSettings.Controls.Add(Me.cboAccessLevel)
        Me.gBoxMeterSettings.Controls.Add(Me.lblAccessLevel)
        Me.gBoxMeterSettings.Controls.Add(Me.txtSeralNumber)
        Me.gBoxMeterSettings.Controls.Add(Me.lblSeralNumber)
        Me.gBoxMeterSettings.Controls.Add(Me.lblMeterID)
        Me.gBoxMeterSettings.Controls.Add(Me.numupMeterNetAddr)
        Me.gBoxMeterSettings.Location = New System.Drawing.Point(11, 3)
        Me.gBoxMeterSettings.Name = "gBoxMeterSettings"
        Me.gBoxMeterSettings.Size = New System.Drawing.Size(531, 156)
        Me.gBoxMeterSettings.TabIndex = 0
        Me.gBoxMeterSettings.TabStop = False
        Me.gBoxMeterSettings.Text = "Определения счетчика"
        '
        'cmdReadAll
        '
        Me.cmdReadAll.Location = New System.Drawing.Point(9, 100)
        Me.cmdReadAll.Name = "cmdReadAll"
        Me.cmdReadAll.Size = New System.Drawing.Size(516, 23)
        Me.cmdReadAll.TabIndex = 16
        Me.cmdReadAll.Text = "Обновить данные"
        Me.cmdReadAll.UseVisualStyleBackColor = True
        '
        'cmdChangePassword
        '
        Me.cmdChangePassword.Location = New System.Drawing.Point(105, 72)
        Me.cmdChangePassword.Name = "cmdChangePassword"
        Me.cmdChangePassword.Size = New System.Drawing.Size(75, 23)
        Me.cmdChangePassword.TabIndex = 6
        Me.cmdChangePassword.Text = "Изменить"
        Me.cmdChangePassword.UseVisualStyleBackColor = True
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Location = New System.Drawing.Point(202, 130)
        Me.txtPhoneNumber.MaxLength = 11
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(76, 20)
        Me.txtPhoneNumber.TabIndex = 7
        Me.txtPhoneNumber.Text = "89163884504"
        '
        'cmdSaveSysTimeoutCoeff
        '
        Me.cmdSaveSysTimeoutCoeff.Location = New System.Drawing.Point(421, 72)
        Me.cmdSaveSysTimeoutCoeff.Name = "cmdSaveSysTimeoutCoeff"
        Me.cmdSaveSysTimeoutCoeff.Size = New System.Drawing.Size(104, 23)
        Me.cmdSaveSysTimeoutCoeff.TabIndex = 15
        Me.cmdSaveSysTimeoutCoeff.Text = "Изменить"
        Me.cmdSaveSysTimeoutCoeff.UseVisualStyleBackColor = True
        '
        'txtSysTimeoutCoeff
        '
        Me.txtSysTimeoutCoeff.Enabled = False
        Me.txtSysTimeoutCoeff.Location = New System.Drawing.Point(380, 74)
        Me.txtSysTimeoutCoeff.Name = "txtSysTimeoutCoeff"
        Me.txtSysTimeoutCoeff.Size = New System.Drawing.Size(35, 20)
        Me.txtSysTimeoutCoeff.TabIndex = 14
        Me.txtSysTimeoutCoeff.Tag = "Always Disable"
        '
        'lblSysTimeoutCoeff
        '
        Me.lblSysTimeoutCoeff.AutoSize = True
        Me.lblSysTimeoutCoeff.Location = New System.Drawing.Point(196, 77)
        Me.lblSysTimeoutCoeff.Name = "lblSysTimeoutCoeff"
        Me.lblSysTimeoutCoeff.Size = New System.Drawing.Size(178, 13)
        Me.lblSysTimeoutCoeff.TabIndex = 13
        Me.lblSysTimeoutCoeff.Text = "Множитель системного таймаута"
        '
        'txtDateOfManufacture
        '
        Me.txtDateOfManufacture.Enabled = False
        Me.txtDateOfManufacture.Location = New System.Drawing.Point(341, 46)
        Me.txtDateOfManufacture.Name = "txtDateOfManufacture"
        Me.txtDateOfManufacture.Size = New System.Drawing.Size(184, 20)
        Me.txtDateOfManufacture.TabIndex = 12
        Me.txtDateOfManufacture.Tag = "Always Disable"
        '
        'lblDateOfManufacture
        '
        Me.lblDateOfManufacture.AutoSize = True
        Me.lblDateOfManufacture.Location = New System.Drawing.Point(228, 49)
        Me.lblDateOfManufacture.Name = "lblDateOfManufacture"
        Me.lblDateOfManufacture.Size = New System.Drawing.Size(106, 13)
        Me.lblDateOfManufacture.TabIndex = 11
        Me.lblDateOfManufacture.Text = "Дата изготовления"
        '
        'chkSavePhoneNumberOnExit
        '
        Me.chkSavePhoneNumberOnExit.AutoSize = True
        Me.chkSavePhoneNumberOnExit.Location = New System.Drawing.Point(309, 132)
        Me.chkSavePhoneNumberOnExit.Name = "chkSavePhoneNumberOnExit"
        Me.chkSavePhoneNumberOnExit.Size = New System.Drawing.Size(140, 17)
        Me.chkSavePhoneNumberOnExit.TabIndex = 8
        Me.chkSavePhoneNumberOnExit.Text = "Сохранить при выходе"
        Me.chkSavePhoneNumberOnExit.UseVisualStyleBackColor = True
        '
        'lblPhoneNumber
        '
        Me.lblPhoneNumber.AutoSize = True
        Me.lblPhoneNumber.Location = New System.Drawing.Point(6, 133)
        Me.lblPhoneNumber.Name = "lblPhoneNumber"
        Me.lblPhoneNumber.Size = New System.Drawing.Size(197, 13)
        Me.lblPhoneNumber.TabIndex = 7
        Me.lblPhoneNumber.Text = "Номер телефона удаленного модема"
        '
        'txtPassword
        '
        Me.txtPassword.AutoCompleteCustomSource.AddRange(New String() {"111111", "123000", "222222"})
        Me.txtPassword.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.txtPassword.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.txtPassword.Location = New System.Drawing.Point(57, 74)
        Me.txtPassword.MaxLength = 6
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(43, 20)
        Me.txtPassword.TabIndex = 5
        Me.txtPassword.Text = "222222"
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(6, 77)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(45, 13)
        Me.lblPassword.TabIndex = 4
        Me.lblPassword.Text = "Пароль"
        '
        'cboAccessLevel
        '
        Me.cboAccessLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAccessLevel.FormattingEnabled = True
        Me.cboAccessLevel.Items.AddRange(New Object() {"1-User", "2-Admin"})
        Me.cboAccessLevel.Location = New System.Drawing.Point(106, 46)
        Me.cboAccessLevel.Name = "cboAccessLevel"
        Me.cboAccessLevel.Size = New System.Drawing.Size(74, 21)
        Me.cboAccessLevel.TabIndex = 3
        '
        'lblAccessLevel
        '
        Me.lblAccessLevel.AutoSize = True
        Me.lblAccessLevel.Location = New System.Drawing.Point(6, 49)
        Me.lblAccessLevel.Name = "lblAccessLevel"
        Me.lblAccessLevel.Size = New System.Drawing.Size(94, 13)
        Me.lblAccessLevel.TabIndex = 2
        Me.lblAccessLevel.Text = "Уровень доступа"
        '
        'txtSeralNumber
        '
        Me.txtSeralNumber.Enabled = False
        Me.txtSeralNumber.Location = New System.Drawing.Point(341, 18)
        Me.txtSeralNumber.Name = "txtSeralNumber"
        Me.txtSeralNumber.Size = New System.Drawing.Size(184, 20)
        Me.txtSeralNumber.TabIndex = 10
        Me.txtSeralNumber.Tag = "Always Disable"
        '
        'lblSeralNumber
        '
        Me.lblSeralNumber.AutoSize = True
        Me.lblSeralNumber.Location = New System.Drawing.Point(235, 21)
        Me.lblSeralNumber.Name = "lblSeralNumber"
        Me.lblSeralNumber.Size = New System.Drawing.Size(99, 13)
        Me.lblSeralNumber.TabIndex = 9
        Me.lblSeralNumber.Text = "Сериийный номер"
        '
        'lblMeterID
        '
        Me.lblMeterID.AutoSize = True
        Me.lblMeterID.Location = New System.Drawing.Point(6, 21)
        Me.lblMeterID.Name = "lblMeterID"
        Me.lblMeterID.Size = New System.Drawing.Size(124, 13)
        Me.lblMeterID.TabIndex = 0
        Me.lblMeterID.Text = "Сетевой адрес (0 - 254)"
        '
        'numupMeterNetAddr
        '
        Me.numupMeterNetAddr.Location = New System.Drawing.Point(136, 19)
        Me.numupMeterNetAddr.Maximum = New Decimal(New Integer() {255, 0, 0, 0})
        Me.numupMeterNetAddr.Name = "numupMeterNetAddr"
        Me.numupMeterNetAddr.Size = New System.Drawing.Size(44, 20)
        Me.numupMeterNetAddr.TabIndex = 1
        '
        'TabPageSettings
        '
        Me.TabPageSettings.Controls.Add(Me.gBoxConnection)
        Me.TabPageSettings.Controls.Add(Me.CommandPanel)
        Me.TabPageSettings.Controls.Add(Me.gBoxDataSource)
        Me.TabPageSettings.Location = New System.Drawing.Point(4, 22)
        Me.TabPageSettings.Name = "TabPageSettings"
        Me.TabPageSettings.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPageSettings.Size = New System.Drawing.Size(558, 548)
        Me.TabPageSettings.TabIndex = 1
        Me.TabPageSettings.Text = "Настройки"
        Me.TabPageSettings.UseVisualStyleBackColor = True
        '
        'gBoxConnection
        '
        Me.gBoxConnection.Controls.Add(Me.gBoxOther)
        Me.gBoxConnection.Controls.Add(Me.gBoxLAN)
        Me.gBoxConnection.Controls.Add(Me.gBoxInterface)
        Me.gBoxConnection.Controls.Add(Me.gBoxSerialPort)
        Me.gBoxConnection.Location = New System.Drawing.Point(8, 90)
        Me.gBoxConnection.Name = "gBoxConnection"
        Me.gBoxConnection.Size = New System.Drawing.Size(536, 400)
        Me.gBoxConnection.TabIndex = 1
        Me.gBoxConnection.TabStop = False
        Me.gBoxConnection.Text = "Параметры связи"
        '
        'gBoxOther
        '
        Me.gBoxOther.Controls.Add(Me.txtChannelDelay)
        Me.gBoxOther.Controls.Add(Me.lblChannelDelay)
        Me.gBoxOther.Location = New System.Drawing.Point(6, 336)
        Me.gBoxOther.Name = "gBoxOther"
        Me.gBoxOther.Size = New System.Drawing.Size(524, 58)
        Me.gBoxOther.TabIndex = 3
        Me.gBoxOther.TabStop = False
        Me.gBoxOther.Text = "Дополнительные параметры"
        '
        'txtChannelDelay
        '
        Me.txtChannelDelay.Location = New System.Drawing.Point(138, 22)
        Me.txtChannelDelay.Name = "txtChannelDelay"
        Me.txtChannelDelay.Size = New System.Drawing.Size(97, 20)
        Me.txtChannelDelay.TabIndex = 1
        '
        'lblChannelDelay
        '
        Me.lblChannelDelay.AutoSize = True
        Me.lblChannelDelay.Location = New System.Drawing.Point(6, 25)
        Me.lblChannelDelay.Name = "lblChannelDelay"
        Me.lblChannelDelay.Size = New System.Drawing.Size(126, 13)
        Me.lblChannelDelay.TabIndex = 0
        Me.lblChannelDelay.Text = "Задержка в канале, мс"
        '
        'gBoxLAN
        '
        Me.gBoxLAN.Controls.Add(Me.txtIPPort)
        Me.gBoxLAN.Controls.Add(Me.lblIPPort)
        Me.gBoxLAN.Controls.Add(Me.txtIP)
        Me.gBoxLAN.Controls.Add(Me.lblIP)
        Me.gBoxLAN.Location = New System.Drawing.Point(256, 76)
        Me.gBoxLAN.Name = "gBoxLAN"
        Me.gBoxLAN.Size = New System.Drawing.Size(274, 253)
        Me.gBoxLAN.TabIndex = 2
        Me.gBoxLAN.TabStop = False
        Me.gBoxLAN.Text = "Локальная сеть"
        '
        'txtIPPort
        '
        Me.txtIPPort.Enabled = False
        Me.txtIPPort.Location = New System.Drawing.Point(91, 46)
        Me.txtIPPort.Name = "txtIPPort"
        Me.txtIPPort.Size = New System.Drawing.Size(141, 20)
        Me.txtIPPort.TabIndex = 3
        '
        'lblIPPort
        '
        Me.lblIPPort.AutoSize = True
        Me.lblIPPort.Enabled = False
        Me.lblIPPort.Location = New System.Drawing.Point(53, 49)
        Me.lblIPPort.Name = "lblIPPort"
        Me.lblIPPort.Size = New System.Drawing.Size(32, 13)
        Me.lblIPPort.TabIndex = 2
        Me.lblIPPort.Text = "Порт"
        '
        'txtIP
        '
        Me.txtIP.Enabled = False
        Me.txtIP.Location = New System.Drawing.Point(91, 19)
        Me.txtIP.Name = "txtIP"
        Me.txtIP.Size = New System.Drawing.Size(141, 20)
        Me.txtIP.TabIndex = 1
        '
        'lblIP
        '
        Me.lblIP.AutoSize = True
        Me.lblIP.Enabled = False
        Me.lblIP.Location = New System.Drawing.Point(5, 22)
        Me.lblIP.Name = "lblIP"
        Me.lblIP.Size = New System.Drawing.Size(80, 13)
        Me.lblIP.TabIndex = 0
        Me.lblIP.Text = "IP Устройства"
        '
        'gBoxInterface
        '
        Me.gBoxInterface.Controls.Add(Me.rButtonRawTCP)
        Me.gBoxInterface.Controls.Add(Me.rButtonCAN)
        Me.gBoxInterface.Controls.Add(Me.rButtonRS)
        Me.gBoxInterface.Location = New System.Drawing.Point(6, 19)
        Me.gBoxInterface.Name = "gBoxInterface"
        Me.gBoxInterface.Size = New System.Drawing.Size(524, 51)
        Me.gBoxInterface.TabIndex = 0
        Me.gBoxInterface.TabStop = False
        Me.gBoxInterface.Text = "Интерфейс"
        '
        'rButtonRawTCP
        '
        Me.rButtonRawTCP.AutoSize = True
        Me.rButtonRawTCP.Enabled = False
        Me.rButtonRawTCP.Location = New System.Drawing.Point(258, 19)
        Me.rButtonRawTCP.Name = "rButtonRawTCP"
        Me.rButtonRawTCP.Size = New System.Drawing.Size(71, 17)
        Me.rButtonRawTCP.TabIndex = 2
        Me.rButtonRawTCP.Text = "Raw TCP"
        Me.rButtonRawTCP.UseVisualStyleBackColor = True
        '
        'rButtonCAN
        '
        Me.rButtonCAN.AutoSize = True
        Me.rButtonCAN.Location = New System.Drawing.Point(76, 19)
        Me.rButtonCAN.Name = "rButtonCAN"
        Me.rButtonCAN.Size = New System.Drawing.Size(47, 17)
        Me.rButtonCAN.TabIndex = 1
        Me.rButtonCAN.Text = "CAN"
        Me.rButtonCAN.UseVisualStyleBackColor = True
        '
        'rButtonRS
        '
        Me.rButtonRS.AutoSize = True
        Me.rButtonRS.Location = New System.Drawing.Point(12, 19)
        Me.rButtonRS.Name = "rButtonRS"
        Me.rButtonRS.Size = New System.Drawing.Size(58, 17)
        Me.rButtonRS.TabIndex = 0
        Me.rButtonRS.Text = "RS-xxx"
        Me.rButtonRS.UseVisualStyleBackColor = True
        '
        'gBoxSerialPort
        '
        Me.gBoxSerialPort.Controls.Add(Me.txtModemInitString)
        Me.gBoxSerialPort.Controls.Add(Me.lblModemInitString)
        Me.gBoxSerialPort.Controls.Add(Me.chkUseModem)
        Me.gBoxSerialPort.Controls.Add(Me.lblFlowControl)
        Me.gBoxSerialPort.Controls.Add(Me.cboFlowControl)
        Me.gBoxSerialPort.Controls.Add(Me.lblStopBits)
        Me.gBoxSerialPort.Controls.Add(Me.cboStopBits)
        Me.gBoxSerialPort.Controls.Add(Me.lblParity)
        Me.gBoxSerialPort.Controls.Add(Me.cboParity)
        Me.gBoxSerialPort.Controls.Add(Me.lblDataBits)
        Me.gBoxSerialPort.Controls.Add(Me.cboDataBits)
        Me.gBoxSerialPort.Controls.Add(Me.lblBaudRate)
        Me.gBoxSerialPort.Controls.Add(Me.cboBaudRate)
        Me.gBoxSerialPort.Controls.Add(Me.cboPortName)
        Me.gBoxSerialPort.Controls.Add(Me.lblPort)
        Me.gBoxSerialPort.Location = New System.Drawing.Point(6, 76)
        Me.gBoxSerialPort.Name = "gBoxSerialPort"
        Me.gBoxSerialPort.Size = New System.Drawing.Size(244, 253)
        Me.gBoxSerialPort.TabIndex = 1
        Me.gBoxSerialPort.TabStop = False
        Me.gBoxSerialPort.Text = "Последовательный порт"
        '
        'txtModemInitString
        '
        Me.txtModemInitString.Location = New System.Drawing.Point(6, 223)
        Me.txtModemInitString.Name = "txtModemInitString"
        Me.txtModemInitString.Size = New System.Drawing.Size(228, 20)
        Me.txtModemInitString.TabIndex = 14
        '
        'lblModemInitString
        '
        Me.lblModemInitString.AutoSize = True
        Me.lblModemInitString.Location = New System.Drawing.Point(3, 207)
        Me.lblModemInitString.Name = "lblModemInitString"
        Me.lblModemInitString.Size = New System.Drawing.Size(167, 13)
        Me.lblModemInitString.TabIndex = 13
        Me.lblModemInitString.Text = "Строка инициализации модема"
        '
        'chkUseModem
        '
        Me.chkUseModem.AutoSize = True
        Me.chkUseModem.Location = New System.Drawing.Point(7, 181)
        Me.chkUseModem.Name = "chkUseModem"
        Me.chkUseModem.Size = New System.Drawing.Size(228, 17)
        Me.chkUseModem.TabIndex = 12
        Me.chkUseModem.Text = "Соединение с использованием модема"
        Me.chkUseModem.UseVisualStyleBackColor = True
        '
        'lblFlowControl
        '
        Me.lblFlowControl.AutoSize = True
        Me.lblFlowControl.Location = New System.Drawing.Point(4, 157)
        Me.lblFlowControl.Name = "lblFlowControl"
        Me.lblFlowControl.Size = New System.Drawing.Size(115, 13)
        Me.lblFlowControl.TabIndex = 10
        Me.lblFlowControl.Text = "Управление потоком"
        '
        'cboFlowControl
        '
        Me.cboFlowControl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFlowControl.FormattingEnabled = True
        Me.cboFlowControl.Items.AddRange(New Object() {"Xon/Xoff", "RTS/CTS", "None"})
        Me.cboFlowControl.Location = New System.Drawing.Point(125, 154)
        Me.cboFlowControl.Name = "cboFlowControl"
        Me.cboFlowControl.Size = New System.Drawing.Size(109, 21)
        Me.cboFlowControl.TabIndex = 11
        '
        'lblStopBits
        '
        Me.lblStopBits.AutoSize = True
        Me.lblStopBits.Location = New System.Drawing.Point(60, 130)
        Me.lblStopBits.Name = "lblStopBits"
        Me.lblStopBits.Size = New System.Drawing.Size(59, 13)
        Me.lblStopBits.TabIndex = 8
        Me.lblStopBits.Text = "Стоп биты"
        '
        'cboStopBits
        '
        Me.cboStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStopBits.FormattingEnabled = True
        Me.cboStopBits.Items.AddRange(New Object() {"1", "1,5", "2"})
        Me.cboStopBits.Location = New System.Drawing.Point(125, 127)
        Me.cboStopBits.Name = "cboStopBits"
        Me.cboStopBits.Size = New System.Drawing.Size(109, 21)
        Me.cboStopBits.TabIndex = 9
        '
        'lblParity
        '
        Me.lblParity.AutoSize = True
        Me.lblParity.Location = New System.Drawing.Point(16, 103)
        Me.lblParity.Name = "lblParity"
        Me.lblParity.Size = New System.Drawing.Size(103, 13)
        Me.lblParity.TabIndex = 6
        Me.lblParity.Text = "Контроль четности"
        '
        'cboParity
        '
        Me.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboParity.FormattingEnabled = True
        Me.cboParity.Items.AddRange(New Object() {"Even", "Odd", "None", "Mark", "Space"})
        Me.cboParity.Location = New System.Drawing.Point(125, 100)
        Me.cboParity.Name = "cboParity"
        Me.cboParity.Size = New System.Drawing.Size(109, 21)
        Me.cboParity.TabIndex = 7
        '
        'lblDataBits
        '
        Me.lblDataBits.AutoSize = True
        Me.lblDataBits.Location = New System.Drawing.Point(46, 76)
        Me.lblDataBits.Name = "lblDataBits"
        Me.lblDataBits.Size = New System.Drawing.Size(73, 13)
        Me.lblDataBits.TabIndex = 4
        Me.lblDataBits.Text = "Биты данных"
        '
        'cboDataBits
        '
        Me.cboDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDataBits.FormattingEnabled = True
        Me.cboDataBits.Items.AddRange(New Object() {"6", "7", "8"})
        Me.cboDataBits.Location = New System.Drawing.Point(125, 73)
        Me.cboDataBits.Name = "cboDataBits"
        Me.cboDataBits.Size = New System.Drawing.Size(109, 21)
        Me.cboDataBits.TabIndex = 5
        '
        'lblBaudRate
        '
        Me.lblBaudRate.AutoSize = True
        Me.lblBaudRate.Location = New System.Drawing.Point(64, 49)
        Me.lblBaudRate.Name = "lblBaudRate"
        Me.lblBaudRate.Size = New System.Drawing.Size(55, 13)
        Me.lblBaudRate.TabIndex = 2
        Me.lblBaudRate.Text = "Скорость"
        '
        'cboBaudRate
        '
        Me.cboBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBaudRate.FormattingEnabled = True
        Me.cboBaudRate.Items.AddRange(New Object() {"300", "600", "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200"})
        Me.cboBaudRate.Location = New System.Drawing.Point(125, 46)
        Me.cboBaudRate.Name = "cboBaudRate"
        Me.cboBaudRate.Size = New System.Drawing.Size(109, 21)
        Me.cboBaudRate.TabIndex = 3
        '
        'cboPortName
        '
        Me.cboPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPortName.Location = New System.Drawing.Point(125, 19)
        Me.cboPortName.Name = "cboPortName"
        Me.cboPortName.Size = New System.Drawing.Size(109, 21)
        Me.cboPortName.Sorted = True
        Me.cboPortName.TabIndex = 1
        '
        'lblPort
        '
        Me.lblPort.AutoSize = True
        Me.lblPort.Location = New System.Drawing.Point(87, 22)
        Me.lblPort.Name = "lblPort"
        Me.lblPort.Size = New System.Drawing.Size(32, 13)
        Me.lblPort.TabIndex = 0
        Me.lblPort.Text = "Порт"
        '
        'CommandPanel
        '
        Me.CommandPanel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.CommandPanel.Controls.Add(Me.cmdCancel)
        Me.CommandPanel.Controls.Add(Me.cmdSave)
        Me.CommandPanel.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.CommandPanel.Location = New System.Drawing.Point(3, 508)
        Me.CommandPanel.Name = "CommandPanel"
        Me.CommandPanel.Size = New System.Drawing.Size(552, 37)
        Me.CommandPanel.TabIndex = 2
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(116, 6)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
        Me.cmdCancel.TabIndex = 1
        Me.cmdCancel.Text = "Отмена"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'cmdSave
        '
        Me.cmdSave.Enabled = False
        Me.cmdSave.Location = New System.Drawing.Point(19, 6)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 0
        Me.cmdSave.Text = "Применить"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'gBoxDataSource
        '
        Me.gBoxDataSource.Controls.Add(Me.cmdCreateConnection)
        Me.gBoxDataSource.Controls.Add(Me.txtConnectionString)
        Me.gBoxDataSource.Controls.Add(Me.rButtonDatabase)
        Me.gBoxDataSource.Controls.Add(Me.cmdSelectFile)
        Me.gBoxDataSource.Controls.Add(Me.txtFilePath)
        Me.gBoxDataSource.Controls.Add(Me.rButtonFile)
        Me.gBoxDataSource.Location = New System.Drawing.Point(8, 6)
        Me.gBoxDataSource.Name = "gBoxDataSource"
        Me.gBoxDataSource.Size = New System.Drawing.Size(536, 77)
        Me.gBoxDataSource.TabIndex = 0
        Me.gBoxDataSource.TabStop = False
        Me.gBoxDataSource.Text = "Источник данных"
        '
        'cmdCreateConnection
        '
        Me.cmdCreateConnection.Location = New System.Drawing.Point(472, 41)
        Me.cmdCreateConnection.Name = "cmdCreateConnection"
        Me.cmdCreateConnection.Size = New System.Drawing.Size(58, 23)
        Me.cmdCreateConnection.TabIndex = 5
        Me.cmdCreateConnection.Text = "Выбор"
        Me.cmdCreateConnection.UseVisualStyleBackColor = True
        '
        'txtConnectionString
        '
        Me.txtConnectionString.Location = New System.Drawing.Point(104, 43)
        Me.txtConnectionString.Name = "txtConnectionString"
        Me.txtConnectionString.Size = New System.Drawing.Size(362, 20)
        Me.txtConnectionString.TabIndex = 4
        '
        'rButtonDatabase
        '
        Me.rButtonDatabase.AutoSize = True
        Me.rButtonDatabase.Location = New System.Drawing.Point(7, 44)
        Me.rButtonDatabase.Name = "rButtonDatabase"
        Me.rButtonDatabase.Size = New System.Drawing.Size(90, 17)
        Me.rButtonDatabase.TabIndex = 3
        Me.rButtonDatabase.Text = "База данных"
        Me.rButtonDatabase.UseVisualStyleBackColor = True
        '
        'cmdSelectFile
        '
        Me.cmdSelectFile.Location = New System.Drawing.Point(472, 15)
        Me.cmdSelectFile.Name = "cmdSelectFile"
        Me.cmdSelectFile.Size = New System.Drawing.Size(58, 23)
        Me.cmdSelectFile.TabIndex = 2
        Me.cmdSelectFile.Text = "Выбор"
        Me.cmdSelectFile.UseVisualStyleBackColor = True
        '
        'txtFilePath
        '
        Me.txtFilePath.Location = New System.Drawing.Point(104, 17)
        Me.txtFilePath.Name = "txtFilePath"
        Me.txtFilePath.Size = New System.Drawing.Size(362, 20)
        Me.txtFilePath.TabIndex = 1
        '
        'rButtonFile
        '
        Me.rButtonFile.AutoSize = True
        Me.rButtonFile.Location = New System.Drawing.Point(7, 20)
        Me.rButtonFile.Name = "rButtonFile"
        Me.rButtonFile.Size = New System.Drawing.Size(54, 17)
        Me.rButtonFile.TabIndex = 0
        Me.rButtonFile.Text = "Файл"
        Me.rButtonFile.UseVisualStyleBackColor = True
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(566, 574)
        Me.Controls.Add(Me.TabControlMain)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(574, 601)
        Me.Name = "Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Счетчик Меркурий 230 - "
        Me.TabControlMain.ResumeLayout(False)
        Me.TabPageAutoWork.ResumeLayout(False)
        Me.TabPageAutoWork.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.StatusStripPacketMode.ResumeLayout(False)
        Me.StatusStripPacketMode.PerformLayout()
        Me.TabPageConfig.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.gBoxMeterSettings.ResumeLayout(False)
        Me.gBoxMeterSettings.PerformLayout()
        CType(Me.numupMeterNetAddr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPageSettings.ResumeLayout(False)
        Me.gBoxConnection.ResumeLayout(False)
        Me.gBoxOther.ResumeLayout(False)
        Me.gBoxOther.PerformLayout()
        Me.gBoxLAN.ResumeLayout(False)
        Me.gBoxLAN.PerformLayout()
        Me.gBoxInterface.ResumeLayout(False)
        Me.gBoxInterface.PerformLayout()
        Me.gBoxSerialPort.ResumeLayout(False)
        Me.gBoxSerialPort.PerformLayout()
        Me.CommandPanel.ResumeLayout(False)
        Me.gBoxDataSource.ResumeLayout(False)
        Me.gBoxDataSource.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents TabPageAutoWork As System.Windows.Forms.TabPage
    Friend WithEvents TabPageSettings As System.Windows.Forms.TabPage
    Friend WithEvents gBoxDataSource As System.Windows.Forms.GroupBox
    Friend WithEvents cmdCreateConnection As System.Windows.Forms.Button
    Friend WithEvents txtConnectionString As System.Windows.Forms.TextBox
    Friend WithEvents rButtonDatabase As System.Windows.Forms.RadioButton
    Friend WithEvents cmdSelectFile As System.Windows.Forms.Button
    Friend WithEvents txtFilePath As System.Windows.Forms.TextBox
    Friend WithEvents rButtonFile As System.Windows.Forms.RadioButton
    Friend WithEvents CommandPanel As System.Windows.Forms.Panel
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents cmdSave As System.Windows.Forms.Button
    Friend WithEvents gBoxConnection As System.Windows.Forms.GroupBox

    Public Sub New()

        ' Этот вызов является обязательным для конструктора.
        InitializeComponent()

        ' Добавьте все инициализирующие действия после вызова InitializeComponent().
        Me.DataState = SettingsState.ssNoData

        Me.cboPortName.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames)

    End Sub
    Friend WithEvents TabPageConfig As System.Windows.Forms.TabPage
    Friend WithEvents gBoxOther As System.Windows.Forms.GroupBox
    Friend WithEvents txtChannelDelay As System.Windows.Forms.TextBox
    Friend WithEvents lblChannelDelay As System.Windows.Forms.Label
    Friend WithEvents gBoxLAN As System.Windows.Forms.GroupBox
    Friend WithEvents txtIPPort As System.Windows.Forms.TextBox
    Friend WithEvents lblIPPort As System.Windows.Forms.Label
    Friend WithEvents txtIP As System.Windows.Forms.TextBox
    Friend WithEvents lblIP As System.Windows.Forms.Label
    Friend WithEvents gBoxInterface As System.Windows.Forms.GroupBox
    Friend WithEvents rButtonRawTCP As System.Windows.Forms.RadioButton
    Friend WithEvents rButtonCAN As System.Windows.Forms.RadioButton
    Friend WithEvents rButtonRS As System.Windows.Forms.RadioButton
    Friend WithEvents gBoxSerialPort As System.Windows.Forms.GroupBox
    Friend WithEvents txtModemInitString As System.Windows.Forms.TextBox
    Friend WithEvents lblModemInitString As System.Windows.Forms.Label
    Friend WithEvents chkUseModem As System.Windows.Forms.CheckBox
    Friend WithEvents lblFlowControl As System.Windows.Forms.Label
    Friend WithEvents cboFlowControl As System.Windows.Forms.ComboBox
    Friend WithEvents lblStopBits As System.Windows.Forms.Label
    Friend WithEvents cboStopBits As System.Windows.Forms.ComboBox
    Friend WithEvents lblParity As System.Windows.Forms.Label
    Friend WithEvents cboParity As System.Windows.Forms.ComboBox
    Friend WithEvents lblDataBits As System.Windows.Forms.Label
    Friend WithEvents cboDataBits As System.Windows.Forms.ComboBox
    Friend WithEvents lblBaudRate As System.Windows.Forms.Label
    Friend WithEvents cboBaudRate As System.Windows.Forms.ComboBox
    Friend WithEvents cboPortName As System.Windows.Forms.ComboBox
    Friend WithEvents lblPort As System.Windows.Forms.Label
    Friend WithEvents gBoxMeterSettings As System.Windows.Forms.GroupBox
    Friend WithEvents txtSeralNumber As System.Windows.Forms.TextBox
    Friend WithEvents lblSeralNumber As System.Windows.Forms.Label
    Friend WithEvents lblMeterID As System.Windows.Forms.Label
    Friend WithEvents numupMeterNetAddr As System.Windows.Forms.NumericUpDown
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents rtxtLogManualMode As System.Windows.Forms.RichTextBox
    Friend WithEvents cboAccessLevel As System.Windows.Forms.ComboBox
    Friend WithEvents lblAccessLevel As System.Windows.Forms.Label
    Friend WithEvents chkSavePhoneNumberOnExit As System.Windows.Forms.CheckBox
    Friend WithEvents lblPhoneNumber As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents cmdSaveSysTimeoutCoeff As System.Windows.Forms.Button
    Friend WithEvents txtSysTimeoutCoeff As System.Windows.Forms.TextBox
    Friend WithEvents lblSysTimeoutCoeff As System.Windows.Forms.Label
    Friend WithEvents txtDateOfManufacture As System.Windows.Forms.TextBox
    Friend WithEvents lblDateOfManufacture As System.Windows.Forms.Label
    Friend WithEvents txtPhoneNumber As System.Windows.Forms.TextBox
    Friend WithEvents cmdChangePassword As System.Windows.Forms.Button
    Friend WithEvents cmdHungUp As System.Windows.Forms.Button
    Friend WithEvents cmdDialUp As System.Windows.Forms.Button
    Friend WithEvents cmdReadAll As System.Windows.Forms.Button
    Friend WithEvents rtxtLogAutoMode As System.Windows.Forms.RichTextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents chkLogAutoScroll As System.Windows.Forms.CheckBox
    Friend WithEvents cmdStop As System.Windows.Forms.Button
    Friend WithEvents cmdStart As System.Windows.Forms.Button
    Friend WithEvents StatusStripPacketMode As System.Windows.Forms.StatusStrip
    Friend WithEvents tslblElapsedTime As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel2 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel3 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents PacketModeProgressBar As System.Windows.Forms.ToolStripProgressBar
End Class
