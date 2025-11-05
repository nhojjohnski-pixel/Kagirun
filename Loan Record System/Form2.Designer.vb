<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblLoanTypeID = New System.Windows.Forms.Label()
        Me.lblTypeofLoan = New System.Windows.Forms.Label()
        Me.lblInterestRate = New System.Windows.Forms.Label()
        Me.lblTermMonths = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboCollateral = New System.Windows.Forms.ComboBox()
        Me.lblCollateral = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboPaymentFrequency = New System.Windows.Forms.ComboBox()
        Me.txtMonthlyPayment = New System.Windows.Forms.TextBox()
        Me.lblMonthlyPayment = New System.Windows.Forms.Label()
        Me.btnChangeStatus = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboStatus = New System.Windows.Forms.ComboBox()
        Me.cboLoanType = New System.Windows.Forms.ComboBox()
        Me.lblTotalPayable = New System.Windows.Forms.Label()
        Me.lblLoanType = New System.Windows.Forms.Label()
        Me.dtpLoanDate = New System.Windows.Forms.DateTimePicker()
        Me.txtInterestRate = New System.Windows.Forms.TextBox()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.cboCustomer = New System.Windows.Forms.ComboBox()
        Me.txtLoanType = New System.Windows.Forms.TextBox()
        Me.dgvLoans = New System.Windows.Forms.DataGridView()
        Me.btnAddLoan = New System.Windows.Forms.Button()
        Me.btnUpdateLoan = New System.Windows.Forms.Button()
        Me.btnRemoveLoan = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dgvLoadLoanSchedule = New System.Windows.Forms.DataGridView()
        Me.btnHistory = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnProceedPayment = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvLoans, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvLoadLoanSchedule, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblLoanTypeID
        '
        Me.lblLoanTypeID.AutoSize = True
        Me.lblLoanTypeID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanTypeID.Location = New System.Drawing.Point(24, 17)
        Me.lblLoanTypeID.Name = "lblLoanTypeID"
        Me.lblLoanTypeID.Size = New System.Drawing.Size(127, 18)
        Me.lblLoanTypeID.TabIndex = 0
        Me.lblLoanTypeID.Text = "Select Customer :"
        '
        'lblTypeofLoan
        '
        Me.lblTypeofLoan.AutoSize = True
        Me.lblTypeofLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTypeofLoan.Location = New System.Drawing.Point(40, 70)
        Me.lblTypeofLoan.Name = "lblTypeofLoan"
        Me.lblTypeofLoan.Size = New System.Drawing.Size(104, 18)
        Me.lblTypeofLoan.TabIndex = 1
        Me.lblTypeofLoan.Text = "Loan Amount :"
        '
        'lblInterestRate
        '
        Me.lblInterestRate.AutoSize = True
        Me.lblInterestRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInterestRate.Location = New System.Drawing.Point(44, 259)
        Me.lblInterestRate.Name = "lblInterestRate"
        Me.lblInterestRate.Size = New System.Drawing.Size(99, 18)
        Me.lblInterestRate.TabIndex = 2
        Me.lblInterestRate.Text = "Interest Rate :"
        '
        'lblTermMonths
        '
        Me.lblTermMonths.AutoSize = True
        Me.lblTermMonths.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTermMonths.Location = New System.Drawing.Point(59, 366)
        Me.lblTermMonths.Name = "lblTermMonths"
        Me.lblTermMonths.Size = New System.Drawing.Size(84, 18)
        Me.lblTermMonths.TabIndex = 3
        Me.lblTermMonths.Text = "Loan Date :"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(65, 392)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(78, 18)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Due Date :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboCollateral)
        Me.GroupBox1.Controls.Add(Me.lblCollateral)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cboPaymentFrequency)
        Me.GroupBox1.Controls.Add(Me.txtMonthlyPayment)
        Me.GroupBox1.Controls.Add(Me.lblMonthlyPayment)
        Me.GroupBox1.Controls.Add(Me.btnChangeStatus)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cboStatus)
        Me.GroupBox1.Controls.Add(Me.cboLoanType)
        Me.GroupBox1.Controls.Add(Me.lblTotalPayable)
        Me.GroupBox1.Controls.Add(Me.lblLoanType)
        Me.GroupBox1.Controls.Add(Me.dtpLoanDate)
        Me.GroupBox1.Controls.Add(Me.txtInterestRate)
        Me.GroupBox1.Controls.Add(Me.dtpDueDate)
        Me.GroupBox1.Controls.Add(Me.txtLoanAmount)
        Me.GroupBox1.Controls.Add(Me.lblLoanTypeID)
        Me.GroupBox1.Controls.Add(Me.lblTypeofLoan)
        Me.GroupBox1.Controls.Add(Me.cboCustomer)
        Me.GroupBox1.Controls.Add(Me.lblInterestRate)
        Me.GroupBox1.Controls.Add(Me.lblTermMonths)
        Me.GroupBox1.Controls.Add(Me.lblStatus)
        Me.GroupBox1.Location = New System.Drawing.Point(-1, 64)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(397, 435)
        Me.GroupBox1.TabIndex = 13
        Me.GroupBox1.TabStop = False
        '
        'cboCollateral
        '
        Me.cboCollateral.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCollateral.FormattingEnabled = True
        Me.cboCollateral.Location = New System.Drawing.Point(164, 177)
        Me.cboCollateral.Name = "cboCollateral"
        Me.cboCollateral.Size = New System.Drawing.Size(198, 24)
        Me.cboCollateral.TabIndex = 31
        '
        'lblCollateral
        '
        Me.lblCollateral.AutoSize = True
        Me.lblCollateral.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCollateral.Location = New System.Drawing.Point(65, 180)
        Me.lblCollateral.Name = "lblCollateral"
        Me.lblCollateral.Size = New System.Drawing.Size(78, 18)
        Me.lblCollateral.TabIndex = 30
        Me.lblCollateral.Text = "Collateral :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(30, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(113, 18)
        Me.Label2.TabIndex = 29
        Me.Label2.Text = "Payment Term :"
        '
        'cboPaymentFrequency
        '
        Me.cboPaymentFrequency.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPaymentFrequency.ForeColor = System.Drawing.SystemColors.WindowText
        Me.cboPaymentFrequency.FormattingEnabled = True
        Me.cboPaymentFrequency.Items.AddRange(New Object() {"Yearly", "", "", "Quarterly", "", "", "Monthly"})
        Me.cboPaymentFrequency.Location = New System.Drawing.Point(164, 114)
        Me.cboPaymentFrequency.Name = "cboPaymentFrequency"
        Me.cboPaymentFrequency.Size = New System.Drawing.Size(200, 24)
        Me.cboPaymentFrequency.TabIndex = 28
        '
        'txtMonthlyPayment
        '
        Me.txtMonthlyPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonthlyPayment.Location = New System.Drawing.Point(164, 292)
        Me.txtMonthlyPayment.Name = "txtMonthlyPayment"
        Me.txtMonthlyPayment.Size = New System.Drawing.Size(200, 24)
        Me.txtMonthlyPayment.TabIndex = 27
        '
        'lblMonthlyPayment
        '
        Me.lblMonthlyPayment.AutoSize = True
        Me.lblMonthlyPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMonthlyPayment.Location = New System.Drawing.Point(14, 298)
        Me.lblMonthlyPayment.Name = "lblMonthlyPayment"
        Me.lblMonthlyPayment.Size = New System.Drawing.Size(130, 18)
        Me.lblMonthlyPayment.TabIndex = 25
        Me.lblMonthlyPayment.Text = "Monthly Payment :"
        '
        'btnChangeStatus
        '
        Me.btnChangeStatus.Location = New System.Drawing.Point(289, 331)
        Me.btnChangeStatus.Name = "btnChangeStatus"
        Me.btnChangeStatus.Size = New System.Drawing.Size(75, 23)
        Me.btnChangeStatus.TabIndex = 25
        Me.btnChangeStatus.Text = "Change Status"
        Me.btnChangeStatus.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(85, 336)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 18)
        Me.Label1.TabIndex = 26
        Me.Label1.Text = "Status :"
        '
        'cboStatus
        '
        Me.cboStatus.FormattingEnabled = True
        Me.cboStatus.Items.AddRange(New Object() {"Active", "", "", "Inactive", "", "", "Paid", "", "", "Stopped"})
        Me.cboStatus.Location = New System.Drawing.Point(162, 333)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(121, 21)
        Me.cboStatus.TabIndex = 25
        '
        'cboLoanType
        '
        Me.cboLoanType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboLoanType.FormattingEnabled = True
        Me.cboLoanType.Items.AddRange(New Object() {"Personal Loan", "Business Loan", "Emergency Loan", "Educational Loan"})
        Me.cboLoanType.Location = New System.Drawing.Point(162, 210)
        Me.cboLoanType.Name = "cboLoanType"
        Me.cboLoanType.Size = New System.Drawing.Size(200, 26)
        Me.cboLoanType.TabIndex = 25
        '
        'lblTotalPayable
        '
        Me.lblTotalPayable.AutoSize = True
        Me.lblTotalPayable.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblTotalPayable.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPayable.Location = New System.Drawing.Point(161, 91)
        Me.lblTotalPayable.Name = "lblTotalPayable"
        Me.lblTotalPayable.Size = New System.Drawing.Size(155, 18)
        Me.lblTotalPayable.TabIndex = 23
        Me.lblTotalPayable.Text = "Amount to Pay : ₱0.00"
        '
        'lblLoanType
        '
        Me.lblLoanType.AutoSize = True
        Me.lblLoanType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanType.Location = New System.Drawing.Point(59, 218)
        Me.lblLoanType.Name = "lblLoanType"
        Me.lblLoanType.Size = New System.Drawing.Size(85, 18)
        Me.lblLoanType.TabIndex = 21
        Me.lblLoanType.Text = "Loan Type :"
        '
        'dtpLoanDate
        '
        Me.dtpLoanDate.Location = New System.Drawing.Point(162, 364)
        Me.dtpLoanDate.Name = "dtpLoanDate"
        Me.dtpLoanDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpLoanDate.TabIndex = 5
        '
        'txtInterestRate
        '
        Me.txtInterestRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInterestRate.Location = New System.Drawing.Point(162, 253)
        Me.txtInterestRate.Name = "txtInterestRate"
        Me.txtInterestRate.Size = New System.Drawing.Size(200, 24)
        Me.txtInterestRate.TabIndex = 20
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Location = New System.Drawing.Point(162, 390)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpDueDate.TabIndex = 6
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoanAmount.Location = New System.Drawing.Point(162, 64)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(200, 24)
        Me.txtLoanAmount.TabIndex = 21
        '
        'cboCustomer
        '
        Me.cboCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCustomer.FormattingEnabled = True
        Me.cboCustomer.Location = New System.Drawing.Point(162, 14)
        Me.cboCustomer.Name = "cboCustomer"
        Me.cboCustomer.Size = New System.Drawing.Size(200, 26)
        Me.cboCustomer.TabIndex = 19
        '
        'txtLoanType
        '
        Me.txtLoanType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoanType.Location = New System.Drawing.Point(-1, 48)
        Me.txtLoanType.Name = "txtLoanType"
        Me.txtLoanType.Size = New System.Drawing.Size(397, 24)
        Me.txtLoanType.TabIndex = 22
        '
        'dgvLoans
        '
        Me.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLoans.BackgroundColor = System.Drawing.Color.Beige
        Me.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLoans.Location = New System.Drawing.Point(458, 81)
        Me.dgvLoans.Name = "dgvLoans"
        Me.dgvLoans.ReadOnly = True
        Me.dgvLoans.Size = New System.Drawing.Size(1118, 340)
        Me.dgvLoans.TabIndex = 14
        Me.dgvLoans.Tag = ""
        '
        'btnAddLoan
        '
        Me.btnAddLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddLoan.Location = New System.Drawing.Point(16, 19)
        Me.btnAddLoan.Name = "btnAddLoan"
        Me.btnAddLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnAddLoan.TabIndex = 15
        Me.btnAddLoan.Text = "Add"
        Me.btnAddLoan.UseVisualStyleBackColor = True
        '
        'btnUpdateLoan
        '
        Me.btnUpdateLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateLoan.Location = New System.Drawing.Point(125, 19)
        Me.btnUpdateLoan.Name = "btnUpdateLoan"
        Me.btnUpdateLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnUpdateLoan.TabIndex = 16
        Me.btnUpdateLoan.Text = "Update"
        Me.btnUpdateLoan.UseVisualStyleBackColor = True
        '
        'btnRemoveLoan
        '
        Me.btnRemoveLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveLoan.Location = New System.Drawing.Point(262, 19)
        Me.btnRemoveLoan.Name = "btnRemoveLoan"
        Me.btnRemoveLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnRemoveLoan.TabIndex = 17
        Me.btnRemoveLoan.Text = "Remove"
        Me.btnRemoveLoan.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnAddLoan)
        Me.GroupBox2.Controls.Add(Me.btnRemoveLoan)
        Me.GroupBox2.Controls.Add(Me.btnUpdateLoan)
        Me.GroupBox2.Location = New System.Drawing.Point(26, 505)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(370, 71)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(458, 20)
        Me.txtSearch.Multiline = True
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(208, 29)
        Me.txtSearch.TabIndex = 19
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(672, 20)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(86, 29)
        Me.btnSearch.TabIndex = 20
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(1318, 36)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(98, 36)
        Me.btnRefresh.TabIndex = 24
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'dgvLoadLoanSchedule
        '
        Me.dgvLoadLoanSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLoadLoanSchedule.BackgroundColor = System.Drawing.Color.Beige
        Me.dgvLoadLoanSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLoadLoanSchedule.Location = New System.Drawing.Point(458, 445)
        Me.dgvLoadLoanSchedule.Name = "dgvLoadLoanSchedule"
        Me.dgvLoadLoanSchedule.RowHeadersVisible = False
        Me.dgvLoadLoanSchedule.Size = New System.Drawing.Size(1118, 207)
        Me.dgvLoadLoanSchedule.TabIndex = 25
        '
        'btnHistory
        '
        Me.btnHistory.Location = New System.Drawing.Point(288, 582)
        Me.btnHistory.Name = "btnHistory"
        Me.btnHistory.Size = New System.Drawing.Size(108, 50)
        Me.btnHistory.TabIndex = 26
        Me.btnHistory.Text = "History"
        Me.btnHistory.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(455, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(159, 18)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Record Of Transaction"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(455, 424)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(106, 18)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Loan Schedule"
        '
        'btnProceedPayment
        '
        Me.btnProceedPayment.BackColor = System.Drawing.Color.LightGreen
        Me.btnProceedPayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProceedPayment.Location = New System.Drawing.Point(1351, 673)
        Me.btnProceedPayment.Name = "btnProceedPayment"
        Me.btnProceedPayment.Size = New System.Drawing.Size(225, 40)
        Me.btnProceedPayment.TabIndex = 32
        Me.btnProceedPayment.Text = "Proceed to Payment"
        Me.btnProceedPayment.UseVisualStyleBackColor = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.LightCoral
        Me.btnBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.Location = New System.Drawing.Point(11, 9)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(86, 31)
        Me.btnBack.TabIndex = 33
        Me.btnBack.Text = "Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.BackgroundImage = Global.Loan_Record_System.My.Resources.Resources.Screenshot_2025_10_13_005908
        Me.ClientSize = New System.Drawing.Size(1604, 805)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnProceedPayment)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnHistory)
        Me.Controls.Add(Me.dgvLoadLoanSchedule)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.txtLoanType)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.dgvLoans)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form2"
        Me.Text = "Loan Transaction"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvLoans, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvLoadLoanSchedule, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblLoanTypeID As Label
    Friend WithEvents lblTypeofLoan As Label
    Friend WithEvents lblInterestRate As Label
    Friend WithEvents lblTermMonths As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvLoans As DataGridView
    Friend WithEvents btnAddLoan As Button
    Friend WithEvents btnUpdateLoan As Button
    Friend WithEvents btnRemoveLoan As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cboCustomer As ComboBox
    Friend WithEvents txtInterestRate As TextBox
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents dtpLoanDate As DateTimePicker
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents lblLoanType As Label
    Friend WithEvents txtLoanType As TextBox
    Friend WithEvents lblTotalPayable As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents cboLoanType As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents btnChangeStatus As Button
    Friend WithEvents txtMonthlyPayment As TextBox
    Friend WithEvents lblMonthlyPayment As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cboPaymentFrequency As ComboBox
    Friend WithEvents dgvLoadLoanSchedule As DataGridView
    Friend WithEvents btnHistory As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblCollateral As Label
    Friend WithEvents btnProceedPayment As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents cboCollateral As ComboBox
End Class
