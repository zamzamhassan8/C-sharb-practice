namespace Bank_account_management_ststem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.labeLAccountID = new System.Windows.Forms.Label();
            this.labelAccountName = new System.Windows.Forms.Label();
            this.labelDeposit = new System.Windows.Forms.Label();
            this.labelDatacreated = new System.Windows.Forms.Label();
            this.textAccountID = new System.Windows.Forms.TextBox();
            this.labelTotalaccount = new System.Windows.Forms.Label();
            this.textAccountname = new System.Windows.Forms.TextBox();
            this.textDeposit = new System.Windows.Forms.TextBox();
            this.textDatacreated = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnTotalcount = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(904, 35);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(124, 68);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(904, 125);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(124, 89);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(904, 220);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(124, 77);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(904, 303);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(124, 74);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // labeLAccountID
            // 
            this.labeLAccountID.AutoSize = true;
            this.labeLAccountID.Location = new System.Drawing.Point(46, 67);
            this.labeLAccountID.Name = "labeLAccountID";
            this.labeLAccountID.Size = new System.Drawing.Size(85, 20);
            this.labeLAccountID.TabIndex = 4;
            this.labeLAccountID.Text = "AccountID";
            // 
            // labelAccountName
            // 
            this.labelAccountName.AutoSize = true;
            this.labelAccountName.Location = new System.Drawing.Point(46, 131);
            this.labelAccountName.Name = "labelAccountName";
            this.labelAccountName.Size = new System.Drawing.Size(110, 20);
            this.labelAccountName.TabIndex = 5;
            this.labelAccountName.Text = "AccountName";
            // 
            // labelDeposit
            // 
            this.labelDeposit.AutoSize = true;
            this.labelDeposit.Location = new System.Drawing.Point(46, 215);
            this.labelDeposit.Name = "labelDeposit";
            this.labelDeposit.Size = new System.Drawing.Size(64, 20);
            this.labelDeposit.TabIndex = 6;
            this.labelDeposit.Text = "Deposit";
            // 
            // labelDatacreated
            // 
            this.labelDatacreated.AutoSize = true;
            this.labelDatacreated.Location = new System.Drawing.Point(46, 297);
            this.labelDatacreated.Name = "labelDatacreated";
            this.labelDatacreated.Size = new System.Drawing.Size(105, 20);
            this.labelDatacreated.TabIndex = 7;
            this.labelDatacreated.Text = "Data Created";
            // 
            // textAccountID
            // 
            this.textAccountID.Location = new System.Drawing.Point(241, 56);
            this.textAccountID.Multiline = true;
            this.textAccountID.Name = "textAccountID";
            this.textAccountID.Size = new System.Drawing.Size(257, 47);
            this.textAccountID.TabIndex = 8;
            // 
            // labelTotalaccount
            // 
            this.labelTotalaccount.AutoSize = true;
            this.labelTotalaccount.Location = new System.Drawing.Point(1005, 500);
            this.labelTotalaccount.Name = "labelTotalaccount";
            this.labelTotalaccount.Size = new System.Drawing.Size(91, 20);
            this.labelTotalaccount.TabIndex = 9;
            this.labelTotalaccount.Text = "Total Count";
            // 
            // textAccountname
            // 
            this.textAccountname.Location = new System.Drawing.Point(241, 109);
            this.textAccountname.Multiline = true;
            this.textAccountname.Name = "textAccountname";
            this.textAccountname.Size = new System.Drawing.Size(257, 52);
            this.textAccountname.TabIndex = 10;
            // 
            // textDeposit
            // 
            this.textDeposit.Location = new System.Drawing.Point(229, 188);
            this.textDeposit.Multiline = true;
            this.textDeposit.Name = "textDeposit";
            this.textDeposit.Size = new System.Drawing.Size(257, 47);
            this.textDeposit.TabIndex = 11;
            // 
            // textDatacreated
            // 
            this.textDatacreated.Location = new System.Drawing.Point(241, 274);
            this.textDatacreated.Multiline = true;
            this.textDatacreated.Name = "textDatacreated";
            this.textDatacreated.Size = new System.Drawing.Size(257, 52);
            this.textDatacreated.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.DarkGray;
            this.dataGridView1.Location = new System.Drawing.Point(3, 383);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(706, 205);
            this.dataGridView1.TabIndex = 13;
            // 
            // btnTotalcount
            // 
            this.btnTotalcount.Location = new System.Drawing.Point(904, 383);
            this.btnTotalcount.Name = "btnTotalcount";
            this.btnTotalcount.Size = new System.Drawing.Size(124, 65);
            this.btnTotalcount.TabIndex = 14;
            this.btnTotalcount.Text = "Total Count";
            this.btnTotalcount.UseVisualStyleBackColor = true;
            this.btnTotalcount.Click += new System.EventHandler(this.btnTotalcount_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1270, 666);
            this.Controls.Add(this.btnTotalcount);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.textDatacreated);
            this.Controls.Add(this.textDeposit);
            this.Controls.Add(this.textAccountname);
            this.Controls.Add(this.labelTotalaccount);
            this.Controls.Add(this.textAccountID);
            this.Controls.Add(this.labelDatacreated);
            this.Controls.Add(this.labelDeposit);
            this.Controls.Add(this.labelAccountName);
            this.Controls.Add(this.labeLAccountID);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSave);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label labeLAccountID;
        private System.Windows.Forms.Label labelAccountName;
        private System.Windows.Forms.Label labelDeposit;
        private System.Windows.Forms.Label labelDatacreated;
        private System.Windows.Forms.TextBox textAccountID;
        private System.Windows.Forms.Label labelTotalaccount;
        private System.Windows.Forms.TextBox textAccountname;
        private System.Windows.Forms.TextBox textDeposit;
        private System.Windows.Forms.TextBox textDatacreated;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnTotalcount;
    }
}

