Imports MySql.Data.MySqlClient

Public Class History
    Dim db As New DbConn()
    Dim dt As New DataTable() '==== ADDED: Store table globally for filtering ====

    ' ====================== LOAD HISTORY RECORDS ======================
    Private Sub History_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHistory()
    End Sub

    Private Sub LoadHistory(Optional ByVal filter As String = "")
        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()

            ' ==== CHANGED: Added WHERE condition for filtering ====
            Dim query As String = "
                SELECT TransactionID, Fullname, LoanType, LoanAmount, InterestRate, LoanDate, DueDate, Status
                FROM loan_history"

            If Not String.IsNullOrEmpty(filter) Then
                query &= " WHERE Fullname LIKE @Filter"
            End If

            Using da As New MySqlDataAdapter(query, conn)
                da.SelectCommand.Parameters.AddWithValue("@Filter", "%" & filter & "%")
                dt = New DataTable()
                da.Fill(dt)
                dgvHistory.DataSource = dt
            End Using
        End Using
    End Sub

    ' ====================== RESTORE RECORD ======================
    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        If dgvHistory.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to restore.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = dgvHistory.SelectedRows(0)
        Dim transactionID As Integer = Convert.ToInt32(selectedRow.Cells("TransactionID").Value)

        If MessageBox.Show("Restore this record back to active loans? (It will stay in history)", "Confirm Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()

            ' Copy record from history to loan_transactions (but do not delete)
            Dim insertQuery As String = "
                INSERT INTO loan_transactions (CustomerID, LoanType, LoanAmount, InterestRate, LoanDate, DueDate, Status)
                SELECT c.Customer_ID, h.LoanType, h.LoanAmount, h.InterestRate, h.LoanDate, h.DueDate, 'Active'
                FROM loan_history h
                INNER JOIN Customer c ON h.Fullname = c.Fullname
                WHERE h.TransactionID = @TransactionID"
            Using insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@TransactionID", transactionID)
                insertCmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record restored successfully (kept in history)!", "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadHistory()
    End Sub

    ' ====================== DELETE RECORD PERMANENTLY ======================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvHistory.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = dgvHistory.SelectedRows(0)
        Dim transactionID As Integer = Convert.ToInt32(selectedRow.Cells("TransactionID").Value)

        If MessageBox.Show("Are you sure you want to permanently delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim deleteQuery As String = "DELETE FROM loan_history WHERE TransactionID = @TransactionID"
            Using cmd As New MySqlCommand(deleteQuery, conn)
                cmd.Parameters.AddWithValue("@TransactionID", transactionID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record deleted permanently.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadHistory()
    End Sub

    ' ====================== BACK BUTTON ======================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim f2 As New Form2()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub dgvHistory_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellContentClick
    End Sub

    ' ====================== SEARCH (Live Filter) ======================
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ' Live filter: filter DataGridView while typing
        Dim searchValue As String = txtSearch.Text.Trim()

        If dt IsNot Nothing Then
            Dim dv As DataView = dt.DefaultView
            dv.RowFilter = String.Format("Fullname LIKE '%{0}%'", searchValue.Replace("'", "''"))
            dgvHistory.DataSource = dv
        End If
    End Sub

    ' ====================== SEARCH BUTTON ======================
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchValue As String = txtSearch.Text.Trim()
        LoadHistory(searchValue)
    End Sub

    ' ====================== CLEAR SEARCH BUTTON ======================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSearch.Clear()
        LoadHistory()
    End Sub

End Class
