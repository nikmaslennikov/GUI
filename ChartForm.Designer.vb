<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChartForm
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
        Dim ChartArea9 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend9 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series17 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series18 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim ChartArea10 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend10 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series19 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series20 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim ChartArea11 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend11 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series21 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series22 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim ChartArea12 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend12 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series23 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim Series24 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        ChartXVel = New DataVisualization.Charting.Chart()
        xTmr = New Timer(components)
        btnStartX = New Button()
        btnStopX = New Button()
        btnExit = New Button()
        btnClearX = New Button()
        ChartXPos = New DataVisualization.Charting.Chart()
        ChartYPos = New DataVisualization.Charting.Chart()
        ChartYVel = New DataVisualization.Charting.Chart()
        btnClearY = New Button()
        btnStopY = New Button()
        btnStartY = New Button()
        yTmr = New Timer(components)
        CType(ChartXVel, ComponentModel.ISupportInitialize).BeginInit()
        CType(ChartXPos, ComponentModel.ISupportInitialize).BeginInit()
        CType(ChartYPos, ComponentModel.ISupportInitialize).BeginInit()
        CType(ChartYVel, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ChartXVel
        ' 
        ChartArea9.Name = "ChartArea1"
        ChartXVel.ChartAreas.Add(ChartArea9)
        Legend9.Name = "Legend1"
        ChartXVel.Legends.Add(Legend9)
        ChartXVel.Location = New Point(13, 12)
        ChartXVel.Margin = New Padding(4, 3, 4, 3)
        ChartXVel.Name = "ChartXVel"
        Series17.ChartArea = "ChartArea1"
        Series17.Legend = "Legend1"
        Series17.Name = "Series1"
        Series18.ChartArea = "ChartArea1"
        Series18.Legend = "Legend1"
        Series18.Name = "Series2"
        ChartXVel.Series.Add(Series17)
        ChartXVel.Series.Add(Series18)
        ChartXVel.Size = New Size(815, 375)
        ChartXVel.TabIndex = 0
        ChartXVel.Text = "X axis Velocity"
        ' 
        ' xTmr
        ' 
        xTmr.Interval = 50
        ' 
        ' btnStartX
        ' 
        btnStartX.Location = New Point(1686, 46)
        btnStartX.Name = "btnStartX"
        btnStartX.Size = New Size(131, 56)
        btnStartX.TabIndex = 1
        btnStartX.Text = "Start X Axis"
        btnStartX.UseVisualStyleBackColor = True
        ' 
        ' btnStopX
        ' 
        btnStopX.Location = New Point(1686, 150)
        btnStopX.Name = "btnStopX"
        btnStopX.Size = New Size(131, 56)
        btnStopX.TabIndex = 2
        btnStopX.Text = "Stop X Axis"
        btnStopX.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(1686, 728)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(131, 56)
        btnExit.TabIndex = 3
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnClearX
        ' 
        btnClearX.Location = New Point(1686, 255)
        btnClearX.Name = "btnClearX"
        btnClearX.Size = New Size(131, 56)
        btnClearX.TabIndex = 4
        btnClearX.Text = "Clear X Axis"
        btnClearX.UseVisualStyleBackColor = True
        ' 
        ' ChartXPos
        ' 
        ChartArea10.Name = "ChartArea1"
        ChartXPos.ChartAreas.Add(ChartArea10)
        Legend10.Name = "Legend1"
        ChartXPos.Legends.Add(Legend10)
        ChartXPos.Location = New Point(849, 12)
        ChartXPos.Margin = New Padding(4, 3, 4, 3)
        ChartXPos.Name = "ChartXPos"
        Series19.ChartArea = "ChartArea1"
        Series19.Legend = "Legend1"
        Series19.Name = "Series1"
        Series20.ChartArea = "ChartArea1"
        Series20.Legend = "Legend1"
        Series20.Name = "Series2"
        ChartXPos.Series.Add(Series19)
        ChartXPos.Series.Add(Series20)
        ChartXPos.Size = New Size(815, 375)
        ChartXPos.TabIndex = 5
        ChartXPos.Text = "X axis positin"
        ' 
        ' ChartYPos
        ' 
        ChartArea11.Name = "ChartArea1"
        ChartYPos.ChartAreas.Add(ChartArea11)
        Legend11.Name = "Legend1"
        ChartYPos.Legends.Add(Legend11)
        ChartYPos.Location = New Point(849, 409)
        ChartYPos.Margin = New Padding(4, 3, 4, 3)
        ChartYPos.Name = "ChartYPos"
        Series21.ChartArea = "ChartArea1"
        Series21.Legend = "Legend1"
        Series21.Name = "Series1"
        Series22.ChartArea = "ChartArea1"
        Series22.Legend = "Legend1"
        Series22.Name = "Series2"
        ChartYPos.Series.Add(Series21)
        ChartYPos.Series.Add(Series22)
        ChartYPos.Size = New Size(815, 375)
        ChartYPos.TabIndex = 7
        ChartYPos.Text = "Chart2"
        ' 
        ' ChartYVel
        ' 
        ChartArea12.Name = "ChartArea1"
        ChartYVel.ChartAreas.Add(ChartArea12)
        Legend12.Name = "Legend1"
        ChartYVel.Legends.Add(Legend12)
        ChartYVel.Location = New Point(13, 409)
        ChartYVel.Margin = New Padding(4, 3, 4, 3)
        ChartYVel.Name = "ChartYVel"
        Series23.ChartArea = "ChartArea1"
        Series23.Legend = "Legend1"
        Series23.Name = "Series1"
        Series24.ChartArea = "ChartArea1"
        Series24.Legend = "Legend1"
        Series24.Name = "Series2"
        ChartYVel.Series.Add(Series23)
        ChartYVel.Series.Add(Series24)
        ChartYVel.Size = New Size(815, 375)
        ChartYVel.TabIndex = 6
        ChartYVel.Text = "Chart1"
        ' 
        ' btnClearY
        ' 
        btnClearY.Location = New Point(1686, 563)
        btnClearY.Name = "btnClearY"
        btnClearY.Size = New Size(131, 56)
        btnClearY.TabIndex = 10
        btnClearY.Text = "Clear Y Axis"
        btnClearY.UseVisualStyleBackColor = True
        ' 
        ' btnStopY
        ' 
        btnStopY.Location = New Point(1686, 484)
        btnStopY.Name = "btnStopY"
        btnStopY.Size = New Size(131, 56)
        btnStopY.TabIndex = 9
        btnStopY.Text = "Stop Y Axis"
        btnStopY.UseVisualStyleBackColor = True
        ' 
        ' btnStartY
        ' 
        btnStartY.Location = New Point(1686, 409)
        btnStartY.Name = "btnStartY"
        btnStartY.Size = New Size(131, 56)
        btnStartY.TabIndex = 8
        btnStartY.Text = "Start Y Axis"
        btnStartY.UseVisualStyleBackColor = True
        ' 
        ' yTmr
        ' 
        yTmr.Interval = 50
        ' 
        ' ChartForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1829, 820)
        Controls.Add(btnClearY)
        Controls.Add(btnStopY)
        Controls.Add(btnStartY)
        Controls.Add(ChartYPos)
        Controls.Add(ChartYVel)
        Controls.Add(ChartXPos)
        Controls.Add(btnClearX)
        Controls.Add(btnExit)
        Controls.Add(btnStopX)
        Controls.Add(btnStartX)
        Controls.Add(ChartXVel)
        Margin = New Padding(4, 3, 4, 3)
        Name = "ChartForm"
        Text = "Charts"
        CType(ChartXVel, ComponentModel.ISupportInitialize).EndInit()
        CType(ChartXPos, ComponentModel.ISupportInitialize).EndInit()
        CType(ChartYPos, ComponentModel.ISupportInitialize).EndInit()
        CType(ChartYVel, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents ChartXVel As DataVisualization.Charting.Chart
    Friend WithEvents xTmr As Timer
    Friend WithEvents btnStartX As Button
    Friend WithEvents btnStopX As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClearX As Button
    Friend WithEvents ChartXPos As DataVisualization.Charting.Chart
    Friend WithEvents ChartYPos As DataVisualization.Charting.Chart
    Friend WithEvents ChartYVel As DataVisualization.Charting.Chart
    Friend WithEvents btnClearY As Button
    Friend WithEvents btnStopY As Button
    Friend WithEvents btnStartY As Button
    Friend WithEvents yTmr As Timer
End Class
