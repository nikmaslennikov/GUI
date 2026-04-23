Imports System.Threading
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Newtonsoft.Json.Linq
Public Class VelocityForm
    Private X_series1 As New Series()
    Private X_series2 As New Series()
    Private X_series3 As New Series()
    Private Y_series1 As New Series()
    Private Y_series2 As New Series()
    Private Y_series3 As New Series()
    Dim chartAreaX As New ChartArea()
    Dim chartAreaY As New ChartArea()
    Private y As Double

    Private Sub myForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        xVelocityChart()
        yVelocityChart()
    End Sub

    Private Sub xVelocityChart()
        ChartX.Series.Clear()
        ChartX.ChartAreas.Clear()
        ChartX.ChartAreas.Add(chartAreaX)
        chartAreaX.Name = "X AXIS VELOCITY"
        chartAreaX.AxisX.Title = "Time"
        chartAreaX.AxisY.Title = "Velocity"

        X_series1.Name = "Command Velocity"
        X_series1.ChartType = SeriesChartType.Line
        X_series1.Color = Color.Blue
        X_series1.BorderWidth = 2 ' Set line thickness

        X_series2.Name = "Actual Velocity"
        X_series2.ChartType = SeriesChartType.Line
        X_series2.Color = Color.Green
        X_series2.BorderWidth = 2
        ChartX.Series.Add(X_series2)

        X_series3.Name = "Satellite Velocity"
        X_series3.ChartType = SeriesChartType.Line
        X_series3.Color = Color.Red
        X_series3.BorderWidth = 2 ' Set line thickness
        ChartX.Series.Add(X_series3)

        ChartX.Titles.Clear()
        ChartX.Titles.Add("X AXIS VELOCITIES")
        ChartX.Titles(0).Font = New Font("Arial", 10, FontStyle.Bold)

        chartAreaX.AxisY.Minimum = xAxisMin ' Set minimum Y-axis value
        chartAreaX.AxisY.Maximum = xAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels

        ChartX.Legends(0).Docking = Docking.Bottom
        ChartX.Legends(0).BorderWidth = 2
        ChartX.Legends(0).Font = New Font("Arial", 9)
    End Sub
    Private Sub yVelocityChart()
        ChartY.Series.Clear()
        ChartY.ChartAreas.Clear()
        ChartY.ChartAreas.Add(chartAreaX)
        chartAreaY.Name = "Y AXIS VELOCITY"
        chartAreaY.AxisX.Title = "Time"
        chartAreaY.AxisY.Title = "Velocity"

        Y_series1.Name = "Command Velocity"
        Y_series1.ChartType = SeriesChartType.Line
        Y_series1.Color = Color.Blue
        Y_series1.BorderWidth = 2 ' Set line thickness

        Y_series2.Name = "Actual Velocity"
        Y_series2.ChartType = SeriesChartType.Line
        Y_series2.Color = Color.Green
        Y_series2.BorderWidth = 2
        ChartY.Series.Add(Y_series2)

        Y_series3.Name = "Satellite Velocity"
        Y_series3.ChartType = SeriesChartType.Line
        Y_series3.Color = Color.Red
        Y_series3.BorderWidth = 2 ' Set line thickness
        ChartY.Series.Add(Y_series3)

        ChartY.Titles.Clear()
        ChartY.Titles.Add("Y AXIS VELOCITIES")
        ChartY.Titles(0).Font = New Font("Arial", 10, FontStyle.Bold)

        chartAreaY.AxisY.Minimum = yAxisMin ' Set minimum Y-axis value
        chartAreaY.AxisY.Maximum = yAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels

        ChartY.Legends(0).Docking = Docking.Bottom
        ChartY.Legends(0).BorderWidth = 2
        ChartY.Legends(0).Font = New Font("Arial", 9)
    End Sub
    Private Sub btnZoomIn_Click(sender As Object, e As EventArgs) Handles btnZoomIn.Click
        If xAxisMin <= -9.0 And xAxisMax >= 9.0 Then
            xAxisMin = xAxisMin + 0.5
            xAxisMax = xAxisMax - 0.5
        End If
        chartAreaX.AxisY.Minimum = xAxisMin ' Set minimum Y-axis value
        chartAreaX.AxisY.Maximum = xAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels
    End Sub
    Private Sub btnZoomOut_Click(sender As Object, e As EventArgs) Handles btnZoomOut.Click
        If xAxisMin >= -9.0 And xAxisMax <= 9.0 Then
            xAxisMin = xAxisMin - 0.5
            xAxisMax = xAxisMax + 0.5
        End If
        chartAreaX.AxisY.Minimum = xAxisMin ' Set minimum Y-axis value
        chartAreaX.AxisY.Maximum = xAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels
    End Sub

    Private Sub runX_chart()
        Dim currentTime = DateAndTime.Now
        Dim z As Double = y - 0.5
        '   If timeCntr < 30 Then 'maxULong Then
        '  timeCntr += 1
        '  Else
        '  timeCntr = 0
        '  X_series1.Points.Clear()
        '  X_series2.Points.Clear()
        '  X_series3.Points.Clear()
        '  End If


        X_series1.Points.AddXY(timeCntr, y) 'ACU_Y_Calc_Vel
        X_series2.Points.AddXY(timeCntr, y + 0.5) ' rYVelocityActual
        X_series3.Points.AddXY(timeCntr, z) ' ACU_SatY_Vel


        '  X_series1.Points.AddXY(timeCntr, ACU_X_Calc_Vel)
        ' X_series2.Points.AddXY(timeCntr, rXVelocityActual)
        ' X_series3.Points.AddXY(timeCntr, ACU_SatX_Vel)
        timeCntr += 1

        ' Optional: Keep only the latest 20 points
        If X_series1.Points.Count > 20 Then
            '  X_series1.Points.RemoveAt(0)
            X_series2.Points.RemoveAt(0)
            X_series3.Points.RemoveAt(0)
            chartAreaX.AxisX.Minimum = timeCntr - 20
            chartAreaX.AxisX.Maximum = timeCntr
        End If



        If goUP = True Then
            If y <= 2 Then
                y = y + 0.1
            Else
                goUP = False
                goDN = True
            End If
        End If
        If goDN = True Then
            If y >= -2 Then
                y = y - 0.1
            Else
                goUP = True
                goDN = False
            End If
        End If
    End Sub
    Private Sub runY_chart()
        Dim currentTime = DateAndTime.Now
        Dim z As Double = y - 0.5
        If timeCntr < 30 Then 'maxULong Then
            timeCntr += 1
        Else
            timeCntr = 0
            Y_series1.Points.Clear()
            Y_series2.Points.Clear()
            Y_series3.Points.Clear()
        End If
        Y_series1.Points.AddXY(currentTime, y) 'ACU_Y_Calc_Vel
        Y_series2.Points.AddXY(currentTime, y + 0.5) ' rYVelocityActual
        Y_series3.Points.AddXY(currentTime, z) ' ACU_SatY_Vel
        If goUP = True Then
            If y <= 2 Then
                y = y + 0.1
            Else
                goUP = False
                goDN = True
            End If
        End If
        If goDN = True Then
            If y >= -2 Then
                y = y - 0.1
            Else
                goUP = True
                goDN = False
            End If
        End If
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Visible = False
        tmrXY.Enabled = False
        xVelocityChart()
        yVelocityChart()
    End Sub
    Private Sub tmrX_Tick(sender As Object, e As EventArgs) Handles tmrXY.Tick
        runX_chart()
        '  runY_chart()
    End Sub

    Public Sub AddDataPoint(ByVal cntr As ULong, value As Double)
        Dim now As DateTime = DateTime.Now
        '   Dim points = ChartX.Series("Command Velocity").Points
        '  If points.Count > 20 Then 'Where maxPoints is the maximum number of points you can allow on your chart
        ' points.RemoveAt(0) 'Will work if points is an Enumerable
        ' End If
        '    Dim points1 = ChartX.Series("Command Velocity").Points
        ' If points1.Count > 20 Then 'Where maxPoints is the maximum number of points you can allow on your chart
        'points1.RemoveAt(0) 'Will work if points is an Enumerable
        ' End If
        '   X_series2.Points.AddXY(now, y)
        X_series3.Points.AddXY(now, y + 1)
        '  X_series2.Points.AddXY(cntr, value)

        '  Dim position As Double = now.AddSeconds(-viewWindowSize).ToOADate() ' Math.Abs(value * 10) '
        ' With ChartX.ChartAreas(0).AxisX
        ' .ScaleView.Size = viewWindowSize
        ' .ScaleView.Position = position
        ' .ScrollBar.Enabled = False
        ' End With
    End Sub

    Private Sub btnZoomIn_Y_Click(sender As Object, e As EventArgs) Handles btnZoomIn_Y.Click
        If xAxisMin <= -9.0 And xAxisMax >= 9.0 Then
            xAxisMin = xAxisMin + 0.5
            xAxisMax = xAxisMax - 0.5
        End If
        chartAreaX.AxisY.Minimum = xAxisMin ' Set minimum Y-axis value
        chartAreaX.AxisY.Maximum = xAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels
    End Sub

    Private Sub btnZoomOut_Y_Click(sender As Object, e As EventArgs) Handles btnZoomOut_Y.Click
        If xAxisMin >= -9.0 And xAxisMax <= 9.0 Then
            xAxisMin = xAxisMin - 0.5
            xAxisMax = xAxisMax + 0.5
        End If
        chartAreaX.AxisY.Minimum = xAxisMin ' Set minimum Y-axis value
        chartAreaX.AxisY.Maximum = xAxisMax ' Set maximum Y-axis value
        chartAreaX.AxisY.Interval = 0.5 ' Set interval between labels
    End Sub
End Class
