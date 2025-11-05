Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Form2
    Dim db As New DbConn()
    Private _customerData As Dictionary(Of String, String)
    Private isNewLoan As Boolean = True  ' track if loan is newly added

    ' ========================= CONSTRUCTOR =========================
    Public Sub New(Optional customerData As Dictionary(Of String, String) = Nothing)
        InitializeComponent()

        _customerData = customerData
        Me.WindowState = FormWindowState.Maximized

        ' Populate dropdowns
        cboLoanType.Items.Clear()
        cboLoanType.Items.AddRange(New String() {"Personal", "Business", "Emergency", "Education"})
        cboLoanType.SelectedIndex = 0

        cboStatus.Items.Clear()
        cboStatus.Items.AddRange(New String() {"Active", "Paid", "Inactive", "Stopped"})
        cboStatus.SelectedIndex = 0

        cboPaymentFrequency.Items.Clear()
        cboPaymentFrequency.Items.AddRange(New String() {"Monthly", "Quarterly", "Yearly"})
        cboPaymentFrequency.SelectedIndex = 0

        txtMonthlyPayment.Text = "₱0.00"
        lblTotalPayable.Text = "₱0.00"

        ' ======== COLLATERAL COMBOBOX ========
        cboCollateral.Items.Clear()
        cboCollateral.Items.AddRange(New String() {
    "Laptop",
    "Cellphone",
    "Motorcycle",
    "Bicycle",
    "Tablet",
    "Appliance (TV, Fridge, etc.)",
    "School Equipment",
    "Gadget",
    "Watch",
    "Camera",
    "Others"
})
        cboCollateral.SelectedIndex = 0
        cboPaymentFrequency.SelectedIndex = 0

        ' === Add event handlers for validation ===
        AddHandler cboStatus.SelectedIndexChanged, AddressOf cboStatus_SelectedIndexChanged
        AddHandler cboCollateral.SelectedIndexChanged, AddressOf cboCollateral_SelectedIndexChanged

        ' DataGridView setup
        With dgvLoans
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
        End With

        ' Default dates
        dtpLoanDate.Value = DateTime.Now
        dtpDueDate.Value = dtpLoanDate.Value.AddMonths(1)

        LoadCustomers()
        If _customerData IsNot Nothing Then PopulateCustomerData()
        LoadLoans()

        ' Auto-update handlers
        AddHandler txtLoanAmount.TextChanged, AddressOf CalculateMonthlyPayment
        AddHandler txtInterestRate.TextChanged, AddressOf CalculateMonthlyPayment
        AddHandler cboPaymentFrequency.SelectedIndexChanged, AddressOf cboPaymentFrequency_Changed
        AddHandler dtpLoanDate.ValueChanged, AddressOf cboPaymentFrequency_Changed
    End Sub

    ' ========================= AUTO DUE DATE =========================
    Private Sub cboPaymentFrequency_Changed(sender As Object, e As EventArgs)
        If cboPaymentFrequency.SelectedItem Is Nothing Then Exit Sub
        Dim term As String = cboPaymentFrequency.SelectedItem.ToString().ToLower()

        If term = "monthly" Then
            dtpDueDate.Value = dtpLoanDate.Value.AddMonths(1)
        ElseIf term = "yearly" Then
            dtpDueDate.Value = dtpLoanDate.Value.AddYears(1)
        End If

        CalculateMonthlyPayment()
    End Sub

    ' ========================= LOAD CUSTOMERS =========================
    Private Sub LoadCustomers()
        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim query As String = "SELECT Customer_ID, Fullname FROM Customer"
            Dim da As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            cboCustomer.DataSource = dt
            cboCustomer.DisplayMember = "Fullname"
            cboCustomer.ValueMember = "Customer_ID"
            cboCustomer.SelectedIndex = -1
        End Using
    End Sub

    ' ========================= POPULATE CUSTOMER =========================
    Private Sub PopulateCustomerData()
        If _customerData IsNot Nothing Then
            Dim customerID As String = _customerData("CustomerID")
            For i As Integer = 0 To cboCustomer.Items.Count - 1
                Dim row As DataRowView = DirectCast(cboCustomer.Items(i), DataRowView)
                If row("Customer_ID").ToString() = customerID Then
                    cboCustomer.SelectedIndex = i
                    Exit For
                End If
            Next
        End If
    End Sub

    ' ========================= VALIDATION =========================
    Private Function ValidateFields() As Boolean
        If cboCustomer.SelectedValue Is Nothing OrElse String.IsNullOrWhiteSpace(cboCustomer.Text) Then
            MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim loanAmount As Decimal
        If String.IsNullOrWhiteSpace(txtLoanAmount.Text) OrElse Not Decimal.TryParse(txtLoanAmount.Text.Trim(), loanAmount) OrElse loanAmount <= 0D Then
            MessageBox.Show("Please enter a valid loan amount greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLoanAmount.Focus()
            Return False
        End If

        Dim interestRate As Decimal
        Dim interestText As String = txtInterestRate.Text.Replace("%", "").Trim()
        If String.IsNullOrWhiteSpace(interestText) OrElse Not Decimal.TryParse(interestText, interestRate) OrElse interestRate < 0D Then
            MessageBox.Show("Please enter a valid interest rate (0 or greater).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtInterestRate.Focus()
            Return False
        End If

        Return True
    End Function

    ' ========================= DUPLICATE CHECK =========================
    Private Function IsDuplicateLoan(customerID As Integer) As Boolean
        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim query As String = "
                SELECT COUNT(*) 
                FROM loan_transactions 
                WHERE CustomerID = @CustomerID 
                AND Status = 'Active'"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@CustomerID", customerID)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    ' ========================= ADD LOAN =========================
    Private Sub btnAddLoan_Click(sender As Object, e As EventArgs) Handles btnAddLoan.Click
        If Not ValidateFields() Then Exit Sub

        Dim customerID As Integer = Convert.ToInt32(cboCustomer.SelectedValue)
        If IsDuplicateLoan(customerID) Then
            MessageBox.Show("This customer already has an active loan. Cannot add another until it is fully paid.",
                            "Duplicate Loan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()

            ' Insert new loan
            Dim query As String = "
    INSERT INTO loan_transactions
    (CustomerID, LoanType, LoanAmount, InterestRate, LoanDate, DueDate, Status, Collateral)
    VALUES (@CustomerID, @LoanType, @LoanAmount, @InterestRate, @LoanDate, @DueDate, @Status, @Collateral)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@CustomerID", cboCustomer.SelectedValue)
                cmd.Parameters.AddWithValue("@LoanType", cboLoanType.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@LoanAmount", txtLoanAmount.Text.Trim())
                cmd.Parameters.AddWithValue("@InterestRate", txtInterestRate.Text.Trim().Replace("%", ""))
                cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value)
                cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value)
                cmd.Parameters.AddWithValue("@Status", cboStatus.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@Collateral", cboCollateral.SelectedItem.ToString())
                cmd.ExecuteNonQuery()
            End Using

            ' ======== AUTO GENERATE LOAN SCHEDULE ========
            Dim lastInsertId As Integer
            Using idCmd As New MySqlCommand("SELECT LAST_INSERT_ID()", conn)
                lastInsertId = Convert.ToInt32(idCmd.ExecuteScalar())
            End Using

            ' Assume 12 monthly payments (adjustable)
            Dim months As Integer = If(cboPaymentFrequency.Text.ToLower() = "yearly", 12, 12)
            Dim loanAmount As Decimal = Convert.ToDecimal(txtLoanAmount.Text.Trim())
            Dim interestRate As Decimal = Convert.ToDecimal(txtInterestRate.Text.Trim().Replace("%", "")) / 100D
            Dim totalPayable As Decimal = loanAmount + (loanAmount * interestRate)
            Dim monthlyPayment As Decimal = totalPayable / months
            Dim dueDate As Date = dtpLoanDate.Value

            For i As Integer = 1 To months
                dueDate = dueDate.AddMonths(1)
                Dim scheduleQuery As String = "
                    INSERT INTO loan_schedule 
                    (TransactionID, InstallmentNo, DueDate, AmountToPay, AmountPaid, Balance, PaymentStatus)
                    VALUES (@TransactionID, @InstallmentNo, @DueDate, @AmountToPay, 0, @Balance, 'Unpaid')"
                Using schedCmd As New MySqlCommand(scheduleQuery, conn)
                    schedCmd.Parameters.AddWithValue("@TransactionID", lastInsertId)
                    schedCmd.Parameters.AddWithValue("@InstallmentNo", i)
                    schedCmd.Parameters.AddWithValue("@DueDate", dueDate)
                    schedCmd.Parameters.AddWithValue("@AmountToPay", monthlyPayment)
                    schedCmd.Parameters.AddWithValue("@Balance", totalPayable - (monthlyPayment * (i - 1)))
                    schedCmd.ExecuteNonQuery()
                End Using
            Next
        End Using

        MessageBox.Show("Loan added successfully with generated schedule!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadLoans()
        ClearFields()
    End Sub

    ' ========================= UPDATE LOAN =========================
    Private Sub btnUpdateLoan_Click(sender As Object, e As EventArgs) Handles btnUpdateLoan.Click
        If dgvLoans.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a loan record to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim query As String = "
            UPDATE loan_transactions 
            SET LoanType=@LoanType, LoanAmount=@LoanAmount, InterestRate=@InterestRate, 
                LoanDate=@LoanDate, DueDate=@DueDate, Status=@Status, Collateral=@Collateral  
            WHERE TransactionID=@TransactionID"
            Using cmd As New MySqlCommand(query, conn)
                Dim row As DataGridViewRow = dgvLoans.SelectedRows(0)
                cmd.Parameters.AddWithValue("@TransactionID", row.Cells("TransactionID").Value)
                cmd.Parameters.AddWithValue("@LoanType", cboLoanType.Text)
                cmd.Parameters.AddWithValue("@LoanAmount", txtLoanAmount.Text)
                cmd.Parameters.AddWithValue("@InterestRate", txtInterestRate.Text.Replace("%", ""))
                cmd.Parameters.AddWithValue("@LoanDate", dtpLoanDate.Value)
                cmd.Parameters.AddWithValue("@DueDate", dtpDueDate.Value)
                cmd.Parameters.AddWithValue("@Status", cboStatus.Text)

                ' ✅ FIX: Always get selected text, even if selection is not committed yet
                Dim collateralValue As String = ""
                If Not String.IsNullOrWhiteSpace(cboCollateral.Text) Then
                    collateralValue = cboCollateral.Text.Trim()
                Else
                    collateralValue = "N/A"
                End If

                cmd.Parameters.AddWithValue("@Collateral", collateralValue)



                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Loan updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
        LoadLoans()
    End Sub


    ' ========================= DELETE LOAN =========================
    Private Sub btnRemoveLoan_Click(sender As Object, e As EventArgs) Handles btnRemoveLoan.Click
        If dgvLoans.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.")
            Exit Sub
        End If

        Dim loanID As String = dgvLoans.SelectedRows(0).Cells("TransactionID").Value.ToString()

        If MessageBox.Show("Are you sure you want to delete this record? It will be moved to history.", "Confirm Delete",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()

            Dim insertQuery As String = "
                INSERT INTO loan_history (TransactionID, Fullname, LoanType, LoanAmount, InterestRate, LoanDate, DueDate, Status) 
                SELECT t.TransactionID, c.Fullname, t.LoanType, t.LoanAmount, t.InterestRate, t.LoanDate, t.DueDate, t.Status
                FROM loan_transactions t
                INNER JOIN Customer c ON t.CustomerID = c.Customer_ID
                WHERE t.TransactionID=@LoanID"
            Using insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@LoanID", loanID)
                insertCmd.ExecuteNonQuery()
            End Using

            Dim deleteQuery As String = "DELETE FROM loan_transactions WHERE TransactionID=@LoanID"
            Using deleteCmd As New MySqlCommand(deleteQuery, conn)
                deleteCmd.Parameters.AddWithValue("@LoanID", loanID)
                deleteCmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record moved to history successfully!")
        LoadLoans()
        ClearFields()
    End Sub

    ' ========================= REFRESH =========================
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadLoans()
        MessageBox.Show("Loan records refreshed.", "Refreshed", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ========================= CLEAR FIELDS =========================
    Private Sub ClearFields()
        cboCustomer.SelectedIndex = -1
        cboLoanType.SelectedIndex = 0
        cboCollateral.SelectedIndex = 0
        txtLoanAmount.Clear()
        txtInterestRate.Clear()
        cboPaymentFrequency.SelectedIndex = 0
        cboStatus.SelectedIndex = 0
        txtMonthlyPayment.Text = "₱0.00"
        lblTotalPayable.Text = "₱0.00"
        dtpLoanDate.Value = DateTime.Now
        dtpDueDate.Value = dtpLoanDate.Value.AddMonths(1)
    End Sub
    ' ========================= STATUS COMBOBOX CHANGE =========================
    Private Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Optional: you can put custom logic here later
        ' For now, just prevent runtime errors
    End Sub


    ' ========================= COLLATERAL COMBOBOX CHANGE =========================
    Private Sub cboCollateral_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Example: show a text box for "Others" collateral
        If cboCollateral.Text = "Others" Then
            If Not Controls.ContainsKey("txtOtherCollateral") Then
                Dim txtOtherCollateral As New TextBox()
                txtOtherCollateral.Name = "txtOtherCollateral"
                txtOtherCollateral.Width = 200
                txtOtherCollateral.Location = New Point(cboCollateral.Left, cboCollateral.Bottom + 5)
                Me.Controls.Add(txtOtherCollateral)
            End If
            Controls("txtOtherCollateral").Visible = True
            Controls("txtOtherCollateral").BringToFront()
        Else
            If Controls.ContainsKey("txtOtherCollateral") Then
                Controls("txtOtherCollateral").Visible = False
            End If
        End If
    End Sub

    ' ========================= LOAD LOANS =========================
    Public Sub LoadLoans()
        If cboCustomer.SelectedValue Is Nothing Then Exit Sub
        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim query As String = "
                SELECT 
    t.TransactionID,
    c.Fullname,
    t.LoanType,
    t.LoanAmount,
    t.InterestRate,
    t.Collateral,
    t.LoanDate,
    t.DueDate,
    t.Status
                FROM loan_transactions t
                INNER JOIN Customer c ON t.CustomerID = c.Customer_ID
                WHERE t.CustomerID = @CustomerID"
            Dim da As New MySqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@CustomerID", cboCustomer.SelectedValue)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvLoans.Columns.Clear()
            dgvLoans.AutoGenerateColumns = True
            dgvLoans.DataSource = dt
            dgvLoans.Refresh()
        End Using
    End Sub

    ' ========================= FLEXIBLE INTEREST + AUTO PAYMENT =========================
    Private Sub CalculateMonthlyPayment()
        Try
            Dim loanAmount As Decimal
            Dim interestRate As Decimal
            Dim totalPayable As Decimal
            Dim monthlyPayment As Decimal
            Dim months As Integer

            ' Parse input safely
            If Not Decimal.TryParse(txtLoanAmount.Text.Trim(), loanAmount) Then
                loanAmount = 0
            End If

            ' ==================== AUTO INTEREST LOGIC ====================
            If Not txtInterestRate.Focused Then
                If loanAmount <= 5000 Then
                    txtInterestRate.Text = "10"
                ElseIf loanAmount <= 10000 Then
                    txtInterestRate.Text = "8"
                ElseIf loanAmount <= 20000 Then
                    txtInterestRate.Text = "7"
                ElseIf loanAmount <= 50000 Then
                    txtInterestRate.Text = "6"
                Else
                    txtInterestRate.Text = "5"
                End If
            End If

            ' Parse interest
            If Not Decimal.TryParse(txtInterestRate.Text.Replace("%", "").Trim(), interestRate) Then
                interestRate = 0
            End If

            ' Convert to decimal
            interestRate /= 100D

            ' Determine payment frequency
            Select Case cboPaymentFrequency.Text.ToLower()
                Case "monthly"
                    months = 1
                Case "quarterly"
                    months = 3
                Case "yearly"
                    months = 12
                Case Else
                    months = 1
            End Select

            ' Compute totals
            totalPayable = loanAmount + (loanAmount * interestRate)
            monthlyPayment = totalPayable / months

            ' Display formatted results
            lblTotalPayable.Text = "₱" & totalPayable.ToString("N2")
            txtMonthlyPayment.Text = "₱" & monthlyPayment.ToString("N2")

        Catch ex As Exception
            MessageBox.Show("Error calculating: " & ex.Message)
        End Try
    End Sub
    ' ========================= LIVE UPDATE WHILE TYPING =========================
    Private Sub txtLoanAmount_TextChanged(sender As Object, e As EventArgs) Handles txtLoanAmount.TextChanged
        CalculateMonthlyPayment()
    End Sub

    Private Sub txtInterestRate_TextChanged(sender As Object, e As EventArgs) Handles txtInterestRate.TextChanged
        CalculateMonthlyPayment()
    End Sub

    Private Sub cboPaymentFrequency_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPaymentFrequency.SelectedIndexChanged
        CalculateMonthlyPayment()
    End Sub


    ' ========================= BACK BUTTON =========================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If MessageBox.Show("Return to Customer Loan?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ' Check if Form1 is already open
            Dim f1 As Form1 = Nothing

            For Each openForm As Form In Application.OpenForms
                If TypeOf openForm Is Form1 Then
                    f1 = DirectCast(openForm, Form1)
                    Exit For
                End If
            Next

            ' If Form1 is not open, create a new one
            If f1 Is Nothing Then
                f1 = New Form1()
            End If

            f1.Show()
            Me.Close()  ' Use Close instead of Hide
        End If
    End Sub


    ' ========================= HISTORY =========================
    Private Sub btnHistory_Click(sender As Object, e As EventArgs) Handles btnHistory.Click
        Dim HistoryForm As New History()
        HistoryForm.Show()
        Me.Hide()
    End Sub

    ' ========================= PROCEED TO PAYMENT =========================
    Private Sub btnProceedPayment_Click(sender As Object, e As EventArgs) Handles btnProceedPayment.Click
        If dgvLoadLoanSchedule.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a schedule row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedSchedule As DataGridViewRow = dgvLoadLoanSchedule.SelectedRows(0)

        ' Validate data
        If dgvLoans.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a loan record first.", "No Loan Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedLoan As DataGridViewRow = dgvLoans.SelectedRows(0)
        Dim loanID As Integer = Convert.ToInt32(selectedLoan.Cells("TransactionID").Value)

        ' Get schedule info
        Dim installmentNo As Integer = Convert.ToInt32(selectedSchedule.Cells("InstallmentNo").Value)
        Dim dueDate As Date = Convert.ToDateTime(selectedSchedule.Cells("DueDate").Value)
        Dim amountToPay As Decimal = Convert.ToDecimal(selectedSchedule.Cells("AmountToPay").Value)
        Dim balance As Decimal = Convert.ToDecimal(selectedSchedule.Cells("Balance").Value)

        ' Open PaymentForm
        Dim payForm As New PaymentForm()
        payForm.ParentFormRef = Me
        payForm.LoanID = loanID
        payForm.InstallmentNo = installmentNo
        payForm.DueDate = dueDate
        payForm.AmountDue = amountToPay
        payForm.Balance = balance

        payForm.Show()
        Me.Hide()
    End Sub
    ' ========================= REFRESH SPECIFIC SCHEDULE =========================
    Public Sub RefreshScheduleAfterPayment(loanID As Integer)
        LoadLoanSchedule(loanID)
        LoadLoans() ' also refresh main loan table
    End Sub



    ' ========================= DGV CLICK =========================
    Private Sub dgvLoans_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLoans.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLoans.Rows(e.RowIndex)

            If dgvLoans.Columns.Contains("TransactionID") AndAlso Not IsDBNull(row.Cells("TransactionID").Value) Then
                Dim transactionID As Integer = Convert.ToInt32(row.Cells("TransactionID").Value)
                LoadLoanSchedule(transactionID)
            End If

            If dgvLoans.Columns.Contains("Fullname") AndAlso Not IsDBNull(row.Cells("Fullname").Value) Then
                cboCustomer.Text = row.Cells("Fullname").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("LoanType") AndAlso Not IsDBNull(row.Cells("LoanType").Value) Then
                cboLoanType.Text = row.Cells("LoanType").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("LoanAmount") AndAlso Not IsDBNull(row.Cells("LoanAmount").Value) Then
                txtLoanAmount.Text = row.Cells("LoanAmount").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("InterestRate") AndAlso Not IsDBNull(row.Cells("InterestRate").Value) Then
                txtInterestRate.Text = row.Cells("InterestRate").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("Collateral") AndAlso Not IsDBNull(row.Cells("Collateral").Value) Then
                cboCollateral.Text = row.Cells("Collateral").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("Status") AndAlso Not IsDBNull(row.Cells("Status").Value) Then
                cboStatus.Text = row.Cells("Status").Value.ToString()
            End If

            If dgvLoans.Columns.Contains("LoanDate") AndAlso Not IsDBNull(row.Cells("LoanDate").Value) Then
                dtpLoanDate.Value = Convert.ToDateTime(row.Cells("LoanDate").Value)
            End If

            If dgvLoans.Columns.Contains("DueDate") AndAlso Not IsDBNull(row.Cells("DueDate").Value) Then
                dtpDueDate.Value = Convert.ToDateTime(row.Cells("DueDate").Value)
            End If
        End If
    End Sub

    ' ========================= LOAD LOAN SCHEDULE =========================
    ' ========================= UPDATE SCHEDULE AFTER PAYMENT =========================
    Public Sub UpdateScheduleStatus(loanID As Integer, installmentNo As Integer)
        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String = "
                UPDATE loan_schedule 
                SET PaymentStatus = 'Paid'
                WHERE TransactionID = @LoanID AND InstallmentNo = @InstallmentNo"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@LoanID", loanID)
                    cmd.Parameters.AddWithValue("@InstallmentNo", installmentNo)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' ✅ Refresh after payment
            RefreshScheduleAfterPayment(loanID)
        Catch ex As Exception
            MessageBox.Show("Error updating schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadLoanSchedule(transactionID As Integer)
        Using conn As MySqlConnection = db.GetConnection()
            conn.Open()
            Dim query As String = "
                SELECT InstallmentNo, DueDate, AmountToPay, AmountPaid, Balance, PaymentStatus
                FROM loan_schedule
                WHERE TransactionID = @TransactionID
                ORDER BY InstallmentNo ASC"
            Dim da As New MySqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@TransactionID", transactionID)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvLoadLoanSchedule.DataSource = dt
        End Using

    End Sub

    ' ========================= WHEN FORM2 IS SHOWN =========================
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        LoadLoans()   ' ✅ Refresh loan records every time Form2 reopens
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub dgvLoadLoanSchedule_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLoadLoanSchedule.CellDoubleClick
        ' Ignore header clicks
        If e.RowIndex < 0 Then Exit Sub

        Try
            ' If no loan is selected, auto-select the first one
            If dgvLoans.SelectedRows.Count = 0 AndAlso dgvLoans.Rows.Count > 0 Then
                dgvLoans.Rows(0).Selected = True
            End If

            ' Make sure there’s still a selected loan
            If dgvLoans.SelectedRows.Count = 0 Then
                MessageBox.Show("No loan record found to link this schedule.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Get selected schedule row
            Dim selectedRow As DataGridViewRow = dgvLoadLoanSchedule.Rows(e.RowIndex)
            selectedRow.Selected = True  ' ✅ Auto-select the row you double-clicked

            ' Extract data from schedule
            Dim installmentNo As Integer = Convert.ToInt32(selectedRow.Cells("InstallmentNo").Value)
            Dim dueDate As Date = Convert.ToDateTime(selectedRow.Cells("DueDate").Value)
            Dim amountToPay As Decimal = Convert.ToDecimal(selectedRow.Cells("AmountToPay").Value)
            Dim balance As Decimal = Convert.ToDecimal(selectedRow.Cells("Balance").Value)

            ' Get loan ID
            Dim selectedLoan As DataGridViewRow = dgvLoans.SelectedRows(0)
            Dim loanID As Integer = Convert.ToInt32(selectedLoan.Cells("TransactionID").Value)

            ' Open PaymentForm
            Dim payForm As New PaymentForm()
            payForm.ParentFormRef = Me
            payForm.LoanID = loanID
            payForm.InstallmentNo = installmentNo
            payForm.DueDate = dueDate
            payForm.AmountDue = amountToPay
            payForm.Balance = balance

            payForm.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Error opening payment form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
