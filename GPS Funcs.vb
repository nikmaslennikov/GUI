Imports System.Globalization

Module GPS_Funcs

    ' Function to parse NMEA data
    Sub ParseNMEAData(data As String)
        If data.StartsWith("$GPGGA") Then
            ' Parse GGA sentence
            Dim parts() As String = data.Split(","c)
            Dim latitude As String = parts(2)
            Dim longitude As String = parts(4)
            '  Console.WriteLine("Latitude: " & latitude)
            '  Console.WriteLine("Longitude: " & longitude)
        End If
        ' Add more parsing logic for other NMEA sentences as needed
    End Sub
    Public Function toDecimal(ByVal Pos As String) As Double
        'Pos="5601.0318"
        'Degrees: 56, Minutes: 010318
        'Berechnung: Decimal Degrees = Degrees + Minutes/60

        'PosDb: 56.010318
        Dim PosDb As Double = Pos 'CType(Replace(Pos, ".", ","), Double) 'Replace . with , (Used in german doubles)
        'Deg: 56

        Dim Deg As Double = Math.Floor(PosDb / 100)

        Dim DecPos As Double = Math.Round(Deg + ((PosDb - (Deg * 100)) / 60), 3)
        Return DecPos '=56.0172

    End Function

    Public Sub parseUtcTime(ByVal utcTime As String)

        Dim Hr As String = Left$(utcTime, 2)
        hourUTC = Val(Hr)
        Dim Min As String = Left$(utcTime, 4)
        Min = Right$(Min, 2)
        minUTC = Val(Min)
        Dim Sec As String = Right$(utcTime, 2)
        secUTC = Val(Sec)
    End Sub
    Public Sub parseTime(ByVal pcTime As String)
        Dim Hr As String = Left$(pcTime, 2)
        hourUTC = Val(Hr)
        Dim Min As String = Left$(pcTime, 5)
        Min = Right$(Min, 2)
        minUTC = Val(Min)
        Dim Sec As String = Right$(pcTime, 2)
        secUTC = Val(Sec)
    End Sub


End Module

