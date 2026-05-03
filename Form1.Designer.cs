namespace LibraryManagementSystem
{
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
            groupBox1 = new GroupBox();
            txtAuthorName = new TextBox();
            lstAuthorBooks = new ListBox();
            btnGetBooks = new Button();
            txtAuthorId = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lblFeeResult = new Label();
            btnCalculateFee = new Button();
            numDaysLate = new NumericUpDown();
            label3 = new Label();
            cmbMemberType = new ComboBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            txtLogs = new TextBox();
            btnCheckout = new Button();
            label4 = new Label();
            cmbEligibleBooks = new ComboBox();
            btnLoadEligible = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.None;
            groupBox1.Controls.Add(txtAuthorName);
            groupBox1.Controls.Add(lstAuthorBooks);
            groupBox1.Controls.Add(btnGetBooks);
            groupBox1.Controls.Add(txtAuthorId);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 530);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Books by Author";
            // 
            // txtAuthorName
            // 
            txtAuthorName.Anchor = AnchorStyles.None;
            txtAuthorName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAuthorName.Location = new Point(13, 111);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.ReadOnly = true;
            txtAuthorName.Size = new Size(240, 25);
            txtAuthorName.TabIndex = 4;
            txtAuthorName.TextAlign = HorizontalAlignment.Center;
            // 
            // lstAuthorBooks
            // 
            lstAuthorBooks.Anchor = AnchorStyles.None;
            lstAuthorBooks.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstAuthorBooks.FormattingEnabled = true;
            lstAuthorBooks.Location = new Point(13, 144);
            lstAuthorBooks.Name = "lstAuthorBooks";
            lstAuthorBooks.Size = new Size(240, 361);
            lstAuthorBooks.TabIndex = 3;
            // 
            // btnGetBooks
            // 
            btnGetBooks.Anchor = AnchorStyles.None;
            btnGetBooks.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGetBooks.Location = new Point(74, 65);
            btnGetBooks.Name = "btnGetBooks";
            btnGetBooks.Size = new Size(123, 38);
            btnGetBooks.TabIndex = 2;
            btnGetBooks.Text = "Get Books";
            btnGetBooks.UseVisualStyleBackColor = true;
            btnGetBooks.Click += btnGetBooks_Click;
            // 
            // txtAuthorId
            // 
            txtAuthorId.Anchor = AnchorStyles.None;
            txtAuthorId.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAuthorId.Location = new Point(92, 30);
            txtAuthorId.Name = "txtAuthorId";
            txtAuthorId.Size = new Size(161, 25);
            txtAuthorId.TabIndex = 1;
            txtAuthorId.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 33);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 0;
            label1.Text = "Author ID:";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.None;
            groupBox2.Controls.Add(lblFeeResult);
            groupBox2.Controls.Add(btnCalculateFee);
            groupBox2.Controls.Add(numDaysLate);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cmbMemberType);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(288, 372);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(270, 174);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Late Fees";
            // 
            // lblFeeResult
            // 
            lblFeeResult.Anchor = AnchorStyles.None;
            lblFeeResult.AutoSize = true;
            lblFeeResult.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeeResult.Location = new Point(190, 118);
            lblFeeResult.Name = "lblFeeResult";
            lblFeeResult.Size = new Size(50, 21);
            lblFeeResult.TabIndex = 6;
            lblFeeResult.Text = "$0.00";
            // 
            // btnCalculateFee
            // 
            btnCalculateFee.Anchor = AnchorStyles.None;
            btnCalculateFee.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculateFee.Location = new Point(15, 110);
            btnCalculateFee.Name = "btnCalculateFee";
            btnCalculateFee.Size = new Size(137, 38);
            btnCalculateFee.TabIndex = 5;
            btnCalculateFee.Text = "Calculate Fee";
            btnCalculateFee.UseVisualStyleBackColor = true;
            btnCalculateFee.Click += btnCalculateFee_Click;
            // 
            // numDaysLate
            // 
            numDaysLate.Anchor = AnchorStyles.None;
            numDaysLate.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numDaysLate.Location = new Point(183, 62);
            numDaysLate.Name = "numDaysLate";
            numDaysLate.Size = new Size(70, 25);
            numDaysLate.TabIndex = 4;
            numDaysLate.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(183, 33);
            label3.Name = "label3";
            label3.Size = new Size(69, 17);
            label3.TabIndex = 3;
            label3.Text = "Days Late:";
            // 
            // cmbMemberType
            // 
            cmbMemberType.Anchor = AnchorStyles.None;
            cmbMemberType.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbMemberType.FormattingEnabled = true;
            cmbMemberType.Items.AddRange(new object[] { "Student", "Faculty" });
            cmbMemberType.Location = new Point(15, 62);
            cmbMemberType.Name = "cmbMemberType";
            cmbMemberType.Size = new Size(137, 25);
            cmbMemberType.TabIndex = 2;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 33);
            label2.Name = "label2";
            label2.Size = new Size(94, 17);
            label2.TabIndex = 1;
            label2.Text = "Member Type:";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.None;
            groupBox3.Controls.Add(txtLogs);
            groupBox3.Controls.Add(btnCheckout);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(cmbEligibleBooks);
            groupBox3.Controls.Add(btnLoadEligible);
            groupBox3.Location = new Point(288, 16);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(270, 350);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Checkout";
            // 
            // txtLogs
            // 
            txtLogs.Anchor = AnchorStyles.None;
            txtLogs.Location = new Point(24, 216);
            txtLogs.Multiline = true;
            txtLogs.Name = "txtLogs";
            txtLogs.ReadOnly = true;
            txtLogs.Size = new Size(223, 115);
            txtLogs.TabIndex = 10;
            // 
            // btnCheckout
            // 
            btnCheckout.Anchor = AnchorStyles.None;
            btnCheckout.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckout.Location = new Point(60, 159);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(150, 38);
            btnCheckout.TabIndex = 9;
            btnCheckout.Text = "Checkout Book";
            btnCheckout.UseVisualStyleBackColor = true;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(88, 92);
            label4.Name = "label4";
            label4.Size = new Size(94, 17);
            label4.TabIndex = 8;
            label4.Text = "Eligible Books:";
            // 
            // cmbEligibleBooks
            // 
            cmbEligibleBooks.Anchor = AnchorStyles.None;
            cmbEligibleBooks.FormattingEnabled = true;
            cmbEligibleBooks.Location = new Point(24, 118);
            cmbEligibleBooks.Name = "cmbEligibleBooks";
            cmbEligibleBooks.Size = new Size(223, 23);
            cmbEligibleBooks.TabIndex = 7;
            // 
            // btnLoadEligible
            // 
            btnLoadEligible.Anchor = AnchorStyles.None;
            btnLoadEligible.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadEligible.Location = new Point(60, 33);
            btnLoadEligible.Name = "btnLoadEligible";
            btnLoadEligible.Size = new Size(150, 38);
            btnLoadEligible.TabIndex = 6;
            btnLoadEligible.Text = "Load Eligible Books";
            btnLoadEligible.UseVisualStyleBackColor = true;
            btnLoadEligible.Click += btnLoadEligible_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(572, 561);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox txtAuthorId;
        private Label label1;
        private ListBox lstAuthorBooks;
        private Button btnGetBooks;
        private NumericUpDown numDaysLate;
        private Label label3;
        private ComboBox cmbMemberType;
        private Label label2;
        private Label lblFeeResult;
        private Button btnCalculateFee;
        private Button btnLoadEligible;
        private ComboBox cmbEligibleBooks;
        private Label label4;
        private TextBox txtLogs;
        private Button btnCheckout;
        private TextBox txtAuthorName;
    }
}
