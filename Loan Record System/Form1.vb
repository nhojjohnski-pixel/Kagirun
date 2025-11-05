Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Dim db As New DbConn()

    ' ---------------- LOAD DATA INTO DATAGRIDVIEW ----------------
    Private Sub LoadData()
        Using conn As MySqlConnection = db.GetConnection()
            Dim query As String = "SELECT * FROM Customer"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        End Using
        DataGridView1.ClearSelection()
    End Sub

    ' ---------------- CLEAR TEXTBOXES ----------------
    Private Sub ClearFields()
        txtCustomerID.Clear()
        txtFullName.Clear()
        txtAddress.Clear()
        txtContact.Clear()
        txtValidID.Clear()
        txtSearch.Clear()
    End Sub

    ' ---------------- VALIDATE USER INPUT ----------------
    Private Function ValidateFields() As Boolean
        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            MessageBox.Show("Fullname is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFullName.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtAddress.Text) Then
            MessageBox.Show("Address is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAddress.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtContact.Text) Then
            MessageBox.Show("Contact Number is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContact.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtValidID.Text) Then
            MessageBox.Show("Valid ID is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtValidID.Focus()
            Return False
        End If
        Return True
    End Function

    ' ---------------- FORM LOAD ----------------
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        Me.WindowState = FormWindowState.Maximized
    End Sub

    ' ---------------- LOAD BUTTON ----------------
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoadData.Click
        LoadData()
        ClearFields()
        MessageBox.Show("All records loaded successfully!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ---------------- SAVE BUTTON ----------------
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateFields() Then Exit Sub

        If Not String.IsNullOrWhiteSpace(txtCustomerID.Text) Then
            MessageBox.Show("Record already exists. Please use the UPDATE button instead.")
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO Customer (Fullname, Address, ContactNumber, ValidID) VALUES (@Fullname, @Address, @ContactNumber, @ValidID)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Fullname", txtFullName.Text)
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContact.Text)
                    cmd.Parameters.AddWithValue("@ValidID", txtValidID.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Record Saved!")
            LoadData()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Error saving record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- UPDATE BUTTON ----------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim idToUpdate As String = GetCustomerIDFromSelection()
        If String.IsNullOrWhiteSpace(idToUpdate) Then
            MessageBox.Show("Please select a record to update.")
            Exit Sub
        End If

        If Not ValidateFields() Then Exit Sub

        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()

                ' Check existing data
                Dim checkQuery As String = "SELECT Fullname, Address, ContactNumber, ValidID FROM Customer WHERE Customer_ID=@Customer_ID"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Customer_ID", idToUpdate)
                    Using reader As MySqlDataReader = checkCmd.ExecuteReader()
                        If reader.Read() Then
                            If reader("Fullname").ToString() = txtFullName.Text.Trim() AndAlso
                               reader("Address").ToString() = txtAddress.Text.Trim() AndAlso
                               reader("ContactNumber").ToString() = txtContact.Text.Trim() AndAlso
                               reader("ValidID").ToString() = txtValidID.Text.Trim() Then
                                MessageBox.Show("No changes detected in the record.")
                                Exit Sub
                            End If
                        End If
                    End Using
                End Using

                ' Update query
                Dim query As String = "UPDATE Customer SET Fullname=@Fullname, Address=@Address, ContactNumber=@ContactNumber, ValidID=@ValidID WHERE Customer_ID=@Customer_ID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Fullname", txtFullName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim())
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContact.Text.Trim())
                    cmd.Parameters.AddWithValue("@ValidID", txtValidID.Text.Trim())
                    cmd.Parameters.AddWithValue("@Customer_ID", idToUpdate)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Record Updated!")
            LoadData()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- DELETE BUTTON ----------------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim idToDelete As String = GetCustomerIDFromSelection()
        If String.IsNullOrWhiteSpace(idToDelete) Then
            MessageBox.Show("Please select a record to delete.")
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to delete this record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM Customer WHERE Customer_ID=@Customer_ID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Customer_ID", idToDelete)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Record deleted successfully.")
            LoadData()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Error while deleting: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------------- CLICK ROW TO FILL TEXTBOXES ----------------
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtCustomerID.Text = TryGetCellValueByNames(row, "Customer_ID", "ID")
            txtFullName.Text = If(row.Cells("Fullname").Value IsNot Nothing, row.Cells("Fullname").Value.ToString(), "")
            txtAddress.Text = If(row.Cells("Address").Value IsNot Nothing, row.Cells("Address").Value.ToString(), "")
            txtContact.Text = If(row.Cells("ContactNumber").Value IsNot Nothing, row.Cells("ContactNumber").Value.ToString(), "")
            txtValidID.Text = If(row.Cells("ValidID").Value IsNot Nothing, row.Cells("ValidID").Value.ToString(), "")
        End If
    End Sub

    ' ---------------- AUTO SEARCH WHILE TYPING (STARTS WITH) ----------------
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        PerformSearch(txtSearch.Text)
    End Sub

    Private Sub PerformSearch(keyword As String)
        Using conn As MySqlConnection = db.GetConnection()
            Dim query As String = "
                SELECT * FROM Customer
                WHERE Fullname LIKE @search COLLATE utf8mb4_general_ci
                OR Address LIKE @search COLLATE utf8mb4_general_ci
                OR ContactNumber LIKE @search COLLATE utf8mb4_general_ci
                OR ValidID LIKE @search COLLATE utf8mb4_general_ci"
            Dim adapter As New MySqlDataAdapter(query, conn)
            adapter.SelectCommand.Parameters.AddWithValue("@search", keyword & "%") ' STARTS WITH behavior
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        End Using
        DataGridView1.ClearSelection()
    End Sub

    ' ---------------- HELPER METHODS ----------------
    Private Function GetCustomerIDFromSelection() As String
        If Not String.IsNullOrWhiteSpace(txtCustomerID.Text) Then
            Return txtCustomerID.Text.Trim()
        End If
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim idVal As String = TryGetCellValueByNames(DataGridView1.CurrentRow, "Customer_ID", "ID")
            If Not String.IsNullOrWhiteSpace(idVal) Then
                Return idVal.Trim()
            End If
        End If
        Return String.Empty
    End Function

    Private Function TryGetCellValueByNames(row As DataGridViewRow, ParamArray names() As String) As String
        For Each name As String In names
            Dim idx As Integer = GetColumnIndexByName(name)
            If idx >= 0 Then
                Dim val = row.Cells(idx).Value
                If val IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(val.ToString()) Then
                    Return val.ToString()
                End If
            End If
        Next
        Return String.Empty
    End Function

    Private Function GetColumnIndexByName(columnName As String) As Integer
        If String.IsNullOrWhiteSpace(columnName) Then Return -1
        For Each col As DataGridViewColumn In DataGridView1.Columns
            If String.Equals(col.Name, columnName, StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(col.DataPropertyName, columnName, StringComparison.OrdinalIgnoreCase) Then
                Return col.Index
            End If
        Next
        Return -1
    End Function

    ' ---------------- PROCEED TO TRANSACTION ----------------
    Private Sub btnProceedTransaction_Click(sender As Object, e As EventArgs) Handles btnProceedTransaction.Click
        ' Get the selected customer's data
        Dim selectedCustomer As Dictionary(Of String, String) = GetSelectedCustomerData()

        If selectedCustomer IsNot Nothing Then
            ' Create an instance of Form2 (LoanForm) and pass the data
            Dim loanForm As New Form2(selectedCustomer) ' Assuming Form2 has a constructor that accepts customer data
            loanForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Please select a customer to proceed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ---------------- MENU ----------------
    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        If MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim loginForm As New Login()
            loginForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        If MessageBox.Show("Are you sure you want to exit the application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    '----------------GET SELECTED CUSTOMER DATA--------------------
    Private Function GetSelectedCustomerData() As Dictionary(Of String, String)
        If DataGridView1.CurrentRow IsNot Nothing Then
            Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
            Dim customerData As New Dictionary(Of String, String)()

            ' Assuming your DataGridView columns are named appropriately (e.g., "CustomerID", "FullName", etc.)
            customerData("CustomerID") = TryGetCellValueByNames(selectedRow, "Customer_ID", "ID")
            customerData("FullName") = If(selectedRow.Cells("Fullname").Value IsNot Nothing, selectedRow.Cells("Fullname").Value.ToString(), "")
            customerData("Address") = If(selectedRow.Cells("Address").Value IsNot Nothing, selectedRow.Cells("Address").Value.ToString(), "")
            customerData("ContactNumber") = If(selectedRow.Cells("ContactNumber").Value IsNot Nothing, selectedRow.Cells("ContactNumber").Value.ToString(), "")
            customerData("ValidID") = If(selectedRow.Cells("ValidID").Value IsNot Nothing, selectedRow.Cells("ValidID").Value.ToString(), "")

            Return customerData
        Else
            Return Nothing
        End If
    End Function

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class