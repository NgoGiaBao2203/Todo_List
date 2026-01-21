namespace TodoList.Forms
{
    partial class Task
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
            label3 = new Label();
            btnRefresh = new Button();
            cboCategory = new ComboBox();
            label7 = new Label();
            dtpCreatedAt = new DateTimePicker();
            groupBox1 = new GroupBox();
            label5 = new Label();
            dtpDeadline = new DateTimePicker();
            label11 = new Label();
            txtStatus = new TextBox();
            label8 = new Label();
            txtDecription = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label4 = new Label();
            btnExit = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            groupBox2 = new GroupBox();
            btnDeleteCategogy = new Button();
            btnAdd = new Button();
            dgvTaskList = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaskList).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 21);
            label3.Name = "label3";
            label3.Size = new Size(172, 54);
            label3.TabIndex = 27;
            label3.Text = "Task list";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Turquoise;
            btnRefresh.Location = new Point(399, 377);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 35);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(139, 67);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(341, 30);
            cboCategory.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F);
            label7.Location = new Point(49, 70);
            label7.Name = "label7";
            label7.Size = new Size(87, 22);
            label7.TabIndex = 21;
            label7.Text = "Category:";
            // 
            // dtpCreatedAt
            // 
            dtpCreatedAt.CustomFormat = "dd/MM/yyyy";
            dtpCreatedAt.Format = DateTimePickerFormat.Custom;
            dtpCreatedAt.Location = new Point(139, 268);
            dtpCreatedAt.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpCreatedAt.Name = "dtpCreatedAt";
            dtpCreatedAt.Size = new Size(223, 30);
            dtpCreatedAt.TabIndex = 39;
            dtpCreatedAt.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(cboCategory);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(dtpCreatedAt);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dtpDeadline);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtDecription);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Times New Roman", 12F);
            groupBox1.Location = new Point(836, 75);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(500, 418);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Manager";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(50, 272);
            label5.Name = "label5";
            label5.Size = new Size(87, 22);
            label5.TabIndex = 40;
            label5.Text = "Create at:";
            // 
            // dtpDeadline
            // 
            dtpDeadline.CustomFormat = "dd/MM/yyyy";
            dtpDeadline.Format = DateTimePickerFormat.Custom;
            dtpDeadline.Location = new Point(139, 306);
            dtpDeadline.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(223, 30);
            dtpDeadline.TabIndex = 35;
            dtpDeadline.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 12F);
            label11.Location = new Point(50, 310);
            label11.Name = "label11";
            label11.Size = new Size(88, 22);
            label11.TabIndex = 38;
            label11.Text = "Deadline:";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(139, 343);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(223, 30);
            txtStatus.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F);
            label8.Location = new Point(72, 347);
            label8.Name = "label8";
            label8.Size = new Size(63, 22);
            label8.TabIndex = 36;
            label8.Text = "Status:";
            // 
            // txtDecription
            // 
            txtDecription.Location = new Point(139, 135);
            txtDecription.Multiline = true;
            txtDecription.Name = "txtDecription";
            txtDecription.ScrollBars = ScrollBars.Vertical;
            txtDecription.Size = new Size(341, 121);
            txtDecription.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(29, 173);
            label1.Name = "label1";
            label1.Size = new Size(109, 22);
            label1.TabIndex = 32;
            label1.Text = "Description:";
            // 
            // txtName
            // 
            txtName.Location = new Point(139, 102);
            txtName.Name = "txtName";
            txtName.Size = new Size(341, 30);
            txtName.TabIndex = 29;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(38, 106);
            label2.Name = "label2";
            label2.Size = new Size(99, 22);
            label2.TabIndex = 31;
            label2.Text = "Task name:";
            // 
            // txtID
            // 
            txtID.Location = new Point(139, 31);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 30);
            txtID.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(58, 35);
            label4.Name = "label4";
            label4.Size = new Size(78, 22);
            label4.TabIndex = 28;
            label4.Text = "Task ID:";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 128, 128);
            btnExit.Font = new Font("Times New Roman", 12F);
            btnExit.Location = new Point(372, 42);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(95, 30);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit ";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Times New Roman", 12F);
            btnDelete.Location = new Point(260, 42);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Times New Roman", 12F);
            btnUpdate.Location = new Point(145, 42);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 29);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDeleteCategogy);
            groupBox2.Controls.Add(btnExit);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Font = new Font("Times New Roman", 12F);
            groupBox2.Location = new Point(836, 497);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(500, 122);
            groupBox2.TabIndex = 25;
            groupBox2.TabStop = false;
            groupBox2.Text = "CRUD";
            // 
            // btnDeleteCategogy
            // 
            btnDeleteCategogy.Font = new Font("Times New Roman", 12F);
            btnDeleteCategogy.Location = new Point(301, 78);
            btnDeleteCategogy.Name = "btnDeleteCategogy";
            btnDeleteCategogy.Size = new Size(167, 29);
            btnDeleteCategogy.TabIndex = 5;
            btnDeleteCategogy.Text = "Delete Categogy";
            btnDeleteCategogy.UseVisualStyleBackColor = true;
            btnDeleteCategogy.Click += btnDeleteCategogy_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Times New Roman", 12F);
            btnAdd.Location = new Point(31, 42);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "New";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvTaskList
            // 
            dgvTaskList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaskList.Location = new Point(21, 87);
            dgvTaskList.Name = "dgvTaskList";
            dgvTaskList.RowHeadersWidth = 51;
            dgvTaskList.Size = new Size(796, 532);
            dgvTaskList.TabIndex = 24;
            dgvTaskList.SelectionChanged += dgvTaskList_SelectionChanged;
            // 
            // Task
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1384, 681);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(dgvTaskList);
            Name = "Task";
            Text = "Task";
            FormClosed += Task_FormClosed;
            Load += Task_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTaskList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Button btnRefresh;
        private ComboBox cboCategory;
        private Label label7;
        private DateTimePicker dtpCreatedAt;
        private GroupBox groupBox1;
        private Label label5;
        private DateTimePicker dtpDeadline;
        private Label label11;
        private TextBox txtStatus;
        private Label label8;
        private TextBox txtDecription;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtID;
        private Label label4;
        private Button btnExit;
        private Button btnDelete;
        private Button btnUpdate;
        private GroupBox groupBox2;
        private Button btnAdd;
        private DataGridView dgvTaskList;
        private Button btnDeleteCategogy;
    }
}