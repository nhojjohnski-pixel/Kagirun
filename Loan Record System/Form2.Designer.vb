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
        Me.lblLoanType = New System.Windows.Forms.Label()
        Me.txtLoanType = New System.Windows.Forms.TextBox()
        Me.dtpLoanDate = New System.Windows.Forms.DateTimePicker()
        Me.txtInterestRate = New System.Windows.Forms.TextBox()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.txtLoanAmount = New System.Windows.Forms.TextBox()
        Me.cboCustomer = New System.Windows.Forms.ComboBox()
        Me.dgvLoans = New System.Windows.Forms.DataGridView()
        Me.btnAddLoan = New System.Windows.Forms.Button()
        Me.btnUpdateLoan = New System.Windows.Forms.Button()
        Me.btnDeleteLoan = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvLoans, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblLoanTypeID
        '
        Me.lblLoanTypeID.AutoSize = True
        Me.lblLoanTypeID.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanTypeID.Location = New System.Drawing.Point(17, 33)
        Me.lblLoanTypeID.Name = "lblLoanTypeID"
        Me.lblLoanTypeID.Size = New System.Drawing.Size(127, 18)
        Me.lblLoanTypeID.TabIndex = 0
        Me.lblLoanTypeID.Text = "Select Customer :"
        '
        'lblTypeofLoan
        '
        Me.lblTypeofLoan.AutoSize = True
        Me.lblTypeofLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTypeofLoan.Location = New System.Drawing.Point(40, 82)
        Me.lblTypeofLoan.Name = "lblTypeofLoan"
        Me.lblTypeofLoan.Size = New System.Drawing.Size(104, 18)
        Me.lblTypeofLoan.TabIndex = 1
        Me.lblTypeofLoan.Text = "Loan Amount :"
        '
        'lblInterestRate
        '
        Me.lblInterestRate.AutoSize = True
        Me.lblInterestRate.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInterestRate.Location = New System.Drawing.Point(45, 187)
        Me.lblInterestRate.Name = "lblInterestRate"
        Me.lblInterestRate.Size = New System.Drawing.Size(99, 18)
        Me.lblInterestRate.TabIndex = 2
        Me.lblInterestRate.Text = "Interest Rate :"
        '
        'lblTermMonths
        '
        Me.lblTermMonths.AutoSize = True
        Me.lblTermMonths.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTermMonths.Location = New System.Drawing.Point(61, 242)
        Me.lblTermMonths.Name = "lblTermMonths"
        Me.lblTermMonths.Size = New System.Drawing.Size(84, 18)
        Me.lblTermMonths.TabIndex = 3
        Me.lblTermMonths.Text = "Loan Date :"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(66, 301)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(78, 18)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Due Date :"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblLoanType)
        Me.GroupBox1.Controls.Add(Me.txtLoanType)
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
        Me.GroupBox1.Location = New System.Drawing.Point(12, 61)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(475, 337)
        Me.GroupBox1.TabIndex = 13
        Me.GroupBox1.TabStop = False
        '
        'lblLoanType
        '
        Me.lblLoanType.AutoSize = True
        Me.lblLoanType.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoanType.Location = New System.Drawing.Point(55, 137)
        Me.lblLoanType.Name = "lblLoanType"
        Me.lblLoanType.Size = New System.Drawing.Size(85, 18)
        Me.lblLoanType.TabIndex = 21
        Me.lblLoanType.Text = "Loan Type :"
        '
        'txtLoanType
        '
        Me.txtLoanType.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoanType.Location = New System.Drawing.Point(162, 135)
        Me.txtLoanType.Name = "txtLoanType"
        Me.txtLoanType.Size = New System.Drawing.Size(200, 21)
        Me.txtLoanType.TabIndex = 22
        '
        'dtpLoanDate
        '
        Me.dtpLoanDate.Location = New System.Drawing.Point(162, 240)
        Me.dtpLoanDate.Name = "dtpLoanDate"
        Me.dtpLoanDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpLoanDate.TabIndex = 5
        '
        'txtInterestRate
        '
        Me.txtInterestRate.Location = New System.Drawing.Point(162, 185)
        Me.txtInterestRate.Name = "txtInterestRate"
        Me.txtInterestRate.Size = New System.Drawing.Size(200, 20)
        Me.txtInterestRate.TabIndex = 20
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Location = New System.Drawing.Point(162, 299)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpDueDate.TabIndex = 6
        '
        'txtLoanAmount
        '
        Me.txtLoanAmount.Location = New System.Drawing.Point(162, 80)
        Me.txtLoanAmount.Name = "txtLoanAmount"
        Me.txtLoanAmount.Size = New System.Drawing.Size(200, 20)
        Me.txtLoanAmount.TabIndex = 21
        '
        'cboCustomer
        '
        Me.cboCustomer.FormattingEnabled = True
        Me.cboCustomer.Location = New System.Drawing.Point(162, 30)
        Me.cboCustomer.Name = "cboCustomer"
        Me.cboCustomer.Size = New System.Drawing.Size(200, 21)
        Me.cboCustomer.TabIndex = 19
        '
        'dgvLoans
        '
        Me.dgvLoans.BackgroundColor = System.Drawing.Color.Beige
        Me.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLoans.Location = New System.Drawing.Point(493, 61)
        Me.dgvLoans.Name = "dgvLoans"
        Me.dgvLoans.ReadOnly = True
        Me.dgvLoans.Size = New System.Drawing.Size(745, 364)
        Me.dgvLoans.TabIndex = 14
        '
        'btnAddLoan
        '
        Me.btnAddLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddLoan.Location = New System.Drawing.Point(6, 10)
        Me.btnAddLoan.Name = "btnAddLoan"
        Me.btnAddLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnAddLoan.TabIndex = 15
        Me.btnAddLoan.Text = "Add"
        Me.btnAddLoan.UseVisualStyleBackColor = True
        '
        'btnUpdateLoan
        '
        Me.btnUpdateLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateLoan.Location = New System.Drawing.Point(109, 10)
        Me.btnUpdateLoan.Name = "btnUpdateLoan"
        Me.btnUpdateLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnUpdateLoan.TabIndex = 16
        Me.btnUpdateLoan.Text = "Update"
        Me.btnUpdateLoan.UseVisualStyleBackColor = True
        '
        'btnDeleteLoan
        '
        Me.btnDeleteLoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteLoan.Location = New System.Drawing.Point(240, 10)
        Me.btnDeleteLoan.Name = "btnDeleteLoan"
        Me.btnDeleteLoan.Size = New System.Drawing.Size(92, 31)
        Me.btnDeleteLoan.TabIndex = 17
        Me.btnDeleteLoan.Text = "Delete"
        Me.btnDeleteLoan.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnAddLoan)
        Me.GroupBox2.Controls.Add(Me.btnDeleteLoan)
        Me.GroupBox2.Controls.Add(Me.btnUpdateLoan)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 404)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(337, 47)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(493, 35)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(209, 20)
        Me.txtSearch.TabIndex = 19
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(708, 35)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(86, 20)
        Me.btnSearch.TabIndex = 20
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.ClientSize = New System.Drawing.Size(1281, 534)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.dgvLoans)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form2"
        Me.Text = "Loan Transaction"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvLoans, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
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
    Friend WithEvents btnDeleteLoan As Button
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
End Class
