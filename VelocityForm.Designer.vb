<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VelocityForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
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
        components = New ComponentModel.Container()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series5 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series6 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VelocityForm))
        ChartX = New DataVisualization.Charting.Chart()
        btnExit = New Button()
        tmrXY = New Timer(components)
        btnZoomIn = New Button()
        btnZoomOut = New Button()
        ChartY = New DataVisualization.Charting.Chart()
        btnZoomOut_Y = New Button()
        btnZoomIn_Y = New Button()
        CType(ChartX, ComponentModel.ISupportInitialize).BeginInit()
        CType(ChartY, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ChartX
        ' 
        ChartArea1.Name = "ChartArea1"
        ChartX.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        ChartX.Legends.Add(Legend1)
        ChartX.Location = New Point(3, 12)
        ChartX.Name = "ChartX"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series1.Color = Color.Red
        Series1.Legend = "Legend1"
        Series1.Name = "Command Velocity"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series2.Color = Color.Blue
        Series2.Legend = "Legend1"
        Series2.Name = "Sat Velocity"
        Series3.ChartArea = "ChartArea1"
        Series3.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series3.Color = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Series3.Legend = "Legend1"
        Series3.Name = "Actual Velocity"
        ChartX.Series.Add(Series1)
        ChartX.Series.Add(Series2)
        ChartX.Series.Add(Series3)
        ChartX.Size = New Size(734, 371)
        ChartX.TabIndex = 0
        ChartX.Text = "ChartX"
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(676, 412)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(140, 30)
        btnExit.TabIndex = 4
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' tmrXY
        ' 
        ' 
        ' btnZoomIn
        ' 
        btnZoomIn.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnZoomIn.Location = New Point(158, 412)
        btnZoomIn.Name = "btnZoomIn"
        btnZoomIn.Size = New Size(140, 30)
        btnZoomIn.TabIndex = 5
        btnZoomIn.Text = "X ZOOM IN"
        btnZoomIn.UseVisualStyleBackColor = True
        ' 
        ' btnZoomOut
        ' 
        btnZoomOut.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnZoomOut.Location = New Point(349, 412)
        btnZoomOut.Name = "btnZoomOut"
        btnZoomOut.Size = New Size(140, 30)
        btnZoomOut.TabIndex = 6
        btnZoomOut.Text = "X ZOOM OUT"
        btnZoomOut.UseVisualStyleBackColor = True
        ' 
        ' ChartY
        ' 
        ChartArea2.Name = "ChartArea1"
        ChartY.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        ChartY.Legends.Add(Legend2)
        ChartY.Location = New Point(743, 12)
        ChartY.Name = "ChartY"
        Series4.ChartArea = "ChartArea1"
        Series4.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series4.Color = Color.Red
        Series4.Legend = "Legend1"
        Series4.Name = "Command Velocity"
        Series5.ChartArea = "ChartArea1"
        Series5.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series5.Color = Color.Blue
        Series5.Legend = "Legend1"
        Series5.Name = "Sat Velocity"
        Series6.ChartArea = "ChartArea1"
        Series6.ChartType = DataVisualization.Charting.SeriesChartType.Line
        Series6.Color = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Series6.Legend = "Legend1"
        Series6.Name = "Actual Velocity"
        ChartY.Series.Add(Series4)
        ChartY.Series.Add(Series5)
        ChartY.Series.Add(Series6)
        ChartY.Size = New Size(734, 371)
        ChartY.TabIndex = 8
        ChartY.Text = "ChartY"
        ' 
        ' btnZoomOut_Y
        ' 
        btnZoomOut_Y.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnZoomOut_Y.Location = New Point(1174, 412)
        btnZoomOut_Y.Name = "btnZoomOut_Y"
        btnZoomOut_Y.Size = New Size(140, 30)
        btnZoomOut_Y.TabIndex = 10
        btnZoomOut_Y.Text = "Y ZOOM OUT"
        btnZoomOut_Y.UseVisualStyleBackColor = True
        ' 
        ' btnZoomIn_Y
        ' 
        btnZoomIn_Y.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnZoomIn_Y.Location = New Point(983, 412)
        btnZoomIn_Y.Name = "btnZoomIn_Y"
        btnZoomIn_Y.Size = New Size(140, 30)
        btnZoomIn_Y.TabIndex = 9
        btnZoomIn_Y.Text = "Y ZOOM IN"
        btnZoomIn_Y.UseVisualStyleBackColor = True
        ' 
        ' VelocityForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlText
        ClientSize = New Size(1479, 450)
        Controls.Add(btnZoomOut_Y)
        Controls.Add(btnZoomIn_Y)
        Controls.Add(ChartY)
        Controls.Add(btnZoomOut)
        Controls.Add(btnZoomIn)
        Controls.Add(btnExit)
        Controls.Add(ChartX)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "VelocityForm"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "X AND Y AXES VELOCITIES"
        CType(ChartX, ComponentModel.ISupportInitialize).EndInit()
        CType(ChartY, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents ChartX As DataVisualization.Charting.Chart
    Friend WithEvents btnExit As Button
    Friend WithEvents tmrXY As Timer
    Friend WithEvents btnZoomIn As Button
    Friend WithEvents btnZoomOut As Button
    Friend WithEvents ChartY As DataVisualization.Charting.Chart
    Friend WithEvents btnZoomOut_Y As Button
    Friend WithEvents btnZoomIn_Y As Button
End Class
