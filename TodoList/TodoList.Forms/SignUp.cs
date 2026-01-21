using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TodoList.Repository.Entities;

namespace TodoList.Forms
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }
        private void ClearData()
        {
            TxtEmailSignUp.Text = "";
            txtPasswordSignUp.Text = "";
            txtTenSignUp.Text = "";
            TxtEmailSignUp.Text = "";
        }

        private void SignUp_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string email = TxtEmailSignUp.Text.Trim();
            string password = txtPasswordSignUp.Text.Trim();
            string name = txtTenSignUp.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please fill in your Email, Password and Name!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                TodoListDbContext _db = new TodoListDbContext();

                bool isExist = _db.Users.Any(u => u.Email.ToLower() == email.ToLower() || u.Name.ToLower() == name.ToLower());
                if (isExist)
                {
                    MessageBox.Show("This email already exists!", "Notification",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                //Lưu User mới
                User newUser = new User
                {
                    Email = email,
                    Password = password,
                    Name = name,
                    Role = 2
                };

                _db.Users.Add(newUser);
                _db.SaveChanges();

                Category defaultCat = new Category
                {
                    CategoryName = "Học tập",
                    UserId = newUser.UserId
                };
                _db.Categories.Add(defaultCat);
                _db.SaveChanges();

                MessageBox.Show("You have successfully signed up", "Successfully");
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}