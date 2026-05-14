namespace MzansiTechContractorsPayrollSystem;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.lblTitle = new Label();
        this.lblContractorName = new Label();
        this.lblHoursWorked = new Label();
        this.lblDependents = new Label();
        this.txtContractorName = new TextBox();
        this.txtHoursWorked = new TextBox();
        this.txtDependents = new TextBox();
        this.btnCalculatePay = new Button();
        this.btnReset = new Button();
        this.btnExit = new Button();
        this.lblGrossPay = new Label();
        this.lblUifDeduction = new Label();
        this.lblPayeDeduction = new Label();
        this.lblMembershipFee = new Label();
        this.lblTotalDeductions = new Label();
        this.lblNetPay = new Label();
        this.txtGrossPay = new TextBox();
        this.txtUifDeduction = new TextBox();
        this.txtPayeDeduction = new TextBox();
        this.txtMembershipFee = new TextBox();
        this.txtTotalDeductions = new TextBox();
        this.txtNetPay = new TextBox();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(17, 28, 153);
        this.ClientSize = new System.Drawing.Size(892, 389);
        this.Controls.Add(this.txtNetPay);
        this.Controls.Add(this.txtTotalDeductions);
        this.Controls.Add(this.txtMembershipFee);
        this.Controls.Add(this.txtPayeDeduction);
        this.Controls.Add(this.txtUifDeduction);
        this.Controls.Add(this.txtGrossPay);
        this.Controls.Add(this.lblNetPay);
        this.Controls.Add(this.lblTotalDeductions);
        this.Controls.Add(this.lblMembershipFee);
        this.Controls.Add(this.lblPayeDeduction);
        this.Controls.Add(this.lblUifDeduction);
        this.Controls.Add(this.lblGrossPay);
        this.Controls.Add(this.btnExit);
        this.Controls.Add(this.btnReset);
        this.Controls.Add(this.btnCalculatePay);
        this.Controls.Add(this.txtDependents);
        this.Controls.Add(this.txtHoursWorked);
        this.Controls.Add(this.txtContractorName);
        this.Controls.Add(this.lblDependents);
        this.Controls.Add(this.lblHoursWorked);
        this.Controls.Add(this.lblContractorName);
        this.Controls.Add(this.lblTitle);
        this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Mzansi Tech Contractors Payroll System";
        this.AcceptButton = this.btnCalculatePay;
        this.CancelButton = this.btnExit;
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(276, 27);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(339, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Mzansi Tech Contractors Payroll";
        this.lblContractorName.AutoSize = true;
        this.lblContractorName.ForeColor = System.Drawing.Color.White;
        this.lblContractorName.Location = new System.Drawing.Point(73, 98);
        this.lblContractorName.Name = "lblContractorName";
        this.lblContractorName.Size = new System.Drawing.Size(106, 17);
        this.lblContractorName.TabIndex = 1;
        this.lblContractorName.Text = "Contractor Name";
        this.lblHoursWorked.AutoSize = true;
        this.lblHoursWorked.ForeColor = System.Drawing.Color.White;
        this.lblHoursWorked.Location = new System.Drawing.Point(77, 144);
        this.lblHoursWorked.Name = "lblHoursWorked";
        this.lblHoursWorked.Size = new System.Drawing.Size(92, 17);
        this.lblHoursWorked.TabIndex = 2;
        this.lblHoursWorked.Text = "Hours Worked";
        this.lblDependents.AutoSize = true;
        this.lblDependents.ForeColor = System.Drawing.Color.White;
        this.lblDependents.Location = new System.Drawing.Point(38, 191);
        this.lblDependents.Name = "lblDependents";
        this.lblDependents.Size = new System.Drawing.Size(141, 17);
        this.lblDependents.TabIndex = 3;
        this.lblDependents.Text = "Number of Dependents";
        this.txtContractorName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtContractorName.Location = new System.Drawing.Point(194, 95);
        this.txtContractorName.Name = "txtContractorName";
        this.txtContractorName.Size = new System.Drawing.Size(190, 25);
        this.txtContractorName.TabIndex = 0;
        this.txtHoursWorked.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtHoursWorked.Location = new System.Drawing.Point(194, 141);
        this.txtHoursWorked.Name = "txtHoursWorked";
        this.txtHoursWorked.Size = new System.Drawing.Size(190, 25);
        this.txtHoursWorked.TabIndex = 1;
        this.txtDependents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDependents.Location = new System.Drawing.Point(194, 188);
        this.txtDependents.Name = "txtDependents";
        this.txtDependents.Size = new System.Drawing.Size(190, 25);
        this.txtDependents.TabIndex = 2;
        this.btnCalculatePay.BackColor = System.Drawing.Color.White;
        this.btnCalculatePay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCalculatePay.Location = new System.Drawing.Point(76, 254);
        this.btnCalculatePay.Name = "btnCalculatePay";
        this.btnCalculatePay.Size = new System.Drawing.Size(104, 31);
        this.btnCalculatePay.TabIndex = 3;
        this.btnCalculatePay.Text = "Calculate Pay";
        this.btnCalculatePay.UseVisualStyleBackColor = false;
        this.btnCalculatePay.Click += new System.EventHandler(this.btnCalculatePay_Click);
        this.btnReset.BackColor = System.Drawing.Color.White;
        this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReset.Location = new System.Drawing.Point(194, 254);
        this.btnReset.Name = "btnReset";
        this.btnReset.Size = new System.Drawing.Size(77, 31);
        this.btnReset.TabIndex = 4;
        this.btnReset.Text = "Reset";
        this.btnReset.UseVisualStyleBackColor = false;
        this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
        this.btnExit.BackColor = System.Drawing.Color.White;
        this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExit.Location = new System.Drawing.Point(285, 254);
        this.btnExit.Name = "btnExit";
        this.btnExit.Size = new System.Drawing.Size(72, 31);
        this.btnExit.TabIndex = 5;
        this.btnExit.Text = "Exit";
        this.btnExit.UseVisualStyleBackColor = false;
        this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
        this.lblGrossPay.AutoSize = true;
        this.lblGrossPay.ForeColor = System.Drawing.Color.White;
        this.lblGrossPay.Location = new System.Drawing.Point(546, 98);
        this.lblGrossPay.Name = "lblGrossPay";
        this.lblGrossPay.Size = new System.Drawing.Size(66, 17);
        this.lblGrossPay.TabIndex = 9;
        this.lblGrossPay.Text = "Gross Pay";
        this.lblUifDeduction.AutoSize = true;
        this.lblUifDeduction.ForeColor = System.Drawing.Color.White;
        this.lblUifDeduction.Location = new System.Drawing.Point(522, 133);
        this.lblUifDeduction.Name = "lblUifDeduction";
        this.lblUifDeduction.Size = new System.Drawing.Size(90, 17);
        this.lblUifDeduction.TabIndex = 10;
        this.lblUifDeduction.Text = "UIF Deduction";
        this.lblPayeDeduction.AutoSize = true;
        this.lblPayeDeduction.ForeColor = System.Drawing.Color.White;
        this.lblPayeDeduction.Location = new System.Drawing.Point(511, 168);
        this.lblPayeDeduction.Name = "lblPayeDeduction";
        this.lblPayeDeduction.Size = new System.Drawing.Size(101, 17);
        this.lblPayeDeduction.TabIndex = 11;
        this.lblPayeDeduction.Text = "PAYE Deduction";
        this.lblMembershipFee.AutoSize = true;
        this.lblMembershipFee.ForeColor = System.Drawing.Color.White;
        this.lblMembershipFee.Location = new System.Drawing.Point(513, 203);
        this.lblMembershipFee.Name = "lblMembershipFee";
        this.lblMembershipFee.Size = new System.Drawing.Size(99, 17);
        this.lblMembershipFee.TabIndex = 12;
        this.lblMembershipFee.Text = "Membership Fee";
        this.lblTotalDeductions.AutoSize = true;
        this.lblTotalDeductions.ForeColor = System.Drawing.Color.White;
        this.lblTotalDeductions.Location = new System.Drawing.Point(503, 238);
        this.lblTotalDeductions.Name = "lblTotalDeductions";
        this.lblTotalDeductions.Size = new System.Drawing.Size(109, 17);
        this.lblTotalDeductions.TabIndex = 13;
        this.lblTotalDeductions.Text = "Total Deductions";
        this.lblNetPay.AutoSize = true;
        this.lblNetPay.ForeColor = System.Drawing.Color.White;
        this.lblNetPay.Location = new System.Drawing.Point(559, 273);
        this.lblNetPay.Name = "lblNetPay";
        this.lblNetPay.Size = new System.Drawing.Size(53, 17);
        this.lblNetPay.TabIndex = 14;
        this.lblNetPay.Text = "Net Pay";
        this.txtGrossPay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtGrossPay.Location = new System.Drawing.Point(628, 95);
        this.txtGrossPay.Name = "txtGrossPay";
        this.txtGrossPay.ReadOnly = true;
        this.txtGrossPay.Size = new System.Drawing.Size(176, 25);
        this.txtGrossPay.TabIndex = 6;
        this.txtGrossPay.TabStop = false;
        this.txtGrossPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtUifDeduction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUifDeduction.Location = new System.Drawing.Point(628, 130);
        this.txtUifDeduction.Name = "txtUifDeduction";
        this.txtUifDeduction.ReadOnly = true;
        this.txtUifDeduction.Size = new System.Drawing.Size(176, 25);
        this.txtUifDeduction.TabIndex = 7;
        this.txtUifDeduction.TabStop = false;
        this.txtUifDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtPayeDeduction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPayeDeduction.Location = new System.Drawing.Point(628, 165);
        this.txtPayeDeduction.Name = "txtPayeDeduction";
        this.txtPayeDeduction.ReadOnly = true;
        this.txtPayeDeduction.Size = new System.Drawing.Size(176, 25);
        this.txtPayeDeduction.TabIndex = 8;
        this.txtPayeDeduction.TabStop = false;
        this.txtPayeDeduction.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtMembershipFee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtMembershipFee.Location = new System.Drawing.Point(628, 200);
        this.txtMembershipFee.Name = "txtMembershipFee";
        this.txtMembershipFee.ReadOnly = true;
        this.txtMembershipFee.Size = new System.Drawing.Size(176, 25);
        this.txtMembershipFee.TabIndex = 9;
        this.txtMembershipFee.TabStop = false;
        this.txtMembershipFee.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtTotalDeductions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtTotalDeductions.Location = new System.Drawing.Point(628, 235);
        this.txtTotalDeductions.Name = "txtTotalDeductions";
        this.txtTotalDeductions.ReadOnly = true;
        this.txtTotalDeductions.Size = new System.Drawing.Size(176, 25);
        this.txtTotalDeductions.TabIndex = 10;
        this.txtTotalDeductions.TabStop = false;
        this.txtTotalDeductions.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.txtNetPay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtNetPay.Location = new System.Drawing.Point(628, 270);
        this.txtNetPay.Name = "txtNetPay";
        this.txtNetPay.ReadOnly = true;
        this.txtNetPay.Size = new System.Drawing.Size(176, 25);
        this.txtNetPay.TabIndex = 11;
        this.txtNetPay.TabStop = false;
        this.txtNetPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblContractorName;
    private Label lblHoursWorked;
    private Label lblDependents;
    private TextBox txtContractorName;
    private TextBox txtHoursWorked;
    private TextBox txtDependents;
    private Button btnCalculatePay;
    private Button btnReset;
    private Button btnExit;
    private Label lblGrossPay;
    private Label lblUifDeduction;
    private Label lblPayeDeduction;
    private Label lblMembershipFee;
    private Label lblTotalDeductions;
    private Label lblNetPay;
    private TextBox txtGrossPay;
    private TextBox txtUifDeduction;
    private TextBox txtPayeDeduction;
    private TextBox txtMembershipFee;
    private TextBox txtTotalDeductions;
    private TextBox txtNetPay;
}
