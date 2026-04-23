Imports System.Net
Imports System.IO
Imports SGPdotNET
Imports SGPdotNET.CoordinateSystem
Imports SGPdotNET.Util
Imports SGPdotNET.Observation
Imports SGPdotNET.Propogation
Imports SGPdotNET.TLE
Imports Microsoft.VisualBasic.Logging
Imports System.Windows.Forms.DataVisualization.Charting

Public Class Satellite_Manager
    Public theseSatellites As Dictionary(Of String, allSatellites)
    Public Sub New(ByVal tleDataPath As String)
        Me.theseSatellites = New Dictionary(Of String, allSatellites)()
        LoadDataFromFile(tleDataPath)
    End Sub

    ' Method to load satellite data from a file.
    Private Sub LoadDataFromFile(ByVal tlePath As String)
        ' Read the data from the file as a string.
        Dim tleData As String = File.ReadAllText(tlePath)
        ' Parse the data from the file.
        ParseData(tleData, tlePath)
    End Sub

    Private Sub ParseData(ByVal tleData As String, Optional ByVal tlePath As String = Nothing)
        Dim tledatadate As DateTime = DateTime.Now
        If tlePath IsNot Nothing Then
            ' Get the last modified date of the TLE data file.
            tledatadate = File.GetLastWriteTime(tlePath)
        End If


        ' Split the data into lines.
        Dim lines As String() = tleData.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)

        ' Iterate over the lines in steps of three (name, line1, line2 of TLE).
        For i As Integer = 0 To lines.Length - 3 Step 3
            ' Trim the satellite name.
            Dim satelliteName As String = lines(i).Trim()
            Dim tleLine1 As String = lines(i + 1).Trim()
            Dim tleLine2 As String = lines(i + 2).Trim()
            Main_Form.lbAcuSats.Items.Add(satelliteName)
            Main_Form.lbAcuSats.Items.Add(tleLine1)
            Main_Form.lbAcuSats.Items.Add(tleLine2)

            ' Create a new satellite and add it to the dictionary.
            Dim thisSatellite As New allSatellites With {
        .Name = satelliteName,
        .TLELine1 = tleLine1,
        .TLELine2 = tleLine2,
        .TLEDataDate = tledatadate
    }

            ' If the satellite already exists in the dictionary, update it.
            If theseSatellites.ContainsKey(satelliteName) Then
                theseSatellites(satelliteName) = thisSatellite

            Else
                ' Otherwise, add the new satellite to the dictionary.
                theseSatellites.Add(satelliteName, thisSatellite)
            End If
        Next
    End Sub


    ' Method to check if a satellite is visible.
    Public Function IsSatelliteVisible(satelliteName As String) As Boolean
        ' Check if the satellite exists in the dictionary.
        If satDecayed = False Then
            If theseSatellites.ContainsKey(satelliteName) Then
                ' Get the satellite.
                Dim thisSatellite As allSatellites = theseSatellites(satelliteName)
                Dim localTime As DateTime = DateTime.Now
                ' Parse the TLE data.
                Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)

                Dim satellite As New Satellite(tle)
                ' Dim groundStation As New GroundStation(observerLocation)

                ' Calculate the topocentric observation from the observer's location.
                Dim latitude As New Angle() ' latitude In degrees
                Dim longitude As New Angle() ' Longitude in degrees
                Dim altitude As Double ' Altitude in kilometers
                latitude = LocLatDeg
                longitude = LocLonDeg
                altitude = LocAltMet
                '  Dim groundStation As New GeodeticCoordinate(latitude, longitude, altitude)
                Dim observerLocation As New GeodeticCoordinate(latitude, longitude, altitude)
                Dim groundStation As New GroundStation(observerLocation)
                Dim eci As EciCoordinate = satellite.Predict(utcTime)

                ' Check if the satellite is visible from the ground station at the specified time.
                Return groundStation.IsVisible(eci, Angle.Zero, utcTime) ' Now including the time parameter
            Else
                Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
            End If
        Else
            MsgBox("Satellites decayed. Select new TLE file!")
        End If
    End Function
    ' Method to calculate the azimuth of a satellite.
    Public Function CalculateAzimuth(satelliteName As String) As Double
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)
            Dim localTime As DateTime = DateTime.Now
            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)

            ' Check the Kind property of localTime and adjust if necessary.
            If localTime.Kind <> DateTimeKind.Utc Then
                ' If localTime is not already UTC, convert it to UTC.
                Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
                localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
                Dim eci As EciCoordinate = satellite.Predict(utcTime)

                ' Calculate the topocentric observation from the observer's location.
                Dim latitude As New Angle() ' latitude In degrees
                Dim longitude As New Angle() ' Longitude in degrees
                Dim altitude As Double ' Altitude in kilometers
                latitude = LocLatDeg
                longitude = LocLonDeg
                altitude = LocAltMet
                Dim groundStation As New GeodeticCoordinate(latitude, longitude, altitude)
                Dim topObs As TopocentricObservation = groundStation.Observe(eci, utcTime)
                ' Return the azimuth in degrees.
                Return topObs.Azimuth.Degrees
            Else
                ' If localTime is already UTC, use it directly.
                Dim eci As EciCoordinate = satellite.Predict(localTime)
                Dim latitude As New Angle() ' latitude In degrees
                Dim longitude As New Angle() ' Longitude in degrees
                Dim altitude As Double ' Altitude in kilometers
                latitude = LocLatDeg
                longitude = LocLonDeg
                altitude = LocAltMet
                Dim groundStation As New GeodeticCoordinate(latitude, longitude, altitude)
                ' Calculate the topocentric observation from the observer's location.
                Dim topObs As TopocentricObservation = groundStation.Observe(eci, utcTime)
                ' Return the azimuth in degrees.
                Return topObs.Azimuth.Degrees
            End If
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function
    ' Method to calculate the eccentricity of a satellite's orbit.
    Public Function CalculateEccentricity(satelliteName As String) As Double
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)

            ' Return the eccentricity of the satellite's orbit.
            Return tle.Eccentricity
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

    ' Method to calculate the Right Ascension (RA) of a satellite.
    Public Function CalculateRightAscension(satelliteName As String) As Double
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)
            Dim localTime As DateTime = DateTime.Now
            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)

            ' Check the Kind property of localTime and adjust if necessary.
            If localTime.Kind <> DateTimeKind.Utc Then
                ' If localTime is not already UTC, convert it to UTC.
                Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
                localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
                ' If GpsDataValid = True Then
                '  utcTime = New DateTime(locYear, locMonth, locDay, acuHr, acuMin, acuSec, acuMSec, DateTimeKind.Utc)
                'Else
                '  utcTime = TimeZoneInfo.ConvertTimeToUtc(localTime, timeZoneInfo)
                'End If
                ' Predict the satellite's position at the given UTC time.
                Dim eci As EciCoordinate = satellite.Predict(utcTime)

                ' Calculate the Right Ascension (RA) from the ECI coordinates.
                Dim ra As Double = Math.Atan2(eci.Position.Y, eci.Position.X)
                If ra < 0 Then
                    ra += 2 * Math.PI ' Normalize RA to be within 0 to 2*PI range
                End If

                ' Convert RA from radians to degrees.
                Return ra * (180 / Math.PI)
            Else
                ' If localTime is already UTC, use it directly.
                Dim eci As EciCoordinate = satellite.Predict(localTime)

                ' Calculate the Right Ascension (RA) from the ECI coordinates.
                Dim ra As Double = Math.Atan2(eci.Position.Y, eci.Position.X)
                If ra < 0 Then
                    ra += 2 * Math.PI ' Normalize RA to be within 0 to 2*PI range
                End If

                ' Convert RA from radians to degrees.
                Return ra * (180 / Math.PI)
            End If
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function
    ' Method to calculate the T+ Epoch (time since the TLE epoch).
    Public Function CalculateTEpoch(satelliteName As String) As String
        Dim localTime As DateTime = DateTime.Now
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)

            ' Check the Kind property of localTime and adjust if necessary.
            If localTime.Kind <> DateTimeKind.Utc Then
                ' If localTime is not already UTC, convert it to UTC.
                Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
                localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
                localTime = TimeZoneInfo.ConvertTimeToUtc(localTime, timeZoneInfo)
            End If

            ' Calculate the T+ Epoch by subtracting the TLE epoch from the current UTC time.
            Dim tEpoch As TimeSpan = localTime - tle.Epoch

            ' Return the T+ Epoch as a formatted string.
            Return tEpoch.ToString("c")
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

    ' Method to calculate the variance of the satellite's position based on a single pass.
    Public Function CalculatePositionVariance(satelliteName As String) As Double
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)

            ' Calculate the list of satellite passes.
            Dim satellitePasses As List(Of SatellitePass) = CalculateSatellitePasses(satelliteName)

            ' Get the current pass. You might need to modify this part to get the current pass.
            ' For now, I'm just getting the first pass in the list.
            Dim satellitePass As SatellitePass = satellitePasses(0)

            ' Predict the satellite's position at the start and end of the pass.
            Dim eciStart As EciCoordinate = satellite.Predict(satellitePass.Start.ToUniversalTime())
            Dim eciEnd As EciCoordinate = satellite.Predict(satellitePass.End.ToUniversalTime())

            ' Calculate the mean position vector.
            Dim meanVector As New Vector3((eciStart.Position.X + eciEnd.Position.X) / 2,
                                  (eciStart.Position.Y + eciEnd.Position.Y) / 2,
                                  (eciStart.Position.Z + eciEnd.Position.Z) / 2)

            ' Calculate the variance.
            Dim variance As Double = ((eciStart.Position.X - meanVector.X) ^ 2 +
                              (eciStart.Position.Y - meanVector.Y) ^ 2 +
                              (eciStart.Position.Z - meanVector.Z) ^ 2 +
                              (eciEnd.Position.X - meanVector.X) ^ 2 +
                              (eciEnd.Position.Y - meanVector.Y) ^ 2 +
                              (eciEnd.Position.Z - meanVector.Z) ^ 2) / 2

            Return variance
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function




    ' Method to calculate the ECI coordinates of a satellite.
    Public Function CalculateECICoordinates(satelliteName As String) As EciCoordinate
        Dim localtime As DateTime = DateTime.Now
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)

            ' Convert local time to UTC.
            Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
            localtime = DateTime.SpecifyKind(localtime, DateTimeKind.Unspecified)
            Dim eci As EciCoordinate = satellite.Predict(utcTime)

            ' Return the ECI coordinates.
            Return eci
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

    ' Method to calculate the declination of a satellite.
    Public Function CalculateDeclination(satelliteName As String) As Double
        Dim localTime As DateTime = DateTime.Now
        Dim eci As EciCoordinate = CalculateECICoordinates(satelliteName)
        ' Use the Length property instead of Distance.
        Dim declination As Double = Math.Asin(eci.Position.Z / eci.Position.Length)
        ' Convert from radians to degrees.
        Return declination * (180 / Math.PI)
    End Function

    ' Method to calculate the altitude of a satellite.
    Public Function CalculateAltitude(satelliteName As String) As Double
        Dim localTime As DateTime = DateTime.Now
        Dim eci As EciCoordinate = CalculateECICoordinates(satelliteName)
        Const earthRadius As Double = 6371 ' Earth's radius in kilometers.
        ' Use the Length property instead of Distance.
        Dim altitude As Double = eci.Position.Length - earthRadius
        Return altitude
    End Function
    ' Method to calculate the elevation of a satellite relative to a ground station.
    Public Function CalculateElevation(satelliteName As String) As Double
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName)
        Return topocentricObservation.Elevation.Degrees
    End Function

    ' Method to calculate the range to a satellite from a ground station.
    Public Function CalculateRange(satelliteName As String) As Double
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName)
        Return topocentricObservation.Range
    End Function

    ' Method to calculate the velocity (range rate) of a satellite relative to a ground station.
    Public Function CalculateVelocity(satelliteName As String) As Double
        Dim topocentricObservation As TopocentricObservation = GetTopocentricObservation(satelliteName)
        Return topocentricObservation.RangeRate
    End Function

    ' Helper method to get the topocentric observation.
    Private Function GetTopocentricObservation(satelliteName As String) As TopocentricObservation
        Dim localtime As DateTime = DateTime.Now
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)
            '  Dim groundStation As New GroundStation(observerLocation)
            Dim latitude As New Angle() ' latitude In degrees
            Dim longitude As New Angle() ' Longitude in degrees
            Dim altitude As Double ' Altitude in kilometers
            latitude = LocLatDeg
            longitude = LocLonDeg
            altitude = LocAltMet
            Dim observerLocation As New GeodeticCoordinate(latitude, longitude, altitude)
            Dim groundStation As New GroundStation(observerLocation)
            ' Convert local time to UTC.
            Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
            localtime = DateTime.SpecifyKind(localtime, DateTimeKind.Unspecified)
            Try

                Return groundStation.Observe(satellite, utcTime)
            Catch ex As SGPdotNET.Exception.DecayedException
                ' Satellite decayed → skip it
                ' Optionally log:
                MsgBox("Old TLE file. Decayed satellite: " & thisSatellite.Name)
                ' BreakLineStyle
                'Return 0
            End Try

        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function


    ' Method to calculate a list of satellite passes from a ground station.
    Public Function CalculateSatellitePasses(satelliteName As String, Optional minimumElevation As Double = 5.0) As List(Of SatellitePass)
        ' Check if the satellite exists in the dictionary.
        If theseSatellites.ContainsKey(satelliteName) Then
            ' Get the satellite.
            Dim thisSatellite As allSatellites = theseSatellites(satelliteName)

            ' Parse the TLE data.
            Dim tle As New Tle(thisSatellite.Name, thisSatellite.TLELine1, thisSatellite.TLELine2)
            Dim satellite As New Satellite(tle)
            ' Dim groundStation As New GroundStation(observerLocation)
            Dim latitude As New Angle() ' latitude In degrees
            Dim longitude As New Angle() ' Longitude in degrees
            Dim altitude As Double ' Altitude in kilometers
            latitude = LocLatDeg
            longitude = LocLonDeg
            altitude = LocAltMet
            Dim observerLocation As New GeodeticCoordinate(latitude, longitude, altitude)
            Dim groundStation As New GroundStation(observerLocation)
            ' Convert local time to UTC and set the observation window.
            Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)
            Dim localTime As DateTime = DateTime.Now()
            localTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified)
            Dim startTimeUtc As DateTime = TimeZoneInfo.ConvertTimeToUtc(localTime.AddHours(-1), timeZoneInfo)
            Dim endTimeUtc As DateTime = startTimeUtc.AddHours(26)
            Dim thisObservation As TopocentricObservation
            ' Initialize the pass number counter.
            Dim passNum As Integer = 0

            ' Create a new list for satellite passes with local times.
            Dim satellitePasses As New List(Of SatellitePass)

            ' Loop through the prediction window in one-minute intervals.
            Dim thisCurrentTime As DateTime = startTimeUtc
            While thisCurrentTime < endTimeUtc
                ' Observe the satellite at the current time.

                Try
                    thisObservation = groundStation.Observe(satellite, thisCurrentTime)
                    ' Check if the satellite's elevation is above the minimum threshold.
                    If thisObservation.Elevation.Degrees > minimumElevation Then
                        ' Record the rise time and initialize variables for maximum elevation and elevation data.
                        Dim riseTime As DateTime = thisCurrentTime
                        Dim maxElevation As Double = Double.MinValue

                        ' Continue observing the satellite until it sets or the prediction window ends.
                        While thisObservation.Elevation.Degrees > minimumElevation And thisCurrentTime < endTimeUtc
                            ' Update the maximum elevation if necessary.
                            If thisObservation.Elevation.Degrees > maxElevation Then
                                maxElevation = thisObservation.Elevation.Degrees
                            End If
                            ' Increment the current time by one second if the elevation is within 5 degrees of 0, else by one minute.
                            If Math.Abs(thisObservation.Elevation.Degrees) <= 5 Then
                                thisCurrentTime = thisCurrentTime.AddSeconds(1)
                            Else
                                thisCurrentTime = thisCurrentTime.AddMinutes(1)
                            End If
                            ' Observe the satellite again at the new time.
                            thisObservation = groundStation.Observe(satellite, thisCurrentTime)
                        End While
                        ' Record the set time.
                        Dim setTime As DateTime = thisCurrentTime

                        ' Add the pass to the list if it ends after the current time.
                        If setTime > startTimeUtc Then
                            ' Create a new satellite pass object with the observed data.
                            Dim satellitePass As New SatellitePass(satellite, TimeZoneInfo.ConvertTimeFromUtc(riseTime, timeZoneInfo), TimeZoneInfo.ConvertTimeFromUtc(setTime, timeZoneInfo), maxElevation, thisObservation.ReferencePosition)
                            ' Add the satellite pass to the list.
                            satellitePasses.Add(satellitePass)
                            ' Increment the pass number for the next pass.
                            passNum += 1
                        End If
                    Else
                        ' Increment the current time by one second if the elevation is within 5 degrees of 0, else by one minute.
                        If Math.Abs(thisObservation.Elevation.Degrees) <= 5 Then
                            thisCurrentTime = thisCurrentTime.AddSeconds(1)
                        Else
                            thisCurrentTime = thisCurrentTime.AddMinutes(1)
                        End If
                    End If

                Catch ex As SGPdotNET.Exception.DecayedException
                    ' Satellite decayed → skip it
                    ' Optionally log:
                    MsgBox("Decayed satellite: " & thisSatellite.Name)
                    satDecayed = True
                    Return New List(Of SatellitePass)()
                End Try
            End While

            ' Return the list of satellite passes with local times.
            Return satellitePasses
        Else
            Throw New ArgumentException($"Satellite with name {satelliteName} does not exist.")
        End If
    End Function

End Class
Public Class allSatellites
    Public Name As String
    Public TLELine1 As String
    Public TLELine2 As String
    Public TLELine3 As String
    Public TLEDataDate As DateTime
    Public ReadOnly Property NoradID As String
        Get
            ' The NORAD ID is the 5-digit number in the second line of the TLE data.
            ' It starts at the 3rd character and is 5 characters long.
            Return TLELine2.Substring(2, 5)
        End Get
    End Property
End Class
Public Structure SatellitePass
    Public Property Satellite As Satellite
    Public Property Start As DateTime
    Public Property [End] As DateTime
    Public Property MaxElevation As Angle
    Public Property ReferencePosition As Coordinate

    Public Sub New(satellite As Satellite, start As DateTime, [end] As DateTime, maxElevation As Angle, referencePosition As Coordinate)
        Me.Satellite = satellite
        Me.Start = start
        Me.End = [end]
        Me.MaxElevation = maxElevation
        Me.ReferencePosition = referencePosition
    End Sub
End Structure

