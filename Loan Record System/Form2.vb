Imports MySql.Data.MySqlClient

Public Class Form2

    Dim db As New DbConn()

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As MySqlConnection = (New DbConn).GetConnection()
            conn.Open()
            Dim query As String = "SELECT Customer_ID, Fullname FROM customer"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cboCustomer.DataSource = dt
            cboCustomer.DisplayMember = "Fullname"
            cboCustomer.ValueMember = "Customer_ID"
        End Using

        LoadLoans()
    End Sub

    Private Sub btnAddLoan_Click(sender As Object, e As EventArgs) Handles btnAddLoan.Click
        If Not ValidateFields() Then Exit Sub

        Using conn As MySqlConnection = (New DbConn).GetConnection()
            conn.Open()

            ' Check kung existing record na pareho lahat ng fields
            Dim checkQuery As String = "SELECT COUNT(*) FROM loan_transactions 
                                    WHERE CustomerID=@CustomerID AND LoanAmount=@LoanAmount 
                                    AND InterestRate=@InterestRate AND LoanDate=@LoanDate 
                                    AND DueDate=@DueDate"
            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@CustomerID", cboCustomer.SelectedValue)
                checkCmd.Parameters.AddWithValue("@LoanAmount", txtLoanAmount.Text.Trim())
                checkCmd.Parameters.AddWithValue("@InterestRate", txtInterestRate.Text.Trim())
                checkCmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value)
                checkCmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value)

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If count > 0 Then
                    MessageBox.Show("Duplicate record detected. Cannot add.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            ' Insert new record
            Dim query As String = "INSERT INTO loan_transactions (CustomerID, LoanAmount, InterestRate, LoanDate, DueDate, Status) 
                               VALUES (@CustomerID, @LoanAmount, @InterestRate, @LoanDate, @DueDate, 'Active')"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@CustomerID", cboCustomer.SelectedValue)
                cmd.Parameters.AddWithValue("@LoanAmount", txtLoanAmount.Text.Trim())
                cmd.Parameters.AddWithValue("@InterestRate", txtInterestRate.Text.Trim())
                cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value)
                cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record Added Successfully!")
        LoadLoans()
        ClearFields()
    End Sub

    Private Sub LoadLoans()
        Using conn As MySqlConnection = (New DbConn).GetConnection()
            conn.Open()
            Dim query As String = "SELECT t.TransactionID, c.Fullname, t.LoanAmount, t.InterestRate, t.LoanDate, t.DueDate, t.Status
                               FROM loan_transactions t
                               INNER JOIN customer c ON t.CustomerID = c.Customer_ID"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvLoans.DataSource = dt
        End Using
    End Sub

    Private Sub btnUpdateLoan_Click(sender As Object, e As EventArgs) Handles btnUpdateLoan.Click
        If dgvLoans.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to update.")
            Exit Sub
        End If

        Dim loanID As String = dgvLoans.SelectedRows(0).Cells("TransactionID").Value.ToString()

        Using conn As MySqlConnection = (New DbConn).GetConnection()
            conn.Open()

            ' Kunin old record
            Dim oldQuery As String = "SELECT LoanAmount, InterestRate, LoanDate, DueDate FROM loan_transactions WHERE TransactionID=@LoanID"
            Dim oldValues As New Dictionary(Of String, Object)

            Using oldCmd As New MySqlCommand(oldQuery, conn)
                oldCmd.Parameters.AddWithValue("@LoanID", loanID)
                Using reader As MySqlDataReader = oldCmd.ExecuteReader()
                    If reader.Read() Then
                        oldValues("LoanAmount") = reader("LoanAmount").ToString()
                        oldValues("InterestRate") = reader("InterestRate").ToString()
                        oldValues("LoanDate") = reader("LoanDate").ToString()
                        oldValues("DueDate") = reader("DueDate").ToString()
                    End If
                End Using
            End Using

            ' Compare with new values
            If oldValues("LoanAmount") = txtLoanAmount.Text.Trim() AndAlso
           oldValues("InterestRate") = txtInterestRate.Text.Trim() AndAlso
           oldValues("LoanDate") = dtpLoanDate.Value.ToString() AndAlso
           oldValues("DueDate") = dtpDueDate.Value.ToString() Then
                MessageBox.Show("No changes detected in the record.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Update query
            Dim query As String = "UPDATE loan_transactions 
                               SET LoanAmount=@LoanAmount, InterestRate=@InterestRate, LoanDate=@LoanDate, DueDate=@DueDate 
                               WHERE TransactionID=@LoanID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@LoanAmount", txtLoanAmount.Text.Trim())
                cmd.Parameters.AddWithValue("@InterestRate", txtInterestRate.Text.Trim())
                cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value)
                cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value)
                cmd.Parameters.AddWithValue("@LoanID", loanID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record Updated Successfully!")
        LoadLoans()
        ClearFields()
    End Sub

    Private Sub btnDeleteLoan_Click(sender As Object, e As EventArgs) Handles btnDeleteLoan.Click
        If dgvLoans.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.")
            Exit Sub
        End If

        Dim loanID As String = dgvLoans.SelectedRows(0).Cells("TransactionID").Value.ToString()

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then Exit Sub

        Using conn As MySqlConnection = (New DbConn).GetConnection()
            conn.Open()
            Dim query As String = "DELETE FROM loan_transactions WHERE TransactionID=@LoanID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@LoanID", loanID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record Deleted Successfully!")
        LoadLoans()
        ClearFields()
    End Sub

    Private Sub dgvLoans_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLoans.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLoans.Rows(e.RowIndex)

            ' Fullname (ComboBox)
            If Not IsDBNull(row.Cells("Fullname").Value) AndAlso row.Cells("Fullname").Value IsNot Nothing Then
                cboCustomer.Text = row.Cells("Fullname").Value.ToString()
            Else
                cboCustomer.Text = ""
            End If

            ' LoanAmount
            If Not IsDBNull(row.Cells("LoanAmount").Value) AndAlso row.Cells("LoanAmount").Value IsNot Nothing Then
                txtLoanAmount.Text = row.Cells("LoanAmount").Value.ToString()
            Else
                txtLoanAmount.Text = "0"
            End If

            ' InterestRate
            If Not IsDBNull(row.Cells("InterestRate").Value) AndAlso row.Cells("InterestRate").Value IsNot Nothing Then
                txtInterestRate.Text = row.Cells("InterestRate").Value.ToString()
            Else
                txtInterestRate.Text = "0"
            End If

            ' LoanDate
            If Not IsDBNull(row.Cells("LoanDate").Value) AndAlso row.Cells("LoanDate").Value IsNot Nothing Then
                dtpLoanDate.Value = Convert.ToDateTime(row.Cells("LoanDate").Value)
            Else
                dtpLoanDate.Value = Date.Now
            End If

            ' DueDate
            If Not IsDBNull(row.Cells("DueDate").Value) AndAlso row.Cells("DueDate").Value IsNot Nothing Then
                dtpDueDate.Value = Convert.ToDateTime(row.Cells("DueDate").Value)
            Else
                dtpDueDate.Value = Date.Now
            End If
        End If
    End Sub

    Private Sub ClearFields()
        cboCustomer.SelectedIndex = -1
        txtLoanAmount.Clear()
        txtInterestRate.Clear()
        dtpLoanDate.Value = DateTime.Now
        dtpDueDate.Value = DateTime.Now
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchText As String = txtSearch.Text.Trim().ToLower()

        If String.IsNullOrEmpty(searchText) Then
            MessageBox.Show("Please enter a name to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim found As Boolean = False

        ' Loop sa rows ng DataGridView
        For Each row As DataGridViewRow In dgvLoans.Rows
            If row.Cells("Fullname").Value IsNot Nothing AndAlso
           row.Cells("Fullname").Value.ToString().ToLower().Contains(searchText) Then

                ' Highlight row
                row.Selected = True
                dgvLoans.FirstDisplayedScrollingRowIndex = row.Index
                found = True
            Else
                row.Selected = False
            End If
        Next

        If Not found Then
            MessageBox.Show("No records found for: " & searchText, "Search", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Function ValidateFields() As Boolean
        If String.IsNullOrWhiteSpace(cboCustomer.Text) OrElse
           String.IsNullOrWhiteSpace(txtLoanAmount.Text) OrElse
           String.IsNullOrWhiteSpace(txtInterestRate.Text) Then
            MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

End Class