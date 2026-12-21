namespace Command_Builder_object_Builder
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
            this.btndaled = new System.Windows.Forms.Button();
            this.btninsert = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.lablename = new System.Windows.Forms.Label();
            this.labelage = new System.Windows.Forms.Label();
            this.labelcourse = new System.Windows.Forms.Label();
            this.textname = new System.Windows.Forms.TextBox();
            this.textage = new System.Windows.Forms.TextBox();
            this.textcourse = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.labelid = new System.Windows.Forms.Label();
            this.textid = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btndaled
            // 
            this.btndaled.Location = new System.Drawing.Point(975, 38);
            this.btndaled.Name = "btndaled";
            this.btndaled.Size = new System.Drawing.Size(97, 84);
            this.btndaled.TabIndex = 0;
            this.btndaled.Text = "Daled";
            this.btndaled.UseVisualStyleBackColor = true;
            this.btndaled.Click += new System.EventHandler(this.btndaled_Click);
            // 
            // btninsert
            // 
            this.btninsert.Location = new System.Drawing.Point(964, 150);
            this.btninsert.Name = "btninsert";
            this.btninsert.Size = new System.Drawing.Size(138, 63);
            this.btninsert.TabIndex = 1;
            this.btninsert.Text = "insert";
            this.btninsert.UseVisualStyleBackColor = true;
            this.btninsert.Click += new System.EventHandler(this.btninsert_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(964, 273);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(138, 66);
            this.btnupdate.TabIndex = 2;
            this.btnupdate.Text = "update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(975, 387);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(133, 75);
            this.btnRead.TabIndex = 3;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // lablename
            // 
            this.lablename.AutoSize = true;
            this.lablename.Location = new System.Drawing.Point(81, 38);
            this.lablename.Name = "lablename";
            this.lablename.Size = new System.Drawing.Size(51, 20);
            this.lablename.TabIndex = 4;
            this.lablename.Text = "Name";
            // 
            // labelage
            // 
            this.labelage.AutoSize = true;
            this.labelage.Location = new System.Drawing.Point(81, 120);
            this.labelage.Name = "labelage";
            this.labelage.Size = new System.Drawing.Size(38, 20);
            this.labelage.TabIndex = 5;
            this.labelage.Text = "Age";
            // 
            // labelcourse
            // 
            this.labelcourse.AutoSize = true;
            this.labelcourse.Location = new System.Drawing.Point(81, 220);
            this.labelcourse.Name = "labelcourse";
            this.labelcourse.Size = new System.Drawing.Size(57, 20);
            this.labelcourse.TabIndex = 6;
            this.labelcourse.Text = "course";
            // 
            // textname
            // 
            this.textname.Location = new System.Drawing.Point(319, 23);
            this.textname.Multiline = true;
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(278, 61);
            this.textname.TabIndex = 7;
            // 
            // textage
            // 
            this.textage.Location = new System.Drawing.Point(324, 120);
            this.textage.Multiline = true;
            this.textage.Name = "textage";
            this.textage.Size = new System.Drawing.Size(273, 45);
            this.textage.TabIndex = 8;
            // 
            // textcourse
            // 
            this.textcourse.Location = new System.Drawing.Point(324, 206);
            this.textcourse.Multiline = true;
            this.textcourse.Name = "textcourse";
            this.textcourse.Size = new System.Drawing.Size(273, 34);
            this.textcourse.TabIndex = 9;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(4, 342);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(703, 214);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // labelid
            // 
            this.labelid.AutoSize = true;
            this.labelid.Location = new System.Drawing.Point(81, 273);
            this.labelid.Name = "labelid";
            this.labelid.Size = new System.Drawing.Size(21, 20);
            this.labelid.TabIndex = 11;
            this.labelid.Text = "id";
            // 
            // textid
            // 
            this.textid.Location = new System.Drawing.Point(324, 273);
            this.textid.Multiline = true;
            this.textid.Name = "textid";
            this.textid.Size = new System.Drawing.Size(273, 34);
            this.textid.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 568);
            this.Controls.Add(this.textid);
            this.Controls.Add(this.labelid);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.textcourse);
            this.Controls.Add(this.textage);
            this.Controls.Add(this.textname);
            this.Controls.Add(this.labelcourse);
            this.Controls.Add(this.labelage);
            this.Controls.Add(this.lablename);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btninsert);
            this.Controls.Add(this.btndaled);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btndaled;
        private System.Windows.Forms.Button btninsert;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Label lablename;
        private System.Windows.Forms.Label labelage;
        private System.Windows.Forms.Label labelcourse;
        private System.Windows.Forms.TextBox textname;
        private System.Windows.Forms.TextBox textage;
        private System.Windows.Forms.TextBox textcourse;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label labelid;
        private System.Windows.Forms.TextBox textid;
    }
}

