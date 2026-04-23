Imports System.IO
Module AcuCmds

    Public Sub ACU_STATUS_QUERRY()
        Dim Data2Send(6) As Byte
        Data2Send(0) = &HA1
        Data2Send(1) = 4
        Data2Send(2) = 1
        Data2Send(3) = 1
    End Sub
    Public Sub ANT_INVENTORY_RQST()
        Cmd_Msg_Data(0) = &HA9
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_APP_CMD()
        Dim sourceFilePath As String = "C:\app\esa.exe"
        Dim destinationPath As String = "C:\esa\esa.exe"
        Try
            File.Copy(sourceFilePath, destinationPath)
        Catch ex As Exception
            ' MsgBox("File Transfer Error: " & ex.Message)
        End Try
    End Sub
    Public Sub ANT_INVENTORY_CMD(day As String, mon As String, year As String, ver As String, sn As String)
        Dim invMsg As String = day + "." + mon + "." + year + "_" + ver + "_SN" + sn
        Dim str2bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(invMsg)
        Dim msgHead As Byte() = {&HAD, 20}
        Dim combinedMsg As Byte() = New Byte(msgHead.Length + str2bytes.Length - 1) {}
        Array.Copy(msgHead, 0, combinedMsg, 0, msgHead.Length)
        Array.Copy(str2bytes, 0, combinedMsg, msgHead.Length, str2bytes.Length)
        Buffer.BlockCopy(combinedMsg, 0, Cmd_Msg_Data, 0, combinedMsg.Length)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_SUNTRACK_CMD()
        Cmd_Msg_Data(0) = &HB0
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Public Sub ANT_BB_RQST_CMD()
        Cmd_Msg_Data(0) = &HB2
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_WATCHDOG_CMD()
        Cmd_Msg_Data(0) = &HB6
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_STANDBY_CMD()
        Cmd_Msg_Data(0) = &HA2
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_DEMO_CMD(AzPos As Double, AzVel As Double, ElPos As Double, ElVel As Double)

        Cmd_Msg_Data(0) = &HA6
        Cmd_Msg_Data(1) = &HE

        num = AzPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = AzVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = ElPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = ElVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)

        Cmd_Msg_Data(10) = 0
        Cmd_Msg_Data(11) = 0
        Cmd_Msg_Data(12) = 0
        Cmd_Msg_Data(13) = 0



        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Public Sub ANT_POINT_CMD(AzPos As Double, AzVel As Double, ElPos As Double, ElVel As Double)

        Cmd_Msg_Data(0) = &HA3
        Cmd_Msg_Data(1) = &HA

        num = AzPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = AzVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = ElPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = ElVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)

        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_GPS_CMD(locLon As Double, locLat As Double, locAlt As Double, locTimeZone As SByte)

        Cmd_Msg_Data(0) = &HA7
        Cmd_Msg_Data(1) = 9

        num = locLon * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = locLat * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = locAlt * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)
        Dim byteValue As Byte = CByte((locTimeZone Mod 256 + 256) Mod 256)
        Cmd_Msg_Data(8) = byteValue

        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_IRU_CMD(yaw As Double, pitch As Double, roll As Double)

        Cmd_Msg_Data(0) = &HAC
        Cmd_Msg_Data(1) = 8 '&HA

        num = yaw * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = pitch * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = roll * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_TRACK_CMD(AzPos As Double, AzVel As Double, ElPos As Double, ElVel As Double)

        Cmd_Msg_Data(0) = &HA6
        Cmd_Msg_Data(1) = &HA

        num = AzPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = AzVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = ElPos * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = ElVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Public Sub ANT_SOFT_RESET()
        Cmd_Msg_Data(0) = &HA4
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Public Sub ANT_STOW_CMD()
        Cmd_Msg_Data(0) = &HA5
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Public Sub ANT_AUTOTRAC_CMD()
        Cmd_Msg_Data(0) = &HA6
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = satIndex
        Cmd_Msg_Data(3) = 2
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
End Module
