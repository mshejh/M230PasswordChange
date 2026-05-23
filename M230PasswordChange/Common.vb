Imports System.Runtime.InteropServices

Public Class Common
    'Private Const InitCRC As UInt16 = UInt16.MaxValue


    Public Shared ReadOnly polyHi() As Byte = {&H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40, &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, _
                                &H0, &HC1, &H81, &H40, &H1, &HC0, &H80, &H41, &H1, &HC0, &H80, &H41, &H0, &HC1, &H81, &H40}

    Public Shared ReadOnly polyLo() As Byte = {&H0, &HC0, &HC1, &H1, &HC3, &H3, &H2, &HC2, &HC6, &H6, &H7, &HC7, &H5, &HC5, &HC4, &H4, _
                                &HCC, &HC, &HD, &HCD, &HF, &HCF, &HCE, &HE, &HA, &HCA, &HCB, &HB, &HC9, &H9, &H8, &HC8, _
                                &HD8, &H18, &H19, &HD9, &H1B, &HDB, &HDA, &H1A, &H1E, &HDE, &HDF, &H1F, &HDD, &H1D, &H1C, &HDC, _
                                &H14, &HD4, &HD5, &H15, &HD7, &H17, &H16, &HD6, &HD2, &H12, &H13, &HD3, &H11, &HD1, &HD0, &H10, _
                                &HF0, &H30, &H31, &HF1, &H33, &HF3, &HF2, &H32, &H36, &HF6, &HF7, &H37, &HF5, &H35, &H34, &HF4, _
                                &H3C, &HFC, &HFD, &H3D, &HFF, &H3F, &H3E, &HFE, &HFA, &H3A, &H3B, &HFB, &H39, &HF9, &HF8, &H38, _
                                &H28, &HE8, &HE9, &H29, &HEB, &H2B, &H2A, &HEA, &HEE, &H2E, &H2F, &HEF, &H2D, &HED, &HEC, &H2C, _
                                &HE4, &H24, &H25, &HE5, &H27, &HE7, &HE6, &H26, &H22, &HE2, &HE3, &H23, &HE1, &H21, &H20, &HE0, _
                                &HA0, &H60, &H61, &HA1, &H63, &HA3, &HA2, &H62, &H66, &HA6, &HA7, &H67, &HA5, &H65, &H64, &HA4, _
                                &H6C, &HAC, &HAD, &H6D, &HAF, &H6F, &H6E, &HAE, &HAA, &H6A, &H6B, &HAB, &H69, &HA9, &HA8, &H68, _
                                &H78, &HB8, &HB9, &H79, &HBB, &H7B, &H7A, &HBA, &HBE, &H7E, &H7F, &HBF, &H7D, &HBD, &HBC, &H7C, _
                                &HB4, &H74, &H75, &HB5, &H77, &HB7, &HB6, &H76, &H72, &HB2, &HB3, &H73, &HB1, &H71, &H70, &HB0, _
                                &H50, &H90, &H91, &H51, &H93, &H53, &H52, &H92, &H96, &H56, &H57, &H97, &H55, &H95, &H94, &H54, _
                                &H9C, &H5C, &H5D, &H9D, &H5F, &H9F, &H9E, &H5E, &H5A, &H9A, &H9B, &H5B, &H99, &H59, &H58, &H98, _
                                &H88, &H48, &H49, &H89, &H4B, &H8B, &H8A, &H4A, &H4E, &H8E, &H8F, &H4F, &H8D, &H4D, &H4C, &H8C, _
                                &H44, &H84, &H85, &H45, &H87, &H47, &H46, &H86, &H82, &H42, &H43, &H83, &H41, &H81, &H80, &H40}

    <StructLayout(LayoutKind.Explicit, pack:=1)> _
    Public Structure CRC16
        <FieldOffset(0)> Public Lo As Byte
        <FieldOffset(1)> Public Hi As Byte
        <FieldOffset(0)> Public CRC As UInt16
    End Structure

    Public Shared Function GetCRC16(ByVal aBuffer() As Byte) As CRC16
        Dim res As CRC16
        res.CRC = UInt16.MaxValue
        Dim bt As Byte
        Dim iBytesCount As Integer = aBuffer.Length - 1
        For iIndex As Integer = 0 To iBytesCount
            bt = res.Lo Xor aBuffer(iIndex)
            res.Lo = res.Hi Xor Common.polyHi(bt)
            res.Hi = Common.polyLo(bt)
        Next
        Return res
    End Function

    Public Shared Function CheckCRC16(ByVal aBuffer() As Byte) As Boolean
        Dim crcCurrent As CRC16
        Dim crcNew As CRC16
        Dim cBuffer() As Byte = aBuffer
        ReDim Preserve cBuffer(aBuffer.Length - 3)

        crcCurrent.Hi = aBuffer(aBuffer.Length - 1)
        crcCurrent.Lo = aBuffer(aBuffer.Length - 2)

        crcNew = Common.GetCRC16(cBuffer)

        Return CRC16.Equals(crcCurrent, crcNew)

    End Function
