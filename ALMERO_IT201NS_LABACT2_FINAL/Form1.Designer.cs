namespace ALMERO_IT201NS_LABACT2_FINAL
{
    partial class frmLostFounde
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
            this.txtItemCodee = new System.Windows.Forms.TextBox();
            this.txtItemNamee = new System.Windows.Forms.TextBox();
            this.txtDescriptione = new System.Windows.Forms.TextBox();
            this.txtLocationFounde = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDateReportede = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.cboStatuse = new System.Windows.Forms.ComboBox();
            this.picQRCodde = new System.Windows.Forms.PictureBox();
            this.btnAdde = new System.Windows.Forms.Button();
            this.btnUpdatee = new System.Windows.Forms.Button();
            this.btnDeletee = new System.Windows.Forms.Button();
            this.btnLoade = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvLostItemse = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnGenerateQRe = new System.Windows.Forms.Button();
            this.btnSaveQRe = new System.Windows.Forms.Button();
            this.txtSearche = new System.Windows.Forms.TextBox();
            this.btnSearche = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCodde)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLostItemse)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtItemCodee
            // 
            this.txtItemCodee.Location = new System.Drawing.Point(112, 29);
            this.txtItemCodee.Name = "txtItemCodee";
            this.txtItemCodee.Size = new System.Drawing.Size(100, 20);
            this.txtItemCodee.TabIndex = 0;
            // 
            // txtItemNamee
            // 
            this.txtItemNamee.Location = new System.Drawing.Point(112, 55);
            this.txtItemNamee.Name = "txtItemNamee";
            this.txtItemNamee.Size = new System.Drawing.Size(181, 20);
            this.txtItemNamee.TabIndex = 1;
            // 
            // txtDescriptione
            // 
            this.txtDescriptione.Location = new System.Drawing.Point(112, 81);
            this.txtDescriptione.Multiline = true;
            this.txtDescriptione.Name = "txtDescriptione";
            this.txtDescriptione.Size = new System.Drawing.Size(181, 34);
            this.txtDescriptione.TabIndex = 2;
            // 
            // txtLocationFounde
            // 
            this.txtLocationFounde.Location = new System.Drawing.Point(112, 121);
            this.txtLocationFounde.Name = "txtLocationFounde";
            this.txtLocationFounde.Size = new System.Drawing.Size(181, 20);
            this.txtLocationFounde.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Item Code:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Item Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Description:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Location Found:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 157);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Date Reported:";
            // 
            // dtpDateReportede
            // 
            this.dtpDateReportede.Location = new System.Drawing.Point(112, 151);
            this.dtpDateReportede.Name = "dtpDateReportede";
            this.dtpDateReportede.Size = new System.Drawing.Size(181, 20);
            this.dtpDateReportede.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 183);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Status:";
            // 
            // cboStatuse
            // 
            this.cboStatuse.FormattingEnabled = true;
            this.cboStatuse.Items.AddRange(new object[] {
            "Lost",
            "",
            "Found",
            "",
            "Claimed"});
            this.cboStatuse.Location = new System.Drawing.Point(112, 177);
            this.cboStatuse.Name = "cboStatuse";
            this.cboStatuse.Size = new System.Drawing.Size(100, 21);
            this.cboStatuse.TabIndex = 11;
            // 
            // picQRCodde
            // 
            this.picQRCodde.Location = new System.Drawing.Point(6, 29);
            this.picQRCodde.Name = "picQRCodde";
            this.picQRCodde.Size = new System.Drawing.Size(209, 201);
            this.picQRCodde.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picQRCodde.TabIndex = 12;
            this.picQRCodde.TabStop = false;
            // 
            // btnAdde
            // 
            this.btnAdde.Location = new System.Drawing.Point(27, 213);
            this.btnAdde.Name = "btnAdde";
            this.btnAdde.Size = new System.Drawing.Size(58, 23);
            this.btnAdde.TabIndex = 13;
            this.btnAdde.Text = "Add Item";
            this.btnAdde.UseVisualStyleBackColor = true;
            this.btnAdde.Click += new System.EventHandler(this.btnAdde_Click);
            // 
            // btnUpdatee
            // 
            this.btnUpdatee.Location = new System.Drawing.Point(91, 213);
            this.btnUpdatee.Name = "btnUpdatee";
            this.btnUpdatee.Size = new System.Drawing.Size(58, 23);
            this.btnUpdatee.TabIndex = 14;
            this.btnUpdatee.Text = "Update";
            this.btnUpdatee.UseVisualStyleBackColor = true;
            this.btnUpdatee.Click += new System.EventHandler(this.btnUpdatee_Click);
            // 
            // btnDeletee
            // 
            this.btnDeletee.Location = new System.Drawing.Point(155, 213);
            this.btnDeletee.Name = "btnDeletee";
            this.btnDeletee.Size = new System.Drawing.Size(58, 23);
            this.btnDeletee.TabIndex = 15;
            this.btnDeletee.Text = "Delete";
            this.btnDeletee.UseVisualStyleBackColor = true;
            this.btnDeletee.Click += new System.EventHandler(this.btnDeletee_Click);
            // 
            // btnLoade
            // 
            this.btnLoade.Location = new System.Drawing.Point(219, 213);
            this.btnLoade.Name = "btnLoade";
            this.btnLoade.Size = new System.Drawing.Size(90, 23);
            this.btnLoade.TabIndex = 16;
            this.btnLoade.Text = "Load Records";
            this.btnLoade.UseVisualStyleBackColor = true;
            this.btnLoade.Click += new System.EventHandler(this.btnLoade_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnLoade);
            this.groupBox1.Controls.Add(this.txtItemCodee);
            this.groupBox1.Controls.Add(this.btnDeletee);
            this.groupBox1.Controls.Add(this.txtItemNamee);
            this.groupBox1.Controls.Add(this.btnUpdatee);
            this.groupBox1.Controls.Add(this.txtDescriptione);
            this.groupBox1.Controls.Add(this.btnAdde);
            this.groupBox1.Controls.Add(this.txtLocationFounde);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboStatuse);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtpDateReportede);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(317, 242);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Item Details & CRUD";
            // 
            // dgvLostItemse
            // 
            this.dgvLostItemse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLostItemse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLostItemse.Location = new System.Drawing.Point(12, 287);
            this.dgvLostItemse.Name = "dgvLostItemse";
            this.dgvLostItemse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLostItemse.Size = new System.Drawing.Size(693, 267);
            this.dgvLostItemse.TabIndex = 18;
            this.dgvLostItemse.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLostItemse_CellClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.btnSaveQRe);
            this.groupBox2.Controls.Add(this.btnGenerateQRe);
            this.groupBox2.Controls.Add(this.picQRCodde);
            this.groupBox2.Location = new System.Drawing.Point(335, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(368, 242);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // btnGenerateQRe
            // 
            this.btnGenerateQRe.Location = new System.Drawing.Point(246, 32);
            this.btnGenerateQRe.Name = "btnGenerateQRe";
            this.btnGenerateQRe.Size = new System.Drawing.Size(100, 23);
            this.btnGenerateQRe.TabIndex = 17;
            this.btnGenerateQRe.Text = "Generate QR Code";
            this.btnGenerateQRe.UseVisualStyleBackColor = true;
            this.btnGenerateQRe.Click += new System.EventHandler(this.btnGenerateQRe_Click);
            // 
            // btnSaveQRe
            // 
            this.btnSaveQRe.Location = new System.Drawing.Point(246, 74);
            this.btnSaveQRe.Name = "btnSaveQRe";
            this.btnSaveQRe.Size = new System.Drawing.Size(100, 23);
            this.btnSaveQRe.TabIndex = 18;
            this.btnSaveQRe.Text = "Save QR Image";
            this.btnSaveQRe.UseVisualStyleBackColor = true;
            this.btnSaveQRe.Click += new System.EventHandler(this.btnSaveQRe_Click);
            // 
            // txtSearche
            // 
            this.txtSearche.Location = new System.Drawing.Point(14, 19);
            this.txtSearche.Name = "txtSearche";
            this.txtSearche.Size = new System.Drawing.Size(100, 20);
            this.txtSearche.TabIndex = 19;
            // 
            // btnSearche
            // 
            this.btnSearche.Location = new System.Drawing.Point(14, 47);
            this.btnSearche.Name = "btnSearche";
            this.btnSearche.Size = new System.Drawing.Size(100, 23);
            this.btnSearche.TabIndex = 20;
            this.btnSearche.Text = "Search by QR";
            this.btnSearche.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSearche);
            this.groupBox3.Controls.Add(this.txtSearche);
            this.groupBox3.Location = new System.Drawing.Point(233, 128);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(127, 79);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "QR Based Search";
            // 
            // frmLostFounde
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 564);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvLostItemse);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmLostFounde";
            this.Text = "Smart Lost and Found QR Tracking System";
            this.Load += new System.EventHandler(this.frmLostFounde_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picQRCodde)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLostItemse)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtItemCodee;
        private System.Windows.Forms.TextBox txtItemNamee;
        private System.Windows.Forms.TextBox txtDescriptione;
        private System.Windows.Forms.TextBox txtLocationFounde;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpDateReportede;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboStatuse;
        private System.Windows.Forms.PictureBox picQRCodde;
        private System.Windows.Forms.Button btnAdde;
        private System.Windows.Forms.Button btnUpdatee;
        private System.Windows.Forms.Button btnDeletee;
        private System.Windows.Forms.Button btnLoade;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvLostItemse;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnSearche;
        private System.Windows.Forms.TextBox txtSearche;
        private System.Windows.Forms.Button btnSaveQRe;
        private System.Windows.Forms.Button btnGenerateQRe;
    }
}

