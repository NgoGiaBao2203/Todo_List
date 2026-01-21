namespace TodoList.Forms
{
    partial class SignUp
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
            groupBox1 = new GroupBox();
            btnBack = new Button();
            label5 = new Label();
            label4 = new Label();
            TxtEmailSignUp = new TextBox();
            btnSignUp = new Button();
            lbl = new Label();
            label3 = new Label();
            label2 = new Label();
            txtPasswordSignUp = new TextBox();
            label1 = new Label();
            txtTenSignUp = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(btnBack);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(TxtEmailSignUp);
            groupBox1.Controls.Add(btnSignUp);
            groupBox1.Controls.Add(lbl);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPasswordSignUp);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTenSignUp);
            groupBox1.Font = new Font("Times New Roman", 13.2000008F);
            groupBox1.Location = new Point(82, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(636, 389);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Login";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.MediumSeaGreen;
            btnBack.Location = new Point(186, 314);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(261, 45);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back to Login";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.2000008F);
            label5.Location = new Point(38, 324);
            label5.Name = "label5";
            label5.Size = new Size(147, 26);
            label5.TabIndex = 10;
            label5.Text = "Back to  login:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.2000008F);
            label4.Location = new Point(189, 119);
            label4.Name = "label4";
            label4.Size = new Size(65, 26);
            label4.TabIndex = 9;
            label4.Text = "Email";
            // 
            // TxtEmailSignUp
            // 
            TxtEmailSignUp.Location = new Point(188, 147);
            TxtEmailSignUp.Name = "TxtEmailSignUp";
            TxtEmailSignUp.Size = new Size(261, 33);
            TxtEmailSignUp.TabIndex = 8;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.DarkSalmon;
            btnSignUp.Location = new Point(186, 263);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(261, 45);
            btnSignUp.TabIndex = 7;
            btnSignUp.Text = "Sign up now";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Times New Roman", 13.2000008F);
            lbl.Location = new Point(94, 273);
            lbl.Name = "lbl";
            lbl.Size = new Size(90, 26);
            lbl.TabIndex = 6;
            lbl.Text = "Sign up:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(220, 6);
            label3.Name = "label3";
            label3.Size = new Size(183, 54);
            label3.TabIndex = 5;
            label3.Text = "SIGN UP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.2000008F);
            label2.Location = new Point(188, 183);
            label2.Name = "label2";
            label2.Size = new Size(102, 26);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // txtPasswordSignUp
            // 
            txtPasswordSignUp.Location = new Point(188, 210);
            txtPasswordSignUp.Name = "txtPasswordSignUp";
            txtPasswordSignUp.PasswordChar = '*';
            txtPasswordSignUp.Size = new Size(261, 33);
            txtPasswordSignUp.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.2000008F);
            label1.Location = new Point(190, 55);
            label1.Name = "label1";
            label1.Size = new Size(66, 26);
            label1.TabIndex = 2;
            label1.Text = "Name";
            // 
            // txtTenSignUp
            // 
            txtTenSignUp.Location = new Point(188, 84);
            txtTenSignUp.Name = "txtTenSignUp";
            txtTenSignUp.Size = new Size(261, 33);
            txtTenSignUp.TabIndex = 0;
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "SignUp";
            Text = "SignUp";
            Load += SignUp_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private TextBox TxtEmailSignUp;
        private Button btnSignUp;
        private Label lbl;
        private Label label3;
        private Label label2;
        private TextBox txtPasswordSignUp;
        private Label label1;
        private TextBox txtTenSignUp;
        private Button btnBack;
        private Label label5;
    }
}