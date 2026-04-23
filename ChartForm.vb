Imports System.Windows.Forms.DataVisualization.Charting
Public Class ChartForm

    Private dataCount1 As Double = 0.0
    Private dataCount2 As Double = 0.0
    Private timeIndex As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupXChart()
        SetupYChart()
    End Sub

    Private Sub SetupYChart()
        ChartYVel.Series.Clear()
        ChartYVel.ChartAreas.Clear()
        ChartYPos.Series.Clear()
        ChartYPos.ChartAreas.Clear()
        Dim areaYVel As New ChartArea("MainArea")
        Dim areaYPos As New ChartArea("MainArea")
        ' Axis titles
        areaYVel.AxisX.Title = "Time (s)"
        areaYVel.AxisY.Title = "Y Velocity (deg/s)"
        ' ESA‑Y style grid
        areaYVel.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaYVel.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaYVel.BackColor = Color.FromArgb(30, 30, 30)
        ' Axis colors
        areaYVel.AxisX.LabelStyle.ForeColor = Color.White
        areaYVel.AxisY.LabelStyle.ForeColor = Color.White
        areaYVel.AxisX.TitleForeColor = Color.White
        areaYVel.AxisY.TitleForeColor = Color.White
        ChartYVel.BackColor = Color.FromArgb(20, 20, 20)
        ChartYVel.ChartAreas.Add(areaYVel)
        ' Commanded velocity line
        Dim yvCmd As New Series("Y Velocity Cmd")
        yvCmd.ChartType = SeriesChartType.Line
        yvCmd.Color = Color.DeepSkyBlue
        yvCmd.BorderWidth = 2
        ' Actual velocity line
        Dim yvAct As New Series("Y Velocity Actual")
        yvAct.ChartType = SeriesChartType.Line
        yvAct.Color = Color.OrangeRed
        yvAct.BorderWidth = 2
        ChartYVel.Series.Add(yvCmd)
        ChartYVel.Series.Add(yvAct)

        '=================== Y Position ==================
        ' Axis titles
        areaYPos.AxisX.Title = "Time (s)"
        areaYPos.AxisY.Title = "Y Position (deg)"
        ' ESA‑Y style grid
        areaYPos.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaYPos.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaYPos.BackColor = Color.FromArgb(30, 30, 30)
        ' Axis colors
        areaYPos.AxisX.LabelStyle.ForeColor = Color.White
        areaYPos.AxisY.LabelStyle.ForeColor = Color.White
        areaYPos.AxisX.TitleForeColor = Color.White
        areaYPos.AxisY.TitleForeColor = Color.White
        ChartYPos.BackColor = Color.FromArgb(20, 20, 20)
        ChartYPos.ChartAreas.Add(areaYVel)
        ' Commanded velocity line
        Dim ypCmd As New Series("Y Position Cmd")
        ypCmd.ChartType = SeriesChartType.Line
        ypCmd.Color = Color.DeepSkyBlue
        ypCmd.BorderWidth = 2
        ' Actual velocity line
        Dim ypAct As New Series("Y Position Actual")
        ypAct.ChartType = SeriesChartType.Line
        ypAct.Color = Color.OrangeRed
        ypAct.BorderWidth = 2
        ChartYPos.Series.Add(ypCmd)
        ChartYPos.Series.Add(ypAct)

    End Sub

    Private Sub SetupXChart()
        ChartXVel.Series.Clear()
        ChartXVel.ChartAreas.Clear()
        ChartXPos.Series.Clear()
        ChartXPos.ChartAreas.Clear()
        Dim areaXVel As New ChartArea("MainArea")
        Dim areaXPos As New ChartArea("MainArea")
        ' Axis titles
        areaXVel.AxisX.Title = "Time (s)"
        areaXVel.AxisY.Title = "X Velocity (deg/s)"
        ' ESA‑Y style grid
        areaXVel.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaXVel.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaXVel.BackColor = Color.FromArgb(30, 30, 30)
        ' Axis colors
        areaXVel.AxisX.LabelStyle.ForeColor = Color.White
        areaXVel.AxisY.LabelStyle.ForeColor = Color.White
        areaXVel.AxisX.TitleForeColor = Color.White
        areaXVel.AxisY.TitleForeColor = Color.White
        ChartXVel.BackColor = Color.FromArgb(20, 20, 20)
        ChartXVel.ChartAreas.Add(areaXVel)
        ' Commanded velocity line
        Dim xvCmd As New Series("X Velocity Cmd")
        xvCmd.ChartType = SeriesChartType.Line
        xvCmd.Color = Color.DeepSkyBlue
        xvCmd.BorderWidth = 2
        ' Actual velocity line
        Dim xvAct As New Series("X Velocity Actual")
        xvAct.ChartType = SeriesChartType.Line
        xvAct.Color = Color.OrangeRed
        xvAct.BorderWidth = 2
        ChartXVel.Series.Add(xvCmd)
        ChartXVel.Series.Add(xvAct)

        '===================X Position ==================
        ' Axis titles
        areaXPos.AxisX.Title = "Time (s)"
        areaXPos.AxisY.Title = "NIK Position (deg)"
        ' ESA‑Y style grid
        areaXPos.AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaXPos.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60)
        areaXPos.BackColor = Color.FromArgb(30, 30, 30)
        ' Axis colors
        areaXPos.AxisX.LabelStyle.ForeColor = Color.White
        areaXPos.AxisY.LabelStyle.ForeColor = Color.White
        areaXPos.AxisX.TitleForeColor = Color.White
        areaXPos.AxisY.TitleForeColor = Color.White
        ChartXPos.BackColor = Color.FromArgb(20, 20, 20)
        ChartXPos.ChartAreas.Add(areaXVel)
        ' Commanded velocity line
        Dim xpCmd As New Series("X Position Cmd")
        xpCmd.ChartType = SeriesChartType.Line
        xpCmd.Color = Color.DeepSkyBlue
        xpCmd.BorderWidth = 2
        ' Actual velocity line
        Dim xpAct As New Series("X Position Actual")
        xpAct.ChartType = SeriesChartType.Line
        xpAct.Color = Color.OrangeRed
        xpAct.BorderWidth = 2
        ChartXPos.Series.Add(xpCmd)
        ChartXPos.Series.Add(xpAct)

    End Sub
    Private Sub Add_X_VelocityPoint(cmdVel As Double, actVel As Double)
        Dim t As DateTime = DateTime.Now
        ' Add new points using timestamp as X value
        ChartXVel.Series("X Velocity Cmd").Points.AddXY(t, cmdVel)
        ChartXVel.Series("X Velocity Actual").Points.AddXY(t, actVel)
        Dim area As ChartArea = ChartXVel.ChartAreas("MainArea")
        ' Tell chart to treat X values as DateTime
        area.AxisX.LabelStyle.Format = "HH:mm:ss"
        area.AxisX.IntervalType = DateTimeIntervalType.Seconds
        area.AxisX.MajorGrid.IntervalType = DateTimeIntervalType.Seconds
        ' Enable scrollbar
        area.AxisX.ScrollBar.Enabled = True
        area.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll
        area.AxisX.ScrollBar.IsPositionedInside = True
        area.AxisX.ScaleView.Zoomable = True
        ' Show last 10 seconds of data
        Dim windowSeconds As Integer = 10
        Dim windowStart As DateTime = t.AddSeconds(-windowSeconds)
        area.AxisX.ScaleView.Position = windowStart.ToOADate()
        area.AxisX.ScaleView.Size = (t - windowStart).TotalDays
    End Sub
    Private Sub Add_X_PositionPoint(cmdPos As Double, actPos As Double)
        Dim t As DateTime = DateTime.Now
        ' Add new points using timestamp as X value
        ChartXPos.Series("X Position Cmd").Points.AddXY(t, cmdPos)
        ChartXPos.Series("X Position Actual").Points.AddXY(t, actPos)
        Dim area As ChartArea = ChartXPos.ChartAreas("MainArea")
        ' Tell chart to treat X values as DateTime
        area.AxisX.LabelStyle.Format = "HH:mm:ss"
        area.AxisX.IntervalType = DateTimeIntervalType.Seconds
        area.AxisX.MajorGrid.IntervalType = DateTimeIntervalType.Seconds
        ' Enable scrollbar
        area.AxisX.ScrollBar.Enabled = True
        area.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll
        area.AxisX.ScrollBar.IsPositionedInside = True
        area.AxisX.ScaleView.Zoomable = True
        ' Show last 10 seconds of data
        Dim windowSeconds As Integer = 10
        Dim windowStart As DateTime = t.AddSeconds(-windowSeconds)
        area.AxisX.ScaleView.Position = windowStart.ToOADate()
        area.AxisX.ScaleView.Size = (t - windowStart).TotalDays
    End Sub
    Private Sub Add_Y_VelocityPoint(cmdVel As Double, actVel As Double)
        Dim t As DateTime = DateTime.Now
        ' Add new points using timestamp as X value
        ChartYVel.Series("Y Velocity Cmd").Points.AddXY(t, cmdVel)
        ChartYVel.Series("Y Velocity Actual").Points.AddXY(t, actVel)
        Dim area As ChartArea = ChartXVel.ChartAreas("MainArea")
        ' Tell chart to treat X values as DateTime
        area.AxisY.LabelStyle.Format = "HH:mm:ss"
        area.AxisY.IntervalType = DateTimeIntervalType.Seconds
        area.AxisY.MajorGrid.IntervalType = DateTimeIntervalType.Seconds
        ' Enable scrollbar
        area.AxisY.ScrollBar.Enabled = True
        area.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll
        area.AxisY.ScrollBar.IsPositionedInside = True
        area.AxisY.ScaleView.Zoomable = True
        ' Show last 10 seconds of data
        Dim windowSeconds As Integer = 10
        Dim windowStart As DateTime = t.AddSeconds(-windowSeconds)
        area.AxisY.ScaleView.Position = windowStart.ToOADate()
        area.AxisY.ScaleView.Size = (t - windowStart).TotalDays
    End Sub
    Private Sub Add_Y_PositionPoint(cmdPos As Double, actPos As Double)
        Dim t As DateTime = DateTime.Now
        ' Add new points using timestamp as X value
        ChartYPos.Series("Y Position Cmd").Points.AddXY(t, cmdPos)
        ChartYPos.Series("Y Position Actual").Points.AddXY(t, actPos)
        Dim area As ChartArea = ChartYPos.ChartAreas("MainArea")
        ' Tell chart to treat X values as DateTime
        area.AxisY.LabelStyle.Format = "HH:mm:ss"
        area.AxisY.IntervalType = DateTimeIntervalType.Seconds
        area.AxisY.MajorGrid.IntervalType = DateTimeIntervalType.Seconds
        ' Enable scrollbar
        area.AxisY.ScrollBar.Enabled = True
        area.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll
        area.AxisY.ScrollBar.IsPositionedInside = True
        area.AxisY.ScaleView.Zoomable = True
        ' Show last 10 seconds of data
        Dim windowSeconds As Integer = 10
        Dim windowStart As DateTime = t.AddSeconds(-windowSeconds)
        area.AxisY.ScaleView.Position = windowStart.ToOADate()
        area.AxisY.ScaleView.Size = (t - windowStart).TotalDays
    End Sub

    Private Sub btnStartX_Click(sender As Object, e As EventArgs) Handles btnStartX.Click
        xTmr.Enabled = True
    End Sub
    Private Sub btnStopX_Click(sender As Object, e As EventArgs) Handles btnStopX.Click
        xTmr.Enabled = False
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Visible = False
    End Sub
    Private Sub btnClearX_Click(sender As Object, e As EventArgs) Handles btnClearX.Click
        ChartXVel.Series.Clear()
        ChartXVel.ChartAreas.Clear()
        ChartXPos.Series.Clear()
        ChartXPos.ChartAreas.Clear()
    End Sub

    Private Sub btnStartY_Click(sender As Object, e As EventArgs) Handles btnStartY.Click
        yTmr.Enabled = True
    End Sub
    Private Sub btnStopY_Click(sender As Object, e As EventArgs) Handles btnStopY.Click
        yTmr.Enabled = False
    End Sub
    Private Sub btnClearY_Click(sender As Object, e As EventArgs) Handles btnClearY.Click
        ChartYVel.Series.Clear()
        ChartYVel.ChartAreas.Clear()
        ChartYPos.Series.Clear()
        ChartYPos.ChartAreas.Clear()
    End Sub


    Private Sub xTmr_Tick(sender As Object, e As EventArgs) Handles xTmr.Tick
        Add_X_VelocityPoint(Val(Main_Form.tbX_Vel.Text), Val(Main_Form.tb_XVel.Text))
        Add_X_PositionPoint(Val(Main_Form.tb_X_CalcPos.Text), Val(Main_Form.tb_XPos.Text))
    End Sub

    Private Sub yTmr_Tick(sender As Object, e As EventArgs) Handles yTmr.Tick
        Add_Y_VelocityPoint(Val(Main_Form.tbY_Vel.Text), Val(Main_Form.tb_YVel.Text))
        Add_Y_PositionPoint(Val(Main_Form.tb_Y_CalcPos.Text), Val(Main_Form.tb_YPos.Text))
    End Sub
End Class
