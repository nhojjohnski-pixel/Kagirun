Imports MySql.Data.MySqlClient

Public Class DbConn
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=localhost;userid=root;password=;database=loan record system")
    End Function
End Class