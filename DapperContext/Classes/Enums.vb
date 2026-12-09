Namespace Context.Configuration
    Public Enum SettingFileMode
        ''' <summary>
        ''' Do not use any configuration file, use default settings
        ''' </summary>
        None
        ''' <summary>
        ''' Use app.config settings configuration file
        ''' </summary>
        NET4x
        ''' <summary>
        ''' Use appsettings.json configuration file
        ''' </summary>
        NETCore
    End Enum
End Namespace