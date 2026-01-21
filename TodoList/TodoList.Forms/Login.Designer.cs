namespace TodoList.Forms
{
    partial class Login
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
            btnsignUp = new Button();
            lbl = new Label();
            label3 = new Label();
            label2 = new Label();
            txtPassword = new TextBox();
            label1 = new Label();
            btnLogin = new Button();
            txtEmail = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DarkSeaGreen;
            groupBox1.Controls.Add(btnsignUp);
            groupBox1.Controls.Add(lbl);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnLogin);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Font = new Font("Times New Roman", 13.2000008F);
            groupBox1.Location = new Point(82, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(636, 383);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Login";
            // 
            // btnsignUp
            // 
            btnsignUp.BackColor = Color.DarkSalmon;
            btnsignUp.Font = new Font("Times New Roman", 13.2000008F);
            btnsignUp.Location = new Point(405, 311);
            btnsignUp.Name = "btnsignUp";
            btnsignUp.Size = new Size(207, 38);
            btnsignUp.TabIndex = 7;
            btnsignUp.Text = "Sign Up";
            btnsignUp.UseVisualStyleBackColor = false;
            btnsignUp.Click += btnsignUp_Click;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Times New Roman", 13.2000008F);
            lbl.Location = new Point(119, 321);
            lbl.Name = "lbl";
            lbl.Size = new Size(280, 26);
            lbl.TabIndex = 6;
            lbl.Text = "Sign Up for an account now:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(251, 14);
            label3.Name = "label3";
            label3.Size = new Size(145, 54);
            label3.TabIndex = 5;
            label3.Text = "LOGIN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.2000008F);
            label2.Location = new Point(191, 149);
            label2.Name = "label2";
            label2.Size = new Size(102, 26);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(191, 178);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(261, 33);
            txtPassword.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.2000008F);
            label1.Location = new Point(191, 79);
            label1.Name = "label1";
            label1.Size = new Size(148, 26);
            label1.TabIndex = 2;
            label1.Text = "Name or email";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Gold;
            btnLogin.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(191, 223);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(261, 46);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login ";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnSignIn_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(191, 108);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(261, 33);
            txtEmail.TabIndex = 0;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Login";
            Text = "Login";
            FormClosed += Login_FormClosed;
            Load += Login_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnsignUp;
        private Label lbl;
        private Label label3;
        private Label label2;
        private TextBox txtPassword;
        private Label label1;
        private Button btnLogin;
        private TextBox txtEmail;
    }
}
