Imports MySql.Data.MySqlClient

Public Class Login
    Dim db As New DbConn()

    ' ========================= CLEAR FIELDS =========================
    Public Sub ClearFields()
        txtUsername.Clear()
        txtPassword.Clear()
        chkShowPassword.Checked = False
        txtPassword.UseSystemPasswordChar = True
        txtUsername.Focus()
    End Sub

    ' ========================= FORM CLOSED =========================
    Private Sub Login_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    ' ========================= FORM LOAD =========================
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        ClearFields()

        ' Hide message label at startup
        lblMessage.Visible = False
    End Sub

    ' ========================= LOGIN BUTTON =========================
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Hide the message label on each new click
        lblMessage.Visible = False

        ' Validation for empty fields
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            lblMessage.Text = "Please enter both username and password."
            lblMessage.Visible = True
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String = "SELECT Username FROM User WHERE Username=@user AND Password=@pass LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())

                    Dim reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim uname As String = reader("Username").ToString()

                        ' Open Main Form
                        Dim mainForm As New Form1()
                        mainForm.Tag = uname
                        mainForm.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        lblMessage.Text = "Please enter the correct username or password."
                        lblMessage.Visible = True
                        ClearFields()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error logging in: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblMessage.Text = "A system error occurred while logging in."
            lblMessage.Visible = True
        End Try
    End Sub

    ' ========================= CANCEL BUTTON =========================
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Application.Exit()
    End Sub

    ' ========================= SHOW / HIDE PASSWORD =========================
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        If chkShowPassword.Checked Then
            txtPassword.UseSystemPasswordChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub
End Class
