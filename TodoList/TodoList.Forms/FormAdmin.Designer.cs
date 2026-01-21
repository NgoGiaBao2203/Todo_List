namespace TodoList.Forms
{
    partial class FormAdmin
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
            dgvTaskList = new DataGridView();
            label3 = new Label();
            cboCategory = new ComboBox();
            label7 = new Label();
            groupBox1 = new GroupBox();
            txtCategoryId = new TextBox();
            label6 = new Label();
            dtpCreatedAt = new DateTimePicker();
            label5 = new Label();
            dtpDeadline = new DateTimePicker();
            label11 = new Label();
            txtStatus = new TextBox();
            label8 = new Label();
            txtDecription = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtTaskID = new TextBox();
            label4 = new Label();
            btnUpdate = new Button();
            btnAdd = new Button();
            groupBox2 = new GroupBox();
            btnDelete = new Button();
            btnExit = new Button();
            dgvListUser = new DataGridView();
            txtUserID = new TextBox();
            label10 = new Label();
            label12 = new Label();
            label13 = new Label();
            groupBox4 = new GroupBox();
            label19 = new Label();
            txtPass = new TextBox();
            label18 = new Label();
            txtNamee = new TextBox();
            label17 = new Label();
            txtRole = new TextBox();
            label16 = new Label();
            txtEmail = new TextBox();
            label15 = new Label();
            txtUserIDD = new TextBox();
            label14 = new Label();
            groupBox5 = new GroupBox();
            btnDeleteUser = new Button();
            btnUpdateUser = new Button();
            btnNewUser = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTaskList).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListUser).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTaskList
            // 
            dgvTaskList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaskList.Location = new Point(22, 552);
            dgvTaskList.Name = "dgvTaskList";
            dgvTaskList.RowHeadersWidth = 51;
            dgvTaskList.Size = new Size(1018, 289);
            dgvTaskList.TabIndex = 22;
            dgvTaskList.SelectionChanged += dgvTaskList_SelectionChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(23, 15);
            label3.Name = "label3";
            label3.Size = new Size(175, 45);
            label3.TabIndex = 21;
            label3.Text = "Manager";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(158, 70);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(425, 27);
            cboCategory.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(60, 73);
            label7.Name = "label7";
            label7.Size = new Size(76, 19);
            label7.TabIndex = 21;
            label7.Text = "Category:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboCategory);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtCategoryId);
            groupBox1.Controls.Add(label6);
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
            groupBox1.Controls.Add(txtTaskID);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Times New Roman", 10.2F);
            groupBox1.Location = new Point(134, 80);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(782, 418);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tasks Manager";
            // 
            // txtCategoryId
            // 
            txtCategoryId.Location = new Point(359, 34);
            txtCategoryId.Name = "txtCategoryId";
            txtCategoryId.Size = new Size(140, 27);
            txtCategoryId.TabIndex = 41;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(241, 39);
            label6.Name = "label6";
            label6.Size = new Size(97, 19);
            label6.TabIndex = 42;
            label6.Text = "Category ID:";
            // 
            // dtpCreatedAt
            // 
            dtpCreatedAt.Format = DateTimePickerFormat.Custom;
            dtpCreatedAt.Location = new Point(158, 271);
            dtpCreatedAt.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpCreatedAt.Name = "dtpCreatedAt";
            dtpCreatedAt.Size = new Size(277, 27);
            dtpCreatedAt.TabIndex = 39;
            dtpCreatedAt.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(49, 275);
            label5.Name = "label5";
            label5.Size = new Size(87, 19);
            label5.TabIndex = 40;
            label5.Text = "CreatedAt: ";
            // 
            // dtpDeadline
            // 
            dtpDeadline.Format = DateTimePickerFormat.Custom;
            dtpDeadline.Location = new Point(158, 309);
            dtpDeadline.MaxDate = new DateTime(2030, 5, 14, 0, 0, 0, 0);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(277, 27);
            dtpDeadline.TabIndex = 35;
            dtpDeadline.Value = new DateTime(2025, 12, 10, 0, 0, 0, 0);
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(63, 313);
            label11.Name = "label11";
            label11.Size = new Size(75, 19);
            label11.TabIndex = 38;
            label11.Text = "Deadline:";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(158, 346);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(277, 27);
            txtStatus.TabIndex = 33;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(83, 350);
            label8.Name = "label8";
            label8.Size = new Size(59, 19);
            label8.TabIndex = 36;
            label8.Text = "Status: ";
            // 
            // txtDecription
            // 
            txtDecription.Location = new Point(158, 139);
            txtDecription.Multiline = true;
            txtDecription.Name = "txtDecription";
            txtDecription.ScrollBars = ScrollBars.Vertical;
            txtDecription.Size = new Size(425, 121);
            txtDecription.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 176);
            label1.Name = "label1";
            label1.Size = new Size(88, 19);
            label1.TabIndex = 32;
            label1.Text = "Decription:";
            // 
            // txtName
            // 
            txtName.Location = new Point(158, 105);
            txtName.Name = "txtName";
            txtName.Size = new Size(425, 27);
            txtName.TabIndex = 29;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 109);
            label2.Name = "label2";
            label2.Size = new Size(84, 19);
            label2.TabIndex = 31;
            label2.Text = "Task name:";
            // 
            // txtTaskID
            // 
            txtTaskID.Location = new Point(97, 34);
            txtTaskID.Name = "txtTaskID";
            txtTaskID.Size = new Size(133, 27);
            txtTaskID.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 39);
            label4.Name = "label4";
            label4.Size = new Size(65, 19);
            label4.TabIndex = 28;
            label4.Text = "Task ID:";
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdate.Location = new Point(9, 107);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(159, 47);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnAdd.Location = new Point(9, 45);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(159, 50);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "New";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Font = new Font("Times New Roman", 10.2F);
            groupBox2.Location = new Point(924, 82);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(188, 255);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "Task manager CRUD";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDelete.Location = new Point(9, 174);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(159, 53);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 128, 128);
            btnExit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnExit.Location = new Point(948, 422);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(159, 64);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit ";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // dgvListUser
            // 
            dgvListUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListUser.Location = new Point(1062, 552);
            dgvListUser.Name = "dgvListUser";
            dgvListUser.RowHeadersWidth = 51;
            dgvListUser.Size = new Size(719, 291);
            dgvListUser.TabIndex = 26;
            dgvListUser.SelectionChanged += dgvListUser_SelectionChanged;
            // 
            // txtUserID
            // 
            txtUserID.Location = new Point(730, 112);
            txtUserID.Name = "txtUserID";
            txtUserID.Size = new Size(135, 27);
            txtUserID.TabIndex = 43;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(649, 116);
            label10.Name = "label10";
            label10.Size = new Size(72, 20);
            label10.TabIndex = 44;
            label10.Text = "User ID:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            label12.Location = new Point(22, 508);
            label12.Name = "label12";
            label12.Size = new Size(119, 35);
            label12.TabIndex = 45;
            label12.Text = "Task list";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Times New Roman", 18F, FontStyle.Bold);
            label13.Location = new Point(1062, 508);
            label13.Name = "label13";
            label13.Size = new Size(119, 35);
            label13.TabIndex = 46;
            label13.Text = "User list";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label19);
            groupBox4.Controls.Add(txtPass);
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(txtNamee);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(txtRole);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(txtEmail);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(txtUserIDD);
            groupBox4.Controls.Add(label14);
            groupBox4.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(1133, 92);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(581, 301);
            groupBox4.TabIndex = 47;
            groupBox4.TabStop = false;
            groupBox4.Text = "User";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(172, 211);
            label19.Name = "label19";
            label19.Size = new Size(217, 19);
            label19.TabIndex = 10;
            label19.Text = "Role 1 is admin, role 2 is user.";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(170, 147);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(362, 27);
            txtPass.TabIndex = 9;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Microsoft Sans Serif", 10.2F);
            label18.Location = new Point(93, 110);
            label18.Name = "label18";
            label18.Size = new Size(58, 20);
            label18.TabIndex = 8;
            label18.Text = "Name:";
            // 
            // txtNamee
            // 
            txtNamee.Location = new Point(172, 107);
            txtNamee.Name = "txtNamee";
            txtNamee.Size = new Size(360, 27);
            txtNamee.TabIndex = 7;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft Sans Serif", 10.2F);
            label17.Location = new Point(62, 147);
            label17.Name = "label17";
            label17.Size = new Size(93, 20);
            label17.TabIndex = 6;
            label17.Text = "Password: ";
            // 
            // txtRole
            // 
            txtRole.Location = new Point(170, 243);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(155, 27);
            txtRole.TabIndex = 5;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 10.2F);
            label16.Location = new Point(93, 247);
            label16.Name = "label16";
            label16.Size = new Size(53, 20);
            label16.TabIndex = 4;
            label16.Text = "Role: ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(172, 65);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(360, 27);
            txtEmail.TabIndex = 3;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 10.2F);
            label15.Location = new Point(98, 72);
            label15.Name = "label15";
            label15.Size = new Size(56, 20);
            label15.TabIndex = 2;
            label15.Text = "Email:";
            // 
            // txtUserIDD
            // 
            txtUserIDD.Location = new Point(170, 29);
            txtUserIDD.Name = "txtUserIDD";
            txtUserIDD.Size = new Size(155, 27);
            txtUserIDD.TabIndex = 1;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 10.2F);
            label14.Location = new Point(83, 32);
            label14.Name = "label14";
            label14.Size = new Size(72, 20);
            label14.TabIndex = 0;
            label14.Text = "User ID:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnDeleteUser);
            groupBox5.Controls.Add(btnUpdateUser);
            groupBox5.Controls.Add(btnNewUser);
            groupBox5.Font = new Font("Times New Roman", 10.2F);
            groupBox5.Location = new Point(1133, 399);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(581, 91);
            groupBox5.TabIndex = 25;
            groupBox5.TabStop = false;
            groupBox5.Text = "User manager CRUD";
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDeleteUser.Location = new Point(404, 27);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(139, 50);
            btnDeleteUser.TabIndex = 3;
            btnDeleteUser.Text = "Delete";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += DeleteUser_Click;
            // 
            // btnUpdateUser
            // 
            btnUpdateUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdateUser.Location = new Point(235, 27);
            btnUpdateUser.Name = "btnUpdateUser";
            btnUpdateUser.Size = new Size(131, 50);
            btnUpdateUser.TabIndex = 2;
            btnUpdateUser.Text = "Update";
            btnUpdateUser.UseVisualStyleBackColor = true;
            btnUpdateUser.Click += btnUpdateUser_Click;
            // 
            // btnNewUser
            // 
            btnNewUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnNewUser.Location = new Point(45, 29);
            btnNewUser.Name = "btnNewUser";
            btnNewUser.Size = new Size(137, 50);
            btnNewUser.TabIndex = 0;
            btnNewUser.Text = "New";
            btnNewUser.UseVisualStyleBackColor = true;
            btnNewUser.Click += btnNewUser_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Turquoise;
            btnRefresh.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(948, 352);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(159, 64);
            btnRefresh.TabIndex = 48;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1803, 865);
            Controls.Add(btnExit);
            Controls.Add(btnRefresh);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtUserID);
            Controls.Add(label10);
            Controls.Add(dgvListUser);
            Controls.Add(dgvTaskList);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("Microsoft Sans Serif", 10.2F);
            Name = "FormAdmin";
            Text = "FormAdmin";
            FormClosed += FormAdmin_FormClosed;
            Load += FormAdmin_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTaskList).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListUser).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTaskList;
        private Label label3;
        private ComboBox cboCategory;
        private Label label7;
        private GroupBox groupBox1;
        private TextBox txtCategoryId;
        private Label label6;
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
        private TextBox txtTaskID;
        private Label label4;
        private Button btnUpdate;
        private Button btnAdd;
        private GroupBox groupBox2;
        private Button btnExit;
        private Button btnDelete;
        private DataGridView dgvListUser;
        private TextBox txtUserID;
        private Label label10;
        private Label label12;
        private Label label13;
        private GroupBox groupBox4;
        private TextBox txtPass;
        private Label label18;
        private TextBox txtNamee;
        private Label label17;
        private TextBox txtRole;
        private Label label16;
        private TextBox txtEmail;
        private Label label15;
        private TextBox txtUserIDD;
        private Label label14;
        private GroupBox groupBox5;
        private Button btnDeleteUser;
        private Button btnUpdateUser;
        private Button btnNewUser;
        private Label label19;
        private Button btnRefresh;
    }
}