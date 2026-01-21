namespace TodoList.Forms
{
    partial class UpdateAdmin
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
            btnCancel = new Button();
            btnSave = new Button();
            lblAdOrUpdate = new Label();
            groupBox1 = new GroupBox();
            txtPassword = new TextBox();
            label18 = new Label();
            txtName = new TextBox();
            label17 = new Label();
            txtEmail = new TextBox();
            label15 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.Location = new Point(461, 348);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 32);
            btnCancel.TabIndex = 34;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.Location = new Point(356, 348);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 32);
            btnSave.TabIndex = 33;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // lblAdOrUpdate
            // 
            lblAdOrUpdate.AutoSize = true;
            lblAdOrUpdate.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdOrUpdate.Location = new Point(34, 8);
            lblAdOrUpdate.Name = "lblAdOrUpdate";
            lblAdOrUpdate.Size = new Size(162, 54);
            lblAdOrUpdate.TabIndex = 32;
            lblAdOrUpdate.Text = "Update";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(label15);
            groupBox1.Location = new Point(34, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(540, 254);
            groupBox1.TabIndex = 35;
            groupBox1.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(119, 161);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(359, 27);
            txtPassword.TabIndex = 17;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Microsoft Sans Serif", 10.2F);
            label18.Location = new Point(40, 102);
            label18.Name = "label18";
            label18.Size = new Size(58, 20);
            label18.TabIndex = 16;
            label18.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(119, 99);
            txtName.Name = "txtName";
            txtName.Size = new Size(359, 27);
            txtName.TabIndex = 15;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft Sans Serif", 10.2F);
            label17.Location = new Point(11, 161);
            label17.Name = "label17";
            label17.Size = new Size(93, 20);
            label17.TabIndex = 14;
            label17.Text = "Password: ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(119, 48);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(359, 27);
            txtEmail.TabIndex = 13;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 10.2F);
            label15.Location = new Point(45, 55);
            label15.Name = "label15";
            label15.Size = new Size(56, 20);
            label15.TabIndex = 12;
            label15.Text = "Email:";
            // 
            // UpdateAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(630, 404);
            Controls.Add(groupBox1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblAdOrUpdate);
            Name = "UpdateAdmin";
            Text = "UpdateAdmin";
            Load += UpdateAdmin_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private Label lblAdOrUpdate;
        private GroupBox groupBox1;
        private TextBox txtPassword;
        private Label label18;
        private TextBox txtName;
        private Label label17;
        private TextBox txtEmail;
        private Label label15;
    }
}