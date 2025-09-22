Imports MySql.Data.MySqlClient

Public Class Login
    Dim db As New DbConn()

    ' ✅ Clear all fields
    Public Sub ClearFields()
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtPassword.UseSystemPasswordChar = True
        txtUsername.Focus()
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ClearFields()
    End Sub

    ' ✅ LOGIN BUTTON
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String = "SELECT username, role FROM users WHERE username=@user AND password=@pass LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim()) ' ⚠ plain text muna (pwede i-hash later)

                    Dim reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim uname As String = reader("username").ToString()
                        Dim role As String = reader("role").ToString()

                        ' ✅ Open Main Form
                        Dim mainForm As New Form1()
                        mainForm.Tag = uname & "|" & role
                        mainForm.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        ClearFields()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error logging in: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ CANCEL BUTTON
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Application.Exit()
    End Sub

    ' ✅ SHOW / HIDE PASSWORD
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        If chkShowPassword.Checked Then
            txtPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub
End Class