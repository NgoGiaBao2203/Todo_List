
using TodoList.Repository;
using TodoList.Repository.Entities;
using TodoList.Services;

namespace TodoList.Forms
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string name = txtEmail.Text;
            string password = txtPassword.Text;

            UserService a = new UserService();
            User? account = a.CheckLogin(email, name, password);

            if (account == null)
            {
                MessageBox.Show("Login failed. Please check your login information again.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //LƯU THÔNG TIN VÀO SESSION ĐỂ CÁC FORM CÓ THỂ LỌC
            UserSession.UserId = account.UserId;
            UserSession.UserName = account.Name;
            // Kiểm tra Role 
            if (account.Role == 1) // Role 1: Admin
            {
                FormAdmin adminForm = new();
                adminForm.Show();
                this.Hide();
            }
            else if (account.Role == 2) // Role 2: User
            {
                Task taskForm = new();
                taskForm.Show();
                this.Hide();
            }
        }
        private void btnsignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUp signUp = new SignUp();
            signUp.Show();
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