End Class

Public Class Device
    Private _DeviceID As String
    Public Property DeviceID() As String
        Get
            Return _DeviceID
        End Get
        Set(ByVal value As String)
            _DeviceID = value
        End Set
    End Property

    Private _DeviceAddress As Byte
    Public Property DeviceAddress() As Byte
        Get
            Return _DeviceAddress
        End Get
        Set(ByVal value As Byte)
            _DeviceAddress = value
        End Set
    End Property

    Private _ReadOnlyPassword As String = "123000"
    Public Property ReadOnlyPassword() As String
        Get
            Return _ReadOnlyPassword
        End Get
        Set(ByVal value As String)
            _ReadOnlyPassword = value
        End Set
    End Property

    Private _WritePassword As String
    Public Property WritePassword() As String
        Get
            Return _WritePassword
        End Get
        Set(ByVal value As String)
            _WritePassword = value
        End Set
    End Property

    Private _AccessLevel As Integer
    Public Property AccessLevel() As Integer
        Get
            Return _AccessLevel
        End Get
        Set(ByVal value As Integer)
            _AccessLevel = value
        End Set
    End Property

    Private _ConnectOptionResult As String = "ОШИБКА"
    Public Property ConnectOptionResult() As String
        Get
            Return _ConnectOptionResult
        End Get
        Set(ByVal value As String)
            _ConnectOptionResult = value
        End Set
    End Property

    Private _WritePasswordOptionResult As Boolean = False
    Public Property WritePasswordOptionResult() As Boolean
        Get
            Return _WritePasswordOptionResult
        End Get
        Set(ByVal value As Boolean)
            _WritePasswordOptionResult = value
        End Set
    End Property

    Private _CheckPasswordOptionResult As Boolean = False
    Public Property CheckPasswordOptionResult() As Boolean
        Get
            Return _CheckPasswordOptionResult
        End Get
        Set(ByVal value As Boolean)
            _CheckPasswordOptionResult = value
        End Set
    End Property

    Private _LastErrorResult As String = "ОПЕРАЦИЯ НЕ ВЫПОЛНЯЛАСЬ"
    Public Property LastErrorResult() As String
        Get
            Return _LastErrorResult
        End Get
        Set(ByVal value As String)
            _LastErrorResult = value
        End Set
    End Property
End Class

Public Class ResponsePoint
    Private _ObjectID As String
    Public Property ObjectID() As String
        Get
            Return _ObjectID
        End Get
        Set(ByVal value As String)
            _ObjectID = value
        End Set
    End Property

    Private _PhoneNumber As String
    Public Property PhoneNumber() As String
        Get
            Return _PhoneNumber
        End Get
        Set(ByVal value As String)
            _PhoneNumber = value
        End Set
    End Property

    Private _ConnectionResult As String
    Public Property ConnectionResult() As String
        Get
            Return _ConnectionResult
        End Get
        Set(ByVal value As String)
            _ConnectionResult = value
        End Set
    End Property

    Public Devices As New List(Of Device)
End Class

