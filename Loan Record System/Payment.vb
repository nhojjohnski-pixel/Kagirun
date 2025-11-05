Imports MySql.Data.MySqlClient
Imports Loan_Record_System

Public Class PaymentForm

    ' ======== RECEIVED FROM FORM2 ========
    Public Property ParentFormRef As Form2
    Public Property LoanID As Integer
    Public Property InstallmentNo As Integer
    Public Property DueDate As Date
    Public Property AmountDue As Decimal
    Public Property Balance As Decimal

    ' ======== DATABASE CONNECTION ========
    Private db As New DbConn()

    ' ========================= FORM LOAD =========================
    Private Sub PaymentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Display data in textboxes
            txtLoanID.Text = LoanID.ToString()
            txtDuedate.Text = DueDate.ToShortDateString()
            txtAmounttoPay.Text = "₱" & AmountDue.ToString("N2")
            txtBalance.Text = Balance.ToString("N2")

            LoadPaymentHistory()
        Catch ex As Exception
            MessageBox.Show("Error loading payment form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================= LOAD PAYMENT HISTORY =========================
    Private Sub LoadPaymentHistory()
        Try
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Dim query As String =
                    "SELECT Payment_ID, TransactionID, Payment_Date, Amount_Paid, Remaining_Balance, Status 
                     FROM payments 
                     WHERE TransactionID = @LoanID 
                     ORDER BY Payment_Date DESC"


                Using da As New MySqlDataAdapter(query, conn)
                    da.SelectCommand.Parameters.AddWithValue("@LoanID", LoanID)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvPayments.DataSource = dt
                End Using
            End Using

            With dgvPayments
                .ReadOnly = True
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .RowHeadersVisible = False
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End With
        Catch ex As Exception
            MessageBox.Show("Error loading payment history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================= PAY BUTTON =========================
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Try
            ' Validate payment input
            Dim paymentAmount As Decimal
            If String.IsNullOrWhiteSpace(txtPaymentAmount.Text) OrElse
                Not Decimal.TryParse(txtPaymentAmount.Text, paymentAmount) Then

                MessageBox.Show("Please enter a valid payment amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If paymentAmount <= 0 OrElse paymentAmount > Balance Then
                MessageBox.Show("Payment amount must be greater than 0 and not exceed the balance.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Calculate new balance
            Dim newBalance As Decimal = Balance - paymentAmount

            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()

                ' Insert new payment record
                Dim insertQuery As String =
                   "INSERT INTO payments (TransactionID, Due_Date, Payment_Date, Amount_Due, Amount_Paid, Remaining_Balance, Status)
                    VALUES (@LoanID, @Due_Date, @Payment_Date, @Amount_Due, @Amount_Paid, @Remaining_Balance, @Status)"

                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@LoanID", LoanID)
                    cmd.Parameters.AddWithValue("@Due_Date", DueDate)
                    cmd.Parameters.AddWithValue("@Payment_Date", DateTime.Now)
                    cmd.Parameters.AddWithValue("@Amount_Due", AmountDue)
                    cmd.Parameters.AddWithValue("@Amount_Paid", paymentAmount)
                    cmd.Parameters.AddWithValue("@Remaining_Balance", newBalance)
                    cmd.Parameters.AddWithValue("@Status", If(newBalance <= 0, "Paid", "Active"))
                    cmd.ExecuteNonQuery()
                End Using

                ' Update main loan balance
                Dim updateLoan As String =
                   "UPDATE loan_transactions 
 SET LoanAmount = @NewBalance, Status = @Status 
 WHERE TransactionID = @LoanID"

                Using cmd2 As New MySqlCommand(updateLoan, conn)
                    cmd2.Parameters.AddWithValue("@NewBalance", newBalance)
                    cmd2.Parameters.AddWithValue("@Status", If(newBalance <= 0, "Paid", "Active"))
                    cmd2.Parameters.AddWithValue("@LoanID", LoanID)
                    cmd2.ExecuteNonQuery()
                End Using ' === Check if all schedules are paid ===
                Dim checkQuery As String =
                    "SELECT COUNT(*) FROM loan_schedule WHERE TransactionID = @LoanID AND PaymentStatus <> 'Paid'"
                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@LoanID", LoanID)
                    Dim unpaidCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If unpaidCount = 0 Then
                        ' All schedules are paid, mark loan as fully paid
                        Dim markPaidQuery As String =
                            "UPDATE loan_transactions SET Status = 'Paid' WHERE TransactionID = @LoanID"
                        Using markPaidCmd As New MySqlCommand(markPaidQuery, conn)
                            markPaidCmd.Parameters.AddWithValue("@LoanID", LoanID)
                            markPaidCmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using

            End Using  ' ✅ this closes your main "Using conn"                                 so this is the code that i should put?


            MessageBox.Show("Payment successfully recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' ✅ Mark this installment as paid in Form2
            If ParentFormRef IsNot Nothing Then
                ParentFormRef.UpdateScheduleStatus(LoanID, InstallmentNo)
            End If

            ' Refresh UI
            Balance = newBalance
            txtBalance.Text = newBalance.ToString("N2")
            txtPaymentAmount.Clear()
            LoadPaymentHistory()

        Catch ex As Exception
            MessageBox.Show("Error during payment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================= BACK BUTTON =========================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            If MessageBox.Show("Return to Loan Transactions?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                If ParentFormRef IsNot Nothing Then
                    ParentFormRef.LoadLoans()      ' ✅ Refresh Form2 data
                    ParentFormRef.Show()           ' ✅ Show Form2 again
                    ParentFormRef.BringToFront()   ' ✅ Bring to front
                End If
                Me.Close()                         ' ✅ Close PaymentForm
            End If
        Catch ex As Exception
            MessageBox.Show("Error returning to previous form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================= WHEN PAYMENTFORM IS SHOWN =========================
    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        ' ✅ Call LoadLoans only if ParentFormRef is set
        If ParentFormRef IsNot Nothing Then
            ParentFormRef.LoadLoans()
        End If
    End Sub

End Class
