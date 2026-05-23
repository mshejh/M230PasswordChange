Imports System.Threading
Imports System.Windows.Forms
Imports System.IO.Ports

Public Class M230Config
    Implements IDisposable
    Private disposed As Boolean = False
    Private _stop As Boolean = False
    'Private ioCompleted As New ManualResetEventSlim(True)
    Protected _lock As New Object

    Private Const AT As String = "AT" & vbCr
    Private Const ATD As String = "ATD"
    Private Const ATO As String = "ATO" & vbCr
    Private Const ATH As String = "ATH" & vbCr
    Private Const OK As String = "OK"

    Private WithEvents comPort As SerialPort
    Private iConnectTimeout As Integer
    'Private msgDataInPort As New ManualResetEventSlim()

    Private iOperatingMode As OperatingModeFlags = OperatingModeFlags.UNKNOWN
    Public ReadOnly Property OperatingMode As OperatingModeFlags
        Get
            Return iOperatingMode
        End Get
    End Property

    Public Enum ResultCodes As UInteger
        OK
        INVALID_PHONE_NUMBER
        CALL_RESULT_NO_CARRIER
        CALL_RESULT_BUSY
        CALL_RESULT_NO_DIAL_TONE
        TIMEOUT_ERROR
        MODEM_NOT_RESPONSE
        MODEM_RETURN_ERROR
        CRC_ERROR
        COMMAND_OR_PARAMETER_ERROR
        INTERNAL_METER_ERROR
        ACCESS_LEVEL_ERROR
        TIME_CORRECTION_LAST_ERROR
        CHANNEL_IS_NOT_OPEN
        MODEM_IS_NOT_USE
        OPERATION_CANCELED
        CONNECTION_LOST
        SELECT_CASE_UNKNOWN_VALUE = UInteger.MaxValue - 1
        UNCNOWN_ERROR = UInteger.MaxValue
    End Enum

    Private uiLastResult As ResultCodes
    Public ReadOnly Property LastResult() As ResultCodes
        Get
            Return uiLastResult
        End Get
    End Property

    Public Enum OperatingModeFlags As UInteger
        UNKNOWN = 0
        RSXXX = &H1
        CAN = &H2
        RAW_TCP = &H4
        USE_MODEM = &H8
        ASCII = &H10
        DATA = &H20
        MODEM_IN_ASCII_MODE = USE_MODEM Or ASCII
        MODEM_IN_DATA_MODE = USE_MODEM Or DATA
        [ERROR] = UInteger.MaxValue
    End Enum

    Public Class BytesInBufferEventArgs
        Inherits EventArgs

        Private _buffer() As Byte
        Public ReadOnly Property Byffer As Byte()
            Get
                Return _buffer
            End Get
        End Property

        Public Sub New(Buffer() As Byte)
            MyBase.New()
            _buffer = Buffer
        End Sub
    End Class

    Public Class StringInBufferEventArgs
        Inherits EventArgs

        Private _text As String
        Public ReadOnly Property StringInBuffer As String
            Get
                Return _text
            End Get
        End Property

        Public Sub New(_value As String)
            MyBase.New()
            _text = _value
        End Sub
    End Class

    Public Event StringTransmitted(ByVal sender As Object, ByVal e As StringInBufferEventArgs)
    Public Event StringRecieved(ByVal sender As Object, ByVal e As StringInBufferEventArgs)
    Public Event BytesTransmitted(ByVal sender As Object, ByVal e As BytesInBufferEventArgs)
    Public Event BytesRecieved(ByVal sender As Object, ByVal e As BytesInBufferEventArgs)

    Public Sub New(PortName As String, PortSettings As String, Optional FirstByteTimeout As Integer = 500, _
                   Optional SystemTimeoutCoefficient As Byte = 1, Optional ConnectTimeout As Integer = 120, _
                   Optional UseCAN As Boolean = False, Optional UseModem As Boolean = False)
        MyBase.New()
        If UseCAN Then
            iOperatingMode = OperatingModeFlags.CAN
        Else
            iOperatingMode = OperatingModeFlags.RSXXX
        End If
        iConnectTimeout = ConnectTimeout
        uiLastResult = ResultCodes.UNCNOWN_ERROR
        comPort = InitialiseSerialPort(PortName, PortSettings)
        Select Case comPort.BaudRate
            Case 300
                comPort.ReadTimeout = 1600 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 160 * SystemTimeoutCoefficient
            Case 600
                comPort.ReadTimeout = 800 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 80 * SystemTimeoutCoefficient
            Case 1200
                comPort.ReadTimeout = 400 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 40 * SystemTimeoutCoefficient
            Case 2400
                comPort.ReadTimeout = 250 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 20 * SystemTimeoutCoefficient
            Case 4800
                comPort.ReadTimeout = 180 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 10 * SystemTimeoutCoefficient
            Case Else
                comPort.ReadTimeout = 150 * SystemTimeoutCoefficient
                comPort.WriteTimeout = 5 * SystemTimeoutCoefficient
        End Select
        comPort.ReadTimeout = comPort.ReadTimeout + FirstByteTimeout
        comPort.Handshake = Handshake.None
        comPort.NewLine = vbCrLf
        comPort.Encoding = System.Text.Encoding.ASCII
        If UseModem Then iOperatingMode = iOperatingMode Or OperatingModeFlags.USE_MODEM
    End Sub

    Public Overloads Sub Dispose() Implements IDisposable.Dispose
        'Освобождаем все ресурсы класса
        Me.Dispose(True)

        ' Указываем сборщику мусора на то, что очистка уже выполнена
        GC.SuppressFinalize(Me)
    End Sub

    Private Overloads Sub Dispose(ByVal disposing As Boolean)
        'Если этот метод уже вызывался, то ничего не делаем.
        If Me.disposed Then Exit Sub

        'Тут освобождаем управляемые ресурсы.
        If disposing Then
            'Если их нет, то этот участок кода можно закомментировать
            If Not (comPort Is Nothing) OrElse comPort.IsOpen Then
                If (iOperatingMode And OperatingModeFlags.MODEM_IN_DATA_MODE) = OperatingModeFlags.MODEM_IN_DATA_MODE Then
                    Me.ModemHungUp()
                End If
                comPort.Close()
            End If
            'If Not (msgDataInPort Is Nothing) Then
            '    msgDataInPort.Dispose()
            'End If
        End If

        'Тут освобождаем неуправляемые ресурсы (если они есть).

        'Тут указываем на то, что метод выполнялся
        Me.disposed = True
    End Sub

    Protected Overrides Sub Finalize()
        Me.Dispose(False)
        MyBase.Finalize()
    End Sub

    Public Overridable Sub Close()
        _stop = True
        'SyncLock _lock
        '    If ioCompleted.IsSet Then
        '        ioCompleted.Reset()
        '    ElseIf Not ioCompleted.Wait(comPort.ReadTimeout) Then
        '        uiLastResult = ResultCodes.TIMEOUT_ERROR
        '    End If
        'End SyncLock
    End Sub

    Public Function ModemHungUp() As ResultCodes
        If IsNothing(comPort) Then Throw New NullReferenceException
        If Not comPort.IsOpen Then comPort.Open()
        Dim counter As Integer = 0
        Do Until counter = 3 OrElse Me.SendEscSequence() = ResultCodes.OK
            counter += 1
        Loop
        uiLastResult = SendCommand(ATH)
        SetOperationMode(uiLastResult)
        Return uiLastResult
    End Function

    Public Function ModemInitialise(ByVal InitStr As String) As ResultCodes
        Dim strInitialise As String

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If (iOperatingMode And OperatingModeFlags.USE_MODEM) = OperatingModeFlags.USE_MODEM Then
            If InitStr = vbNullString Then
                strInitialise = AT
            Else
                strInitialise = InitStr & vbCr
            End If
            If Not comPort.IsOpen Then comPort.Open()
            uiLastResult = SendCommand(strInitialise)
            SetOperationMode(uiLastResult)
        Else
            uiLastResult = ResultCodes.MODEM_IS_NOT_USE
        End If
        Return uiLastResult
    End Function

    Public Function ModemPhoneCall(ByVal PhoneNumber As String, ConnectTimeout As Integer) As ResultCodes
        Dim strResult As String = vbNullString
        Static lastPhoneNumber As String

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        Try
            If (iOperatingMode And OperatingModeFlags.USE_MODEM) = OperatingModeFlags.USE_MODEM Then
                If (iOperatingMode And OperatingModeFlags.MODEM_IN_DATA_MODE) = OperatingModeFlags.MODEM_IN_DATA_MODE Then
                    If PhoneNumber = lastPhoneNumber Then
                        Return ResultCodes.OK
                    Else
                        ModemHungUp()
                    End If
                End If
                If Not comPort.IsOpen Then comPort.Open()
                If PhoneNumber = vbNullString Then Return ResultCodes.INVALID_PHONE_NUMBER

                lastPhoneNumber = ATD & PhoneNumber & vbCr
                Dim e As New StringInBufferEventArgs(lastPhoneNumber)
                RaiseEvent StringTransmitted(Me, e)
                comPort.DiscardOutBuffer()
                comPort.DiscardInBuffer()
                comPort.Write(lastPhoneNumber)
                For index = 1 To iConnectTimeout
                    strResult = strResult & comPort.ReadExisting
                    If Not strResult = vbNullString Then
                        e = New StringInBufferEventArgs(strResult)
                        If strResult.IndexOf("NO CARRIER", StringComparison.CurrentCultureIgnoreCase) >= 0 Then
                            RaiseEvent StringRecieved(Me, e)
                            uiLastResult = ResultCodes.CALL_RESULT_NO_CARRIER
                            Return uiLastResult
                        ElseIf strResult.IndexOf("BUSY", StringComparison.CurrentCultureIgnoreCase) >= 0 Then
                            RaiseEvent StringRecieved(Me, e)
                            uiLastResult = ResultCodes.CALL_RESULT_BUSY
                            Return uiLastResult
                        ElseIf strResult.IndexOf("NO DIALTONE", StringComparison.CurrentCultureIgnoreCase) >= 0 Then
                            RaiseEvent StringRecieved(Me, e)
                            uiLastResult = ResultCodes.CALL_RESULT_NO_DIAL_TONE
                            Return uiLastResult
                        ElseIf strResult.IndexOf("CONNECT", StringComparison.CurrentCultureIgnoreCase) >= 0 Then
                            iOperatingMode = iOperatingMode And (Not OperatingModeFlags.ASCII)
                            iOperatingMode = iOperatingMode Or OperatingModeFlags.DATA
                            RaiseEvent StringRecieved(Me, e)
                            uiLastResult = ResultCodes.OK
                            Return uiLastResult
                        End If
                    End If
                    index += 1
                    Thread.Sleep(1000)
                Next
                uiLastResult = ResultCodes.TIMEOUT_ERROR
                Return uiLastResult
            Else
                uiLastResult = ResultCodes.MODEM_IS_NOT_USE
                Return uiLastResult
            End If
        Catch ex As Exception
            Return uiLastResult
            'Finally
            '    If Not ioCompleted.IsSet Then ioCompleted.Set()
        End Try
    End Function

    Public Sub Reinitialise(PortName As String, PortSettings As String, Optional FirstByteTimeout As Integer = 500, _
                            Optional SystemTimeoutCoefficient As Byte = 1, Optional ConnectTimeout As Integer = 120, _
                            Optional UseCAN As Boolean = False, Optional UseModem As Boolean = False)

    End Sub

    Public Function TestOfChannel(MeterAddress As Byte) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdTestChannel(MeterAddress)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()

        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, 4 - iReadBytes)
            Loop While iReadBytes < 4
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            uiLastResult = Me.GetCmdResult(answ(1))
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Public Function ConnectToDevice(DeviceAddress As Byte, AccessLevel As Byte, Password As String) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdOpenChannel(DeviceAddress, AccessLevel, Password)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If comPort.CDHolding Then
            Try
                Do
                    iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, 4 - iReadBytes)
                Loop While iReadBytes < 4
            Catch ex As TimeoutException
                uiLastResult = ResultCodes.TIMEOUT_ERROR
                Return uiLastResult
            End Try
            RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
            If Common.CheckCRC16(answ) Then
                uiLastResult = Me.GetCmdResult(answ(1))
                Return uiLastResult
            Else
                uiLastResult = ResultCodes.CRC_ERROR
                Return uiLastResult
            End If
        Else
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
    End Function

    Public Function GetDeviceID(DeviceAddress As Byte, ByRef DeviceId As String, ByRef DateOfManufacture As String) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdDeviceID(DeviceAddress)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, 10 - iReadBytes)
            Loop While iReadBytes < 10
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            For index = 1 To 4
                DeviceId &= answ(index).ToString("D2")
            Next
            For index = 5 To 7
                DateOfManufacture &= answ(index).ToString("D2") & "."
            Next
            DateOfManufacture = DateOfManufacture.TrimEnd(".")
            uiLastResult = ResultCodes.OK
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Public Function ChangePassword(DeviceAddress As Byte, AccessLevel As Byte, OldPassword As String, NewPassword As String) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdChangePassword(DeviceAddress, AccessLevel, OldPassword, NewPassword)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, 4 - iReadBytes)
            Loop While iReadBytes < 4
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            uiLastResult = Me.GetCmdResult(answ(1))
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Public Function GetSystemTimeoutCoefficient(DeviceAddress As Byte, ByRef SystemTimeoutCoefficient As Byte) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdReadSystemTimeoutCoefficient(DeviceAddress)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, 5 - iReadBytes)
            Loop While iReadBytes < 5
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            uiLastResult = ResultCodes.OK
            SystemTimeoutCoefficient = answ(2)
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Public Function WriteSystemTimeoutCoefficient(DeviceAddress As Byte, ByRef SystemTimeoutCoefficient As Byte) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdWriteSystemTimeoutCoefficient(DeviceAddress, SystemTimeoutCoefficient)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, answ.Length - iReadBytes)
            Loop While iReadBytes < answ.Length
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            uiLastResult = Me.GetCmdResult(answ(1))
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Public Function CloseChannel(DeviceAddress As Byte) As ResultCodes
        Dim cmd() As Byte
        Dim answ() As Byte = {0, 0, 0, 0}
        Dim iReadBytes As Integer

        uiLastResult = ResultCodes.UNCNOWN_ERROR

        If Not comPort.IsOpen Then comPort.Open()
        cmd = GetCmdCloseChannel(DeviceAddress)
        RaiseEvent BytesTransmitted(Me, New BytesInBufferEventArgs(cmd))
        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        comPort.Write(cmd, 0, cmd.Length)
        iReadBytes = 0
        If Not comPort.CDHolding Then
            uiLastResult = ResultCodes.CONNECTION_LOST
            Return uiLastResult
        End If
        Try
            Do
                iReadBytes = iReadBytes + comPort.Read(answ, iReadBytes, answ.Length - iReadBytes)
            Loop While iReadBytes < answ.Length
        Catch ex As TimeoutException
            uiLastResult = ResultCodes.TIMEOUT_ERROR
            Return uiLastResult
        End Try
        RaiseEvent BytesRecieved(Me, New BytesInBufferEventArgs(answ))
        If Common.CheckCRC16(answ) Then
            uiLastResult = Me.GetCmdResult(answ(1))
            Return uiLastResult
        Else
            uiLastResult = ResultCodes.CRC_ERROR
            Return uiLastResult
        End If
    End Function

    Private Function GetCmdChangePassword(DeviceAddress As Byte, AccessLevel As Byte, OldPassword As String, NewPassword As String) As Byte()
        Dim result() As Byte = {DeviceAddress, 3, 31, AccessLevel, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}
        For index = 0 To OldPassword.Length - 1
            result(index + 4) = Byte.Parse(OldPassword(index))
        Next
        For index = 0 To NewPassword.Length - 1
            result(index + 10) = Byte.Parse(NewPassword(index))
        Next
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(17)
        result(16) = crc.Lo
        result(17) = crc.Hi
        Return result
    End Function

    Private Function InitialiseSerialPort(PortName As String, PortSettings As String) As SerialPort
        Dim ps() As String = Strings.Split(PortSettings, ";")
        Dim portParity As Parity
        Dim portStopBits As StopBits

        If ps.Length = 4 Then
            Select Case ps(2).ToUpper
                Case "N" : portParity = Parity.None
                Case "E" : portParity = Parity.Even
                Case "O" : portParity = Parity.Odd
                Case "S" : portParity = Parity.Space
                Case "M" : portParity = Parity.Mark
                Case Else
                    Throw New ArgumentException("Недопустимое значение аргумента 'Parity'.", "PortSettings")
            End Select

            Select Case ps(3)
                Case "1" : portStopBits = StopBits.One
                Case "2" : portStopBits = StopBits.Two
                Case "1.5" : portStopBits = StopBits.OnePointFive
                Case "0" : portStopBits = StopBits.None
                Case Else
                    Throw New ArgumentException("Недопустимое значение аргумента 'StopBits'.", "PortSettings")
            End Select
        Else
            Throw New ArgumentException("Ошибка в строке описания параметров порта.")
        End If
        Return New SerialPort(PortName, Integer.Parse(ps(0)), portParity, Integer.Parse(ps(1)), portStopBits)
    End Function

    Private Function GetCmdTestChannel(MeterAddress As Byte) As Byte()
        Dim result() As Byte = {MeterAddress, 0}
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(3)
        result(2) = crc.Lo
        result(3) = crc.Hi
        Return result
    End Function

    Private Function GetCmdOpenChannel(MeterAddress As Byte, AccessLevel As Byte, Password As String) As Byte()
        Dim result() As Byte = {MeterAddress, 1, AccessLevel, 0, 0, 0, 0, 0, 0}
        For index = 0 To Password.Length - 1
            result(index + 3) = Byte.Parse(Password(index))
        Next
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(10)
        result(9) = crc.Lo
        result(10) = crc.Hi
        Return result
    End Function

    Private Function GetCmdCloseChannel(MeterAddress As Byte) As Byte()
        Dim result() As Byte = {MeterAddress, 2}
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(3)
        result(2) = crc.Lo
        result(3) = crc.Hi
        Return result
    End Function

    Private Function GetCmdWriteSystemTimeoutCoefficient(MeterAddress As Byte, SystemTimeoutCoefficient As Byte) As Byte()
        Dim result() As Byte = {MeterAddress, 3, 50, SystemTimeoutCoefficient}
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(5)
        result(4) = crc.Lo
        result(5) = crc.Hi
        Return result
    End Function


    Private Function GetCmdDeviceID(DeviceAddress As Byte) As Byte()
        Dim result() As Byte = {DeviceAddress, 8, 0}
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(4)
        result(3) = crc.Lo
        result(4) = crc.Hi
        Return result
    End Function

    Private Function GetCmdReadSystemTimeoutCoefficient(DeviceAddress As Byte) As Byte()
        Dim result() As Byte = {DeviceAddress, 8, 29}
        Dim crc As Common.CRC16 = Common.GetCRC16(result)
        ReDim Preserve result(4)
        result(3) = crc.Lo
        result(4) = crc.Hi
        Return result
    End Function

    Private Function GetCmdResult(bResult As Byte) As ResultCodes
        Select Case bResult And &HF
            Case 0 : Return ResultCodes.OK
            Case 1 : Return ResultCodes.COMMAND_OR_PARAMETER_ERROR
            Case 2 : Return ResultCodes.INTERNAL_METER_ERROR
            Case 3 : Return ResultCodes.ACCESS_LEVEL_ERROR
            Case 4 : Return ResultCodes.TIME_CORRECTION_LAST_ERROR
            Case 5 : Return ResultCodes.CHANNEL_IS_NOT_OPEN
            Case Else : Return ResultCodes.UNCNOWN_ERROR
        End Select
    End Function

    Private Function SendEscSequence() As ResultCodes
        Dim strResult As String
        Dim rcResult As ResultCodes

        'Удалить данные из выходного буфера порта
        comPort.DiscardOutBuffer()
        'Удалить данные из входного буфера порта
        comPort.DiscardInBuffer()
        'Послать модему Escape-последовательность.
        comPort.Write("+")
        comPort.Write("+")
        comPort.Write("+")
        'Сгенерировать сообщение о записи в порт символов Escape-последовательности
        Dim e As New StringInBufferEventArgs("+++")
        RaiseEvent StringTransmitted(Me, e)
        'Задержка выхода модема из режима передачи данных до трех секунд,
        'может возникнуть ложное исключение TimeoutException.
        Thread.Sleep(3000)
        'Выполнить чтение из буфера порта до появления ответа "OK".
        Try
            strResult = comPort.ReadTo(OK)
            'Если исключение TimeoutException не возникло, то модем перешел в командный режим.
            strResult = "OK"
            e = New StringInBufferEventArgs(strResult)
            RaiseEvent StringRecieved(Me, e)
            rcResult = ResultCodes.OK
        Catch ex As TimeoutException
            strResult = comPort.ReadExisting()
            rcResult = ResultCodes.TIMEOUT_ERROR
            e = New StringInBufferEventArgs(strResult)
            RaiseEvent StringRecieved(Me, e)
        End Try
        Return rcResult
    End Function

    Private Function SendCommand(Command As String) As ResultCodes
        Dim strResult As String
        Dim rcResult As ResultCodes
        Dim e As New StringInBufferEventArgs(Command)

        comPort.DiscardOutBuffer()
        comPort.DiscardInBuffer()
        comPort.Write(Command)
        RaiseEvent StringTransmitted(Me, e)
        Try
            comPort.ReadTo(OK)
            e = New StringInBufferEventArgs(OK)
            RaiseEvent StringRecieved(Me, e)
            rcResult = ResultCodes.OK
        Catch ex As TimeoutException
            strResult = comPort.ReadExisting()
            If strResult = vbNullString Then
                rcResult = ResultCodes.MODEM_NOT_RESPONSE
            ElseIf strResult.IndexOf("ERROR", StringComparison.CurrentCultureIgnoreCase) >= 0 Then
                rcResult = ResultCodes.MODEM_RETURN_ERROR
            Else
                rcResult = ResultCodes.UNCNOWN_ERROR
            End If
            e = New StringInBufferEventArgs(strResult)
            RaiseEvent StringRecieved(Me, e)
        End Try
        Return rcResult
        comPort.DiscardOutBuffer()
        comPort.DiscardInBuffer()
    End Function

    Private Sub SetOperationMode(Result As ResultCodes)
        Select Case Result
            Case ResultCodes.OK, ResultCodes.MODEM_RETURN_ERROR
                iOperatingMode = iOperatingMode Or OperatingModeFlags.MODEM_IN_ASCII_MODE
                iOperatingMode = iOperatingMode And (Not OperatingModeFlags.DATA)
            Case ResultCodes.MODEM_NOT_RESPONSE, ResultCodes.UNCNOWN_ERROR
                iOperatingMode = iOperatingMode And (Not OperatingModeFlags.ASCII)
                iOperatingMode = iOperatingMode And (Not OperatingModeFlags.DATA)
            Case Else
                Throw New ArgumentOutOfRangeException("Внутренняя ошибка. Обратитесь к разработчику.")
        End Select
    End Sub

    'Private Sub comPort_PinChanged(sender As Object, e As System.IO.Ports.SerialPinChangedEventArgs) Handles comPort.PinChanged
    '    Select Case e.EventType
    '        Case SerialPinChange.CtsChanged
    '            _stop = True
    '            If Not ioFlag.IsSet Then ioFlag.Wait()
    '            If Not comPort.CtsHolding Then
    '                iOperatingMode = iOperatingMode Or OperatingModeFlags.MODEM_IN_ASCII_MODE
    '                iOperatingMode = iOperatingMode And (Not OperatingModeFlags.DATA)
    '                ModemHungUp()
    '            End If
    '    End Select
    'End Sub

    Private Sub comPort_PinChanged(sender As Object, e As SerialPinChangedEventArgs) Handles comPort.PinChanged
        Dim ev As StringInBufferEventArgs
        If e.EventType = SerialPinChange.CDChanged Then
            If comPort.CDHolding Then
                ev = New StringInBufferEventArgs("ОБНАРУЖЕНА НЕСУЩАЯ!")
            Else
                ev = New StringInBufferEventArgs("ПОТЕРЯ НЕСУЩЕЙ! НЕОЖИДАННЫЙ РАЗРЫВ СОЕДИНЕНИЯ...")
            End If
            RaiseEvent StringTransmitted(sender, ev)
        End If
    End Sub
End Class
