namespace InvoiceTotal
{
    partial class frmInvoiceTotal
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
            label1 = new Label();
            txtSubtotal = new TextBox();
            label2 = new Label();
            txtDiscountPct = new TextBox();
            label3 = new Label();
            txtDiscountAmt = new TextBox();
            label4 = new Label();
            txtTotal = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            btnClear = new Button();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtAverageOfInvoices = new TextBox();
            txtTotalOfInvoices = new TextBox();
            txtEnterSubtotal = new TextBox();
            txtNumberOfInvoices = new TextBox();
            label8 = new Label();
            txtSmallestInvoice = new TextBox();
            txtLargestInvoice = new TextBox();
            label9 = new Label();
            label10 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 66);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "&Subtotal:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(127, 63);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(100, 23);
            txtSubtotal.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 95);
            label2.Name = "label2";
            label2.Size = new Size(100, 15);
            label2.TabIndex = 2;
            label2.Text = "Discount Percent:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDiscountPct
            // 
            txtDiscountPct.Location = new Point(127, 92);
            txtDiscountPct.Name = "txtDiscountPct";
            txtDiscountPct.ReadOnly = true;
            txtDiscountPct.Size = new Size(100, 23);
            txtDiscountPct.TabIndex = 3;
            txtDiscountPct.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 124);
            label3.Name = "label3";
            label3.Size = new Size(104, 15);
            label3.TabIndex = 4;
            label3.Text = "Discount Amount:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDiscountAmt
            // 
            txtDiscountAmt.Location = new Point(127, 121);
            txtDiscountAmt.Name = "txtDiscountAmt";
            txtDiscountAmt.ReadOnly = true;
            txtDiscountAmt.Size = new Size(100, 23);
            txtDiscountAmt.TabIndex = 5;
            txtDiscountAmt.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 153);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 6;
            label4.Text = "Total:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(127, 153);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 7;
            txtTotal.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(303, 188);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "&Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(485, 188);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(395, 188);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(285, 32);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 9;
            label5.Text = "Number of Invoices:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(285, 61);
            label6.Name = "label6";
            label6.Size = new Size(96, 15);
            label6.TabIndex = 10;
            label6.Text = "Total of invoices:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(286, 95);
            label7.Name = "label7";
            label7.Size = new Size(113, 15);
            label7.TabIndex = 11;
            label7.Text = "Average of invoices:";
            // 
            // txtAverageOfInvoices
            // 
            txtAverageOfInvoices.Location = new Point(430, 92);
            txtAverageOfInvoices.Name = "txtAverageOfInvoices";
            txtAverageOfInvoices.ReadOnly = true;
            txtAverageOfInvoices.Size = new Size(100, 23);
            txtAverageOfInvoices.TabIndex = 12;
            // 
            // txtTotalOfInvoices
            // 
            txtTotalOfInvoices.Location = new Point(430, 58);
            txtTotalOfInvoices.Name = "txtTotalOfInvoices";
            txtTotalOfInvoices.ReadOnly = true;
            txtTotalOfInvoices.Size = new Size(100, 23);
            txtTotalOfInvoices.TabIndex = 13;
            // 
            // txtEnterSubtotal
            // 
            txtEnterSubtotal.Location = new Point(127, 35);
            txtEnterSubtotal.Name = "txtEnterSubtotal";
            txtEnterSubtotal.Size = new Size(100, 23);
            txtEnterSubtotal.TabIndex = 14;
            // 
            // txtNumberOfInvoices
            // 
            txtNumberOfInvoices.Location = new Point(430, 24);
            txtNumberOfInvoices.Name = "txtNumberOfInvoices";
            txtNumberOfInvoices.ReadOnly = true;
            txtNumberOfInvoices.Size = new Size(100, 23);
            txtNumberOfInvoices.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 38);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 16;
            label8.Text = "Enter &Subtotal:";
            // 
            // txtSmallestInvoice
            // 
            txtSmallestInvoice.Location = new Point(430, 153);
            txtSmallestInvoice.Name = "txtSmallestInvoice";
            txtSmallestInvoice.ReadOnly = true;
            txtSmallestInvoice.Size = new Size(100, 23);
            txtSmallestInvoice.TabIndex = 17;
            // 
            // txtLargestInvoice
            // 
            txtLargestInvoice.Location = new Point(430, 124);
            txtLargestInvoice.Name = "txtLargestInvoice";
            txtLargestInvoice.ReadOnly = true;
            txtLargestInvoice.Size = new Size(100, 23);
            txtLargestInvoice.TabIndex = 18;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(285, 127);
            label9.Name = "label9";
            label9.Size = new Size(89, 15);
            label9.TabIndex = 19;
            label9.Text = "Largest invoice:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(286, 156);
            label10.Name = "label10";
            label10.Size = new Size(95, 15);
            label10.TabIndex = 20;
            label10.Text = "Smallest invoice:";
            // 
            // frmInvoiceTotal
            // 
            AcceptButton = btnCalculate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(572, 223);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(txtLargestInvoice);
            Controls.Add(txtSmallestInvoice);
            Controls.Add(label8);
            Controls.Add(txtNumberOfInvoices);
            Controls.Add(txtEnterSubtotal);
            Controls.Add(txtTotalOfInvoices);
            Controls.Add(txtAverageOfInvoices);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnClear);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(txtDiscountAmt);
            Controls.Add(label3);
            Controls.Add(txtDiscountPct);
            Controls.Add(label2);
            Controls.Add(txtSubtotal);
            Controls.Add(label1);
            Name = "frmInvoiceTotal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Invoice Total";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox txtSubtotal;
        private Label label2;
        private TextBox txtDiscountPct;
        private Label label3;
        private TextBox txtDiscountAmt;
        private Label label4;
        private TextBox txtTotal;
        private Button btnCalculate;
        private Button btnExit;
        private Button btnClear;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtAverageOfInvoices;
        private TextBox txtTotalOfInvoices;
        private TextBox txtEnterSubtotal;
        private TextBox txtNumberOfInvoices;
        private Label label8;
        private TextBox txtSmallestInvoice;
        private TextBox txtLargestInvoice;
        private Label label9;
        private Label label10;
    }
}