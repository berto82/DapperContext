Imports BertoSoftware.Context.Tools

Public Class CustomContext
    Inherits DapperContextSqlServer

    Public Sub New(connectionString As String)
        MyBase.New(connectionString)
    End Sub

End Class
