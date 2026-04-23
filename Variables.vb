Imports System.IO
Imports System.Security.Cryptography.Pkcs

Module Variables
    Public ZoneID As String = "Pacific Standard Time"
    ' ACU Tags written to SMLC
    Public xTrackingMode As Integer = 0
    Public xACUError As Integer = 0
    Public rX_MoveToPos As Double = 5.0
    Public rX_MoveSpd As Double = 2.1
    Public rY_MoveToPos As Double = 5.1
    Public rY_MoveSpd As Double = 2.3
    Public rAzimuthTarget As Single = 77.3
    Public rElevationTarget As Double = 49.7
    Public rSignalStrength As Double = 99.73
    Public rX_MoveAccel As Double = 10.0
    Public rY_MoveAccel As Double = 10.0
    Public rSpare_21 As Double = 10.721
    Public iACUMonth As Integer = 10
    Public iACUDay As Integer = 1
    Public iACUYear As Integer = 2024
    Public iACUHour As Integer = 11
    Public iACUMinute As Integer = 21
    Public iACUSecond As Integer = 49
    Public iACUMillisecond As Integer = 133
    Public AzTarget As Integer()
    Public Sat_Pos_out_of_Range As String = "In a View"
    ' Tags read from SMLC
    Public xXAxisAtVelocity As Single = 0
    Public xYAxisAtVelocity As Single = 0
    Public xSMLCError As Integer = 0
    Public xSystemReady As Integer = 0
    Public xMoveComplete As Integer = 0
    Public rXPositionActual As Single = 0
    Public rXVelocityActual As Single = 0
    Public rYPositionActual As Single = 0
    Public rYVelocityActual As Single = 0
    Public rSpare_551 As Integer = 0
    Public rSpare_553 As Integer = 0
    Public satIndx As Integer = 1
    Public satInViewCnt As Integer = 0
    Public satMaxElevation As Double = 0.0
    Public crntSatInTrack As String = "NONE"
    Public systemErr As Integer = 0
    Public antennaErr As Integer = 0
    Public satFileOpened As Boolean = False

    Public newSatName As String = ""
    Public newSatTleLine1 As String = ""
    Public newSatTleLine2 As String = ""


    Public LogDataFlag As Boolean = False
    Public RunDataFlag As Boolean = False
    Public ModBusConnected As Boolean = False

    Public test_cntr As Integer
    Public FileName As String = ""
    Public DirNameRun As String = "C:\ESA_LOG\"
    Public objFile As StreamWriter 'BinaryWriter '
    Public MyFileInfo As System.IO.FileInfo


    Public acuData(30) As Integer
    Public smlcData(30) As Integer
    Public rxStartReg As Integer = 501
    Public rxMsgLen As Integer = 15
    Public gdAzCurrentPosDeg As Double
    Public gdElCurrentPosDeg As Double
    Public antMode As Integer = 0
    Public activeMode As Integer = 0
    Public demoModeRun As Boolean = False
    Public demoRound As UInt16 = 0
    Public acuMsgRcvd As Boolean = True

    Public Const TEST As Integer = 5
    Public Const DEMO = 5
    Public Const TRACKING = 4
    Public Const MAN_POINT = 2
    Public Const STANDBY = 1
    Public Const STOW = 32
    Public Const RESET = 64
    Public Const SUNTRK = 128

    Public SmlcMode As Integer = 0
    Public cnfgPath As String = "C:\GUI_CNFG\Cnfg\SmlcCnfg.txt"

    Public tleFile As IO.StreamReader
    Public cnfgFile As IO.StreamReader
    Public satelliteName As String

    Public localData As GeodeticCoordinate
    Public localStation As GroundStation

    Public DayOfYear As Integer
    Public SatOrbit As Integer = 0
    Public LocLonDeg As Double
    Public LocLatDeg As Double
    Public LocAltMet As Double
    Public dbYaw As Double = 0.0
    Public dbPitch As Double = 0.0
    Public dbRoll As Double = 0.0
    Public GpsDataValid As Boolean = False
    Public GpsUtcTime As String
    Public GpsAltitude As String
    Public GpsSatellites As String
    Public setUTC As Boolean = False
    Public hourUTC As Integer
    Public minUTC As Integer
    Public secUTC As Integer

    Public vel_X As Double = 0.0
    Public vel_Y As Double = 0.0
    Public pointCmd_X As Double = 0.0
    Public pointCmd_Y As Double = 0.0

    'Demo Mode
    Public DemoStep As Integer = 0
    Public MoveComlete As Boolean = False

    'Pointing Test
    Public runTestMode As Boolean = False
    Public testStep As Integer = 0
    Public testCmd As Double = 0.0
    Public testCmdIncr As Double = 10.0
    Public X_PntErr As Double = 0.0
    Public Y_PntErr As Double = 0.0
    Public testVelCmd As Double = 0.0
    Public pointTest As Integer = 1
    Public runTest As Integer = 2
    Public boolFake As Boolean = False




    ' GPS Serial Port
    ' Public SerComm As SerialPort
    Public GpsBuffer As Byte()
    Public GpsHeader As String
    Public GpsData As String
    Public comOpen = False

    Public jd1
    'Public Az_Trgt As Double
    'Public El_Trgt As Double
    ' Public ThetaGJD As Double
    Public SkewAng As Double
    Public Const Pi = 3.14159265358979
    ' Public Const deg2rad = 3.14159265358979 / 180
    Public Const Re = 6378.135
    'Public Const dev180_pi = 57.2957795
    Public Const secday = 86400.0#
    Public Const twopi = 6.28318530717959
    Public Const omega_E = 1.00273790934
    Public Const pio2 = 1.5707963267949


    Public jd As Double
    Public Az_Off As Double
    Public El_Off As Double

    Public SatAzTrgt As Double = 0.0
    Public SatElTrgt As Double = 0.0
    Public X_Calc_Vel As Double = 0.0
    Public Y_Calc_Vel As Double = 0.0
    Public X_Calc_Pos As Double = 0.0
    Public Y_Calc_Pos As Double = 0.0
    Public X_Vel_Err As Double = 0.0
    Public Y_Vel_Err As Double = 0.0
    Public X_Pos_Err As Double = 0.0
    Public Y_Pos_Err As Double = 0.0

    Public ACU_SatAzTrgt As Double = 0.0
    Public ACU_SatElTrgt As Double = 0.0
    Public ACU_X_Calc_Vel As Double = 0.0
    Public ACU_Y_Calc_Vel As Double = 0.0
    Public ACU_X_Calc_Pos As Double = 0.0
    Public ACU_Y_Calc_Pos As Double = 0.0
    Public ACU_X_Vel_Err As Double = 0.0
    Public ACU_Y_Vel_Err As Double = 0.0
    Public ACU_X_Pos_Err As Double = 0.0
    Public ACU_Y_Pos_Err As Double = 0.0

    Public ACU_SatX_Vel As Double = 0.0
    Public ACU_SatY_Vel As Double = 0.0

    Public Cmd_Rcved As Boolean = True
    Public GoConnect As Boolean = False
    Public BlenderConnect As Boolean = False
    Public satIndex As Integer = 9
    Public runTmrCntr As Integer = 0
    Public AzCmd As Double = 0.0
    Public ElCmd As Double = 0.0

    Public locYear As Integer = 0
    Public locMonth As Integer = 0
    Public locDay As Integer = 0
    Public locHr As Integer = 0
    Public locMin As Integer = 0
    Public locSec As Integer = 0
    Public locMSec As Integer = 0

    Public yearUTC As Integer = 0
    Public monthUTC As Integer = 0
    Public dayUTC As Integer = 0

    Public hourGPS As Integer = 0
    Public minGPS As Integer = 0
    Public secGPS As Integer = 0
    Public msecUTC As Integer = 0

    Public msecUTCc As Integer = 0
    Public offsetHours As Integer = 0
    Public acuOffsetHours As Integer = 0
    Public blendIP As String = "127.0.0.1"
    Public blendPort As Integer = 9000
    Public blenderCntr As Integer = 10
    Public tleDataPath As String = ""
    Public timeZoneId As String

    'ANTENNA STATUS 
    Public dispMode As String
    Public commStatus As Integer
    Public SmlcErrAxisY As Boolean = False
    Public SmlcErrAxisX As Boolean = False
    Public OvercurrentAxisY2 As Boolean = False
    Public OvercurrentAxisY1 As Boolean = False
    Public OvercurrentAxisX2 As Boolean = False
    Public OvercurrentAxisX1 As Boolean = False
    Public SoftLimitY As Boolean = False
    Public SoftLimitX As Boolean = False
    Public TargetErrY2 As Boolean = False
    Public TargetErrY1 As Boolean = False
    Public TargetErrX2 As Boolean = False
    Public TargetErrX1 As Boolean = False
    Public TargetErrY As Boolean = False
    Public TargetErrX As Boolean = False
    Public SoftStopEnabled As Boolean = False
    Public EstopNotOK As Boolean = False

    Public acuYear As Integer = 0
    Public acuMonth As Integer = 0
    Public acuDay As Integer = 0
    Public acuHr As Integer = 0
    Public acuMin As Integer = 0
    Public acuSec As Integer = 0
    Public acuMSec As Integer = 0

    Public posLeft As Integer = 477
    Public posTop As Integer = 671

    Public satNum As Integer = 0
    Public satTime As Integer = 0
    Public sendInvRqst As Boolean = True
    Public sendInv As Boolean = False
    Public utcTime As DateTime
    Public invPass As String = "2323"
    Public azOffset As Double = 0.0
    Public elOffset As Double = 0.0

    Public BB_SaveFlag As Integer = 0
    Public gdAzBB_Alpha As Double = 0.0
    Public gdAzBB_Beta As Double = 0.0
    Public gdAzBB_Beta2 As Double = 0.0

    Public gdElBB_Alpha As Double = 0.0
    Public gdElBB_Beta As Double = 0.0
    Public gdElBB_Beta2 As Double = 0.0
    Public xAxisMin As Double = -5.0
    Public xAxisMax As Double = 5.0
    Public yAxisMin As Double = -5.0
    Public yAxisMax As Double = 5.0
    Public timeCntr As Long = 0L
    Public Const maxULong As ULong = ULong.MaxValue
    Public goUP As Boolean = True
    Public goDN As Boolean = False
    Public oldTime As DateTime
    Public azCoef As Double = 1.016
    Public elCoef As Double = 1.01
    Public SlantRange As Double = 0.0
    Public azLog As Double = 0.0
    Public elLog As Double = 0.0
    Public satName As String = ""
    Public invMsg As String = ""
    Public X_Offset As Double = 0.0
    Public Y_Offset As Double = 0.0

    Public dbX_UpTravel_Lim As Double = 90.0
    Public dbX_DnTravel_Lim As Double = -90.0
    Public dbY_UpTravel_Lim As Double = 90.0
    Public dbY_DnTravel_Lim As Double = -90.0


    'TEST
    Public testMode As String
    Public loadAcuInfo As Boolean = False
    Public gotLocInfo As Boolean = False
    Public runAutotrack As Boolean = False
    Public sendAutorack As Boolean = False
    Public targetSatellite As String = ""
    Public trgtEl As Double = 10.0
    Public startTracking As Boolean = False
    Public getNewSat As Boolean = False
    Public oldElTrgt As Double
    Public runAcuTrack As Boolean = False
    Public runSingleTrack As Boolean = False

    ' Decoed Satellites
    Public satDecayed As Boolean = False

    Public testCnt As Integer = 0



    Public AosTime As String
    Public losTime As String
    Public maxElevation As String


    '===========DEMO MODE===============
    Public xDemoTrgt As Double = 0.0
    Public yDemoTrgt As Double = 0.0
    Public xDemoErr As Double = 0.0
    Public yDemoErr As Double = 0.0
    Public xDemoVelocity As Integer = 5.0
    Public yDemoVelocity As Integer = 5.0


    Public switchSat As Boolean = False
    Public restartAuto As Boolean = False
    Public startAutoTrackCntr As Integer = 0



End Module

