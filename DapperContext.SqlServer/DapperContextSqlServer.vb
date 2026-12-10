Imports System.Data.Common
Imports Dapper
Imports Microsoft.Data.SqlClient

Namespace Context.Tools
    Public Class DapperContextSqlServer
        Inherits DapperContext

        Public Sub New()
            Try
                Me.Connection = New SqlConnection
                Me.Connection.ConnectionString = CreateConnectionString()
                Me.Connect()
            Catch ex As Exception
                Throw
            End Try

        End Sub

        Public Sub New(connectionString As String)
            Try
                Me.Connection = New SqlConnection()
                Me.Connection.ConnectionString = CreateConnectionString(connectionString)
                Me.Connect()
            Catch ex As Exception
                Throw
            End Try
        End Sub

        ''' <summary>
        ''' Check if the database exists.
        ''' </summary>
        ''' <param name="dbName">The name of the database to check.</param>
        ''' <returns>True if the database exists, otherwise False.</returns>
        ''' <remarks>Uses information_schema to check for the existence of the database.</remarks>
        Public Overrides Function DatabaseExist(dbName As String) As Boolean
            Try
                Return Me.Connection.Query(Of String)("SELECT name FROM master.sys.databases WHERE name = @p0", New With {.p0 = dbName}).Count > 0
            Catch ex As Exception
                Throw
            End Try

            Return False

        End Function

        Private Function CreateConnectionString() As String
            Return CreateConnectionString(String.Empty)
        End Function

        Private Function CreateConnectionString(connectionString As String) As String

            Dim cnString As String = String.Empty

            If String.IsNullOrEmpty(connectionString) Then
                cnString = GetConnectionString()
            Else
                cnString = connectionString
            End If

            Dim cnStringBuilder As New DbConnectionStringBuilder
            cnStringBuilder.ConnectionString = cnString

            Dim efConnectionString As Object = Nothing

            If cnStringBuilder.TryGetValue("provider connection string", efConnectionString) = True Then
                cnStringBuilder.ConnectionString = CStr(efConnectionString)
            End If

            If cnStringBuilder.ContainsKey("TrustServerCertificate") = False Then
                cnStringBuilder.Add("TrustServerCertificate", True)
            End If

            Return cnStringBuilder.ConnectionString

        End Function

    End Class
End Namespace