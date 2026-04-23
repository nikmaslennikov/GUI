Imports System
Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.IO.Ports
Imports System.Linq.Expressions
Imports System.Net
Imports System.Net.Sockets
Imports System.Numerics
Imports System.Resources
Imports System.Runtime.ConstrainedExecution
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.JavaScript.JSType
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports AxWMPLib
Imports EasyModbus
Imports Microsoft.VisualBasic.Logging
Imports Newtonsoft.Json
Imports Sgp4
Imports SGPdotNET.CoordinateSystem
Imports SGPdotNET.CoordinateSystems
Imports SGPdotNET.Observation
Imports SGPdotNET.Propagation
Imports SGPdotNET.TLE
Imports SGPdotNET.Util



Public Class Main_Form
    ' Windows API functions and constant for scroll position.
    <DllImport("user32.dll")>
    Private Shared Function GetScrollPos(ByVal hwnd As IntPtr, ByVal nBar As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SetScrollPos(ByVal hwnd As IntPtr, ByVal nBar As Integer, ByVal nPos As Integer, ByVal bRedraw As Boolean) As Integer
    End Function
    Public encoding As Encoding
    Private Const SB_VERT As Integer = 1
    Dim appName As String = "ESA-Y Graphical User Interface (GUI) Ver.40_001 04.15.2026" ' My.Application.Info.AssemblyName
    Dim thisTitle As String = appName ' & " Ver." & majorVersion & "." & minorVersion
    Dim thisVersion As Version = System.Reflection.Assembly.GetExecutingAssembly().GetName.Version
    Private lblPrefixText As New Dictionary(Of String, String)
    Public Shared CurrentProject As New Satellite_Tracker_Project
    Public Shared allSatManeger As Satellite_Manager = Nothing
    Dim uiUpdates As Integer = 0
    Dim updateAntenna As Boolean = False
    Dim updateSatellite As Boolean = False
    Private thisClient As TcpClient
    Private thisStream As NetworkStream
    Private thisWriter As StreamWriter
    Private thisReader As StreamReader
    Private thisResponseThread As Thread
    Dim ModClient As ModbusClient
    Private GpsSerial As New SerialPort
    Private countdownTimeHi As String = "0"
    Private selectedTime As String
    Private fileOpened As Boolean = False

    Private Async Function InitializeProject(Optional skipQuestion As Boolean = False) As Task(Of (IsSuccess As Boolean, ErrorMessage As String))
        Dim isSuccess As Boolean = False
        Dim errorMessage As String = String.Empty
        Dim cancelCounter As Integer = 0

        While cancelCounter < 3
            Try
                '   CurrentProject.Load(tleDataPath) 'openFileDialog.FileName)
                isSuccess = True
                Return (True, "")
            Catch ex As Exception
                ' An error occurred
                '    errorMessage = ex.Message
                Return (isSuccess, errorMessage)
            End Try
            ' Add a small delay before showing the MessageBox
            Await Task.Delay(1)
        End While

        If cancelCounter >= 3 Then
            Application.Exit()
        End If

        Return (isSuccess, errorMessage)
    End Function


    Private Function CreateProject() As (IsSuccess As Boolean, ErrorMessage As String)
        Dim isSuccess As Boolean = False
        Dim errorMessage As String = String.Empty
        Dim cancelCounter As Integer = 0

        While cancelCounter < 3
            ' Dim projectName As String = "esa_1" 'InputBox("Enter the project name:", thisTitle)
            Dim projectName As String = InputBox("Enter the project name:", thisTitle)
            CurrentProject.ProjectName = projectName

            If String.IsNullOrEmpty(projectName) Then
                ' User clicked Cancel or entered an empty name
                cancelCounter += 1
                If cancelCounter >= 3 Then
                    errorMessage = "User canceled project creation!"
                    Return (isSuccess, errorMessage)
                End If
            ElseIf Not projectName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 Then
                Main_Form.CurrentProject.SatellitesToObserve = Nothing
                Main_Form.CurrentProject.SatelliteToTrack = Nothing
                isSuccess = True
                Return (isSuccess, errorMessage)
            Else
                ' The project name is invalid
                errorMessage = "The project name contains invalid characters!"
            End If
        End While

        Return (isSuccess, errorMessage)
    End Function


    Private Sub LoadProject()
        allSatManeger = New Satellite_Manager(tleDataPath) 'CurrentProject.TleDataPath)
        GetLibraryData()
        If satDecayed = False Then
            GetVisibleSatellitesData()
            satIndx = lstSatVisible.Items.Count - 1
            GetCurrentUpcomingSatelliteData()
            GetPassPredictionData()
        Else
            '  MsgBox("2.Decayed Satellites. Select new TLE file!")
        End If

    End Sub


    ' Method to get the countdown text for a satellite's next pass.
    Public Function GetCountdownText(ByVal startTime As DateTime, ByVal endTime As DateTime) As String
        ' Initialize the countdown text.
        Dim countdownText As String = ""

        ' Get the current time.
        Dim currentTime As DateTime = DateTime.Now

        ' Determine the countdown text based on the satellite's acquisition and loss of signal times.
        If currentTime < startTime Then
            ' Satellite is yet to be acquired.
            Dim timeUntilAOS = startTime.Subtract(currentTime)
            If timeUntilAOS.TotalSeconds <= 0 Then
                countdownText = "Until AOS: NOW"
            Else
                countdownText = "Until AOS: " & timeUntilAOS.ToString("hh\:mm\:ss")
            End If
        ElseIf currentTime >= startTime AndAlso currentTime <= endTime Then
            ' Satellite is currently visible.
            Dim timeUntilLOS = endTime.Subtract(currentTime)
            If timeUntilLOS.TotalSeconds <= 0 Then
                countdownText = "Until LOS: NOW"
            Else
                countdownText = "Until LOS: " & timeUntilLOS.ToString("hh\:mm\:ss")
            End If
        End If

        Return countdownText
    End Function

    Public Sub UpdateListViewRowData(listViews As List(Of System.Windows.Forms.ListView))
        For Each listView In listViews
            ' Create a dictionary to hold the new texts for each item
            Dim newTexts As New Dictionary(Of ListViewItem, Tuple(Of String, String))

            For Each item As ListViewItem In listView.Items
                ' Assuming SubItem4 and SubItem5 are the 4th and 5th columns (0-indexed)
                Dim subItem4 As String = item.SubItems(3).Text
                Dim subItem5 As String = item.SubItems(4).Text

                ' Check if either subItem4 or subItem5 is "N/A"
                Dim newText As String
                If subItem4 = "N/A" OrElse subItem5 = "N/A" Then
                    newText = "N/A"
                Else
                    ' Call the GetCountDownText function
                    newText = GetCountdownText(subItem4, subItem5)
                End If

                ' Call the allSatManeger.CalculateElevation function
                Dim itemName As String = item.Text

                ' If the listView is lstSatPassPred, trim the item name
                If listView.Name = "lstSatPassPred" Then
                    Dim index As Integer = itemName.LastIndexOf(" - ")
                    If index >= 0 Then
                        itemName = itemName.Substring(0, index)
                    End If
                End If

                Dim newElevation As String = String.Format("{0:0.0}°", allSatManeger.CalculateElevation(itemName))

                ' Store the new texts in the dictionary
                newTexts(item) = Tuple.Create(newText, newElevation)
            Next

            ' Now update the UI in one go
            listView.Invoke(Sub()
                                For Each item As ListViewItem In listView.Items
                                    Dim newText As Tuple(Of String, String) = newTexts(item)
                                    item.SubItems(2).Text = newText.Item1
                                    item.SubItems(5).Text = newText.Item2
                                Next
                            End Sub)
        Next
    End Sub


    ' Retrieves a list of satellite data for the library, including current and upcoming passes.
    Public Sub GetLibraryData()
        Dim libraryItems As New List(Of ListViewItem)
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        If lstSatLibrary.SelectedItems.Count > 0 Then
            selectedItem = lstSatLibrary.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatLibrary.TopItem

        lstSatLibrary.SuspendLayout()
        lstSatLibrary.Items.Clear()


        If satDecayed = False Then

            For Each satelliteName In allSatManeger.theseSatellites.Keys.OrderBy(Function(key) key)
                Dim item As New ListViewItem(satelliteName.ToString())
                Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
                Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End > currentTime)
                If satDecayed = True Then
                    MsgBox("Decayed satellites. Select new TLE file!")
                    lstSatLibrary.SuspendLayout()
                    lstSatLibrary.Items.Clear()
                    Exit For

                End If
                If currentOrNextPass.Equals(New SatellitePass()) Then
                    item.SubItems.Add(allSatManeger.theseSatellites(satelliteName).NoradID.ToString)
                    item.SubItems.Add("N/A")
                    item.SubItems.Add("N/A")
                    item.SubItems.Add("N/A")
                    item.SubItems.Add("N/A")
                    item.SubItems.Add("0.0°")
                    item.BackColor = Color.LightGray
                Else
                    Dim countdownText As String = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)
                    If countdownText <> "" Then
                        AosTime = currentOrNextPass.Start.ToString()
                        losTime = currentOrNextPass.End.ToString()
                        maxElevation = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"

                        item.SubItems.Add(allSatManeger.theseSatellites(satelliteName).NoradID.ToString)
                        item.SubItems.Add(countdownText)
                        item.SubItems.Add(AosTime)
                        item.SubItems.Add(losTime)
                        item.SubItems.Add(Math.Round(allSatManeger.CalculateElevation(satelliteName), 1).ToString() & "°")
                        item.SubItems.Add(maxElevation)
                        item.SubItems.Add("0.0°")

                        If allSatManeger.IsSatelliteVisible(satelliteName) Then
                            item.BackColor = Color.Gray
                        Else
                            item.BackColor = Color.Black
                        End If
                    Else
                        Continue For
                    End If
                End If

                lstSatLibrary.Items.Add(item)
            Next

            ' Calculate the width of three 'X' characters.
            Dim graphics As Graphics = lstSatLibrary.CreateGraphics()
            Dim size As SizeF = graphics.MeasureString("XXX", lstSatLibrary.Font)
            Dim padding As Integer = CInt(Math.Ceiling(size.Width))

            ' Resize the columns.
            For Each column As ColumnHeader In lstSatLibrary.Columns
                lstSatLibrary.AutoResizeColumn(column.Index, ColumnHeaderAutoResizeStyle.HeaderSize)
                Dim width1 As Integer = column.Width
                lstSatLibrary.AutoResizeColumn(column.Index, ColumnHeaderAutoResizeStyle.ColumnContent)
                Dim width2 As Integer = column.Width
                column.Width = Math.Max(width1, width2)

                ' Add the padding to the first column.
                If column.Index = 0 Then
                    column.Width += padding
                End If
            Next

            If selectedItem IsNot Nothing Then
                For Each item As ListViewItem In lstSatLibrary.Items
                    If item.Text = selectedItem.Text Then
                        item.Selected = True
                        Exit For
                    End If
                Next
            End If
            If topItem IsNot Nothing Then
                For Each item As ListViewItem In lstSatLibrary.Items
                    If item.Text = topItem.Text Then
                        lstSatLibrary.TopItem = item
                        Exit For
                    End If
                Next
            End If
        Else
            ' MsgBox("!!!!Decayed satellites. Select new TLE file!")
        End If
        lblSatCnt.Text = "Sat Count: " & allSatManeger.theseSatellites.Count.ToString() 'lblPrefixText("stsStripLblLibrarySatCount") & allSatManeger.theseSatellites.Count.ToString()
        lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()
        UIUpdateTimer1Minute.Enabled = True
        BTN_Connect.Enabled = True
        lstSatLibrary.ResumeLayout()
    End Sub

    ' Retrieves a list of visible satellites.
    Public Sub GetVisibleSatellitesData()
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        Dim topItem As ListViewItem = lstSatVisible.TopItem
        Dim losTime As String

        lstSatVisible.SuspendLayout()
        lstSatVisible.Items.Clear()

        ' Create a list to store the visible satellites and their LOS times.
        Dim visibleSatellites As New List(Of Tuple(Of String, DateTime))

        For Each satelliteName In allSatManeger.theseSatellites.Keys
            ' Check if the satellite is visible.
            If allSatManeger.IsSatelliteVisible(satelliteName) Then
                Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
                Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End > currentTime)

                If Not currentOrNextPass.Equals(New SatellitePass()) Then
                    visibleSatellites.Add(Tuple.Create(satelliteName, currentOrNextPass.End))
                End If
            End If
        Next

        ' Order the visible satellites by LOS time.
        For Each satelliteTuple In visibleSatellites.OrderBy(Function(t) t.Item2)
            Dim satelliteName = satelliteTuple.Item1
            Dim item As New ListViewItem(satelliteName.ToString())
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
            Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End >= currentTime)

            Dim crntStart = currentOrNextPass.End

            Dim countdownTimeCrnt As String = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)


            If countdownTimeCrnt <> "" Then
                Dim aosTime As String = currentOrNextPass.Start.ToString()
                losTime = currentOrNextPass.End.ToString()
                Dim maxElevation As String = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"
                item.SubItems.Add(allSatManeger.theseSatellites(satelliteName).NoradID.ToString)
                item.SubItems.Add(countdownTimeCrnt)
                item.SubItems.Add(aosTime)
                item.SubItems.Add(losTime)
                item.SubItems.Add(" " & Math.Round(allSatManeger.CalculateElevation(satelliteName), 1).ToString() & "°")
                item.SubItems.Add(maxElevation)
                item.SubItems.Add("0.0°")
                item.BackColor = Color.Black 'LightGreen
                lstSatVisible.Items.Add(item)
            End If

            If runAutotrack = True And getNewSat = True Then
                Dim crntEl As Double = allSatManeger.CalculateElevation(satelliteName)
                If crntEl > trgtEl Then
                    trgtEl = crntEl
                    targetSatellite = satelliteName
                End If
                '   TB3.Text = "Satellite: " & satelliteName & ", EL:" & trgtEl
                selectedTime = losTime
                '   switchSat = True
                ''  startTracking = True
                '  sendAutorack = True
            End If
        Next
        If getNewSat = True Then
            ' LB1.Items.Add("2. New Satellite: " & targetSatellite & ", EL:" & trgtEl)
            getNewSat = False
            switchSat = True
            startTracking = True
            sendAutorack = True
        End If
        If startTracking = True And switchSat = True Then
            autoSatTracking(targetSatellite)
            switchSat = False
            startTracking = False
            If runAutotrack = True Then
                If got_connected = True And sendAutorack = True Then
                    sendTleData()
                    testCnt += 1
                    ' TB2.Text = "Sent Autorack! testCnt = " & testCnt.ToString()
                    ' LB1.Items.Add("3. sentAutotrack= " & sendAutorack & ", testCnt = " & testCnt.ToString())
                    sendAutorack = False
                    startTracking = False
                    restartAuto = False
                End If
            End If
        End If

        If runAutotrack = True And startTracking = False Then

            If restartAuto = False Then
                If startAutoTrackCntr < 100 Then
                    startAutoTrackCntr += 1
                Else
                    restartAuto = True
                    '    LB1.Items.Add("4. restartAuto = True, Cntr: " & startAutoTrackCntr.ToString())
                    startAutoTrackCntr = 0
                    testCnt = 0
                End If
            End If
            If switchSat = False And restartAuto = True And (Val(tb_X_CalcPos.Text) >= 75.0 Or Val(tb_X_CalcPos.Text <= -75.0) Or Val(tb_Y_CalcPos.Text >= 75.0) Or Val(tb_Y_CalcPos.Text <= -75.0)) Then ' Or oldEl <= 10.0 Then 'NIK try this at home with SMLC connected
                ' TB2.Text = "Got limit! Change satellite!"
                ' LB1.Items.Add("            ")
                ' LB1.Items.Add("/==============================/")
                ' LB1.Items.Add("1.Got limit!restartAuto = " & restartAuto)
                '  LB1.Items.Add("X = " & tb_X_CalcPos.Text & ", Y = " & tb_Y_CalcPos.Text)
                getNewSat = True
                trgtEl = 1.0
                restartAuto = False
                runAutotrack = True
                updateSatellite = True
                startAutoTrackCntr = 0
            End If


        End If





        ' Set the column widths of lstSatVisible based on lstSatLibrary.
        For i As Integer = 0 To lstSatVisible.Columns.Count - 1
            If i < lstSatLibrary.Columns.Count Then
                lstSatVisible.Columns(i).Width = lstSatLibrary.Columns(i).Width
            End If
        Next

        If selectedItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatVisible.Items
                If item.Text = selectedItem.Text Then
                    item.Selected = True
                    Exit For
                End If
            Next
        End If
        If topItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatVisible.Items
                If item.Text = topItem.Text Then
                    lstSatVisible.TopItem = item
                    Exit For
                End If
            Next
        End If
        satInViewCnt = lstSatVisible.Items.Count
        lblInView.Text = ""
        lblInView.Text = "In View Count: " & lstSatVisible.Items.Count
        lstSatVisible.ResumeLayout()
        lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()

    End Sub
    Private Async Sub wait2sec()
        ' TB2.Text = "Now"
        Await Task.Delay(TimeSpan.FromSeconds(1.0))
        '  TB2.Text = "Later"
    End Sub
    Public Function GetVisibleSatellitesMaxEl(ByVal satName As String) As Double
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        Dim maxEl As Double = 0.0
        If lstSatVisible.SelectedItems.Count > 0 Then
            selectedItem = lstSatVisible.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatVisible.TopItem
        ' Create a list to store the visible satellites and their LOS times.
        Dim visibleSatellites As New List(Of Tuple(Of String, DateTime))

        For Each satelliteName In allSatManeger.theseSatellites.Keys
            ' Check if the satellite is visible.
            If allSatManeger.IsSatelliteVisible(satelliteName) Then
                Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
                Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End > currentTime)

                If Not currentOrNextPass.Equals(New SatellitePass()) Then
                    visibleSatellites.Add(Tuple.Create(satelliteName, currentOrNextPass.End))
                End If
            End If
        Next

        ' Order the visible satellites by LOS time.
        For Each satelliteTuple In visibleSatellites.OrderBy(Function(t) t.Item2)
            Dim satelliteName = satelliteTuple.Item1
            Dim item As New ListViewItem(satelliteName.ToString())
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
            Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End >= currentTime)

            Dim countdownText As String = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)

            If countdownText <> "" Then
                Dim aosTime As String = currentOrNextPass.Start.ToString()
                Dim losTime As String = currentOrNextPass.End.ToString()
                Dim maxElevation As String = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"

                If satelliteName = satName Then
                    Return currentOrNextPass.MaxElevation.Degrees
                End If


            End If
        Next
        '   satInViewCnt = lstSatVisible.Items.Count

    End Function
    ' Retrieves a list of satellites that are currently visible or will be visible in the next hour.
    Public Sub GetCurrentUpcomingSatelliteData()
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        If lstSatCurrentUpcoming.SelectedItems.Count > 0 Then
            selectedItem = lstSatCurrentUpcoming.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatCurrentUpcoming.TopItem

        lstSatCurrentUpcoming.SuspendLayout()
        lstSatCurrentUpcoming.Items.Clear()

        ' Create a list to store the visible satellites and their AOS times.
        Dim currentUpcomingSatellites As New List(Of Tuple(Of String, DateTime))

        For Each satelliteName In allSatManeger.theseSatellites.Keys 'lbAcuSats.Items()  '
            ' Check if the satellite is visible or will be visible in the next hour.
            Try
                Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
                Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End > currentTime AndAlso p.Start <= currentTime.AddHours(1))
                If Not currentOrNextPass.Equals(New SatellitePass()) Then
                    currentUpcomingSatellites.Add(Tuple.Create(satelliteName, currentOrNextPass.Start))
                End If
            Catch ex As Exception
                MsgBox("Error occurred: " & ex.Message & ". Sat Name: " & satelliteName & ". Update TLE file", MsgBoxStyle.Critical, "SATELLITE DECAYED")
                Application.Exit()
            End Try



        Next

        ' Order the visible satellites by AOS time.
        For Each satelliteTuple In currentUpcomingSatellites.OrderBy(Function(t) t.Item2)
            Dim satelliteName = satelliteTuple.Item1
            Dim item As New ListViewItem(satelliteName.ToString())
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
            Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.End >= currentTime AndAlso p.Start <= currentTime.AddHours(1))

            Dim countdownText As String = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)
            If countdownText <> "" Then
                Dim aosTime As String = currentOrNextPass.Start.ToString()
                Dim losTime As String = currentOrNextPass.End.ToString()
                Dim maxElevation As String = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"

                item.SubItems.Add(allSatManeger.theseSatellites(satelliteName).NoradID.ToString)
                item.SubItems.Add(countdownText)
                item.SubItems.Add(aosTime)
                item.SubItems.Add(losTime)
                item.SubItems.Add(" " & Math.Round(allSatManeger.CalculateElevation(satelliteName), 1).ToString() & "°")
                item.SubItems.Add(maxElevation)
                item.SubItems.Add("0.0°")

                If allSatManeger.IsSatelliteVisible(satelliteName) Then
                    item.BackColor = Color.Black
                Else
                    item.BackColor = Color.DarkGray
                End If

                lstSatCurrentUpcoming.Items.Add(item)
            End If
        Next

        ' Set the column widths of lstSatCurrentUpcoming based on lstSatLibrary.
        For i As Integer = 0 To lstSatCurrentUpcoming.Columns.Count - 1
            If i < lstSatLibrary.Columns.Count Then
                lstSatCurrentUpcoming.Columns(i).Width = lstSatLibrary.Columns(i).Width
            End If
        Next

        If selectedItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatCurrentUpcoming.Items
                If item.Text = selectedItem.Text Then
                    item.Selected = True
                    Exit For
                End If
            Next
        End If
        If topItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatCurrentUpcoming.Items
                If item.Text = topItem.Text Then
                    lstSatCurrentUpcoming.TopItem = item
                    Exit For
                End If
            Next
        End If

        ' Set the Text property of the ToolStripStatusLabel controls.
        '  stsStripLblCurrentUpcomingCount.Text = lblPrefixText("stsStripLblCurrentUpcomingCount") & lstSatCurrentUpcoming.Items.Count.ToString()
        '  stsStripLblCurrentUpcomingLastUpdate.Text = lblPrefixText("stsStripLblCurrentUpcomingLastUpdate") & DateTime.Now.ToString()

        lstSatCurrentUpcoming.ResumeLayout()
    End Sub
    ' Retrieves a list of satellite passes within the next 24 hours.
    Public Sub GetPassPredictionData()
        Dim currentTime As DateTime = DateTime.Now
        Dim selectedItem As ListViewItem = Nothing
        Dim invalidPass As New SatellitePass() With {.Start = DateTime.MinValue}

        If lstSatPassPred.SelectedItems.Count > 0 Then
            selectedItem = lstSatPassPred.SelectedItems(0)
        End If
        Dim topItem As ListViewItem = lstSatPassPred.TopItem

        lstSatPassPred.SuspendLayout()
        lstSatPassPred.Items.Clear()

        ' Create a list to store the visible satellites and their AOS times.
        Dim currentUpcomingSatellites As New List(Of Tuple(Of String, DateTime, Integer))

        For Each satelliteName In allSatManeger.theseSatellites.Keys
            ' Check if the satellite will be visible in the next 24 hours.
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
            Dim passNumber As Integer = 1
            For Each pass In passes
                If pass.Start > currentTime Then
                    currentUpcomingSatellites.Add(Tuple.Create(satelliteName, pass.Start, passNumber))
                    passNumber += 1
                End If
            Next
        Next

        ' Order the visible satellites by AOS time.
        For Each satelliteTuple In currentUpcomingSatellites.OrderBy(Function(t) t.Item2)
            Dim satelliteName = satelliteTuple.Item1
            Dim passNumber = satelliteTuple.Item3
            Dim item As New ListViewItem($"{satelliteName} - {passNumber}")
            Dim passes = allSatManeger.CalculateSatellitePasses(satelliteName)
            Dim currentOrNextPass = passes.FirstOrDefault(Function(p) p.Start > currentTime AndAlso p.End > currentTime)

            Dim countdownText As String = GetCountdownText(currentOrNextPass.Start, currentOrNextPass.End)
            If countdownText <> "" Then
                Dim aosTime As String = currentOrNextPass.Start.ToString()
                Dim losTime As String = currentOrNextPass.End.ToString()
                Dim maxElevation As String = currentOrNextPass.MaxElevation.Degrees.ToString("0.0") & "°"

                item.SubItems.Add(allSatManeger.theseSatellites(satelliteName).NoradID.ToString)
                item.SubItems.Add(countdownText)
                item.SubItems.Add(aosTime)
                item.SubItems.Add(losTime)
                item.SubItems.Add(" " & Math.Round(allSatManeger.CalculateElevation(satelliteName), 1).ToString() & "°")
                item.SubItems.Add(maxElevation)
                item.SubItems.Add("0.0°")

                item.BackColor = Color.LightGray

                lstSatPassPred.Items.Add(item)
            End If
        Next

        ' Set the column widths of lstSatPassPred based on lstSatLibrary.
        For i As Integer = 0 To lstSatPassPred.Columns.Count - 1
            If i < lstSatLibrary.Columns.Count Then
                lstSatPassPred.Columns(i).Width = lstSatLibrary.Columns(i).Width
            End If
        Next

        If selectedItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatPassPred.Items
                If item.Text = selectedItem.Text Then
                    item.Selected = True
                    Exit For
                End If
            Next
        End If
        If topItem IsNot Nothing Then
            For Each item As ListViewItem In lstSatPassPred.Items
                If item.Text = topItem.Text Then
                    lstSatPassPred.TopItem = item
                    Exit For
                End If
            Next
        End If

        ' Set the Text property of the ToolStripStatusLabel controls.
        ' stsStripLblPassPredCount.Text = lblPrefixText("stsStripLblPassPredCount") & lstSatPassPred.Items.Count.ToString()
        ' stsStripLblPassPredLastUpdate.Text = lblPrefixText("stsStripLblPassPredLastUpdate") & DateTime.Now.ToString()

        lstSatPassPred.ResumeLayout()
    End Sub
    Private Sub InitializeCommPort()
        Dim Portnames As String() = System.IO.Ports.SerialPort.GetPortNames
        If Portnames.Length = 0 Then '  Is Nothing Then
            MsgBox("There are no Serial Ports detected!", , "COMMUNICATION ERROR!")
        Else
            comboPorts.Items.AddRange(Portnames)
            comboPorts.Text = Portnames(0)
            comOpen = False
        End If

    End Sub
    Public Sub Check_Cmd_Err(ByVal err_byte As Byte)
        Dim CmdId As String = ""
        If CmdID_Sent = &HA1 Then
            CmdId = "STATUS RQST"
        ElseIf CmdID_Sent = &HA2 Then
            CmdId = "STANDBY"
        ElseIf CmdID_Sent = &HA3 Then
            CmdId = "Man POINT: "
        ElseIf CmdID_Sent = &H4 Then
            CmdId = "MAN POINT: "
        ElseIf CmdID_Sent = &H5 Then
            CmdId = "Park: "
        ElseIf CmdID_Sent = &HB Then
            CmdId = "Offset Pos.: "
        ElseIf CmdID_Sent = &HC Then
            CmdId = "HPT Power: "
        ElseIf CmdID_Sent = &H42 Then
            CmdId = "Time Set: "
        End If
        Dim ignore As Boolean = False
        If ignore = False Then
            If err_byte = 0 Then 'no errors
                '  TxtCmdRtn.ForeColor = Color.Green
                '  TxtCmdRtn.Text = CmdId & "NO ERRORS"
            ElseIf err_byte = 1 Then 'no errors
                '  TxtCmdRtn.ForeColor = Color.Red
                '  TxtCmdRtn.Text = CmdId & "Parameter ERROR!"
            ElseIf err_byte = 3 Then 'no errors
                '  TxtCmdRtn.ForeColor = Color.Red
                '  TxtCmdRtn.Text = CmdId & "Length ERROR!"
            ElseIf err_byte = 4 Then 'no errors
                '  TxtCmdRtn.ForeColor = Color.Red
                '   TxtCmdRtn.Text = CmdId & "Execution ERROR!"
            End If
        End If
        CmdID_Sent = 0
        Cmd_Sent = False
    End Sub
    Public Sub Check_Ethernet_data()
        Dim ACU_Socket As NetworkStream = guiSocket.GetStream()
        Dim returndata As String = ""
        Dim NumOfBytesRead As Integer = 0
        Dim inBuffer(255) As Byte
        Dim ID_Byte As Byte = 0
        Dim INST_MSG_DATA(13) As Byte
        Dim InstCallMsg(13) As Byte
        Dim Rtn_Msg(7) As Byte
        Dim Rtn_Msg_Data(7) As Byte
        Dim newpoint As Integer = 0
        Dim ang_factor As Double = 32767 / 180
        Dim az_peak As Double = 0.0
        Dim el_peak As Double = 0.0
        Dim SNR As Double = 0.0
        Dim byte_cnt As Integer = 0
        Dim msg_length As Integer = 0

        If ACU_Socket.DataAvailable Then 'ACU_Socket.CanRead Then
            Do
                NumOfBytesRead = ACU_Socket.Read(inBuffer, 0, 255)
            Loop While ACU_Socket.DataAvailable
            '  returndata = System.Text.Encoding.Default.GetString(inBuffer)
            Dim testDat As Integer = inBuffer(8)
            returndata = BitConverter.ToString(inBuffer, 0, NumOfBytesRead)
            ID_Byte = inBuffer(0) 'Asc(Mid(returndata, 1, 1))
            msg_length = inBuffer(1) 'Asc(Mid(returndata, 2, 1))
            '  returndata = BitConverter.ToString(inBuffer, 0, NumOfBytesRead).Replace("-", "")
            ' lblMode.Text = returndata
            If invMsg <> "" Then
                Me.Text = thisTitle & "  Connected ACU: " & invMsg
            Else
                Me.Text = thisTitle & " No ACU Connected"
            End If
        End If
        If NumOfBytesRead > 0 Then
            If ID_Byte = &HA0 Then '238 Command response, check for valid command return
                For byte_cnt = 1 To NumOfBytesRead Step 1
                    Rtn_Msg_Data(byte_cnt - 1) = Asc(Mid(returndata, byte_cnt, 1)) 'ACU_STAT_DATA(byte_cnt - 1)) = Asc(Mid(Msg, byte_cnt, 1))   
                Next byte_cnt
                Check_Cmd_Err(Rtn_Msg_Data(6))
            ElseIf ID_Byte = &HA1 Then '&HA1 Then
                ACU_STATUS_DATA(inBuffer, msg_length)
            ElseIf ID_Byte = &HA9 Then
                invMsg = Encoding.UTF8.GetString(inBuffer, 2, NumOfBytesRead - 2)
                '  If sendInvRqst = True Then
                'sendInvRqst = False
                Me.Text = thisTitle & "  Connected ACU: " & invMsg
                ' End If
                If sendInv = True Then
                    tbInvRead.Text = invMsg
                End If
            ElseIf ID_Byte = &HB3 Then
                ACU_BBordner_DATA(inBuffer, msg_length)

            End If
            returndata = ""
            CmdID_Sent = 0
            Cmd_Sent = False
            acuMsgRcvd = True
            ACU_Socket.Flush()
        End If
    End Sub

    Private Sub checkCommStatus(sts As Integer)
        lblGPS.Text = "GPS NOT CONNECTED"

        lblGPS.ForeColor = Color.Red
        If sts >= 6 Then
            sts = sts - 6
            lblGPS.Text = "GPS CONNECTED.VALID"
            GpsDataValid = True
            lblGPS.ForeColor = Color.FromArgb(178, 228, 37)
            ' Else
            '  GpsDataValid = False
        End If
        If sts >= 2 Then
            sts = sts - 2
            lblGPS.Text = "GPS CONNECTED.INVALID"
            GpsDataValid = False
            lblGPS.ForeColor = Color.Red
        End If
        If sts >= 1 Then
            sts = sts - 1
            lblSMLC.Text = "ANTENNA CONNECTED"
            lblSMLC.ForeColor = Color.FromArgb(178, 228, 37)
        Else
            lblSMLC.Text = "ANTENNA NOT CONNECTED"
            lblSMLC.ForeColor = Color.Red
        End If
    End Sub
    Private Sub checkCmdSent(cmd As Integer, sts As Integer)
        Dim cmdTx As String = ""
        Dim cmdSts As String = ""
        If cmd = 2 Then
            cmdTx = "STANDBY CMD"
        End If
        If cmd = 3 Then
            cmdTx = "AZ/EL POINT CMD"
        End If
        If cmd = 4 Then
            cmdTx = "ANT RESET CMD"
        End If
        If cmd = 5 Then
            cmdTx = "STOW CMD"
        End If
        If cmd = 6 Then
            cmdTx = "AUTOTRACK CMD"
        End If
        If cmd = 7 Then
            cmdTx = "LOC/SAT/IRU CMD"
        End If
        If cmd = 8 Then
            cmdTx = "TIME SET CMD"
        End If
        If cmd = 9 Then
            cmdTx = "INVENTORY RQST"
        End If
        If cmd = 10 Then
            cmdTx = "ACU TO SMLC CNTRL"
        End If
        If cmd = 11 Then
            cmdTx = "SMLC SOFT RESET"
        End If
        If cmd = 12 Then
            cmdTx = "IRU SET CMD"
        End If
        If cmd = 13 Then
            cmdTx = "INVENTORY CMD"
        End If
        If cmd = 14 Then
            cmdTx = "X/Y POINT CMD"
        End If
        If sts = 0 Then
            cmdSts = "OK"
        Else
            cmdSts = "ERROR"
        End If
        tbCmd.Text = cmdTx
        tbCmdSts.Text = cmdSts

    End Sub

    Public Sub ACU_STATUS_DATA(msg() As Byte, data_len As Long) 'ByVal Msg As Object, ByVal data_len As Long)
        Dim angle As Double
        Dim intValue As Integer = 0
        Dim stsData As Long = 0
        Dim Az_Err As Double = 0.0
        Dim El_Err As Double = 0.0
        Dim SatLon As Double = 0.0
        Try
            lbAntMsg.Items.Clear()
            antMode = msg(2)
            commStatus = msg(3)
            checkCommStatus(commStatus)
            modeSelect(antMode)

            stsData = (msg(4)) * 256 + msg(5)
            antennaErr = stsData
            checkAntStatus(antennaErr)

            stsData = (msg(6)) * 256 + msg(7)
            systemErr = stsData
            checkSysStatus(systemErr)

            '  angle = (msg(8)) * 256 + msg(9)
            angle = CDbl(CLng(msg(8)) * 256 + msg(9))
            If angle > 32768 Then angle = angle - 65536
            tbAzCmd.Text = (angle / 100).ToString()
            azLog = Val(tbAzCmd.Text)
            ' angle = (msg(10)) * 256 + msg(11)
            angle = CDbl(CLng(msg(10)) * 256 + msg(11))
            If angle > 32768 Then angle = angle - 65536
            ACU_X_Calc_Pos = angle / 100
            tb_X_CalcPos.Text = Format(ACU_X_Calc_Pos, "##0.00")

            angle = (msg(12)) * 256 + msg(13)
            If angle > 32768 Then angle = angle - 65536
            rXPositionActual = angle / 100
            tb_XPos.Text = Format(rXPositionActual, "##0.00")

            angle = (msg(14)) * 256 + msg(15)
            If angle > 32768 Then angle = angle - 65536
            ACU_X_Pos_Err = angle / 100
            tb_X_Pos_Err.Text = Format(ACU_X_Pos_Err, "##0.00")

            angle = (msg(16)) * 256 + msg(17)
            If angle > 32768 Then angle = angle - 65536
            ACU_X_Calc_Vel = angle / 100
            tbX_Vel.Text = Format(ACU_X_Calc_Vel, "##0.00")

            angle = (msg(18)) * 256 + msg(19)
            If angle > 32768 Then angle = angle - 65536
            rXVelocityActual = angle / 100
            tb_XVel.Text = Format(rXVelocityActual, "##0.00")

            angle = (msg(20)) * 256 + msg(21)
            If angle > 32768 Then angle = angle - 65536
            ACU_X_Vel_Err = angle / 100
            tb_X_Vel_Err.Text = Format(ACU_X_Vel_Err, "##0.00")

            angle = (msg(22)) * 256 + msg(23)
            If angle > 32768 Then angle = angle - 65536
            Dim elCmd As Double = angle / 100
            tbElCmd.Text = Format(elCmd, "##0.00")
            elLog = elCmd


            angle = (msg(24)) * 256 + msg(25)
            If angle > 32768 Then angle = angle - 65536
            ACU_Y_Calc_Pos = angle / 100
            tb_Y_CalcPos.Text = Format(ACU_Y_Calc_Pos, "##0.00")

            angle = (msg(26)) * 256 + msg(27)
            If angle > 32768 Then angle = angle - 65536
            rYPositionActual = angle / 100
            tb_YPos.Text = Format(rYPositionActual, "##0.00")

            angle = (msg(28)) * 256 + msg(29)
            If angle > 32768 Then angle = angle - 65536
            ACU_Y_Pos_Err = angle / 100
            tb_Y_Pos_Err.Text = Format(ACU_Y_Pos_Err, "##0.00")

            angle = (msg(30)) * 256 + msg(31)
            If angle > 32768 Then angle = angle - 65536
            ACU_Y_Calc_Vel = angle / 100
            tbY_Vel.Text = Format(ACU_Y_Calc_Vel, "##0.00")

            angle = (msg(32)) * 256 + msg(33)
            If angle > 32768 Then angle = angle - 65536
            rYVelocityActual = angle / 100
            tb_YVel.Text = Format(rYVelocityActual, "##0.00")

            angle = (msg(34)) * 256 + msg(35)
            If angle > 32768 Then angle = angle - 65536
            ACU_Y_Vel_Err = angle / 100
            tb_Y_Vel_Err.Text = Format(ACU_Y_Vel_Err, "##0.00")

            ' GPS DATA
            angle = (msg(36)) * 256 + msg(37)
            If angle > 32768 Then angle = angle - 65536
            LocLatDeg = angle / 100
            tbLatRtn.Text = LocLatDeg

            angle = (msg(38)) * 256 + msg(39)
            If angle > 32768 Then angle = angle - 65536
            LocLonDeg = angle / 100
            tbLonRtn.Text = LocLonDeg

            angle = (msg(40)) * 256 + msg(41)
            ' If angle > 32768 Then angle = angle - 65536
            LocAltMet = angle / 100
            tbAltRtn.Text = LocAltMet

            angle = (msg(42)) * 256 + msg(43)
            If angle > 32768 Then angle = angle - 65536
            dbYaw = angle / 100
            tbYawRtn.Text = dbYaw
            angle = (msg(44)) * 256 + msg(45)
            If angle > 32768 Then angle = angle - 65536
            dbPitch = angle / 100
            tbPitchRtn.Text = dbPitch
            angle = (msg(46)) * 256 + msg(47)
            If angle > 32768 Then angle = angle - 65536
            dbRoll = angle / 100
            tbRollRtn.Text = dbRoll


            acuOffsetHours = Convert.ToInt16(msg(48))
            If acuOffsetHours > 128 Then
                acuOffsetHours = acuOffsetHours - 256
            End If
            If acuOffsetHours = -8 Then
                ZoneID = "Pacific Standard Time"
            ElseIf acuOffsetHours = -7 Then
                ZoneID = "Mountain Standard Time"
            ElseIf acuOffsetHours = -6 Then
                ZoneID = "Central America Standard Time"
            ElseIf acuOffsetHours = -5 Then
                ZoneID = "Eastern Standard Time"
            End If
            tbTimeZone.Text = acuOffsetHours.ToString
            timeZoneId = ZoneID

            If loadAcuInfo = False Then
                writeCnfg()
                loadAcuInfo = False
            End If

            acuYear = msg(49) * 256 + msg(50)
            acuMonth = msg(51)
            acuDay = msg(52)
            acuHr = msg(53)
            acuMin = msg(54)
            acuSec = msg(55)
            acuMSec = msg(56) * 256 + msg(57)
            txtAcuTime.Text = acuHr.ToString & ":" & acuMin.ToString & ":" & acuSec.ToString ' & "." & acuMSec.ToString()
            Dim cmdID As Integer = msg(58)
            Dim cmdSts As Integer = msg(59)
            checkCmdSent(cmdID, cmdSts)

            angle = (msg(60)) * 256 + msg(61)
            If angle > 32768 Then angle = angle - 65536
            azOffset = angle / 100
            angle = (msg(62)) * 256 + msg(63)
            If angle > 32768 Then angle = angle - 65536
            elOffset = angle / 100
            tbAzOffRtn.Text = Format(azOffset, "00.00")
            tbElOffRtn.Text = Format(elOffset, "00.00")
            tbAzOff.Text = Format(azOffset, "00.00")
            tbElOff.Text = Format(elOffset, "00.00")

            angle = (msg(64)) * 256 + msg(65)
            If angle > 32768 Then angle = angle - 65536
            ACU_SatX_Vel = angle / 100
            tbSatX_Vel.Text = Format(ACU_SatX_Vel, "##0.00")
            angle = (msg(66)) * 256 + msg(67)
            If angle > 32768 Then angle = angle - 65536
            ACU_SatY_Vel = angle / 100
            tbSatY_Vel.Text = Format(ACU_SatY_Vel, "##0.00")

            angle = (msg(68)) * 256 + msg(69)
            If angle > 32768 Then angle = angle - 65536
            tbX_Offset.Text = Format((angle / 100), "##0.00")
            X_Offset = Format((angle / 100), "##0.00")


            angle = (msg(70)) * 256 + msg(71)
            If angle > 32768 Then angle = angle - 65536
            tbY_Offset.Text = Format((angle / 100), "##0.00")
            Y_Offset = Format((angle / 100), "##0.00")

            intValue = (msg(72)) * 256 + msg(73)
            tbRateOld.Text = intValue

            angle = (msg(74)) * 256 + msg(75)
            If angle > 32768 Then angle = angle - 65536
            dbX_UpTravel_Lim = Format((angle / 100), "##0.00")
            dbX_DnTravel_Lim = -dbX_UpTravel_Lim
            tbX_TrvlLim.Text = "+/- " & dbX_UpTravel_Lim.ToString()

            angle = (msg(76)) * 256 + msg(77)
            If angle > 32768 Then angle = angle - 65536
            dbY_UpTravel_Lim = Format((angle / 100), "##0.0")
            dbY_DnTravel_Lim = -dbY_UpTravel_Lim
            tbY_TrvlLim.Text = "+/- " & dbY_UpTravel_Lim.ToString()

            CmdID_Sent = 0
            Cmd_Rcved = False
        Catch ex As Exception
            '   MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub ACU_BBordner_DATA(msg() As Byte, data_len As Long) 'ByVal Msg As Object, ByVal data_len As Long)
        Dim dataValue As Double
        Try

            dataValue = (msg(2)) * 256 + msg(3)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdAzBB_Alpha = (dataValue / 100).ToString()
            tbAzA_Old.Text = Format(gdAzBB_Alpha, "##0.00")
            tbAzA.Text = Format(gdAzBB_Alpha, "##0.00")
            dataValue = (msg(4)) * 256 + msg(5)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdAzBB_Beta = dataValue / 100
            tbAzB.Text = Format(gdAzBB_Beta, "##0.00")
            tbAzB_Old.Text = Format(gdAzBB_Beta, "##0.00")

            dataValue = (msg(6)) * 256 + msg(7)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdAzBB_Beta2 = dataValue / 100
            tbAzB.Text = Format(gdAzBB_Beta2, "##0.00")
            tbAzB_Old.Text = Format(gdAzBB_Beta2, "##0.00")

            dataValue = (msg(8)) * 256 + msg(9)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdElBB_Alpha = dataValue / 100
            tbElA.Text = Format(gdElBB_Alpha, "##0.00")
            tbElA_Old.Text = Format(gdElBB_Alpha, "##0.00")

            dataValue = (msg(10)) * 256 + msg(11)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdElBB_Beta = dataValue / 100
            tbElB.Text = Format(gdElBB_Beta, "##0.00")
            tbElB_Old.Text = Format(gdElBB_Beta, "##0.00")

            dataValue = (msg(12)) * 256 + msg(13)
            If dataValue > 32768 Then dataValue = dataValue - 65536
            gdElBB_Beta2 = dataValue / 100
            tbElB2.Text = Format(gdElBB_Beta2, "##0.00")
            tbElB2_Old.Text = Format(gdElBB_Beta2, "##0.00")

            CmdID_Sent = 0
            Cmd_Rcved = False
        Catch ex As Exception
            '   MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub viewInit()
        lstSatLibrary.Left = 478
        lstSatVisible.Left = 478
        lstSatPassPred.Left = 478
        lstSatCurrentUpcoming.Left = 478

        lstSatLibrary.Top = 12
        lstSatVisible.Top = 12
        lstSatPassPred.Top = 21
        lstSatCurrentUpcoming.Top = 12
        lstSatLibrary.Visible = True
        gbAntennaError.Top = 291
        gbAntennaError.Left = 1039
        gbInventory.Location = New Point(477, 671)
        gbAZEL_Offsets_Set.Location = New Point(477, 671)
        gbSMLC.Location = New Point(477, 671)
        gbBBordner.Location = New Point(477, 671)
        gbXY_Offsets.Location = New Point(477, 671)
        gbRate.Location = New Point(477, 671)
        gbTest.Location = New Point(477, 671)
    End Sub
    Private Sub cleanInfo()
        Me.Text = thisTitle & "  NO ACU CONNECTED"
        viewInit()
        lblSMLC.Text = "ANTENNA NOT CONNECTED"
        lblGPS.Text = "GPS NOT CONNECTED"
        lblSMLC.ForeColor = Color.White
        lblGPS.ForeColor = Color.White
        txtAcuTime.Text = ""
        tbTimeZone.Text = ""
        tbCmdSts.Text = ""

    End Sub
    Private Sub getUTC()
        Dim localTime As DateTime = DateTime.Now
        Dim timeZoneID As String = ZoneID
        Dim timeZoneInfo As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneID)
        Dim utcNow = TimeZoneInfo.ConvertTimeToUtc(localTime, TimeZoneInfo.Local)
        yearUTC = utcNow.Year
        monthUTC = utcNow.Month
        dayUTC = utcNow.Day
        If GpsDataValid = True Then
            hourUTC = acuHr
            minUTC = acuMin
            secUTC = acuSec
            msecUTC = acuMSec
            msecUTC = utcNow.Millisecond
            utcTime = New DateTime(yearUTC, monthUTC, dayUTC, hourUTC, minUTC, secUTC, DateTimeKind.Utc)
        Else
            hourUTC = utcNow.Hour
            minUTC = utcNow.Minute
            secUTC = utcNow.Second
            msecUTC = utcNow.Millisecond
            utcTime = New DateTime(yearUTC, monthUTC, dayUTC, hourUTC, minUTC, secUTC, DateTimeKind.Utc)
        End If
    End Sub
    Private Sub TestInit()
        With cbMode
            .Items.Add("STANDBY")
            .Items.Add("POINT")
            .Items.Add("TRACKING")
            .Items.Add("STOW")
            .Items.Add("INVALID 0x00")
            .Items.Add("INVALID 0x07")
            btnWatchDog.Text = "Kill Watchdog"
            ' Set default selected item
            .SelectedIndex = 0
        End With
    End Sub

    Private Async Sub Main_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load 'Satellite_Robotracker_
        Dim localTime As DateTime = DateTime.Now
        Dim ZoneInfo As TimeZoneInfo
        viewInit()
        TestInit()
        Me.Text = thisTitle
        cleanInfo()
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US")
        Application.CurrentCulture = New CultureInfo("EN-US")
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
        ' Now you can use the encoding 1252
        encoding = Encoding.GetEncoding(1252)
        UIUpdateTimer1Second.Enabled = True
        ' Set the video file path
        picBox.Visible = True
        picBox.Location = New Point(posLeft, posTop)

    End Sub

    Private Sub UIUpdateTimer1Second_Tick(sender As Object, e As EventArgs) Handles UIUpdateTimer1Second.Tick
        Dim utcNow As DateTime = DateTime.UtcNow
        If satFileOpened = True And satDecayed = False Then
            UpdateListViewRowData(New List(Of System.Windows.Forms.ListView)({lstSatLibrary, lstSatVisible, lstSatCurrentUpcoming, lstSatPassPred}))
            If runAutotrack = True Then GetVisibleSatellitesData()
            If updateSatellite = True Then
                trackSatellte()
            End If
            LogData()
        End If
    End Sub
    Private Sub autoSatTracking(satTarget As String)
        Dim selectedItem As String 'ListViewItem
        Dim searchText = ""
        Dim foundIndex = -1
        selectedItem = satTarget 'lstSatVisible.SelectedItems(0)
        '   End Select
        If selectedItem IsNot Nothing Then
            CurrentProject.SatelliteToTrack = satTarget 'selectedItem.Text
            searchText = satTarget
            ' Loop through all items in the ListBox
            For i = 0 To lbAcuSats.Items.Count - 1
                If lbAcuSats.Items(i).ToString.Contains(searchText) Then
                    foundIndex = i
                    Exit For ' Exit the loop once the text is found
                End If
            Next

            ' Check if the text was found
            If foundIndex <> -1 Then
                lbAcuSats.SelectedIndex = foundIndex
                newSatName = lbAcuSats.SelectedItem
                lbAcuSats.SelectedIndex = foundIndex + 1
                newSatTleLine1 = lbAcuSats.SelectedItem
                lbAcuSats.SelectedIndex = foundIndex + 2
                newSatTleLine2 = lbAcuSats.SelectedItem
            Else
                MessageBox.Show("Text not found.")
            End If

        End If

    End Sub

    Private Sub btnStartTrackingSat_Click(sender As Object, e As EventArgs) Handles btnStartTrackingSat.Click, btnStartTrackingSat.Click

        Dim selectedTabName = "tabSatVisible" 'tabCtrlLists.SelectedTab.Name
        Dim searchText = ""
        Dim foundIndex = -1
        Dim selectedItem As ListViewItem
        If lstSatLibrary.Visible = True Then
            If lstSatLibrary.SelectedItems.Count > 0 Then
                selectedItem = lstSatLibrary.SelectedItems(0)
            End If
        End If
        '  Case "tabSatVisible"
        If lstSatVisible.Visible = True Then
            If lstSatVisible.SelectedItems.Count > 0 Then
                selectedItem = lstSatVisible.SelectedItems(0)
            End If
        End If
        ' Case "tabSatCureentUpcoming"
        If lstSatCurrentUpcoming.Visible = True Then
            If lstSatCurrentUpcoming.SelectedItems.Count > 0 Then
                selectedItem = lstSatCurrentUpcoming.SelectedItems(0)
            End If
        End If
        '  Case "tabSatPassPred"
        If lstSatPassPred.Visible = True Then
            If lstSatPassPred.SelectedItems.Count > 0 Then
                selectedItem = lstSatPassPred.SelectedItems(0)
            End If
        End If
        '   End Select
        If selectedItem IsNot Nothing Then
            CurrentProject.SatelliteToTrack = selectedItem.Text
            searchText = selectedItem.Text
            ' Loop through all items in the ListBox
            For i = 0 To lbAcuSats.Items.Count - 1
                If lbAcuSats.Items(i).ToString.Contains(searchText) Then
                    foundIndex = i
                    Exit For ' Exit the loop once the text is found
                End If
            Next

            ' Check if the text was found
            If foundIndex <> -1 Then
                '   MessageBox.Show("Text found at index: " & foundIndex)
                ' Optionally, you can select the item in the ListBox
                lbAcuSats.SelectedIndex = foundIndex
                newSatName = lbAcuSats.SelectedItem
                targetSatellite = newSatName
                lbAcuSats.SelectedIndex = foundIndex + 1
                newSatTleLine1 = lbAcuSats.SelectedItem
                lbAcuSats.SelectedIndex = foundIndex + 2
                newSatTleLine2 = lbAcuSats.SelectedItem
                updateSatellite = True
                btnStartTrackingSat.Enabled = False
                btnStopTrackingSat.Enabled = True
                runSingleTrack = True
            Else
                MessageBox.Show("Text not found.")
            End If

        Else
            MessageBox.Show("No satellite selected!")
        End If

    End Sub

    Private Sub trackSatellte()
        Dim satToTrack As String = If(String.IsNullOrEmpty(CurrentProject.SatelliteToTrack), "", CurrentProject.SatelliteToTrack)
        Dim AOS As String = If(String.IsNullOrEmpty(lstSatLibrary.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Text = satToTrack)?.SubItems(3).Text), "", lstSatLibrary.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Text = satToTrack)?.SubItems(3).Text)
        Dim LOS As String = If(String.IsNullOrEmpty(lstSatLibrary.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Text = satToTrack)?.SubItems(4).Text), "", lstSatLibrary.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Text = satToTrack)?.SubItems(4).Text)
        satName = satToTrack

        lblSatName.Text = "lblSatName: " & satToTrack 'lblPrefixText("lblSatName") & satToTrack
        lblSatID.Text = "SatID: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.theseSatellites(satToTrack).NoradID, "")
        lblTopEpoc.Text = "TopEpoc: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateTEpoch(satToTrack), "")
        lblSatRA.Text = "SatRA: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateRightAscension(satToTrack).ToString("F2"), "")
        lblSatDec.Text = "SatDec: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateDeclination(satToTrack).ToString("F2"), "")
        lblSatAZ.Text = "SatAZ: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateAzimuth(satToTrack).ToString("F2"), "")
        lblSatElev.Text = "SatElev: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateElevation(satToTrack).ToString("F2"), "")
        lblSatAlt.Text = "SatAlt: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateAltitude(satToTrack).ToString("F2"), "")
        '       lblSatVar.Text = "SatVar: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculatePositionVariance(satToTrack).ToString("F2"), "")
        lblSatRange.Text = "SatRange: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateRange(satToTrack).ToString("F2"), "")
        lblSatVel.Text = "SatVel: " & If(allSatManeger.theseSatellites.ContainsKey(satToTrack), allSatManeger.CalculateVelocity(satToTrack).ToString("F2"), "")
        lblSatAOS.Text = "SatAOS: " & AOS
        lblSatLOS.Text = "SatLOS: " & LOS
        If AOS = "" Or LOS = "" Then
            dispAOSLOSTime.Text = ""
        Else
            dispAOSLOSTime.Text = GetCountdownText(AOS, LOS)
        End If
    End Sub

    Private Sub btnStopTrackingSat_Click(sender As Object, e As EventArgs) Handles btnStopTrackingSat.Click, btnStopTrackingSat.Click
        updateSatellite = False
        btnStartTrackingSat.Enabled = True
        btnAutoTrck.Enabled = True
        startTracking = False
        runAutotrack = False
        runAcuTrack = False
        lblAutoTrack.Visible = False
        If Autotrack = True Then Autotrack = False
    End Sub

    Private Sub DemoMode()
        Dim newPoint As Boolean = False
        Select Case DemoStep
            Case 1
                antMode = MAN_POINT
                XDemoTrgt = 0.0
                YDemoTrgt = 0.0
                tbX_Vel.Text = xDemoVelocity.ToString()
                tbY_Vel.Text = yDemoVelocity.ToString()
                newPoint = True
                ' DemoStep = 2


            Case 2
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = 80.0
                    yDemoTrgt = 80.0
                    newPoint = True
                    demoRound += 1
                    '   DemoStep = 3
                End If

            Case 3
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = -80.0
                    yDemoTrgt = -80.0
                    newPoint = True
                    ' DemoStep = 4
                End If
            Case 4
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = 0.0
                    yDemoTrgt = 0.0
                    newPoint = True
                    '  DemoStep = 5
                End If
            Case 5
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = 45.0
                    yDemoTrgt = 45.0
                    newPoint = True
                    ' DemoStep = 6
                End If
            Case 6
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = -45.0
                    yDemoTrgt = -45.0
                    newPoint = True
                    ' DemoStep = 7
                End If
            Case 7
                If Math.Abs(xDemoErr) < 1.0 And Math.Abs(yDemoErr) < 1.0 And cb_Move.Checked = True Then
                    xDemoTrgt = 0.0
                    yDemoTrgt = 0.0
                    newPoint = True

                    '  DemoStep = 2
                End If
        End Select
        xDemoErr = xDemoTrgt - Val(tb_XPos.Text)
        yDemoErr = yDemoTrgt - Val(tb_YPos.Text)
        If newPoint = True Then
            SMLC_POINT_CMD(xDemoTrgt, xDemoVelocity, yDemoTrgt, yDemoVelocity)
            Thread.Sleep(1000)   ' delay 1 second
            newPoint = False
            If DemoStep < 7 Then
                DemoStep += 1
            Else
                DemoStep = 2
            End If

        End If
        If DemoStep > 0 Then
            tbDemoStep.Text = (DemoStep - 1).ToString()
        Else
            tbDemoStep.Text = (DemoStep).ToString()
        End If
        tbDemoRound.Text = demoRound.ToString()
    End Sub
    Public Sub Send_ACU_Cmd(ByVal NewCmdID As Byte)
        Dim serverStream As NetworkStream = guiSocket.GetStream()
        Dim msg_length As Integer = 0
        Select Case NewCmdID
            Case &HA1 ' Satus Request
                msg_length = 4
            Case &HA2 ' Standby
                msg_length = 4
            Case &HA3
                msg_length = 60 'Man Point
                '  Case &H4
                '       msg_length = 8 'Reset Antenna Configuration (re-reference)
            Case &H4
                msg_length = 8 'Standby or Park
            Case &H5
                msg_length = 8 'SAA Power Reset
            Case &H6 'Start Install Cal
                msg_length = 8
            Case &H7 'New Install Cal Point (1-12)
                msg_length = 8
            Case &H8 'Close Install Call
                msg_length = 8
        End Select
        acuMsgRcvd = False
        serverStream.Write(Cmd_Msg_Data, 0, Cmd_Msg_Data(1))
        serverStream.Flush()
    End Sub
    Private Sub tmrRun_Tick(sender As Object, e As EventArgs) Handles tmrRun.Tick
        If GoConnect = True Then
            tcpClient()
        End If
        If got_connected = False And gotLocInfo = False Then
            readCnfg()
            gotLocInfo = True
        End If
        FormatDateTime(Now, DateFormat.GeneralDate)
        locYear = DateTime.Now.ToString("yyyy")
        locMonth = DateTime.Now.ToString("MM")
        locDay = DateTime.Now.ToString("dd")
        locHr = DateTime.Now.ToString("HH")
        locMin = DateTime.Now.ToString("mm")
        locSec = DateTime.Now.ToString("ss")
        locMSec = DateTime.Now.ToString("ms")
        getUTC()
        If comOpen = True Then
            tbCommStatus.Text = "PORT OPEN"
            tbCommStatus.ForeColor = Color.Black
            tbCommStatus.BackColor = Color.Lime
        Else
            tbCommStatus.Text = "PORT CLOSED"
            tbCommStatus.BackColor = Color.LightYellow
            tbCommStatus.ForeColor = Color.Black
        End If
        If satFileOpened = True Then
            btnLibrary.Enabled = True
            btnVisible.Enabled = True
            btnUpcomming.Enabled = True
            btnPredict.Enabled = True
            ' btnStartTrackingSat.Enabled = True
        Else
            btnLibrary.Enabled = False
            btnVisible.Enabled = False
            btnUpcomming.Enabled = False
            btnPredict.Enabled = False
            ' btnStartTrackingSat.Enabled = False
        End If


        If demoModeRun = True Then
            DemoMode()
        End If


    End Sub
    Private Sub LogData()
        If RunDataFlag = True Then
            Try
                If activeMode = DEMO Then
                    satName = "DEMO"
                End If

                objFile.WriteLine(System.DateTime.Now.Hour & ":" & System.DateTime.Now.Minute & ":" & System.DateTime.Now.Second _
                & "," & commStatus & "," & dispMode & "," & antennaErr & "," & systemErr _
                & "," & Format(ACU_X_Calc_Pos, "00.00") & "," & Format(rXPositionActual, "00.00") & "," & Format((ACU_X_Calc_Pos - rXPositionActual), "00.00") _
                & "," & Format(ACU_X_Calc_Vel, "00.00") & "," & Format(rXVelocityActual, "00.00") & "," & Format((ACU_X_Calc_Vel - rXVelocityActual), "00.00") _
                & "," & Format(ACU_Y_Calc_Pos, "00.00") & "," & Format(rYPositionActual, "00.00") & "," & Format((ACU_Y_Calc_Pos - rYPositionActual), "00.00") _
                & "," & Format(ACU_Y_Calc_Vel, "00.00") & "," & Format(rYVelocityActual, "00.00") & "," & Format((ACU_Y_Calc_Vel - rYVelocityActual), "00.00") & "," & tbSatX_Vel.Text & "," & tbSatY_Vel.Text & "," & satName)

                '       & "," & Format(tbAzOff.Text, "00.00") & "," & Format((tbElOff.Text), "00.00") & "," & Format((tbSNR.Text), "00.00"))
                MyFileInfo = My.Computer.FileSystem.GetFileInfo(FileName)
                tbLogSize.Text = MyFileInfo.Length / 1000
                If MyFileInfo.Length / 1000 >= 10000 Then
                    LogStop()
                    LogStart(runTest)
                End If
            Catch ex As Exception
                Dim errMsg As String = "ERROR"
            End Try
        End If
    End Sub
    Private Sub tcpClient()
        Try
            If got_connected = True Then
                If CmdID_Sent = 0 And acuMsgRcvd = True Then
                    If sendInvRqst = True Then
                        ANT_INVENTORY_RQST()
                        sendInvRqst = False
                    Else
                        Try
                            ACU_STATUS_QUERRY()
                        Catch ex As Exception
                            guiSocket.Close()
                            guiSocket = Nothing
                            '  guiSocket = New TcpClient
                            LblTCP_Sts.Text = "NO CONNECTION"
                            LblTCP_Sts.BackColor = Color.Red
                            got_connected = False
                            btnDisconnect.Enabled = False
                            BTN_Connect.Enabled = True
                            BTN_Connect.Text = "CONNECT"
                            GoConnect = False
                            Me.Text = thisTitle
                            MsgBox(" ACU CLOSED CONNECTION") 'ex.ToString())
                            cleanInfo()
                        End Try
                    End If
                Else
                    If CmdID_Sent = 100 Then
                        sendTleData()
                    End If
                    If CmdID_Sent <> 0 And acuMsgRcvd = True Then
                        CmdID_Sent = 0
                        Cmd_Rcved = False
                        Send_ACU_Cmd(CmdID_Sent)
                    End If
                End If
                If got_connected <> False Then
                    Check_Ethernet_data()
                End If

            End If
            If GoConnect = True Then
                If guiSocket Is Nothing OrElse Not guiSocket.Connected Then

                    guiSocket = New TcpClient()

                    Try
                        guiSocket.Connect(txtIpAddress.Text, Val(txtPort.Text))
                    Catch ex As Exception
                        GoConnect = False
                        Dim response As MsgBoxResult = MsgBox("No ACU connected! Do you want to exit?", vbYesNo, "Exit Application")

                        If response = MsgBoxResult.Yes Then
                            Application.Exit()
                        Else
                            LblTCP_Sts.Text = "NO CONNECTION"
                            LblTCP_Sts.BackColor = Color.Red
                            got_connected = False
                            btnDisconnect.Enabled = False
                            BTN_Connect.Enabled = True
                            BTN_Connect.Text = "CONNECT"
                            GoConnect = False
                            Me.Text = thisTitle
                        End If


                    End Try

                    If guiSocket.Available = True Then
                        LblTCP_Sts.Text = "ACU CONNECTING"
                        LblTCP_Sts.BackColor = Color.Yellow
                        tmrRun.Interval = 100
                    Else
                        LblTCP_Sts.Text = "ACU: NO CONNECTION"
                        LblTCP_Sts.BackColor = Color.Red
                        LblTCP_Sts.ForeColor = Color.White
                        BTN_Connect.Enabled = True
                        btnDisconnect.Enabled = False
                        cleanInfo()
                    End If
                    '     BTN_Connect.Enabled = False
                Else
                    If got_connected = False Then
                        guiSocket.ReceiveTimeout = 3000
                        tmrRun.Interval = 100
                        got_connected = True
                        LblTCP_Sts.Text = "ACU CONNECTED"
                        LblTCP_Sts.BackColor = Color.FromArgb(178, 228, 37)
                        LblTCP_Sts.ForeColor = Color.Black
                        BTN_Connect.Enabled = False
                        btnDisconnect.Enabled = True
                        cleanInfo()

                    End If
                End If
            End If
        Catch ex As Exception
            guiSocket.Close()
            guiSocket = Nothing
            '  guiSocket = New TcpClient
            LblTCP_Sts.Text = "NO CONNECTION"
            LblTCP_Sts.BackColor = Color.Red
            got_connected = False
            btnDisconnect.Enabled = False
            BTN_Connect.Enabled = True
            BTN_Connect.Text = "CONNECT"
            GoConnect = False
            Me.Text = thisTitle
            MsgBox(ex.ToString())
            cleanInfo()
        End Try
    End Sub
    Private Sub addOneByte(indx As Integer, value As Integer)
        Dim valMode As Integer = 0
        '  If indx = 0 Then
        acuData(indx) = value
        '  End If
    End Sub
    Private Sub addInteger(indata As Integer, indx As Integer)
        Try
            acuData(indx) = indata 'Convert from short to 16 bit integer
        Catch ex As Exception
            '  MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub addTwoBytes(indata As Single, indx As Integer)
        Try
            Dim byteArray() As Byte = BitConverter.GetBytes(indata) 'singleValue)
            ' Convert the byte array to a 16-bit short array
            Dim shortArray(byteArray.Length \ 2 - 1) As Short
            Buffer.BlockCopy(byteArray, 0, shortArray, 0, byteArray.Length)
            acuData(indx) = shortArray(1) 'Convert from short to 16 bit integer
            acuData(indx - 1) = shortArray(0)
            ' For Each value In acuData
            'lstWrite.Items.Add(value)
            ' Next
            '  ModClient.WriteMultipleRegisters(tbWriteAddr.Text, acuData)
        Catch ex As Exception
            '    MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Function ConvertBytes2Single(Reg_1 As Integer, Reg_0 As Integer) As Single
        Dim register1 As Short
        Dim register2 As Short
        Dim combined As UInteger
        Dim uReg1 As UShort '
        Dim uReg2 As UShort
        ' Convert the 32-bit integer to a byte array
        Dim bytes() As Byte
        ' Convert the byte array to a float
        Dim result As Single
        register1 = Reg_1
        register2 = Reg_0
        If register2 < 0 Then
            uReg2 = BitConverter.ToUInt16(BitConverter.GetBytes(register2), 0)
        Else
            uReg2 = register2
        End If
        If register1 < 0 Then
            uReg1 = BitConverter.ToUInt16(BitConverter.GetBytes(register1), 0)
        Else
            uReg1 = register1
        End If
        ' Combine the two 16-bit registers into a 32-bit integer
        combined = CType(uReg1, UInteger) << 16 Or uReg2 'register2
        ' Convert the 32-bit integer to a byte array
        bytes = BitConverter.GetBytes(combined)
        ' Convert the byte array to a float
        result = BitConverter.ToSingle(bytes, 0)
        Return result ' = BitConverter.ToSingle(bytes, 0)
    End Function

    Private Sub checkAntStatus(ByVal status As Integer)
        If status >= 32768 Then
            status = status - 32768
            SmlcErrAxisY = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y axis SMLC error")
        Else
            SmlcErrAxisY = False
        End If
        If status >= 16384 Then
            status = status - 16384
            SmlcErrAxisX = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X axis SMLC error")
        Else
            SmlcErrAxisX = False
        End If
        If status >= 8192 Then
            status = status - 8192
            OvercurrentAxisY2 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y2 motor overcurrent")
        Else
            OvercurrentAxisY2 = False
        End If
        If status >= 4096 Then
            status = status - 4096
            OvercurrentAxisY1 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y1 motor overcurrent")
        Else
            OvercurrentAxisY1 = False
        End If
        If status >= 2048 Then
            status = status - 2048
            OvercurrentAxisX2 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X2 motor overcurrent")
        Else
            OvercurrentAxisX2 = False
        End If
        If status >= 1024 Then
            status = status - 1024
            OvercurrentAxisX1 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X1 motor overcurrent")
        Else
            OvercurrentAxisX1 = False
        End If
        If status >= 512 Then
            status = status - 512
            SoftLimitY = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y position exceeds limit")
        Else
            SoftLimitY = False
        End If
        If status >= 256 Then
            status = status - 256
            SoftLimitX = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X position exceeds limit")
        Else
            SoftLimitX = False
        End If
        If status >= 128 Then
            status = status - 128
            TargetErrY2 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y2 target counts exceeds 1000")
        Else
            TargetErrY2 = False
        End If
        If status >= 64 Then
            status = status - 64
            TargetErrY1 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y1 target counts exceeds 1000")
        Else
            TargetErrY1 = False
        End If
        If status >= 32 Then
            status = status - 32
            TargetErrY = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y position over 1 deg for 50 ms")
        Else
            TargetErrY = False

        End If
        If status >= 16 Then
            status = status - 16
            TargetErrX2 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X2 target counts exceeds 1000")
        Else
            TargetErrX2 = False
        End If
        If status >= 8 Then
            status = status - 8
            TargetErrX1 = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X1 target counts exceeds 1000")
        Else
            TargetErrX1 = False
        End If
        If status >= 4 Then
            status = status - 4
            TargetErrX = True
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X position over 1 deg for 50 ms")
        Else
            TargetErrX = False
        End If
        If status >= 2 Then
            status = status - 2
        End If
        If status >= 1 Then
            status = status - 1
            EstopNotOK = True
            lbAntMsg.Items.Add("Estop circuit fault!")
        Else
            EstopNotOK = False
        End If

    End Sub

    Private Sub checkSysStatus(ByVal status As Integer)
        If status >= 32768 Then
            status = status - 32768
            cbSoftLoad.Checked = True
            gbAntennaError.Visible = True
            '  lbAntMsg.Items.Add("Gears loading in progress")
        Else
            cbSoftLoad.Checked = False

        End If
        If status >= 16384 Then
            status = status - 16384
            cb_SoftStop.Checked = True
            lbAntMsg.Items.Add("Soft Stop preset on SMLC Web")
        Else
            cb_SoftStop.Checked = False
        End If
        If status >= 8192 Then
            status = status - 8192
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y axis velocity cmd above max")
        End If
        If status >= 4096 Then
            status = status - 4096
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y axis position cmd above max")
        End If
        If status >= 2048 Then
            status = status - 2048
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X axis velocity cmd above max")
        End If
        If status >= 1024 Then
            status = status - 1024
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X axis position cmd above max")
        End If
        If status >= 512 Then
            status = status - 512
        End If
        If status >= 256 Then
            status = status - 256
        End If
        If status >= 128 Then
            status = status - 128
        End If
        If status >= 64 Then
            status = status - 64
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("Y axis fault")
        End If
        If status >= 32 Then
            status = status - 32
            gbAntennaError.Visible = True
            lbAntMsg.Items.Add("X axis fault")
        End If
        If status >= 16 Then
            status = status - 16
            MoveComlete = True
            cb_Move.Checked = True
            cb_Move.ForeColor = Color.LightGreen
            '   lbAntMsg.Items.Add("xMoveComplete")
        Else
            MoveComlete = False
            cb_Move.Checked = False
            cb_Move.ForeColor = Color.White
        End If
        If status >= 8 Then
            status = status - 8
            cbSystemReady.Checked = True
            cbSystemReady.ForeColor = Color.LightGreen
            '    lbAntMsg.Items.Add("xSystemReady")
        Else
            cbSystemReady.Checked = False
            cbSystemReady.ForeColor = Color.White
        End If
        If status >= 4 Then
            status = status - 4
            cb_SMLC.Checked = True
            cb_SMLC.ForeColor = Color.Red
            lbAntMsg.Items.Add("xSMLCError")
        Else
            cb_SMLC.Checked = False
            cb_SMLC.ForeColor = Color.White
        End If
        If status >= 2 Then
            status = status - 2
            '      lbAntMsg.Items.Add("YAxisAtConstantVelocity")

        Else
            '     lbAntMsg.Items.Add("YAxisNotAtConstantVelocity")
        End If
        If status >= 1 Then
            '      lbAntMsg.Items.Add("XAxisAtConstantVelocity")
            status = status - 1

        Else
            '       lbAntMsg.Items.Add("XAxisNotAtConstantVelocity")
        End If
    End Sub

    Private Sub BTN_Connect_Click(sender As Object, e As EventArgs) Handles BTN_Connect.Click
        GoConnect = True
        sendInvRqst = True
    End Sub

    Public Sub AngToByte(ByVal angle As Double) ' As Byte ' C
        If angle < 0 Then angle = angle + 360
        Dim intData As UShort = 0
        intData = CUInt(angle * 100)
        AngByte = BitConverter.GetBytes(intData)
        '  frmMain.TB1.Text = "0= " & AngByte(0).ToString & ",1= " & AngByte(1).ToString & ", intData = " & intData
    End Sub

    Public Sub ACU_STATUS_QUERRY()
        Dim Data2Send(5) As Byte
        Data2Send(0) = &HA1
        Data2Send(1) = 4
        Data2Send(2) = 0
        Data2Send(3) = 0
        CmdID_Sent = 0 'Cmd_Msg_Data(0)
        Dim serverStream As NetworkStream = guiSocket.GetStream()
        serverStream.Write(Data2Send, 0, Data2Send.Length - 1)
        serverStream.Flush()
    End Sub
    Public Sub SET_TIME_CMD()
        Cmd_Msg_Data(0) = &HA8
        Cmd_Msg_Data(1) = 11
        num = locYear
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)
        Cmd_Msg_Data(4) = locMonth
        Cmd_Msg_Data(5) = locDay
        Cmd_Msg_Data(6) = locHr
        Cmd_Msg_Data(7) = locMin
        Cmd_Msg_Data(8) = locSec

        num = locMSec
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(9) = byteArray(1)
        Cmd_Msg_Data(10) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub



    Private Function azel_to_xyz(az As Double, el As Double) As Tuple(Of Double, Double, Double)
        Dim azRad As Double = 0.0
        Dim elRad As Double = 0.0
        Dim xRet As Double = 0.0
        Dim yRet As Double = 0.0
        Dim zRet As Double = 0.0
        'Convert to radians
        azRad = az * (Math.PI / 180)
        elRad = el * (Math.PI / 180)

        zRet = Math.Cos(elRad)
        xRet = Math.Asin(Math.Sin(azRad) * Math.Cos(elRad))
        yRet = Math.Atan(Math.Cos(azRad) * Math.Cos(elRad) / Math.Sin(elRad))

        '  X = sin - 1(sin(az) * cos(el))
        '  Y = tan - 1(cos(az) / tan(el))

        ' Assume unit range or use actual slant range (distance to satellite)
        ' Radius Is inversely related to elevation (zenith Is center)
        Dim r As Double = 1 'SlantRange ' in meters or km

        ' Local Cartesian coordinates (East-North-Up or SEZ)
        Dim X As Double = r * Math.Cos(elRad) * Math.Sin(azRad) ' East
        Dim Y As Double = r * Math.Cos(elRad) * Math.Cos(azRad) ' North

        xRet = xRet * (180.0 / Math.PI) * -1
        yRet = yRet * (180.0 / Math.PI)

        Dim xAng As Double = X * (180.0 / Math.PI) * -1
        Dim yAng As Double = Y * (180.0 / Math.PI)

        Return New Tuple(Of Double, Double, Double)(
            xRet, yRet, zRet)
    End Function
    Public Sub LogStart(ByVal testType As Integer)
        Dim MyDay As String = ""
        Dim MyYear As String = ""
        Dim MyMonth As String = ""
        MyDay = System.DateTime.Now.Day    'Format(MyDate, "dd")
        MyMonth = System.DateTime.Now.Month 'Format(MyDate, "MM")
        MyYear = System.DateTime.Now.Year  'Format(MyDate, "yy")
        Try
            '
            FileName = DirNameRun & "Log_" & MyMonth & "_" & MyDay & "_" & MyYear & "_" & System.DateTime.Now.Hour & "_" & System.DateTime.Now.Minute & "_" & System.DateTime.Now.Second & ".txt"
            tbLogFile.Text = FileName
            If Not System.IO.Directory.Exists(DirNameRun) Then System.IO.Directory.CreateDirectory(DirNameRun)
            objFile = New System.IO.StreamWriter(FileName)
            objFile.WriteLine("Started: " & MyMonth & "_" & MyDay & "_" & MyYear & "_" & System.DateTime.Now.Hour & "_" &
                              System.DateTime.Now.Minute & "_" & System.DateTime.Now.Second)
            objFile.WriteLine("COMM STS, Connected:, 1 = Antenna, 2 = GPS not Valid, 4 = GPS Valid")
            objFile.WriteLine("ACU STS and SYS STS: Check ICD")
            objFile.WriteLine("Time, COMM STS, MODE, ACU STS, SYS STS, X_CMD_POS, X_CRNT_POS, X_POS_ERR,X_CMD_VEL, X_CRNT_VEL, X_VEL_ERR, Y_CMD_POS, Y_CRNT_POS, Y_POS_ERR, Y_CMD_VEL, Y_CRNT_VEL, Y_VEL_ERR, SAT_VEL_X, SAT_VEL_Y, SAT.NAME")

            RunDataFlag = True

        Catch e As IOException
            MsgBox("Can Not create file. Err: " + e.Message, MsgBoxStyle.DefaultButton1, "ERROR")
        End Try
    End Sub
    Public Sub LogStop()
        objFile.Close()
        ' tmrRun.Enabled = False
    End Sub
    Private Sub CloseSocket()
        If got_connected = True Then
            GoConnect = False
            LblTCP_Sts.Text = "NO CONNECTION"
            LblTCP_Sts.BackColor = Color.Red
            got_connected = False
            btnDisconnect.Enabled = False
            BTN_Connect.Enabled = True
            Thread.Sleep(1000)
            guiSocket.Close()
            guiSocket = New TcpClient
        End If
        cleanInfo()
    End Sub

    Private Sub btnDisconnect_Click(sender As Object, e As EventArgs) Handles btnDisconnect.Click
        CloseSocket()
    End Sub
    Private Sub writeCnfg()
        Try
            Using writer As New StreamWriter(cnfgPath)
                writer.WriteLine(tbLocLon.Text)
                writer.WriteLine(tbLocLat.Text)
                writer.WriteLine(tbLocAlt.Text)
                writer.WriteLine(tbSatLon.Text)
                writer.WriteLine(tbYaw.Text)
                writer.WriteLine(tbPitch.Text)
                writer.WriteLine(tbRoll.Text)
                writer.WriteLine(timeZoneId)
            End Using
        Catch ex As Exception
            '  MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub readCnfg()
        Try
            Dim lines() As String = File.ReadAllLines(cnfgPath)
            tbLonRtn.Text = lines(0)
            tbLatRtn.Text = lines(1)
            tbAltRtn.Text = lines(2)
            'TxtSatLon.Text = lines(3)
            tbYawRtn.Text = lines(4)
            tbPitchRtn.Text = lines(5)
            tbRollRtn.Text = lines(6)
            timeZoneId = lines(7)

            tbTimeZone.Text = timeZoneId
            LocLonDeg = Val(tbLonRtn.Text)
            LocLatDeg = Val(tbLatRtn.Text)
            LocAlt = Val(tbAltRtn.Text)
            If timeZoneId = "Pacific Standard Time" Then
                offsetHours = -8
            ElseIf timeZoneId = "Mountain Standard Time" Then
                offsetHours = -7
            ElseIf timeZoneId = "Central America Standard Time" Then
                offsetHours = -6
            ElseIf timeZoneId = "Eastern Standard Time" Then
                offsetHours = -5
            End If
            dbYaw = Val(tbYawRtn.Text)
            dbPitch = Val(tbPitchRtn.Text)
            dbRoll = Val(tbRollRtn.Text)
        Catch ex As Exception
            MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Public Function Calc_AzElRng(Lat As Double) As Double
        Dim vect_rx, vect_ry, vect_rz
        Dim top_s, top_e, top_z

        vect_rx = SatX - ObsX
        vect_ry = SatY - ObsY
        vect_rz = SatZ - ObsZ
        top_s = Math.Sin(Lat * deg2rad) * Math.Cos(ThetaObsPos) * vect_rx + Math.Sin(Lat * deg2rad) * Math.Sin(ThetaObsPos) * vect_ry - Math.Cos(Lat * deg2rad) * vect_rz
        top_e = -Math.Sin(ThetaObsPos) * vect_rx + Math.Cos(ThetaObsPos) * vect_ry
        top_z = Math.Cos(Lat * deg2rad) * Math.Cos(ThetaObsPos) * vect_rx + Math.Cos(Lat * deg2rad) * Math.Sin(ThetaObsPos) * vect_ry + Math.Sin(Lat * deg2rad) * vect_rz
        SatRng = Math.Sqrt(vect_rx * vect_rx + vect_ry * vect_ry + vect_rz * vect_rz)
        If top_s <> 0 Then SatAz = Math.Atan(-top_e / top_s) * dev180_pi
        If (SatRng <> 0) Then SatEl = Math.Asin(top_z / SatRng) * dev180_pi
        If (top_s > 0) Then SatAz = SatAz + 180
        If (top_s < 0) Then SatAz = SatAz + 360
        '  TxtSatAz.Text = Format(SatAz, "##0.00")
        '   TxtSatEl.Text = Format(SatEl, "##0.00")
        Return True
    End Function
    Private Sub btnSoftEnable_Click(sender As Object, e As EventArgs)
        ANT_SOFT_RESET()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        'ModClient.Disconnect()
        LblTCP_Sts.Text = "Disconnected"
        ' tmrRun.Enabled = False
        BTN_Connect.Enabled = True
        btnDisconnect.Enabled = False
        ModBusConnected = False
        Application.Exit()
    End Sub

    Private Sub btnMan_Click(sender As Object, e As EventArgs)
        If btnSend.Enabled = False Then btnSend.Enabled = True
        btnMan.Enabled = False
        btnTrack.Enabled = False
        antMode = MAN_POINT
    End Sub
    Private Sub modeSelect(ByVal mode As Integer)
        If mode = 1 Then
            cb_Stop.Checked = True
            cb_Stop.ForeColor = Color.FromArgb(178, 228, 37)
            dispMode = "STANDBY"
        Else
            cb_Stop.Checked = False
            cb_Stop.ForeColor = Color.White
        End If
        If mode = 2 Then
            cb_Manual.Checked = True
            cb_Manual.ForeColor = Color.FromArgb(178, 228, 37)
            dispMode = "MAN POINT"
        Else
            cb_Manual.Checked = False
            cb_Manual.ForeColor = Color.White
        End If
        If mode = 4 Then
            cb_Track.Checked = True
            cb_Track.ForeColor = Color.FromArgb(178, 228, 37)
            dispMode = "AUTOTRACK"
        Else
            cb_Track.Checked = False
            cb_Track.ForeColor = Color.White
        End If
        If mode = 16 Then
            cb_Stow.Checked = True
            cb_Stow.ForeColor = Color.FromArgb(178, 228, 37)
            dispMode = "STOW"
        Else
            cb_Stow.Checked = False
            cb_Stow.ForeColor = Color.White
        End If
        If activeMode = DEMO Then
            cb_Demo.Checked = True
            cb_Demo.ForeColor = Color.FromArgb(178, 228, 37)
        Else
            cb_Demo.Checked = False
            cb_Demo.ForeColor = Color.White
        End If
    End Sub
    Private Sub btnTrack_Click(sender As Object, e As EventArgs)
        antMode = TRACKING
        activeMode = TRACKING
        Autotrack = True

    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs)
        If btnSend.Enabled = True Then btnSend.Enabled = False
        If btnMan.Enabled = False Then btnMan.Enabled = True
        If btnTrack.Enabled = False Then btnTrack.Enabled = True
        ANT_STANDBY_CMD()
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        gbSats.Visible = True
    End Sub
    Private Sub btnDemo_Click(sender As Object, e As EventArgs)
        If demoModeRun = False Then
            demoModeRun = True
            DemoStep = 1
            activeMode = DEMO
        End If
    End Sub

    Private Sub btnComOpen_Click(sender As Object, e As EventArgs) Handles btnComOpen.Click
        Dim SerComm As New SerialPort
        If btnComOpen.Text = "OPEN" Then
            Try
                If SerComm.IsOpen = True Then
                    SerComm.Close()
                End If
                With SerComm
                    .ParityReplace = &H3B                    ' replace ";" when parity error occurs 
                    .PortName = comboPorts.Text
                    .BaudRate = "9600"
                    .Parity = Parity.None
                    .DataBits = "8" ' 8
                    .StopBits = StopBits.One 'CInt(cobStopBits.Text) 'IO.Ports.StopBits.One
                    .Handshake = Handshake.None
                    .RtsEnable = False
                    '.ReceivedBytesThreshold = 1             'threshold: one byte in buffer > event is fired 
                    '.NewLine = vbCr         ' CR must be the last char in frame. This terminates the SerialPort.readLine 
                    .ReadTimeout = 1000
                    ' AddHandler .DataReceived, AddressOf DoUpdate ' DataReceivedHandler
                End With
                GpsSerial = SerComm
                GpsSerial.Open()
                comOpen = GpsSerial.IsOpen

                If comOpen = True Then
                    tbCommStatus.Text = "PORT OPEN"
                    tbCommStatus.ForeColor = Color.Black
                    tbCommStatus.BackColor = Color.LightGreen
                Else
                    tbCommStatus.Text = "CLOSED"
                    tbCommStatus.BackColor = Color.LightYellow
                    tbCommStatus.ForeColor = Color.Black
                    comOpen = False
                End If
                btnComOpen.Text = "CLOSE"

            Catch ex As Exception
                comOpen = False
                '          MsgBox("Error Open: " & ex.Message)
            End Try
        Else
            comOpen = False
            'NAV_TIMER.Enabled = False
            tbCommStatus.Text = "OPEN"
            GpsSerial.DiscardInBuffer()
            GpsSerial.Close()
        End If

    End Sub

    Private Sub btnStow_Click(sender As Object, e As EventArgs)
        ANT_STOW_CMD()
    End Sub
    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        GoConnect = False
        got_connected = False

        If guiSocket IsNot Nothing Then
            Thread.Sleep(1000)
            guiSocket.Close()
        End If
        Application.Exit()
    End Sub

    Private Sub btnTrack_Click_1(sender As Object, e As EventArgs) Handles btnTrack.Click
        If Autotrack = False Then Autotrack = True
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False

        If runAcuTrack = False Then
            If got_connected = True Then sendTleData()
        Else
            sendAutorack = True
            runAcuTrack = True
        End If

    End Sub

    Private Sub GetVisible()
        If lstSatVisible.Visible = True And satDecayed = False Then
            GetVisibleSatellitesData()
            lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()
        End If
    End Sub

    Private Sub btnVisible_Click(sender As Object, e As EventArgs) Handles btnVisible.Click
        If satDecayed = False Then
            GetVisibleSatellitesData()
        Else
            MsgBox("Decayed satellites. Select new TLE file!")
        End If
        lstSatVisible.Visible = True
        lstSatLibrary.Visible = False
        lstSatPassPred.Visible = False
        lstSatCurrentUpcoming.Visible = False
        '  lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()
        lstSatLibrary.Visible = False
    End Sub

    Private Sub btnUpcomming_Click(sender As Object, e As EventArgs) Handles btnUpcomming.Click
        If satDecayed = False Then
            GetCurrentUpcomingSatelliteData()
            lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()
            lstSatCurrentUpcoming.Visible = True
            lstSatPassPred.Visible = False
            lstSatVisible.Visible = False
            lstSatLibrary.Visible = False
        Else
            MsgBox("3. Decayed satellites. Select new TLE file!")
        End If

    End Sub

    Private Sub btnPredict_Click(sender As Object, e As EventArgs) Handles btnPredict.Click
        CloseSocket()
        GetPassPredictionData()
        lblLastUpdate.Text = "Last Update: " & DateTime.Now.ToString()
        lstSatPassPred.Visible = True
        lstSatCurrentUpcoming.Visible = False
        lstSatVisible.Visible = False
        lstSatLibrary.Visible = False

    End Sub

    Private Sub btnLibrary_Click(sender As Object, e As EventArgs) Handles btnLibrary.Click
        lstSatLibrary.Visible = True
        lstSatVisible.Visible = False
        lstSatPassPred.Visible = False
        lstSatCurrentUpcoming.Visible = False

    End Sub

    Private Sub btnStop_Click_1(sender As Object, e As EventArgs) Handles btnStop.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False

        If runAcuTrack = True Then runAcuTrack = False
        startTracking = False
        runAutotrack = False
        runAcuTrack = False
        lblAutoTrack.Visible = False
        If Autotrack = True Then Autotrack = False
        sendAutorack = False
        lblAutoTrack.Visible = False
        activeMode = STANDBY
        ANT_STANDBY_CMD()
    End Sub

    Private Sub btnMan_Click_1(sender As Object, e As EventArgs) Handles btnMan.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False
        If gbXY_Offsets.Visible = True Then gbXY_Offsets.Visible = False
        gbPointCmd.Visible = True
        gbPointCmd.Location = New Point(posLeft, posTop)
        If gbGPS.Visible = True Then gbGPS.Visible = False
    End Sub

    Private Sub btnStow_Click_1(sender As Object, e As EventArgs) Handles btnStow.Click
        If Autotrack = True Then Autotrack = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If runAcuTrack = True Then runAcuTrack = False
        sendAutorack = False
        lblAutoTrack.Visible = False
        ANT_STOW_CMD()
    End Sub

    Private Sub btnLog_Click_1(sender As Object, e As EventArgs) Handles btnLog.Click
        'If Autotrack = True Then Autotrack = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        ' If demoModeRun = True Then demoModeRun = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        gbLog.Visible = True
        gbLog.Location = New Point(posLeft, posTop)
    End Sub

    Private Sub btnRunTest_Click_1(sender As Object, e As EventArgs) Handles btnRunTest.Click
        If Autotrack = True Then Autotrack = False
        gbDemo.Visible = True
        gbDemo.Location = New Point(posLeft, posTop)
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False
        demoModeRun = True
        If gbLog.Visible = True Then gbLog.Visible = False
        tbDemoStartTime.Text = ""
        tbDemoStopTime.Text = ""
        tbDemoRound.Text = "0"
        tbDemoStep.Text = "0"
    End Sub


    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        ANT_POINT_CMD(Val(tb_AzTrgt.Text), Val(tb_X_Vel.Text), Val(tb_ElTrgt.Text), Val(tb_Y_Vel.Text))

        ' X_Calc_Pos = Xangle(Az_Trgt + azOffset, El_Trgt + elOffset) + X_Offset
        ' Y_Calc_Pos = Yangle(Az_Trgt + azOffset, El_Trgt + elOffset) + Y_Offset

        X_Calc_Pos = Xangle(Az_Trgt, El_Trgt)
        Y_Calc_Pos = Yangle(Az_Trgt, El_Trgt)

        'Dim xyz = azel_to_xyz(Val(tb_AzTrgt.Text), Val(tb_ElTrgt.Text))
        ' X_Calc_Pos = xyz.Item1
        'Y_Calc_Pos = xyz.Item2
        tb_X_Trgt.Text = Format(X_Calc_Pos, "##0.00")
        tb_Y_Trgt.Text = Format(Y_Calc_Pos, "##0.00")
        tbX_Vel.Text = tb_X_Vel.Text
        tbY_Vel.Text = tb_Y_Vel.Text
        activeMode = 1

    End Sub

    Private Sub btnCloseMe_Click(sender As Object, e As EventArgs) Handles btnCloseMe.Click
        gbPointCmd.Visible = False

    End Sub

    Private Sub btnGPS_Click(sender As Object, e As EventArgs) Handles btnGPS.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False

        If gbLog.Visible = True Then gbLog.Visible = False
        gbGPS.Visible = True
        gbGPS.Location = New Point(posLeft, posTop)
        If gbLog.Visible = True Then gbLog.Visible = False
    End Sub

    Private Sub btnGpsClose_Click(sender As Object, e As EventArgs) Handles btnGpsClose.Click
        gbGPS.Visible = False
    End Sub
    Private Sub GeoPointCmd()
        Dim utcNow As DateTime = DateTime.UtcNow
        Dim jd As Double = (utcNow.ToOADate() + 2415018.5)
        ThetaG_JD(jd)

        If got_connected = True Then
            Calc_My_Position(Val(tbLonRtn.Text), Val(tbLatRtn.Text), Val(tbAltRtn.Text), ThetaGJD)
        Else
            Calc_My_Position(Val(tbLocLon.Text), Val(tbLocLat.Text), Val(tbAltRtn.Text), ThetaGJD)
        End If
        Calc_Sat_Position(Val(tbSatLon.Text), Val(tbSatLat.Text), 35786, ThetaGJD)
        Calc_AzElRng(Val(tbLocLat.Text))
        skew_angle_calc(tbSatLon.Text, tbLocLon.Text, tbLocLat.Text, dbYaw, dbPitch, dbRoll)
        Calc_AzEl_Offset(SatAz, SatEl, dbYaw, dbPitch, dbRoll)
        Dim xyz = azel_to_xyz(Az_Trgt + azOffset, El_Trgt + elOffset)
        X_Calc_Pos = xyz.Item1
        Y_Calc_Pos = xyz.Item2
        ANT_POINT_CMD(Az_Trgt, 5.0, El_Trgt, 5.0)
        activeMode = 1
    End Sub
    Private Sub btnGpsSend_Click(sender As Object, e As EventArgs) Handles btnGpsSend.Click
        LocLonDeg = Val(tbLocLon.Text)
        LocLatDeg = Val(tbLocLat.Text)
        LocAltMet = Val(tbLocAlt.Text)
        ' Get the local time zone
        Dim localZone As TimeZoneInfo = TimeZoneInfo.Local
        ' Get the offset in hours
        Dim offset As TimeSpan = localZone.BaseUtcOffset
        offsetHours = offset.TotalHours
        ANT_GPS_CMD(LocLonDeg, LocLatDeg, LocAltMet, offsetHours)

    End Sub

    Private Sub btnGeoPoint_Click(sender As Object, e As EventArgs) Handles btnGeoPoint.Click
        GeoPointCmd()
    End Sub
    Private Sub sendTleData()
        Dim serverStream As NetworkStream = guiSocket.GetStream()
        ' Build payload text
        Dim payload As String() = {
        newSatName,
        newSatTleLine1,
        newSatTleLine2,
        vbCr
    }
        Dim dataToSend As String = String.Join(",", payload)
        Dim payloadBytes() As Byte = Encoding.UTF8.GetBytes(dataToSend)
        ' Build final message: [A6][payload...]
        Dim finalBytes(payloadBytes.Length) As Byte
        finalBytes(0) = &HA6
        Array.Copy(payloadBytes, 0, finalBytes, 1, payloadBytes.Length)
        CmdID_Sent = &HA6
        ' Send
        serverStream.Write(finalBytes, 0, finalBytes.Length)
    End Sub


    Private Sub btnOpenFile_Click(sender As Object, e As EventArgs) Handles btnOpenFile.Click
        Dim openFileDialog1 As New OpenFileDialog
        satDecayed = False
        btnLibrary.Enabled = False
        btnVisible.Enabled = False
        btnUpcomming.Enabled = False
        btnPredict.Enabled = False
        CloseSocket()
        BTN_Connect.Enabled = False
        lblSatCnt.Text = "Satellite Count:"
        openFileDialog1.RestoreDirectory = True
        lblSatCnt.Text = "DATA LOGGING"

        If openFileDialog1.ShowDialog = DialogResult.OK Then
            tbFileName.Text = openFileDialog1.FileName
            tleDataPath = tbFileName.Text
            fileOpened = True
        End If
        If fileOpened = True Then
            LoadProject()
            satFileOpened = True
            GoConnect = True
            BTN_Connect.Enabled = True
        End If
        openFileDialog1.Dispose()
    End Sub
    Private Sub btnDemoRun_Click(sender As Object, e As EventArgs) Handles btnDemoRun.Click
        demoModeRun = True
        xDemoVelocity = Val(tb_X_Demo_Vel.Text)
        yDemoVelocity = Val(tb_Y_Demo_Vel.Text)
        demoModeRun = True
        demoRound = 0
        DemoStep = 1
        activeMode = DEMO
        tbDemoStartTime.Text = Now.ToString(“HH:mm:ss”)
        tbDemoStopTime.Text = ""
    End Sub

    Private Sub btnDemoExit_Click(sender As Object, e As EventArgs) Handles btnDemoExit.Click
        gbDemo.Visible = False
    End Sub
    Private Sub btnDemoStop_Click(sender As Object, e As EventArgs) Handles btnDemoStop.Click
        demoModeRun = False
        xDemoVelocity = Val(tb_X_Demo_Vel.Text)
        yDemoVelocity = Val(tb_Y_Demo_Vel.Text)
        demoModeRun = True
        DemoStep = 0
        activeMode = STANDBY
        tbDemoStopTime.Text = Now.ToString(“HH:mm:ss”)
        ANT_STANDBY_CMD()
    End Sub

    Private Sub btnCloseLog_Click(sender As Object, e As EventArgs) Handles btnCloseLog.Click
        gbLog.Visible = False
        '  If gbTest.Visible = True Then gbTest.Visible = False
    End Sub

    Private Sub btnStartLog_Click(sender As Object, e As EventArgs) Handles btnStartLog.Click
        If btnStartLog.Text = "START LOG" Then
            LogStart(runTest)
            btnStartLog.Text = "STOP LOG"
            btnLog.Text = "LOGGING"
        Else
            btnStartLog.Text = "START LOG"
            btnLog.Text = "LOG DATA"
            RunDataFlag = False
            LogStop()
        End If
    End Sub

    Private Sub btnSetIru_Click(sender As Object, e As EventArgs) Handles btnSetIru.Click
        dbYaw = Val(tbYaw.Text)
        dbPitch = Val(tbPitch.Text)
        dbRoll = Val(tbRoll.Text)

        ANT_IRU_CMD(dbYaw, dbPitch, dbRoll)

        ' SET_TIME_CMD()
    End Sub

    Private Sub btnInvRqst_Click(sender As Object, e As EventArgs)
        ANT_APP_CMD()
    End Sub

    Private Sub btnSmlc_Click(sender As Object, e As EventArgs) Handles btnSmlc.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False
        gbXY_Offsets.Visible = False
        gbPointCmd.Visible = False
        gbSMLC.Location = New Point(posLeft, posTop)
        gbSMLC.Visible = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        gbSMLC.Visible = False
    End Sub

    Private Sub btnAcu2SmlcCntrl_Click(sender As Object, e As EventArgs) Handles btnAcu2SmlcCntrl.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False

        If runAcuTrack = True Then runAcuTrack = False
        sendAutorack = False
        lblAutoTrack.Visible = False
        activeMode = STANDBY
        ANT_STANDBY_CMD()

        Cmd_Msg_Data(0) = &HAA
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Private Sub btnSmlcSoftReset_Click(sender As Object, e As EventArgs) Handles btnSmlcSoftReset.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False

        If runAcuTrack = True Then runAcuTrack = False
        sendAutorack = False
        lblAutoTrack.Visible = False
        activeMode = STANDBY
        ANT_STANDBY_CMD()
        Cmd_Msg_Data(0) = &HAB
        Cmd_Msg_Data(1) = 4
        Cmd_Msg_Data(2) = 0
        Cmd_Msg_Data(3) = 0
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Private Sub btnErrorClose_Click(sender As Object, e As EventArgs) Handles btnErrorClose.Click
        lbAntMsg.Items.Clear()
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ' Dim password As String = InputBox("Enter the password:", "Password Required")
        ' If password = "2323" Then
        ' MessageBox.Show("Access Granted!")
        gbInventory.Visible = True
        '     gbSMLC.Visible = False
        ' Else
        ' MessageBox.Show("Access Denied!")
        ' End If
    End Sub

    Private Sub btnExitInv_Click(sender As Object, e As EventArgs) Handles btnExitInv.Click
        gbInventory.Visible = False
        gbSMLC.Visible = False

    End Sub

    Private Sub btnReadInv_Click(sender As Object, e As EventArgs) Handles btnReadInv.Click
        ANT_INVENTORY_RQST()
        sendInv = True
    End Sub

    Private Sub btnWriteInv_Click(sender As Object, e As EventArgs) Handles btnWriteInv.Click
        Dim password = InputBox("Enter the password:", "Password Required")
        If password = invPass Then
            ANT_INVENTORY_CMD(tbDay.Text, tbMonth.Text, tbYear.Text, tbVer.Text, tbSN.Text)
        Else
            MessageBox.Show("Access Denied!")
        End If

    End Sub
    Private Sub SMLC_POINT_CMD(xCmd As Double, xVel As Double, yCmd As Double, yVel As Double)
        Cmd_Msg_Data(0) = &HAE
        Cmd_Msg_Data(1) = &HA

        num = xCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = xVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = yCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = yVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)

        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Private Sub btnCCW_Click(sender As Object, e As EventArgs) Handles btnCCW.Click
        tbAzOff.Text = Format(Val(tbAzOff.Text) - Val(tbAzStep.Text), "#0.00")
        sendOffsetsCmd()
    End Sub

    Private Sub btnUP_Click(sender As Object, e As EventArgs) Handles btnUP.Click
        tbElOff.Text = Format(Val(tbElOff.Text) + Val(tbElStep.Text), "#0.00")
        sendOffsetsCmd()
    End Sub

    Private Sub btnDN_Click(sender As Object, e As EventArgs) Handles btnDN.Click
        tbElOff.Text = Format(Val(tbElOff.Text) - Val(tbElStep.Text), "#0.00")
        sendOffsetsCmd()
    End Sub

    Private Sub btnStep_Click(sender As Object, e As EventArgs) Handles btnStep.Click

        gbAZEL_Offsets_Set.Visible = True
        gbSMLC.Visible = False
    End Sub

    Private Sub btnCloseStep_Click(sender As Object, e As EventArgs) Handles btnCloseStep.Click
        gbAZEL_Offsets_Set.Visible = False
    End Sub

    Private Sub UIUpdateTimer1Minute_Tick(sender As Object, e As EventArgs) Handles UIUpdateTimer1Minute.Tick
        uiUpdates += 1
        If uiUpdates >= 20 And runAutotrack = False Then
            GetVisible()
            uiUpdates = 0
        End If
    End Sub

    Private Sub btnSend_XY_Click(sender As Object, e As EventArgs) Handles btnSend_XY.Click
        SMLC_POINT_CMD(Val(tb_X_Trgt.Text), Val(tb_X_Vel.Text), Val(tb_Y_Trgt.Text), Val(tb_Y_Vel.Text))
    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs)
        tbAzOff.Text = azOffset.ToString
        tbElOff.Text = elOffset.ToString

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Cmd_Msg_Data(0) = &HAF
        Cmd_Msg_Data(1) = 6
        num = Val(tbAzOff.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = Val(tbElOff.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Private Sub sendOffsetsCmd()
        Cmd_Msg_Data(0) = &HAF
        Cmd_Msg_Data(1) = 6
        num = Val(tbAzOff.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)
        num = Val(tbElOff.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Private Sub sendXY_OffsetsCmd()
        Cmd_Msg_Data(0) = &HB3
        Cmd_Msg_Data(1) = 6
        num = Val(tbX_Offset.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)
        num = Val(tbY_Offset.Text * 100)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub
    Private Sub sendUdateRateCmd()
        Cmd_Msg_Data(0) = &HB4
        Cmd_Msg_Data(1) = 4
        num = Val(tbRateNew.Text)
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Private Sub btnSunTrack_Click(sender As Object, e As EventArgs) Handles btnSunTrack.Click
        If Autotrack = True Then Autotrack = False
        If demoModeRun = True Then demoModeRun = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        If gbLog.Visible = True Then gbLog.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False

        updateSatellite = False
        btnStartTrackingSat.Enabled = True
        btnAutoTrck.Enabled = True
        startTracking = False
        runAutotrack = False
        runAcuTrack = False
        lblAutoTrack.Visible = False
        If Autotrack = True Then Autotrack = False

        satName = "SUN_TRACK"
        ANT_SUNTRACK_CMD()
    End Sub

    Private Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        If gbPointCmd.Visible = True Then gbPointCmd.Visible = False
        If gbGPS.Visible = True Then gbGPS.Visible = False
        ' If demoModeRun = True Then demoModeRun = False
        If gbAZEL_Offsets_Set.Visible = True Then gbAZEL_Offsets_Set.Visible = False
        If gbSMLC.Visible = True Then gbSMLC.Visible = False
        If gbDemo.Visible = True Then gbDemo.Visible = False
        If activeMode = STANDBY Then
            gbTest.Visible = True
            If runAcuTrack = True Then runAcuTrack = False
            sendAutorack = False
            lblAutoTrack.Visible = False
        Else
            MsgBox("The system must be in STANDBY mode!", MsgBoxStyle.Information, "STOP")

        End If
    End Sub
    Private Sub btnCW_Click_1(sender As Object, e As EventArgs) Handles btnCW.Click
        tbAzOff.Text = Format(Val(tbAzOff.Text) + Val(tbAzStep.Text), "#0.000")
        sendOffsetsCmd()
    End Sub

    Private Sub btnAzOff2Zero_Click(sender As Object, e As EventArgs) Handles btnAzOff2Zero.Click
        tbAzOff.Text = 0.0
        sendOffsetsCmd()
    End Sub

    Private Sub btnElOff2Zero_Click(sender As Object, e As EventArgs) Handles btnElOff2Zero.Click
        tbElOff.Text = 0.0
        sendOffsetsCmd()
    End Sub

    Private Sub btnBB_Close_Click(sender As Object, e As EventArgs) Handles btnBB_Close.Click
        gbBBordner.Visible = False
    End Sub

    Private Sub btnBB_Send_Click(sender As Object, e As EventArgs) Handles btnBB_Send.Click
        BB_SaveFlag = 0
        ANT_TUNE_CMD(Val(tbAzA.Text), Val(tbAzB.Text), Val(tbAzB2.Text), Val(tbElA.Text), Val(tbElB.Text), Val(tbElB2.Text))
    End Sub
    Public Sub ANT_TUNE_CMD(AzA As Double, AzB As Double, AzB2 As Double, ElA As Double, ElB As Double, ElB2 As Double)

        Cmd_Msg_Data(0) = &HB1
        Cmd_Msg_Data(1) = &HF

        num = AzA * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(2) = byteArray(1)
        Cmd_Msg_Data(3) = byteArray(0)

        num = AzB * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(4) = byteArray(1)
        Cmd_Msg_Data(5) = byteArray(0)

        num = AzB2 * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(6) = byteArray(1)
        Cmd_Msg_Data(7) = byteArray(0)

        num = ElA * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(8) = byteArray(1)
        Cmd_Msg_Data(9) = byteArray(0)

        num = ElB * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(10) = byteArray(1)
        Cmd_Msg_Data(11) = byteArray(0)

        num = ElB2 * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(12) = byteArray(1)
        Cmd_Msg_Data(13) = byteArray(0)

        Cmd_Msg_Data(14) = BB_SaveFlag
        BB_SaveFlag = 0

        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Private Sub btnBBordnerOpen_Click(sender As Object, e As EventArgs) Handles btnBBordnerOpen.Click
        Dim password = InputBox("Enter the password:", "Tracking tuning can be done only by qualified ESA-Y engineer. Password Required")

        If password = invPass Then
            gbBBordner.Visible = True
        Else
            MessageBox.Show("Access Denied!")
        End If


    End Sub

    Private Sub btnBbRqst_Click(sender As Object, e As EventArgs) Handles btnBbRqst.Click
        ANT_BB_RQST_CMD()
    End Sub

    Private Sub btnBbSave_Click(sender As Object, e As EventArgs) Handles btnBbSave.Click
        BB_SaveFlag = 1
        ANT_TUNE_CMD(Val(tbAzA.Text), Val(tbAzB.Text), Val(tbAzB2.Text), Val(tbElA.Text), Val(tbElB.Text), Val(tbElB2.Text))
    End Sub

    Private Sub btnXY_Offsets_Exit_Click(sender As Object, e As EventArgs) Handles btnXY_Offsets_Exit.Click
        gbXY_Offsets.Visible = False
    End Sub

    Private Sub btnX_Neg_Click(sender As Object, e As EventArgs) Handles btnX_Neg.Click
        tbX_Offset.Text = Format(Val(tbX_Offset.Text) - Val(tbX_Step.Text), "#0.00")
        sendXY_OffsetsCmd()
    End Sub

    Private Sub btnX_Pos_Click(sender As Object, e As EventArgs) Handles btnX_Pos.Click
        tbX_Offset.Text = Format(Val(tbX_Offset.Text) + Val(tbX_Step.Text), "#0.00")
        sendXY_OffsetsCmd()
    End Sub

    Private Sub btnY_Neg_Click(sender As Object, e As EventArgs) Handles btnY_Neg.Click
        tbY_Offset.Text = Format(Val(tbY_Offset.Text) - Val(tbY_Step.Text), "#0.00")
        sendXY_OffsetsCmd()
    End Sub

    Private Sub btnY_Pos_Click(sender As Object, e As EventArgs) Handles btnY_Pos.Click
        tbY_Offset.Text = Format(Val(tbY_Offset.Text) + Val(tbY_Step.Text), "#0.00")
        sendXY_OffsetsCmd()
    End Sub

    Private Sub btnXY_Offsets_Click(sender As Object, e As EventArgs) Handles btnXY_Offsets.Click
        gbXY_Offsets.Visible = True
    End Sub

    Private Sub btnSendRate_Click(sender As Object, e As EventArgs) Handles btnSendRate.Click
        sendUdateRateCmd()
    End Sub

    Private Sub btnCloseRate_Click(sender As Object, e As EventArgs) Handles btnCloseRate.Click
        gbRate.Visible = False

    End Sub

    Private Sub LblTCP_Sts_Click(sender As Object, e As EventArgs) Handles LblTCP_Sts.Click
        gbRate.Visible = True
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles tbMon.TextChanged

    End Sub

    Private Sub btnTestClose_Click(sender As Object, e As EventArgs) Handles btnTestClose.Click
        gbTest.Visible = False
    End Sub

    Private Function getMode(mode As String) As Integer
        Dim testMode As Integer = 0
        Select Case mode
            Case "STANDBY"
                testMode = 1
            Case "POINT"
                testMode = 2
            Case "TRACKING"
                testMode = 4
            Case "STOW"
                testMode = &H20
            Case "INVALID 0x00"
                testMode = 0
            Case "INVALID 0x07"
                testMode = &H7
        End Select
        Return testMode
    End Function

    Private Sub SMLC_TEST_CMD(xCmd As Double, xVel As Double, yCmd As Double, yVel As Double, azCmd As Double, elCmd As Double, xAccel As Double, yAccel As Double _
                                                    , mon As Integer, day As Integer, year As UInt16, hr As Integer, min As Integer, sec As Integer, mSec As Integer)

        Dim mode As String = cbMode.SelectedItem
        Dim testMode As Integer = getMode(mode)

        Cmd_Msg_Data(0) = &HB5
        Cmd_Msg_Data(1) = 28
        Cmd_Msg_Data(2) = testMode

        num = xCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(3) = byteArray(1)
        Cmd_Msg_Data(4) = byteArray(0)

        num = xVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(5) = byteArray(1)
        Cmd_Msg_Data(6) = byteArray(0)

        num = yCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(7) = byteArray(1)
        Cmd_Msg_Data(8) = byteArray(0)

        num = yVel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(9) = byteArray(1)
        Cmd_Msg_Data(10) = byteArray(0)

        num = azCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(11) = byteArray(1)
        Cmd_Msg_Data(12) = byteArray(0)

        num = elCmd * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(13) = byteArray(1)
        Cmd_Msg_Data(14) = byteArray(0)

        num = xAccel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(15) = byteArray(1)
        Cmd_Msg_Data(16) = byteArray(0)

        num = yAccel * 100
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(17) = byteArray(1)
        Cmd_Msg_Data(18) = byteArray(0)

        Cmd_Msg_Data(19) = mon
        Cmd_Msg_Data(20) = day

        num = year
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(21) = byteArray(1)
        Cmd_Msg_Data(22) = byteArray(0)

        Cmd_Msg_Data(23) = hr
        Cmd_Msg_Data(24) = min
        Cmd_Msg_Data(25) = sec

        num = mSec
        byteArray = BitConverter.GetBytes(num)
        Cmd_Msg_Data(26) = byteArray(1)
        Cmd_Msg_Data(27) = byteArray(0)
        CmdID_Sent = Cmd_Msg_Data(0)
    End Sub

    Private Sub btnTestSend_Click(sender As Object, e As EventArgs) Handles btnTestSend.Click
        SMLC_TEST_CMD(Val(tbXP.Text), Val(tbXV.Text), Val(tbYP.Text), Val(tbYV.Text), Val(tbAzP.Text), Val(tbElP.Text), Val(tbXA.Text), Val(tbYA.Text) _
                                                    , Val(tbMon.Text), Val(tbD.Text), Val(tbY.Text), Val(tbH.Text), Val(tbM.Text), Val(tbS.Text), Val(tbMS.Text))
    End Sub

    Private Sub btnAutoTrck_Click(sender As Object, e As EventArgs) Handles btnAutoTrck.Click
        If fileOpened = True Then
            If runSingleTrack = True Then
                getNewSat = True
                '  switchSat = True
                runSingleTrack = False
            End If
            runAutotrack = True
            '  startTracking = True
            updateSatellite = True
            restartAuto = True
            btnAutoTrck.Enabled = False
            btnStartTrackingSat.Enabled = False
            btnStopTrackingSat.Enabled = True
            btnAutoTrck.Enabled = False
            lblAutoTrack.Visible = True
            ' startAutoTrackCntr = 
        Else
            MsgBox("No TLE file opened!", MsgBoxStyle.Exclamation, "TLE ERROR")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ChartForm.Visible = True
    End Sub

    Private Sub btnWatchDog_Click(sender As Object, e As EventArgs) Handles btnWatchDog.Click
        If btnWatchDog.Text = "Kill Watchdog" Then
            btnWatchDog.Text = "Watchdog"
            ANT_WATCHDOG_CMD()
        Else
            btnWatchDog.Text = "Kill Watchdog"
            ANT_WATCHDOG_CMD()
        End If
    End Sub
End Class

