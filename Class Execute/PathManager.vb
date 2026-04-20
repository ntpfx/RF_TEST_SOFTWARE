Imports RF_TEST.Logger

Imports System.IO

''' <summary>
''' Path Manager - Handle Local and Server paths
''' </summary>
Public Class PathManager
    Private _iniFile As Class_Ini_File_Process.Class_Ini_File_Process
    Private _logger As Logger

    Public Property BasePathLocal As String
    Public Property BasePathServer As String
    Public Property ReportFolder As String
    Public Property LogFolder As String
    Public Property VNACalFolder As String

    Public Property VNACalHistoryFolder As String
    Public Property ATSCalFolder As String
    Public Property ATSCalHistoryFolder As String
    Public Property EnableServerBackup As Boolean

    Public Sub New(iniFile As Class_Ini_File_Process.Class_Ini_File_Process, logger As Logger)
        _iniFile = iniFile
        _logger = logger
        LoadPathConfig()
    End Sub

    ''' <summary>
    ''' Load path configuration from INI
    ''' </summary>
    Private Sub LoadPathConfig()
        Try
            ' Read base paths
            BasePathLocal = _iniFile.ReadCfgFile("Paths", "Base_Path_Local")
            BasePathServer = _iniFile.ReadCfgFile("Paths", "Base_Path_Server")

            ' Read folder names
            ReportFolder = _iniFile.ReadCfgFile("Paths", "Report_Folder")
            LogFolder = _iniFile.ReadCfgFile("Paths", "Log_Folder")
            VNACalFolder = _iniFile.Readcfgfile("Paths", "VNA_Cal_Folder")
            ATSCalFolder = _iniFile.ReadCfgFile("Paths", "ATS_Cal_Folder")
            VNACalHistoryFolder = _iniFile.ReadCfgFile("Paths", "VNA_Cal_History_Folder")
            ATSCalHistoryFolder = _iniFile.ReadCfgFile("Paths", "ATS_Cal_History_Folder")

            ' Read options
            EnableServerBackup = (_iniFile.Readcfgfile("Paths", "Enable_Server_Backup") = "yes")

            _logger.Info("Path configuration loaded successfully")

        Catch ex As Exception
            _logger.Error($"LoadPathConfig error: {ex.Message}")
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' Get local report path
    ''' </summary>
    Public Function GetReportPath_Local() As String
        Return IO.Path.Combine(BasePathLocal, ReportFolder)
    End Function

    ''' <summary>
    ''' Get server report path
    ''' </summary>
    Public Function GetReportPath_Server() As String
        Return IO.Path.Combine(BasePathServer, ReportFolder)
    End Function

    ''' <summary>
    ''' Get local log path
    ''' </summary>
    Public Function GetLogPath_Local() As String
        Return IO.Path.Combine(BasePathLocal, LogFolder)
    End Function

    ''' <summary>
    ''' Get server log path
    ''' </summary>
    Public Function GetLogPath_Server() As String
        Return IO.Path.Combine(BasePathServer, LogFolder)
    End Function

    ''' <summary>
    ''' Get VNA cal path (local only)
    ''' </summary>
    Public Function GetVNACalPath() As String
        Return IO.Path.Combine(BasePathLocal, VNACalFolder)
    End Function

    Public Function GetVNACalPathHistory() As String
        Return IO.Path.Combine(BasePathLocal, VNACalHistoryFolder)
    End Function

    Public Function GetVNACalPath_Server() As String
        Return IO.Path.Combine(BasePathServer, VNACalFolder)
    End Function

    Public Function GetVNACalPathHistory_Server() As String
        Return IO.Path.Combine(BasePathServer, VNACalHistoryFolder)
    End Function

    ''' <summary>
    ''' Get ATS cal path (local only)
    ''' </summary>
    Public Function GetATSCalPath() As String
        Return IO.Path.Combine(BasePathLocal, ATSCalFolder)
    End Function

    Public Function GetATSCalPath_History() As String
        Return IO.Path.Combine(BasePathLocal, ATSCalHistoryFolder)
    End Function

    Public Function GetATSCalPath_Server() As String
        Return IO.Path.Combine(BasePathServer, ATSCalFolder)
    End Function

    Public Function GetATSCalPathHistory_Server() As String
        Return IO.Path.Combine(BasePathServer, ATSCalHistoryFolder)
    End Function





    ''' <summary>
    ''' Create all required folders
    ''' </summary>
    Public Sub CreateAllFolders()
        Try
            ' Local folders
            CreateFolderIfNotExists(GetReportPath_Local())
            CreateFolderIfNotExists(GetLogPath_Local())
            CreateFolderIfNotExists(GetVNACalPath())
            CreateFolderIfNotExists(GetVNACalPathHistory())
            CreateFolderIfNotExists(GetATSCalPath())
            CreateFolderIfNotExists(GetATSCalPath_History())

            ' Server folders (if enabled)
            If EnableServerBackup Then
                CreateFolderIfNotExists(GetReportPath_Server())
                CreateFolderIfNotExists(GetLogPath_Server())

                CreateFolderIfNotExists(GetVNACalPath_Server())
                CreateFolderIfNotExists(GetATSCalPath_Server())
                CreateFolderIfNotExists(GetVNACalPathHistory_Server())
                CreateFolderIfNotExists(GetATSCalPathHistory_Server())

            End If

            _logger.Info("All folders created successfully")

        Catch ex As Exception
            _logger.Error($"CreateAllFolders error: {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Copy file from local to server
    ''' </summary>
    Public Function CopyToServer(localFilePath As String, fileType As String) As Boolean
        Try
            If Not EnableServerBackup Then
                _logger.Info("Server backup is disabled - skipping")
                Return True
            End If

            Dim fileName As String = IO.Path.GetFileName(localFilePath)
            Dim serverPath As String = ""

            Select Case fileType.ToUpper()
                Case "REPORT"
                    serverPath = IO.Path.Combine(GetReportPath_Server(), fileName)
                Case "LOG"
                    serverPath = IO.Path.Combine(GetLogPath_Server(), fileName)
                Case Else
                    _logger.Warning($"Unknown file type: {fileType}")
                    Return False
            End Select

            _logger.Info($"Copying {fileType} to server...")
            _logger.Info($"From: {localFilePath}")
            _logger.Info($"To: {serverPath}")

            IO.File.Copy(localFilePath, serverPath, True)

            _logger.Info($"✓ {fileType} copied to server successfully")
            Return True

        Catch ex As Exception
            _logger.Error($"CopyToServer error: {ex.Message}")
            Return False
        End Try
    End Function

    Public Sub CreateFolderIfNotExists(folderPath As String)
        If Not IO.Directory.Exists(folderPath) Then
            IO.Directory.CreateDirectory(folderPath)
            _logger.Info($"Created folder: {folderPath}")
        End If
    End Sub

End Class
