using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TodoList.Services;

namespace TodoList.Forms
{
    public partial class UpdateAdmin : Form
    {
        public int UserID { get; set; } = 0;
        private UserService _userService = new();
        public UpdateAdmin()
        {
            InitializeComponent();
        }

        private void UpdateAdmin_Load(object sender, EventArgs e)
        {
            if (UserID > 0)
            {
                var user = _userService.GetAllUser().FirstOrDefault(u => u.UserId == this.UserID);

                if (user != null)
                {
                    txtName.Text = user.Name;
                    txtEmail.Text = user.Email;
                    txtPassword.Text = user.Password;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Name and Email cannot be empty!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var userUpdate = _userService.GetAllUser().FirstOrDefault(u => u.UserId == this.UserID);

                if (userUpdate != null)
                {
                    userUpdate.Name = txtName.Text.Trim();
                    userUpdate.Email = txtEmail.Text.Trim();
                    userUpdate.Password = txtPassword.Text.Trim();

                    _userService.UpdateUser(userUpdate);
                    MessageBox.Show("Update user successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
