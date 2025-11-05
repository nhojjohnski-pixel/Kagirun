Imports MySql.Data.MySqlClient

Public Class DbConn
    Private connectionString As String = "server=127.0.0.1;userid=root;password=;database=loan record system;"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function
End Class
