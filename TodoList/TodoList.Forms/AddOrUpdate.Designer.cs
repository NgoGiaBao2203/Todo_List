namespace TodoList.Forms
{
    partial class AddOrUpdate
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
            lblAdOrUpdate = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            cboCategory = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            dtpCreatedAt = new DateTimePicker();
            label10 = new Label();
            label5 = new Label();
            label12 = new Label();
            label13 = new Label();
            dtpDeadline = new DateTimePicker();
            label14 = new Label();
            label11 = new Label();
            txtStatus = new TextBox();
            label8 = new Label();
            txtDecription = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            label4 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblAdOrUpdate
            // 
            lblAdOrUpdate.AutoSize = true;
            lblAdOrUpdate.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdOrUpdate.Location = new Point(12, 25);
            lblAdOrUpdate.Name = "lblAdOrUpdate";
            lblAdOrUpdate.Size = new Size(302, 54);
            lblAdOrUpdate.TabIndex = 29;
            lblAdOrUpdate.Text = "Add or Update";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboCategory);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(dtpCreatedAt);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(dtpDeadline);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtDecription);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(50, 97);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(500, 486);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(9, 228);
            label3.Name = "label3";
            label3.Size = new Size(87, 22);
            label3.TabIndex = 41;
            label3.Text = "Category:";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(99, 225);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(341, 28);
            cboCategory.TabIndex = 20;
            cboCategory.SelectedIndexChanged += cboCategory_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F);
            label6.Location = new Point(39, 271);
            label6.Name = "label6";
            label6.Size = new Size(87, 22);
            label6.TabIndex = 47;
            label6.Text = "Create at:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 228);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F);
            label9.Location = new Point(37, 310);
            label9.Name = "label9";
            label9.Size = new Size(88, 22);
            label9.TabIndex = 46;
            label9.Text = "Deadline:";
            // 
            // dtpCreatedAt
            // 
            dtpCreatedAt.CustomFormat = "dd/MM/yyyy";
            dtpCreatedAt.Format = DateTimePickerFormat.Custom;
            dtpCreatedAt.Location = new Point(126, 268);
            dtpCreatedAt.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpCreatedAt.Name = "dtpCreatedAt";
            dtpCreatedAt.Size = new Size(223, 27);
            dtpCreatedAt.TabIndex = 39;
            dtpCreatedAt.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F);
            label10.Location = new Point(63, 347);
            label10.Name = "label10";
            label10.Size = new Size(63, 22);
            label10.TabIndex = 45;
            label10.Text = "Status:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 272);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 40;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 12F);
            label12.Location = new Point(18, 137);
            label12.Name = "label12";
            label12.Size = new Size(109, 22);
            label12.TabIndex = 44;
            label12.Text = "Description:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 12F);
            label13.Location = new Point(28, 60);
            label13.Name = "label13";
            label13.Size = new Size(99, 22);
            label13.TabIndex = 43;
            label13.Text = "Task name:";
            // 
            // dtpDeadline
            // 
            dtpDeadline.CustomFormat = "dd/MM/yyyy";
            dtpDeadline.Format = DateTimePickerFormat.Custom;
            dtpDeadline.Location = new Point(126, 306);
            dtpDeadline.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(223, 27);
            dtpDeadline.TabIndex = 35;
            dtpDeadline.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 12F);
            label14.Location = new Point(47, 59);
            label14.Name = "label14";
            label14.Size = new Size(0, 22);
            label14.TabIndex = 42;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(51, 310);
            label11.Name = "label11";
            label11.Size = new Size(0, 20);
            label11.TabIndex = 38;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(126, 343);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(223, 27);
            txtStatus.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(45, 347);
            label8.Name = "label8";
            label8.Size = new Size(0, 20);
            label8.TabIndex = 36;
            // 
            // txtDecription
            // 
            txtDecription.Location = new Point(126, 92);
            txtDecription.Multiline = true;
            txtDecription.Name = "txtDecription";
            txtDecription.ScrollBars = ScrollBars.Vertical;
            txtDecription.Size = new Size(341, 121);
            txtDecription.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 137);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 32;
            // 
            // txtName
            // 
            txtName.Location = new Point(126, 55);
            txtName.Name = "txtName";
            txtName.Size = new Size(341, 27);
            txtName.TabIndex = 29;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 59);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 35);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 28;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.Location = new Point(474, 606);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 36);
            btnCancel.TabIndex = 31;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.Location = new Point(369, 606);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 36);
            btnSave.TabIndex = 30;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // AddOrUpdate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(613, 663);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblAdOrUpdate);
            Controls.Add(groupBox1);
            Name = "AddOrUpdate";
            Text = "AddOrUpdate";
            Load += AddOrUpdate_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdOrUpdate;
        private GroupBox groupBox1;
        private ComboBox cboCategory;
        private Label label7;
        private DateTimePicker dtpCreatedAt;
        private Label label5;
        private DateTimePicker dtpDeadline;
        private Label label11;
        private TextBox txtStatus;
        private Label label8;
        private TextBox txtDecription;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private Label label4;
        private Button btnCancel;
        private Button btnSave;
        private Label label3;
        private Label label6;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label13;
        private Label label14;
    }
}