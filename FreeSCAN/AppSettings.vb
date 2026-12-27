Option Strict Off
Option Explicit On
Imports System.Collections.Generic

''' <summary>
''' Portable replacement for the Microsoft.VisualBasic.Interaction GetSetting /
''' SaveSetting / DeleteSetting functions (which store values in the Windows
''' registry under "HKCU\Software\VB and VBA Program Settings").
'''
''' Values are kept in simple INI-style files under the user's Application Data
''' folder (Windows: %APPDATA%\FreeSCAN\<app>.ini; Linux/macOS: the .NET
''' equivalent folder), so application settings survive unchanged when this code
''' is ported to modern .NET and run cross-platform - no registry dependency.
'''
''' Method signatures mirror Microsoft.VisualBasic.Interaction so call sites are
''' drop-in: GetSetting(app, section, key[, default]), SaveSetting(app, section,
''' key, value), DeleteSetting(app, section[, key]).
''' </summary>
Public Module AppSettings

    Private ReadOnly StoreLock As New Object()
    ' cache: appname(lower) -> sectionname(lower) -> key(lower) -> value (as stored string)
    Private ReadOnly Cache As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))(StringComparer.OrdinalIgnoreCase)

    Private ReadOnly Utf8NoBom As New System.Text.UTF8Encoding(False)
    Private ReadOnly CrLf As String = Char.ConvertFromUtf32(13) & Char.ConvertFromUtf32(10)

    ''' <summary>
    ''' Returns the stored value for a key, or defaultValue if the key does not exist.
    ''' Mirrors Microsoft.VisualBasic.Interaction.GetSetting: the 3-argument form
    ''' returns an empty string for missing keys.
    ''' </summary>
    Public Function GetSetting(appname As String, sectionname As String, key As String, Optional defaultValue As Object = "") As Object
        SyncLock StoreLock
            Dim table As Dictionary(Of String, String) = GetOrLoadTable(appname, sectionname)
            Dim value As String
            If table.TryGetValue(key.ToLowerInvariant(), value) Then
                Return value
            End If
        End SyncLock
        Return defaultValue
    End Function

    ''' <summary>Stores a value (converted to its string form) for a key.</summary>
    Public Sub SaveSetting(appname As String, sectionname As String, key As String, setting As Object)
        SyncLock StoreLock
            Dim table As Dictionary(Of String, String) = GetOrLoadTable(appname, sectionname)
            table(key.ToLowerInvariant()) = ToStoredString(setting)
            Flush(appname)
        End SyncLock
    End Sub

    ''' <summary>
    ''' Deletes settings, mirroring Microsoft.VisualBasic.Interaction.DeleteSetting:
    ''' DeleteSetting(app, section) removes an entire section;
    ''' DeleteSetting(app, section, key) removes a single key.
    ''' </summary>
    Public Sub DeleteSetting(appname As String, sectionname As String, Optional key As String = Nothing)
        SyncLock StoreLock
            Dim table As Dictionary(Of String, String) = GetOrLoadTable(appname, sectionname) ' ensures the file is loaded into the cache first
            If key Is Nothing Then
                Cache(appname.ToLowerInvariant()).Remove(sectionname.ToLowerInvariant())
            Else
                table.Remove(key.ToLowerInvariant())
            End If
            Flush(appname)
        End SyncLock
    End Sub

    ' ---------------------------------------------------------------------
    ' internals (callers must hold StoreLock)
    ' ---------------------------------------------------------------------

    Private Function GetOrLoadTable(appname As String, sectionname As String) As Dictionary(Of String, String)
        Dim appKey As String = appname.ToLowerInvariant()
        If Not Cache.ContainsKey(appKey) Then
            Cache(appKey) = New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)
            LoadFile(appname)
        End If
        Dim sections As Dictionary(Of String, Dictionary(Of String, String)) = Cache(appKey)
        Dim secKey As String = sectionname.ToLowerInvariant()
        If Not sections.ContainsKey(secKey) Then
            sections(secKey) = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        End If
        Return sections(secKey)
    End Function

    Private Sub LoadFile(appname As String)
        Dim path As String = FilePath(appname)
        If Not System.IO.File.Exists(path) Then
            ' First use of this app name: on Windows, pull in legacy VB6/VB registry
            ' settings (HKCU\Software\VB and VBA Program Settings\<app>) as a one-time
            ' migration. If anything was migrated the cache is populated and the INI
            ' file now exists, so there is nothing left to read.
            TryMigrateFromRegistry(appname)
            Return
        End If
        Dim sections As Dictionary(Of String, Dictionary(Of String, String)) = Cache(appname.ToLowerInvariant())
        Dim current As Dictionary(Of String, String) = Nothing
        For Each rawLine As String In System.IO.File.ReadAllLines(path, Utf8NoBom)
            If rawLine.Length = 0 Then Continue For
            If rawLine(0) = "["c Then
                Dim closeBracket As Integer = rawLine.IndexOf("]"c)
                If closeBracket <= 1 Then Continue For
                Dim secName As String = rawLine.Substring(1, closeBracket - 1)
                Dim secKey As String = secName.ToLowerInvariant()
                If Not sections.ContainsKey(secKey) Then
                    sections(secKey) = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                End If
                current = sections(secKey)
            ElseIf rawLine(0) <> ";"c Then
                If current Is Nothing Then Continue For
                Dim eq As Integer = rawLine.IndexOf("="c)
                If eq <= 0 Then Continue For
                current(rawLine.Substring(0, eq).ToLowerInvariant()) = Unescape(rawLine.Substring(eq + 1))
            End If
        Next
    End Sub

    ''' <summary>
    ''' One-time migration of legacy VB6/VB registry settings written by the old
    ''' Microsoft.VisualBasic.Interaction GetSetting/SaveSetting calls
    ''' (HKCU\Software\VB and VBA Program Settings\<app>\<section>\<key>) into the
    ''' INI store. Runs only while the app's INI file does not exist yet; on
    ''' non-Windows platforms, or when no legacy data exists, this is a no-op.
    ''' Best effort: every failure is swallowed so settings access never breaks.
    ''' Returns True if legacy values were migrated (cache populated, file written).
    ''' </summary>
    Private Function TryMigrateFromRegistry(appname As String) As Boolean
        Try
            Dim basePath As String = "Software\VB and VBA Program Settings"
            Using appKey As Global.Microsoft.Win32.RegistryKey = Global.Microsoft.Win32.Registry.CurrentUser.OpenSubKey(basePath & "\" & appname)
                If appKey Is Nothing Then Return False
                Dim sections As Dictionary(Of String, Dictionary(Of String, String)) = Cache(appname.ToLowerInvariant())
                For Each secName As String In appKey.GetSubKeyNames()
                    Using secKey As Global.Microsoft.Win32.RegistryKey = appKey.OpenSubKey(secName)
                        If secKey Is Nothing Then Continue For
                        Dim secTable As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                        For Each valName As String In secKey.GetValueNames()
                            secTable(valName.ToLowerInvariant()) = ToStoredString(secKey.GetValue(valName))
                        Next
                        sections(secName.ToLowerInvariant()) = secTable
                    End Using
                Next
                Flush(appname)
                Return sections.Count > 0
            End Using
        Catch
            ' Migration is best effort; never let it break settings access.
            Return False
        End Try
    End Function

    Private Sub Flush(appname As String)
        Dim appKey As String = appname.ToLowerInvariant()
        If Not Cache.ContainsKey(appKey) Then Return
        Dim sb As New System.Text.StringBuilder()
        For Each sectionKvp As KeyValuePair(Of String, Dictionary(Of String, String)) In Cache(appKey)
            sb.Append("[").Append(sectionKvp.Key).Append("]").Append(CrLf)
            For Each valueKvp As KeyValuePair(Of String, String) In sectionKvp.Value
                sb.Append(valueKvp.Key).Append("=").Append(Escape(valueKvp.Value)).Append(CrLf)
            Next
        Next
        System.IO.File.WriteAllText(FilePath(appname), sb.ToString(), Utf8NoBom)
    End Sub

    Private Function FilePath(appname As String) As String
        Dim safe As String = appname
        For Each bad As Char In System.IO.Path.GetInvalidFileNameChars()
            safe = safe.Replace(bad.ToString(), "_")
        Next
        Dim dir As String = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FreeSCAN")
        System.IO.Directory.CreateDirectory(dir)
        Return System.IO.Path.Combine(dir, safe & ".ini")
    End Function

    Private Function ToStoredString(value As Object) As String
        If value Is Nothing Then Return ""
        Return value.ToString()
    End Function

    Private Function Escape(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Replace(Char.ConvertFromUtf32(13), "\r").Replace(Char.ConvertFromUtf32(10), "\n")
    End Function

    Private Function Unescape(value As String) As String
        If value Is Nothing Then Return ""
        Return value.Replace("\r", Char.ConvertFromUtf32(13)).Replace("\n", Char.ConvertFromUtf32(10))
    End Function

End Module