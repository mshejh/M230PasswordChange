Imports M230PasswordChange.M230Config
Imports System.IO.Ports
Imports System.Threading
Imports Microsoft.Office.Interop.Excel
Imports System.Globalization

Public Class Main
    Protected Friend Enum SettingsState
        ssNoData
        ssDataReload
        ssDataChanged
    End Enum

    Private WorkThread As Thread
    Private WorkThreadStopped As New ManualResetEventSlim(True)
    Private StopThread As Thread

    Private enSettingsState As SettingsState
    Protected Friend Property DataState As SettingsState
        Set(value As SettingsState)
            enSettingsState = value
        End Set
        Get
            Return enSettingsState
        End Get
    End Property

    Private thisLock As New Object

    Delegate Sub DisplayData(stringValue As String)
    Private DelegateOfLogPrint As New DisplayData(AddressOf AppendTextToRTF)
    Private DelegateOfSerialNumberText As New DisplayData(AddressOf AppendTextTo_txtSerialNumber)
    Private DelegateOfDateOfManufactureText As New DisplayData(AddressOf AppendTextTo_txtDateOfManufacture)
    Private DelegateOfSysTimeoutCoeffText As New DisplayData(AddressOf AppendTextTo_txtSysTimeoutCoeff)
    Private DelegateOfPasswordText As New DisplayData(AddressOf AppendTextTo_txtPassword)

    Delegate Sub Enable(Obj As Object, Value As Boolean)
    Private DelegateOfControlEnable As New Enable(AddressOf SetEnable)
    Private WithEvents M230 As M230Config

    Delegate Sub ProgressBarSetIntValueCallback(ByVal _value As Integer)
    Delegate Sub ProgressBarPerformStepCallback()

    Private bStop As Boolean
    Private bAuto As Boolean = False
    Private bManual As Boolean = False
    Private PhoneNumber As String
    Private DeviceAddress As Byte = 0
    Private AccessLevel As Byte = 0
    Private Password As String = vbNullString
    Private NewPassword As String = vbNullString

    Private ResponsePointList As New List(Of ResponsePoint)

    Private excelApp As Microsoft.Office.Interop.Excel.Application
    Private excelWorkBook As Microsoft.Office.Interop.Excel.Workbook

    Private Sub RadioButtonInterface_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rButtonDatabase.CheckedChanged, _
        rButtonFile.CheckedChanged
        Me.gBoxSerialPort.Enabled = Not Me.rButtonRawTCP.Checked
        Me.gBoxLAN.Enabled = Me.rButtonRawTCP.Checked
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub RadioButtonDataSource_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rButtonRS.CheckedChanged, _
       rButtonCAN.CheckedChanged, rButtonRawTCP.CheckedChanged
        Me.txtConnectionString.Enabled = Me.rButtonDatabase.Checked
        Me.cmdCreateConnection.Enabled = Me.rButtonDatabase.Checked
        Me.txtFilePath.Enabled = Me.rButtonFile.Checked
        Me.cmdSelectFile.Enabled = Me.rButtonFile.Checked
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub cmdSave_Click(sender As System.Object, e As System.EventArgs) Handles cmdSave.Click
        SaveSettings()
    End Sub

    Private Sub cmdCancel_Click(sender As System.Object, e As System.EventArgs) Handles cmdCancel.Click
        ReloadSettings()
    End Sub

    Private Sub cmdStart_Click(sender As System.Object, e As System.EventArgs) Handles cmdStart.Click
        Me.cmdStart.Enabled = False
        SyncLock thisLock
            bStop = False
            bAuto = True
            bManual = False
        End SyncLock
        Me.rtxtLogAutoMode.AppendText(vbCrLf & vbCrLf & "[" & Now.ToLocalTime.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & _
                                      "] ---> СТАРТ ПАКЕТНОГО РЕЖИМА" & vbCrLf)

        Try
            If My.Settings.DataSourceFile Then
                If IsNothing(excelApp) Then excelApp = New Microsoft.Office.Interop.Excel.Application()
                excelApp.DisplayAlerts = False
                excelWorkBook = excelApp.Workbooks.Open(My.Settings.DataSourceFilePath, False)
            ElseIf My.Settings.DataSourceDatabase Then
                Me.rtxtLogAutoMode.AppendText("РАБОТА С БАЗОЙ ДАННЫХ ПОКА НЕ РЕАЛИЗОВАНА. ПРОВЕРЬТЕ НАСТРОЙКИ..." & vbCrLf)
                Exit Sub
            Else
                Me.rtxtLogAutoMode.AppendText("НЕ ОПРЕДЕЛЕН ИСТОЧНИК ДАННЫХ ДЛЯ ПРИЛОЖЕНИЯ. ПРОВЕРЬТЕ НАСТРОЙКИ..." & vbCrLf)
                Exit Sub
            End If
        Catch ex As System.Runtime.InteropServices.COMException
            Me.rtxtLogAutoMode.AppendText(ex.Message)
            Exit Sub
        End Try

        If M230 Is Nothing Then
            Dim sysTimeout As Byte = 1
            If My.Settings.UseModem Then sysTimeout = 10
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, SystemTimeoutCoefficient:=sysTimeout, _
                                  UseCAN:=My.Settings.UseCAN, UseModem:=My.Settings.UseModem)
        End If

        WorkThread = New Thread(AddressOf PacketModeRun)
        WorkThread.Start()
        Me.cmdStop.Enabled = True
    End Sub

    Private Sub ReloadSettings()
        My.Settings.Reload()
        Me.TabControlMain.SuspendLayout()
        Me.TabPageSettings.SuspendLayout()
        Me.gBoxConnection.SuspendLayout()
        Me.CommandPanel.SuspendLayout()
        Me.gBoxDataSource.SuspendLayout()
        Me.SuspendLayout()
        Me.rButtonFile.Checked = My.Settings.DataSourceFile
        Me.txtFilePath.Text = My.Settings.DataSourceFilePath
        Me.txtFilePath.Enabled = My.Settings.DataSourceFile
        Me.rButtonDatabase.Checked = My.Settings.DataSourceDatabase
        Me.txtConnectionString.Text = My.Settings.DatabaseConnectionString
        Me.txtConnectionString.Enabled = My.Settings.DataSourceDatabase
        Me.rButtonRS.Checked = My.Settings.UseRS
        Me.rButtonCAN.Checked = My.Settings.UseCAN
        Me.cboPortName.Text = My.Settings.SerialPortName
        Dim sps() As String = My.Settings.SerialPortSettings.Split(";")
        Me.cboBaudRate.Text = sps(0)
        Me.cboDataBits.Text = sps(1)
        Select Case sps(2)
            Case "N" : Me.cboParity.Text = "None"
            Case "E" : Me.cboParity.Text = "Nven"
            Case "O" : Me.cboParity.Text = "Odd"
            Case "S" : Me.cboParity.Text = "Space"
            Case "M" : Me.cboParity.Text = "Mark"
            Case Else : Me.cboParity.Text = ""
        End Select
        Me.cboStopBits.Text = sps(3)
        Me.cboFlowControl.Text = My.Settings.SerialPortFlowControl
        Me.txtModemInitString.Text = My.Settings.ModemInitString
        Me.chkUseModem.Checked = My.Settings.UseModem
        Me.txtChannelDelay.Text = My.Settings.ChannelDelay.ToString
        Me.cmdSave.Enabled = False
        Me.TabControlMain.ResumeLayout(False)
        Me.TabPageSettings.ResumeLayout(False)
        Me.gBoxConnection.ResumeLayout(False)
        Me.gBoxConnection.PerformLayout()
        Me.CommandPanel.ResumeLayout(False)
        Me.gBoxDataSource.ResumeLayout(False)
        Me.gBoxDataSource.PerformLayout()
        Me.ResumeLayout(False)
        Me.DataState = SettingsState.ssDataReload
    End Sub

    Private Sub SaveSettings()
        My.Settings.DataSourceFile = Me.rButtonFile.Checked
        My.Settings.DataSourceFilePath = Me.txtFilePath.Text
        My.Settings.DataSourceDatabase = Me.rButtonDatabase.Checked
        My.Settings.DatabaseConnectionString = Me.txtConnectionString.Text
        My.Settings.UseModem = Me.chkUseModem.Checked
        My.Settings.UseRS = Me.rButtonRS.Checked
        My.Settings.UseCAN = Me.rButtonCAN.Checked
        My.Settings.SerialPortName = Me.cboPortName.Text
        My.Settings.SerialPortSettings = Me.cboBaudRate.Text & ";" & Me.cboDataBits.Text & ";" & Me.cboParity.Text.First _
             & ";" & Me.cboStopBits.Text
        My.Settings.ModemInitString = Me.txtModemInitString.Text
        My.Settings.ChannelDelay = Integer.Parse(Me.txtChannelDelay.Text)
        My.Settings.Save()
        Me.DataState = SettingsState.ssDataReload
        Me.cmdSave.Enabled = False
    End Sub

    Private Sub StopThreadProc()
        If Not IsNothing(WorkThread) Then
            SyncLock thisLock
                bStop = True
            End SyncLock
        End If
        On Error Resume Next
        Me.Invoke(DelegateOfLogPrint, New Object() {"ПРЕРЫВАНИЕ ПО ТРЕБОВАНИЮ ПОЛЬЗОВАТЕЛЯ..." & vbCrLf})
        WorkThreadStopped.Wait()

        If Not IsNothing(M230) Then
            M230.Dispose()
            M230 = Nothing
        End If

        SyncLock thisLock
            bAuto = False
            bManual = False
        End SyncLock
    End Sub

    Private Sub cmdStop_Click(sender As System.Object, e As System.EventArgs) Handles cmdStop.Click
        Me.cmdStop.Enabled = False
        StopThread = New Thread(AddressOf StopThreadProc)
        StopThread.Start()
    End Sub

    Private Sub M230_BytesRecieved(sender As Object, arg As BytesInBufferEventArgs) Handles M230.BytesRecieved
        Dim strBytes As String = vbNullString
        Dim dt As DateTime = Now

        For index = 0 To arg.Byffer.Length - 1
            strBytes &= arg.Byffer(index).ToString("X2") & "_"
        Next
        strBytes = strBytes.Trim("_")
        Me.Invoke(Me.DelegateOfLogPrint, "[" & dt.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & "] : <- " & strBytes & vbCrLf)
    End Sub

    Private Sub M230_BytesTransmitted(sender As Object, arg As BytesInBufferEventArgs) Handles M230.BytesTransmitted
        Dim strBytes As String = vbNullString
        Dim dt As DateTime = Now

        For index = 0 To arg.Byffer.Length - 1
            strBytes &= arg.Byffer(index).ToString("X2") & "_"
        Next
        strBytes = strBytes.Trim("_")
        Me.Invoke(Me.DelegateOfLogPrint, "[" & dt.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & "] : -> " & strBytes & vbCrLf)

    End Sub

    Private Sub M230_StringRecieved(sender As System.Object, e As StringInBufferEventArgs) Handles M230.StringRecieved
        Me.Invoke(Me.DelegateOfLogPrint, "[" & Now.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & "] : <- " & e.StringInBuffer.Trim(vbCrLf) & vbCrLf)
    End Sub

    Private Sub M230_StringTransmitted(sender As System.Object, e As StringInBufferEventArgs) Handles M230.StringTransmitted
        Me.Invoke(Me.DelegateOfLogPrint, "[" & Now.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & "] : -> " & e.StringInBuffer.Trim(vbCrLf) & vbCrLf)
    End Sub

    Private Sub PacketModeRun()
        Dim _counter, _devices As Integer
        Dim _resppoint As ResponsePoint
        Dim _device As Device
        Dim excelSheet As Worksheet
        Dim excelCellRange, nextCellRange, firstCellRange As Range
        Dim NextResppointObjectID As String

        WorkThreadStopped.Reset()

        Try
            Me.Invoke(DelegateOfLogPrint, "ЗАПОЛНЕНИЕ СПИСКА ТОЧЕК ОПРОСА ИЗ ФАЙЛА" & vbCrLf)
            excelSheet = excelWorkBook.ActiveSheet
            firstCellRange = excelSheet.Cells(2, 1)
            excelCellRange = firstCellRange
            If IsNothing(excelCellRange) Then Exit Sub

            ResponsePointList.Clear()
            ProgressBarReset(0)
            _devices = 0
            Do
                _resppoint = New ResponsePoint
                _resppoint.ObjectID = excelCellRange.Value
                _resppoint.PhoneNumber = excelCellRange.Offset(ColumnOffset:=1).Value
                _counter = 0
                ResponsePointList.Add(_resppoint)
                Me.Invoke(Me.DelegateOfLogPrint, "ДОБАВЛЕНА ТОЧКА ОПРОСА №" & _resppoint.ObjectID & vbCrLf)
                Do
                    Try
                        _device = New Device
                        _device.DeviceID = excelCellRange.Offset(RowOffset:=_counter, ColumnOffset:=3).Value
                        'Try
                        'Integer.Parse(_device.DeviceID)
                        'Catch ex As Exception
                        'MsgBox("ПАРОЛЬ ДОЛЖЕН СОСТОЯТЬ ИЗ ШЕСТИ ЦИФР!!!", MsgBoxStyle.Critical, "ОШИБКА!")
                        'Exit Do
                        'End Try
                        _device.DeviceAddress = Byte.Parse(excelCellRange.Offset(RowOffset:=_counter, ColumnOffset:=4).Value)
                        _device.WritePassword = excelCellRange.Offset(RowOffset:=_counter, ColumnOffset:=5).Value
                        _device.AccessLevel = 2
                        _resppoint.Devices.Add(_device)
                        _counter += 1
                        Me.Invoke(Me.DelegateOfLogPrint, "ДОБАВЛЕН СЧЕТЧИК №" & _device.DeviceID & vbCrLf)
                        _devices += 1
                        NextResppointObjectID = excelCellRange.Offset(RowOffset:=_counter).Value
                        If NextResppointObjectID <> _resppoint.ObjectID Then
                            Exit Do
                        End If
                        'Catch ex As Exception
                    Catch ex As ArgumentNullException
                        Exit Do
                    End Try
                Loop
                nextCellRange = excelCellRange.Offset(RowOffset:=_counter)
                excelCellRange = nextCellRange
            Loop Until nextCellRange.Value = Nothing

            If Not IsNothing(excelWorkBook) Then excelWorkBook.Close(SaveChanges:=False)

            ProgressBarSetMaximum(_devices)

            SyncLock thisLock
                If bStop Then
                    Exit Sub
                End If
            End SyncLock

            ResponsePointList.ForEach(AddressOf ChangePasswordAndCoeff)

            Me.Invoke(DelegateOfLogPrint, "СОХРАНЕНИЕ РЕЗУЛЬТАТОВ" & vbCrLf)

            excelWorkBook = excelApp.Workbooks.Open(My.Settings.DataSourceFilePath, False)
            excelSheet = excelWorkBook.ActiveSheet
            excelSheet.Range("A1").Select()

            Dim enResponsePoint As IEnumerator(Of ResponsePoint) = ResponsePointList.GetEnumerator
            enResponsePoint.Reset()
            Do While enResponsePoint.MoveNext
                excelCellRange = excelApp.Cells.Find(enResponsePoint.Current.ObjectID, LookAt:=XlLookAt.xlWhole)
                If Not IsNothing(excelCellRange) Then
                    excelCellRange.Offset(ColumnOffset:=6).Value = enResponsePoint.Current.ConnectionResult
                    Dim enDevice As IEnumerator(Of Device) = enResponsePoint.Current.Devices.GetEnumerator
                    enDevice.Reset()
                    Do While enDevice.MoveNext
                        excelCellRange = excelApp.Cells.Find(enDevice.Current.DeviceID, LookAt:=XlLookAt.xlWhole)
                        excelCellRange.Offset(ColumnOffset:=6).Value = enDevice.Current.ConnectOptionResult
                        If enDevice.Current.WritePasswordOptionResult Then
                            excelCellRange.Offset(ColumnOffset:=7).Value = "ПАРОЛЬ ИЗМЕНЕН НА:"
                            'excelCellRange.Offset(ColumnOffset:=8).Value = enDevice.Current.WritePassword
                            excelCellRange.Offset(ColumnOffset:=8).Value = enDevice.Current.ReadOnlyPassword
                        Else
                            excelCellRange.Offset(ColumnOffset:=7).Value = enDevice.Current.LastErrorResult
                            excelCellRange.Offset(ColumnOffset:=8).Value = vbNullString
                        End If
                        If enDevice.Current.CheckPasswordOptionResult Then
                            excelCellRange.Offset(ColumnOffset:=9).Value = "ГОТОВО"
                            'excelCellRange.Offset(ColumnOffset:=10).Value = "UPDATE param_oprsh2 SET pw='" & _
                            '    enDevice.Current.WritePassword & "', pwlevel=0 WHERE place_id=" & enResponsePoint.Current.ObjectID & _
                            '    " AND n_sh=" & enDevice.Current.DeviceID & ";"
                            excelCellRange.Offset(ColumnOffset:=10).Value = "ИЗМЕНЕНИЙ В БД НЕ ВНОСИТЬ!!!"
                        Else
                            excelCellRange.Offset(ColumnOffset:=9).Value = "ОШИБКА"
                        End If
                    Loop
                Else
                    Me.Invoke(DelegateOfLogPrint, "ОШИБКА!!! Не могу найти точку опроса №" & enResponsePoint.Current.ObjectID & vbCrLf)
                End If
            Loop

            If Not IsNothing(excelWorkBook) Then excelWorkBook.Close(SaveChanges:=True)

            Me.Invoke(DelegateOfLogPrint, "РЕЗУЛЬТАТЫ СОХРАНЕНЫ" & vbCrLf)

        Catch ex As Threading.ThreadAbortException
            Me.Invoke(Me.DelegateOfLogPrint, "Программа прервана." & vbCrLf)
        Catch ex As UnauthorizedAccessException
            Me.Invoke(Me.DelegateOfLogPrint, ex.Message & vbCrLf _
                      & "Вероятно порт занят другим приложением." & vbCrLf)
        Catch ex As System.IO.IOException
            Me.Invoke(Me.DelegateOfLogPrint, ex.Message & vbCrLf _
                      & "Проверьте настройки приложения." & vbCrLf)
        Catch ex As System.Threading.SynchronizationLockException
        Catch ex As Exception
            Me.Invoke(Me.DelegateOfLogPrint, "ВОЗНИКЛО НЕОБРАБОТАННОЕ ИСКЛЮЧЕНИЕ:" & vbCrLf & ex.Message & vbCrLf & vbCrLf & ex.ToString)
        Finally
            Me.Invoke(Me.DelegateOfLogPrint, vbCrLf & vbCrLf & "[" & Now.ToLocalTime.ToString("dd.mm.yyyy HH:mm:ss.ffffzzz") & _
                      "] ---> ОСТАНОВ ПАКЕТНОГО РЕЖИМА")
            If Not IsNothing(excelWorkBook) And excelApp.Workbooks.Count > 0 Then excelWorkBook.Close(SaveChanges:=True)
            If Not IsNothing(excelApp) Then
                excelApp.DisplayAlerts = True
                excelApp.Quit()
            End If
            excelApp = Nothing

            If Not IsNothing(M230) Then
                M230.Dispose()
                M230 = Nothing
            End If

            SyncLock thisLock
                bAuto = False
                bManual = False
            End SyncLock

            Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdStop, False})
            Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdStart, True})
            ProgressBarReset(0)
            WorkThreadStopped.Set()
        End Try
    End Sub

    Private Sub SetChange()
        Select Case enSettingsState
            Case SettingsState.ssDataChanged
                Me.cmdSave.Enabled = True
            Case SettingsState.ssDataReload
                Me.cmdSave.Enabled = False
            Case SettingsState.ssNoData
                Me.cmdSave.Enabled = False
                Me.cmdCancel.Enabled = False
                MsgBox("Не удалось загрузить параметры приложения!")
            Case Else
                Throw New IndexOutOfRangeException("Недопустимый индекс состояния объекта!")
        End Select
    End Sub

    Private Sub txt_Validated(sender As System.Object, e As System.EventArgs) Handles txtIP.Validated, txtChannelDelay.Validated, _
        txtConnectionString.Validated, txtFilePath.Validated, txtIP.Validated, txtIPPort.Validated, txtModemInitString.Validated, _
        chkUseModem.Validated
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub chkUseModem_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkUseModem.CheckedChanged
        Me.lblModemInitString.Enabled = Me.chkUseModem.Checked
        Me.txtModemInitString.Enabled = Me.chkUseModem.Checked
        Me.cmdDialUp.Enabled = Me.chkUseModem.Checked
        Me.cmdHungUp.Enabled = Me.chkUseModem.Checked
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub cbo_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cboPortName.SelectedIndexChanged, _
        cboBaudRate.SelectedIndexChanged, cboDataBits.SelectedIndexChanged, cboFlowControl.SelectedIndexChanged, _
        cboParity.SelectedIndexChanged, cboStopBits.SelectedIndexChanged
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub txt_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtChannelDelay.KeyPress, _
        txtConnectionString.KeyPress, txtFilePath.KeyPress, txtIP.KeyPress, txtIPPort.KeyPress, txtModemInitString.KeyPress
        If Me.DataState = SettingsState.ssDataChanged Then Exit Sub
        Me.DataState = SettingsState.ssDataChanged
        Me.SetChange()
    End Sub

    Private Sub cmdDialUp_Click(sender As System.Object, e As System.EventArgs) Handles cmdDialUp.Click
        Dim sysTimeoutCoeff As Byte = 10

        SyncLock thisLock
            bManual = True
            bStop = False
        End SyncLock

        PhoneNumber = Me.txtPhoneNumber.Text

        If M230 Is Nothing Then
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, sysTimeoutCoeff, UseCAN:=My.Settings.UseCAN, _
                                  UseModem:=True)
        End If

        WorkThread = New Threading.Thread(AddressOf PhoneCall)
        WorkThread.Start()
    End Sub

    Private Sub TabPageSettings_Enter(sender As System.Object, e As System.EventArgs) Handles TabPageSettings.Enter
        ReloadSettings()
    End Sub

    Private Sub TabPageConfig_Enter(sender As System.Object, e As System.EventArgs) Handles TabPageConfig.Enter
        If bAuto Then
            MsgBox("Программа работает в автоматическом режиме." & vbCrLf & "Переход в ручной режим невозможен.", _
                    MsgBoxStyle.Exclamation, "ПРЕДУПРЕЖДЕНИЕ!")
            Me.TabControlMain.SelectTab(0)
            Exit Sub
        End If
        Me.chkSavePhoneNumberOnExit.Checked = My.Settings.SaveLastPhoneNumber
        If My.Settings.SaveLastPhoneNumber = True Then
            Me.numupMeterNetAddr.Value = My.Settings.LastMeterAddress
            Me.cboAccessLevel.Text = My.Settings.LastAccessLevel
            Me.txtPassword.Text = My.Settings.LastPassword
            Me.txtPhoneNumber.Text = My.Settings.LastPhoneNumber
        Else
            Me.cboAccessLevel.SelectedIndex = 1
            Me.txtPassword.Text = "222222"
        End If
        Me.cmdDialUp.Enabled = My.Settings.UseModem
        Me.cmdHungUp.Enabled = My.Settings.UseModem
    End Sub

    Private Sub Main_FormClosing(sender As System.Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        StopThread = New Thread(AddressOf StopThreadProc)
        StopThread.Start()
        SaveLastSettings()
    End Sub

    Private Sub cmdHungUp_Click(sender As System.Object, e As System.EventArgs) Handles cmdHungUp.Click
        bManual = True
        Dim _counter As Integer = 0

        If Not IsNothing(WorkThread) Then
            Do Until WorkThread.ThreadState = ThreadState.Stopped
                SyncLock thisLock
                    bStop = True
                End SyncLock
            Loop
        End If

        bManual = True
        If IsNothing(M230) Then
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                  UseModem:=My.Settings.UseModem)
        End If
        Do Until M230.ModemHungUp() = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            _counter += 1
        Loop

        If Not IsNothing(M230) Then
            M230.Dispose()
            M230 = Nothing
        End If

        cmdDialUp.Enabled = True
        cmdHungUp.Enabled = False
        bManual = False
    End Sub

    Private Sub SaveLastSettings()
        If Me.chkSavePhoneNumberOnExit.Checked = True Then
            My.Settings.LastMeterAddress = Me.numupMeterNetAddr.Value
            My.Settings.LastAccessLevel = Me.cboAccessLevel.Text
            My.Settings.LastPassword = Me.txtPassword.Text
            My.Settings.LastPhoneNumber = Me.txtPhoneNumber.Text
        End If
        My.Settings.SaveLastPhoneNumber = Me.chkSavePhoneNumberOnExit.Checked
        My.Settings.Save()
    End Sub

    Private Sub TabPageConfig_Leave(sender As Object, e As EventArgs) Handles TabPageConfig.Leave
        SaveLastSettings()
    End Sub

    Sub AppendTextToRTF_AutoMode(stringValue)
        Me.rtxtLogAutoMode.AppendText(stringValue)
        If Me.chkLogAutoScroll.Checked Then Me.rtxtLogAutoMode.ScrollToCaret()
    End Sub

    Sub AppendTextToRTF_ManualMode(stringValue)
        Me.rtxtLogManualMode.AppendText(stringValue)
        Me.rtxtLogManualMode.ScrollToCaret()
    End Sub

    Private Sub PhoneCall()
        Dim counter As Integer
        Dim _stop As Boolean = False
        Dim _error As Boolean = False
        Try
            Me.Invoke(Me.DelegateOfControlEnable, {Nothing, False})
            Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdDialUp, False})
            Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdHungUp, False})
            counter = 1
            Do Until counter = My.Settings.RepeatCount + 1
                Me.Invoke(Me.DelegateOfLogPrint, vbCrLf & Strings.StrDup(50, "+") & vbCrLf)
                Me.Invoke(Me.DelegateOfLogPrint, ("ПОПЫТКА СОЕДИНЕНИЯ №" & counter.ToString & vbCrLf))
                If counter > 1 Then
                    Me.Invoke(Me.DelegateOfLogPrint, ("ЗАДЕРЖКА 15 c ПЕРЕД ПОВТОРНЫМ НАБОРОМ НОМЕРА ..." & vbCrLf))
                    Thread.Sleep(15000)
                    SyncLock thisLock
                        If bStop Then Exit Sub
                    End SyncLock
                End If
                Me.Invoke(Me.DelegateOfLogPrint, ("ИНИЦИАЛИЗАЦИЯ МОДЕМА" & vbCrLf))
                If M230.ModemInitialise(My.Settings.ModemInitString) = ResultCodes.OK Then
                    Me.Invoke(Me.DelegateOfLogPrint, ("СОЕДИНЕНИЕ С УДАЛЕННЫМ МОДЕМОМ" & vbCrLf))
                    Select Case M230.ModemPhoneCall(PhoneNumber, 30)
                        Case ResultCodes.OK
                            Me.Invoke(Me.DelegateOfLogPrint, ("СОЕДИНЕНИЕ УСТАНОВЛЕНО" & vbCrLf))
                            Exit Sub
                        Case ResultCodes.CALL_RESULT_BUSY
                            Me.Invoke(Me.DelegateOfLogPrint, ("УДАЛЕННЫЙ МОДЕМ ЗАНЯТ" & vbCrLf))
                            counter += 1
                        Case ResultCodes.CALL_RESULT_NO_CARRIER
                            Me.Invoke(Me.DelegateOfLogPrint, ("УДАЛЕННЫЙ МОДЕМ НЕ ОТВЕЧАЕТ" & vbCrLf))
                            counter += 1
                        Case ResultCodes.CALL_RESULT_NO_DIAL_TONE
                            Me.Invoke(Me.DelegateOfLogPrint, ("ОТСУТСТВУЕТ СИГНАЛ В ЛИНИИ" & vbCrLf))
                            counter += 1
                        Case ResultCodes.MODEM_RETURN_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("МОДЕМ ВЕРНУЛ СООБЩЕНИЕ ОБ ОШИБКЕ" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case ResultCodes.MODEM_NOT_RESPONSE
                            Me.Invoke(Me.DelegateOfLogPrint, ("МОДЕМ НЕ ОТВЕЧАЕТ" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case ResultCodes.INVALID_PHONE_NUMBER
                            Me.Invoke(Me.DelegateOfLogPrint, ("НЕПРАВИЛЬНЫЙ ТЕЛЕФОННЫЙ НОМЕР" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case ResultCodes.TIMEOUT_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ИСТЕКЛО ВРЕМЯ УСТАНОВЛЕНИЯ СОЕДИНЕНИЯ" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case Else
                            Exit Sub
                    End Select
                Else
                    Select Case M230.LastResult
                        Case ResultCodes.MODEM_RETURN_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("МОДЕМ ВЕРНУЛ СООБЩЕНИЕ ОБ ОШИБКЕ" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case ResultCodes.MODEM_NOT_RESPONSE
                            Me.Invoke(Me.DelegateOfLogPrint, ("МОДЕМ НЕ ОТВЕЧАЕТ" & vbCrLf))
                            _error = True
                            Exit Sub
                        Case ResultCodes.UNCNOWN_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("НЕИЗВЕСТНАЯ ОШИБКА." & vbCrLf))
                            _error = True
                            Exit Sub
                        Case Else
                            _error = True
                            Throw New ArgumentOutOfRangeException("Внутренняя ошибка. Обратитесь к разработчику.")
                    End Select
                End If
                SyncLock thisLock
                    _stop = bStop
                End SyncLock
                If _stop Then
                    If (M230.OperatingMode Or OperatingModeFlags.MODEM_IN_DATA_MODE) = OperatingModeFlags.MODEM_IN_DATA_MODE Then
                        M230.ModemHungUp()
                    End If
                    Exit Sub
                End If
            Loop
            Me.Invoke(Me.DelegateOfLogPrint, ("ИСТЕКЛИ ПОПЫТКИ УСТАНОВИТЬ СОЕДИНЕНИЕ" & vbCrLf))
            _error = True
        Catch ex As UnauthorizedAccessException
            Me.Invoke(Me.DelegateOfLogPrint, (ex.Message.Trim(vbCrLf) & vbCrLf _
                      & "Вероятно порт занят другим приложением." & vbCrLf))
            _error = True
        Catch ex As System.IO.IOException
            Me.Invoke(Me.DelegateOfLogPrint, (ex.Message.Trim(vbCrLf) & vbCrLf & "Проверьте настройки приложения." & vbCrLf))
            _error = True
        Catch ex As Exception
            Me.Invoke(Me.DelegateOfLogPrint, (ex.Message & vbCrLf))
            _error = True
        Finally
            SyncLock thisLock
                If bManual Then
                    Me.Invoke(Me.DelegateOfControlEnable, {Nothing, True})
                    If _error Then
                        Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdDialUp, True})
                    Else
                        Me.Invoke(Me.DelegateOfControlEnable, {Me.cmdHungUp, True})
                    End If
                End If
                bManual = False
            End SyncLock
        End Try
    End Sub

    Private Sub TestOfChannel()
        Dim _counter As Integer

        bManual = True
        If IsNothing(M230) Then
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                  UseModem:=My.Settings.UseModem)
        End If

        Do
            M230.TestOfChannel(DeviceAddress)
            Select Case M230.LastResult
                Case ResultCodes.OK
                    Me.Invoke(Me.DelegateOfLogPrint, ("КАНАЛ СКОНФИГУРИРОВАН" & vbCrLf))
                Case ResultCodes.TIMEOUT_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ДОСТУПЕН" & vbCrLf))
                Case ResultCodes.CRC_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                Case ResultCodes.INTERNAL_METER_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
            End Select
            _counter += 1
        Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
        bManual = False
    End Sub

    Private Sub TabPageSettings_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TabPageSettings.Validating
        If enSettingsState = SettingsState.ssDataChanged Then
            Select Case MsgBox("Настройки приложения были изменены, но не сохранены." & "Сохранить?", MsgBoxStyle.Exclamation Or _
                               MsgBoxStyle.YesNoCancel, "ПРЕДУПРЕЖДЕНИЕ!")
                Case MsgBoxResult.Yes
                    SaveSettings()
                Case MsgBoxResult.Cancel
                    e.Cancel = True
                Case Else
                    ReloadSettings()
            End Select
        End If
    End Sub

    Sub AppendTextTo_txtSerialNumber(txt As String)
        Me.txtSeralNumber.Text = txt
    End Sub

    Sub SetEnableTo_cmdDialUp(_enable As Boolean)
        Me.cmdDialUp.Enabled = _enable
    End Sub

    Private Sub cmdChangePassword_Click(sender As System.Object, e As System.EventArgs) Handles cmdChangePassword.Click
        NewPassword = InputBox("НОВОЕ ЗНАЧЕНИЕ", "ВВЕДИТЕ НОВЫЙ ПАРОЛЬ", "ШЕСТЬ ЦИФР ОТ 000000 ДО 999999")
        If NewPassword = vbNullString Then Exit Sub
        If NewPassword.Count > 6 Then
            MsgBox("ПАРОЛЬ ДОЛЖЕН СОСТОЯТЬ ИЗ ШЕСТИ ЦИФР!!!", MsgBoxStyle.Critical, "ОШИБКА!")
            Exit Sub
        End If
        Try
            Integer.Parse(NewPassword)
        Catch ex As Exception
            MsgBox("ПАРОЛЬ ДОЛЖЕН СОСТОЯТЬ ИЗ ШЕСТИ ЦИФР!!!", MsgBoxStyle.Critical, "ОШИБКА!")
            Exit Sub
        End Try
        Me.SetEnable(Nothing, False)
        DeviceAddress = Me.numupMeterNetAddr.Value
        AccessLevel = cboAccessLevel.SelectedIndex + 1
        Password = txtPassword.Text
        WorkThread = New Threading.Thread(AddressOf Me.ChangePassword)
        WorkThread.Start()
    End Sub

    Private Sub ChangePassword()
        Dim _counter As Integer = 0

        bManual = True
        Try
            If IsNothing(M230) Then
                M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                      My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                      UseModem:=My.Settings.UseModem)
            End If

            Do
                M230.ChangePassword(DeviceAddress, AccessLevel, Password, NewPassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОК! ПРОВЕРКА..." & vbCrLf))
                    Case ResultCodes.ACCESS_LEVEL_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ПОПЫТКА ПОЛУЧИТЬ ДОСТУП..." & vbCrLf))
                        Do
                            M230.ConnectToDevice(DeviceAddress, AccessLevel, Password)
                            Select Case M230.LastResult
                                Case ResultCodes.OK
                                    Me.Invoke(Me.DelegateOfLogPrint, ("КАНАЛ ОТКРЫТ" & vbCrLf))
                                Case ResultCodes.ACCESS_LEVEL_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ПОПЫТКА ПОЛУЧИТЬ ДОСТУП..." & vbCrLf))
                                Case ResultCodes.TIMEOUT_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                                Case ResultCodes.CRC_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                                Case ResultCodes.INTERNAL_METER_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                                Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                            End Select
                        Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If M230.LastResult = ResultCodes.OK Then
                _counter = 0
                Do
                    M230.ConnectToDevice(DeviceAddress, AccessLevel, NewPassword)
                    Select Case M230.LastResult
                        Case ResultCodes.OK
                            Me.Invoke(Me.DelegateOfLogPrint, ("КАНАЛ ОТКРЫТ" & vbCrLf))
                            Me.Invoke(Me.DelegateOfLogPrint, ("ПАРОЛЬ " & Password & " ИЗМЕНЕН НА " & NewPassword & vbCrLf))
                            Me.Invoke(Me.DelegateOfPasswordText, NewPassword)
                        Case ResultCodes.ACCESS_LEVEL_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ПОПЫТКА ПОЛУЧИТЬ ДОСТУП..." & vbCrLf))
                        Case ResultCodes.TIMEOUT_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                        Case ResultCodes.CRC_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                        Case ResultCodes.INTERNAL_METER_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                        Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                    End Select
                    _counter += 1
                Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount

            End If
        Finally
            bManual = False
            Me.Invoke(Me.DelegateOfControlEnable, {Nothing, True})
        End Try
    End Sub

    Sub AppendTextTo_txtDateOfManufacture(Text As String)
        Me.txtDateOfManufacture.Text = Text
    End Sub

    Sub AppendTextTo_txtSysTimeoutCoeff(Text As String)
        Me.txtSysTimeoutCoeff.Text = Text
    End Sub

    Private Sub cmdCloseChannelToDevice_Click(sender As Object, e As EventArgs)
        DeviceAddress = Me.numupMeterNetAddr.Value
        AccessLevel = Me.cboAccessLevel.SelectedIndex + 1
        Password = Me.txtPassword.Text

        WorkThread = New Threading.Thread(AddressOf Me.CloseChannelToDevice)
        WorkThread.Start()
        Me.txtSeralNumber.Text = vbNullString
        Me.txtDateOfManufacture.Text = vbNullString
        Me.txtSysTimeoutCoeff.Text = vbNullString
    End Sub

    Private Sub CloseChannelToDevice()
        Dim _counter As Integer = 0

        bManual = True

        If IsNothing(M230) Then
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                  UseModem:=My.Settings.UseModem)
        End If

        Do
            M230.CloseChannel(DeviceAddress)
            Select Case M230.LastResult
                Case ResultCodes.OK
                    Me.Invoke(Me.DelegateOfLogPrint, ("КАНАЛ ЗАКРЫТ" & vbCrLf))
                Case ResultCodes.TIMEOUT_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                Case ResultCodes.CRC_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                Case ResultCodes.INTERNAL_METER_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                    Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
            End Select
            _counter += 1
        Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
        bManual = False
    End Sub

    Private Sub cmdSaveSysTimeoutCoeff_Click(sender As Object, e As EventArgs) Handles cmdSaveSysTimeoutCoeff.Click
        Dim NewValue As Byte
        Try
            NewValue = Byte.Parse(InputBox("НОВОЕ ЗНАЧЕНИЕ", "МНОЖИТЕЛЬ СИСТЕМНОГО ТАЙМАУТА", "ОТ 1 ДО 20"))
        Catch ex As Exception
            MsgBox("ОШИБКА В ЗНАЧЕНИИ!!!" & vbCrLf & "ОПЕРАЦИЯ ОТМЕНЕНА", MsgBoxStyle.Critical, "ОШИБКА!")
            Exit Sub
        End Try
        If NewValue < 1 Or NewValue > 20 Then
            MsgBox("ЗНАЧЕНИЕ ПАРАМЕТРА ВЫХОДИТ ЗА ПРЕДЕЛЫ ДИАПАЗОНА!!!" & vbCrLf & "ОПЕРАЦИЯ ОТМЕНЕНА", MsgBoxStyle.Critical, "ОШИБКА!")
            Exit Sub
        End If

        Me.SetEnable(Nothing, False)

        DeviceAddress = Me.numupMeterNetAddr.Value
        AccessLevel = Me.cboAccessLevel.SelectedIndex + 1
        Password = Me.txtPassword.Text

        WorkThread = New Threading.Thread(AddressOf Me.SaveSysTimeoutCoeff)
        WorkThread.Start(NewValue)
    End Sub

    Private Sub SaveSysTimeoutCoeff(NewValue As Byte)
        Dim _counter As Integer = 0

        bManual = True
        Try
            If IsNothing(M230) Then
                M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                      My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                      UseModem:=My.Settings.UseModem)
            End If

            _counter = 0
            Do
                M230.WriteSystemTimeoutCoefficient(DeviceAddress, NewValue)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПАРАМЕТР 'Множитель системного таймаута' ИЗМЕНЕН НА " & NewValue & vbCrLf))
                    Case ResultCodes.ACCESS_LEVEL_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ПОПЫТКА ПОЛУЧИТЬ ДОСТУП..." & vbCrLf))
                        Do
                            M230.ConnectToDevice(DeviceAddress, AccessLevel, Password)
                            Select Case M230.LastResult
                                Case ResultCodes.OK
                                    Me.Invoke(Me.DelegateOfLogPrint, ("КАНАЛ ОТКРЫТ" & vbCrLf))
                                Case ResultCodes.ACCESS_LEVEL_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ПОПЫТКА ПОЛУЧИТЬ ДОСТУП..." & vbCrLf))
                                Case ResultCodes.TIMEOUT_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                                Case ResultCodes.CRC_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                                Case ResultCodes.INTERNAL_METER_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                                Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                                    Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                            End Select
                        Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            _counter = 0
            Dim SysTimeoutCoeff As Byte = 0
            Do
                M230.GetSystemTimeoutCoefficient(DeviceAddress, SysTimeoutCoeff)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, "ДАННЫЕ ПОЛУЧЕНЫ - МНОЖИТЕЛЬ - " & SysTimeoutCoeff.ToString & vbCrLf)
                        Me.Invoke(Me.DelegateOfSysTimeoutCoeffText, SysTimeoutCoeff.ToString)
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf)
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf)
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf)
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf)
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
        Finally
            'If Not IsNothing(M230) Then
            '    M230.Dispose()
            '    M230 = Nothing
            'End If
            bManual = False
            Me.Invoke(Me.DelegateOfControlEnable, {Nothing, True})
        End Try
    End Sub

    Private Sub cmdAutoPasswordChange_Click(sender As System.Object, e As System.EventArgs)
        Dim _device As New Device

        _device.DeviceAddress = Me.numupMeterNetAddr.Value
        _device.AccessLevel = Me.cboAccessLevel.SelectedIndex + 1
        _device.WritePassword = Me.txtPassword.Text
        Me.txtSeralNumber.Text = vbNullString
        Me.txtDateOfManufacture.Text = vbNullString
        Me.txtSysTimeoutCoeff.Text = vbNullString
        bManual = True

        WorkThread = New Threading.Thread(AddressOf Me.AutoPasswordChange)
        WorkThread.Start(_device)
    End Sub

    Private Sub AutoPasswordChange(_device As Device)
        Dim _counter As Integer

        Try
            SyncLock thisLock
                If bStop Then Exit Sub
                If bManual Then Me.Invoke(Me.DelegateOfControlEnable, {Nothing, False})
            End SyncLock
            Do
                M230.TestOfChannel(_device.DeviceAddress)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НА ЛИНИИ" & vbCrLf))
                        _device.ConnectOptionResult = "НА ЛИНИИ"
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ДОСТУПЕН" & vbCrLf))
                        _device.ConnectOptionResult = "НЕ ДОСТУПЕН"
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                        _device.ConnectOptionResult = "ОШИБКА КОНТРОЛЬНОЙ СУММЫ"
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                        _device.ConnectOptionResult = "ВНУТРЕННЯЯ ОШИБКА"
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                        _device.ConnectOptionResult = "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР"
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub
            _device.ConnectOptionResult = "СЧЕТЧИК НА ЛИНИИ"
            _counter = 0
            Do
                M230.ConnectToDevice(_device.DeviceAddress, _device.AccessLevel, _device.WritePassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК ГОТОВ К ПРИЕМУ КОМАНД" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            Dim SysTimeoutCoeff As Byte = 0
            Do
                M230.GetSystemTimeoutCoefficient(_device.DeviceAddress, SysTimeoutCoeff)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, "ДАННЫЕ ПОЛУЧЕНЫ - МНОЖИТЕЛЬ - " & SysTimeoutCoeff.ToString & vbCrLf)
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf)
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf)
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf)
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf)
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            If Not (SysTimeoutCoeff = 10) Then
                SysTimeoutCoeff = 10
                _counter = 0
                Do
                    M230.WriteSystemTimeoutCoefficient(_device.DeviceAddress, SysTimeoutCoeff)
                    Select Case M230.LastResult
                        Case ResultCodes.OK
                            Me.Invoke(Me.DelegateOfLogPrint, ("ПАРАМЕТР 'Множитель системного таймаута' ИЗМЕНЕН НА " & SysTimeoutCoeff & vbCrLf))
                        Case ResultCodes.TIMEOUT_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                        Case ResultCodes.CRC_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                        Case ResultCodes.INTERNAL_METER_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                        Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                            Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                    End Select
                    _counter += 1
                    SyncLock thisLock
                        If bStop Then Exit Sub
                    End SyncLock
                Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
                If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub
            End If
            Me.Invoke(Me.DelegateOfSysTimeoutCoeffText, SysTimeoutCoeff.ToString)

            _counter = 0
            Do
                M230.CloseChannel(_device.DeviceAddress)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК ВЫВЕДЕН ИЗ РЕЖИМА ПРИЕМА КОМАНД" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            Do
                M230.ConnectToDevice(_device.DeviceAddress, _device.AccessLevel, _device.WritePassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК ГОТОВ К ПРИЕМУ КОМАНД" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            Dim DeviceId As String = vbNullString
            Dim DateOfManufacture As String = vbNullString
            Do
                M230.GetDeviceID(_device.DeviceAddress, DeviceId, DateOfManufacture)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, "ДАННЫЕ ПОЛУЧЕНЫ - СЕРИЙНЫЙ НОМЕР - " & DeviceId & vbCrLf)
                        Me.Invoke(Me.DelegateOfSerialNumberText, DeviceId)
                        Me.Invoke(Me.DelegateOfDateOfManufactureText, DateOfManufacture)
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf)
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf)
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf)
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf)
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            NewPassword = DeviceId.Substring(DeviceId.Length - 3) & "000"
            'NewPassword = _device.WritePassword.Replace(0, "1")
            'NewPassword = "123" & DeviceId.Substring(DeviceId.Length - 3)
            Do
                'M230.ChangePassword(_device.DeviceAddress, _device.AccessLevel, _device.WritePassword, NewPassword)
                M230.ChangePassword(_device.DeviceAddress, 1, _device.ReadOnlyPassword, NewPassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        'Me.Invoke(Me.DelegateOfLogPrint, ("ПАРОЛЬ " & _device.WritePassword & " ИЗМЕНЕН НА " & NewPassword & vbCrLf))
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПАРОЛЬ " & _device.ReadOnlyPassword & " ИЗМЕНЕН НА " & NewPassword & vbCrLf))
                        '_device.WritePassword = NewPassword
                        _device.ReadOnlyPassword = NewPassword
                        _device.WritePasswordOptionResult = True
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then
                _device.LastErrorResult = "НЕТ ПОДТВЕРЖДЕНИЯ СМЕНЫ ПАРОЛЯ!!!"
                Exit Sub
            End If

            _counter = 0
            Do
                M230.CloseChannel(_device.DeviceAddress)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК ВЫВЕДЕН ИЗ РЕЖИМА ПРИЕМА КОМАНД" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            Me.Invoke(Me.DelegateOfLogPrint, ("ПОДТВЕРЖДЕНИЕ ИЗМЕНЕНИЯ ПАРОЛЯ..." & vbCrLf))
            Do
                'M230.ConnectToDevice(_device.DeviceAddress, _device.AccessLevel, _device.WritePassword)
                M230.ConnectToDevice(_device.DeviceAddress, 1, _device.ReadOnlyPassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("НОВЫЙ ПАРОЛЬ ПОДТВЕРЖДЕН!" & vbCrLf))
                        _device.CheckPasswordOptionResult = True
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ПРИБОР НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА ПРИБОРА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
                SyncLock thisLock
                    If bStop Then Exit Sub
                End SyncLock
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
        Catch ex As ThreadAbortException
            M230.Dispose()
        Catch ex As Exception
            Me.Invoke(Me.DelegateOfLogPrint, (ex.Message & vbCrLf & ex.ToString))
        Finally
            SyncLock thisLock
                If bManual Then
                    Me.Invoke(Me.DelegateOfControlEnable, {Nothing, True})
                    bManual = False
                End If
            End SyncLock
            SyncLock thisLock
                If bAuto Then ProgressBarPerformStep()
            End SyncLock
        End Try
    End Sub

    Sub SetEnable(obj As Object, value As Boolean)
        If IsNothing(obj) Then
            Dim en As IEnumerator = Me.gBoxMeterSettings.Controls.GetEnumerator()
            Dim ctrl As Control
            Do While en.MoveNext
                ctrl = CType(en.Current, Control)
                If Not (CType(ctrl.Tag, String) = "Always Disable") Then ctrl.Enabled = value
            Loop
        Else
            CType(obj, Control).Enabled = value
        End If
    End Sub

    Sub AppendTextToRTF(_text As String)
        If bAuto Then
            AppendTextToRTF_AutoMode(_text)
        ElseIf bManual Then
            AppendTextToRTF_ManualMode(_text)
        End If
    End Sub

    Private Sub cmdSelectFile_Click(sender As System.Object, e As System.EventArgs) Handles cmdSelectFile.Click
        Dim fopDlg As New OpenFileDialog
        fopDlg.FileName = My.Settings.DataSourceFilePath
        fopDlg.AddExtension = True
        fopDlg.CheckFileExists = True
        fopDlg.CheckPathExists = True
        fopDlg.Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls"
        fopDlg.Multiselect = False
        If fopDlg.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Me.txtFilePath.Text = fopDlg.FileName
            Me.DataState = SettingsState.ssDataChanged
            Me.SetChange()
        End If
    End Sub

    Private Sub ChangePasswordAndCoeff(_responsepoint As ResponsePoint)
        PhoneNumber = _responsepoint.PhoneNumber
        SyncLock thisLock
            If bStop Then
                Exit Sub
            End If
        End SyncLock
        PhoneCall()
        SyncLock thisLock
            If bStop Then
                Exit Sub
            End If
        End SyncLock
        If M230.LastResult = ResultCodes.OK Then
            _responsepoint.ConnectionResult = "СОЕДИНЕНИЕ УСТАНОВЛЕНО"
            _responsepoint.Devices.ForEach(AddressOf Me.AutoPasswordChange)
            M230.ModemHungUp()
        Else
            _responsepoint.ConnectionResult = "ОШИБКА КАНАЛА СВЯЗИ"
            For i As Integer = 1 To _responsepoint.Devices.Count
                ProgressBarPerformStep()
            Next
        End If
    End Sub

    Sub AppendTextTo_txtPassword(NevValue As String)
        txtPassword.Text = NevValue
    End Sub

    Private Sub cmdReadAll_Click(sender As Object, e As EventArgs) Handles cmdReadAll.Click
        Dim _device As New Device

        _device.DeviceAddress = Me.numupMeterNetAddr.Value
        _device.AccessLevel = Me.cboAccessLevel.SelectedIndex + 1
        _device.WritePassword = Me.txtPassword.Text
        Me.txtSeralNumber.Text = vbNullString
        Me.txtDateOfManufacture.Text = vbNullString
        Me.txtSysTimeoutCoeff.Text = vbNullString
        bManual = True

        If IsNothing(M230) Then
            M230 = New M230Config(My.Settings.SerialPortName, My.Settings.SerialPortSettings, _
                                  My.Settings.ChannelDelay, UseCAN:=My.Settings.UseCAN, _
                                  UseModem:=My.Settings.UseModem)
        End If

        WorkThread = New Threading.Thread(AddressOf Me.ReadAll_Click)
        WorkThread.Start(_device)

    End Sub

    Private Sub ReadAll_Click(_device As Device)
        Dim _counter As Integer

        Try
            Me.Invoke(Me.DelegateOfControlEnable, {Nothing, False})
            Do
                M230.TestOfChannel(_device.DeviceAddress)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НА ЛИНИИ" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ДОСТУПЕН" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub
            _device.ConnectOptionResult = "СЧЕТЧИК НА ЛИНИИ"
            _counter = 0
            Do
                M230.ConnectToDevice(_device.DeviceAddress, _device.AccessLevel, _device.WritePassword)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК ГОТОВ К ПРИЕМУ КОМАНД" & vbCrLf))
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf))
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf))
                    Case ResultCodes.ACCESS_LEVEL_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ОБМЕН ДАННЫМИ ЗАПРЕЩЕН. ОПЕРАЦИЯ ОТМЕНЕНА..." & vbCrLf))
                        Exit Sub
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf))
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, ("НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf))
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            _counter = 0
            Dim SysTimeoutCoeff As Byte = 0
            Do
                M230.GetSystemTimeoutCoefficient(_device.DeviceAddress, SysTimeoutCoeff)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, "ДАННЫЕ ПОЛУЧЕНЫ - МНОЖИТЕЛЬ - " & SysTimeoutCoeff.ToString & vbCrLf)
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf)
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf)
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf)
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf)
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub

            Me.Invoke(Me.DelegateOfSysTimeoutCoeffText, SysTimeoutCoeff.ToString)

            _counter = 0
            Dim DeviceId As String = vbNullString
            Dim DateOfManufacture As String = vbNullString
            Do
                M230.GetDeviceID(_device.DeviceAddress, DeviceId, DateOfManufacture)
                Select Case M230.LastResult
                    Case ResultCodes.OK
                        Me.Invoke(Me.DelegateOfLogPrint, "ДАННЫЕ ПОЛУЧЕНЫ - СЕРИЙНЫЙ НОМЕР - " & DeviceId & vbCrLf)
                        Me.Invoke(Me.DelegateOfSerialNumberText, DeviceId)
                        Me.Invoke(Me.DelegateOfDateOfManufactureText, DateOfManufacture)
                    Case ResultCodes.TIMEOUT_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "СЧЕТЧИК НЕ ОТВЕЧАЕТ" & vbCrLf)
                    Case ResultCodes.CRC_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ОШИБКА КОНТРОЛЬНОЙ СУММЫ" & vbCrLf)
                    Case ResultCodes.INTERNAL_METER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "ВНУТРЕННЯЯ ОШИБКА СЧЕТЧИКА" & vbCrLf)
                    Case ResultCodes.COMMAND_OR_PARAMETER_ERROR
                        Me.Invoke(Me.DelegateOfLogPrint, "НЕДОПУСТИМАЯ КОМАНДА ИЛИ ПАРАМЕТР" & vbCrLf)
                End Select
                _counter += 1
            Loop Until M230.LastResult = ResultCodes.OK OrElse _counter = My.Settings.RepeatCount
            If Not (M230.LastResult = ResultCodes.OK) Then Exit Sub
        Catch ex As Exception
            Me.Invoke(Me.DelegateOfLogPrint, (ex.Message & vbCrLf & ex.ToString))
        Finally
            Me.Invoke(Me.DelegateOfControlEnable, {Nothing, True})
        End Try

    End Sub

    Private Sub ProgressBarPerformStep()
        If Me.ProgressBar1.InvokeRequired Then
            Dim d As New ProgressBarPerformStepCallback(AddressOf ProgressBarPerformStep)
            Me.Invoke(d)
        Else
            Me.ProgressBar1.PerformStep()
        End If
    End Sub

    Private Sub ProgressBarSetMaximum(ByVal _value As Integer)
        If Me.ProgressBar1.InvokeRequired Then
            Dim d As New ProgressBarSetIntValueCallback(AddressOf ProgressBarSetMaximum)
            Me.Invoke(d, New Object() {_value})
        Else
            Me.ProgressBar1.Maximum = _value
        End If
    End Sub

    Private Sub ProgressBarSetMinimum(ByVal _value As Integer)
        If Me.ProgressBar1.InvokeRequired Then
            Dim d As New ProgressBarSetIntValueCallback(AddressOf ProgressBarSetMaximum)
            Me.Invoke(d, New Object() {_value})
        Else
            Me.ProgressBar1.Minimum = _value
        End If
    End Sub

    Private Sub ProgressBarReset(ByVal _value As Integer)
        If Me.ProgressBar1.InvokeRequired Then
            Dim d As New ProgressBarSetIntValueCallback(AddressOf ProgressBarSetMaximum)
            Me.Invoke(d, New Object() {_value})
        Else
            Me.ProgressBar1.Value = _value
        End If
    End Sub

    Private Sub txtModemInitString_TextChanged(sender As Object, e As EventArgs) Handles txtModemInitString.TextChanged

    End Sub

    Private Sub txtChannelDelay_TextChanged(sender As Object, e As EventArgs) Handles txtChannelDelay.TextChanged

    End Sub
End Class
