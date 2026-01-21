using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TodoList.Repository;
using TodoList.Services;

namespace TodoList.Forms
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            TaskService _task = new();
            UserService _user = new();
            CategoryService _cate = new();

            var _resultTask = _task.GetAllTask();
            var _resultUser = _user.GetAllUser();
            dgvTaskList.DataSource = _resultTask;
            dgvListUser.DataSource = _resultUser;

            if (dgvTaskList.Columns["User"] != null)
                dgvTaskList.Columns["User"].Visible = false;
            if (dgvListUser.Columns["Tasks"] != null)
                dgvListUser.Columns["Tasks"].Visible = false;
            if (dgvListUser.Columns["Categories"] != null)
                dgvListUser.Columns["Categories"].Visible = false;


            var listCate = _cate.GetAllCategory();
            cboCategory.DataSource = null;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.DataSource = listCate;

        }

        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you are ready to exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                this.Close();
        }
        private void dgvTaskList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTaskList.SelectedRows.Count > 0)
            {
                var selectTask = (TodoList.Repository.Entities.Task)dgvTaskList.SelectedRows[0].DataBoundItem;

                txtTaskID.Text = selectTask.TaskId.ToString();
                txtCategoryId.Text = selectTask.CategoryId.ToString();
                txtUserID.Text = selectTask.UserId.ToString();
                txtName.Text = selectTask.TaskName?.ToString();
                txtStatus.Text = selectTask.Status;
                txtDecription.Text = selectTask.Description;
                dtpCreatedAt.Value = selectTask.CreatedAt ?? DateTime.Now;
                dtpDeadline.Value = selectTask.Deadline ?? DateTime.Now;
                cboCategory.Text = selectTask.CategoryName?.ToString();
            }
        }
        private void dgvListUser_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvListUser.SelectedRows.Count > 0)
            {
                var selectUser = (TodoList.Repository.Entities.User)dgvListUser.SelectedRows[0].DataBoundItem;

                txtUserIDD.Text = selectUser.UserId.ToString();
                txtNamee.Text = selectUser.Name?.ToString();
                txtEmail.Text = selectUser.Email?.ToString();
                txtPass.Text = selectUser.Password.ToString();
                txtRole.Text = selectUser.Role.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (string.IsNullOrWhiteSpace(txtTaskID.Text) || !int.TryParse(txtTaskID.Text, out id))
            {
                MessageBox.Show("Please select a task from the list to update!", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            AddOrUpdate update = new();
            update.taskID = Convert.ToInt32(txtTaskID.Text);
            update.ShowDialog();
            TaskService _service = new TaskService();
            var result = _service.GetAllTask();
            dgvTaskList.DataSource = null;
            dgvTaskList.DataSource = result;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TaskService _taskService = new();
            AddOrUpdate add = new();
            add.ShowDialog();
            var result = _taskService.GetAllTask();
            dgvTaskList.DataSource = null;
            dgvTaskList.DataSource = result;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            TaskService _service = new();
            int id;

            //Kiểm tra có ID hay không
            if (string.IsNullOrWhiteSpace(txtTaskID.Text) || !int.TryParse(txtTaskID.Text, out id))
            {
                MessageBox.Show("Please select a task to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this task?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _service.DeleteTask(id);
                MessageBox.Show("Delete successful!", "Success");
                var data = _service.GetAllTask();
                dgvTaskList.DataSource = null;
                dgvTaskList.DataSource = data;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            TaskService _task = new();
            UserService _user = new();
            CategoryService _cate = new();

            var _resultTask = _task.GetAllTask();
            var _resultUser = _user.GetAllUser();
            dgvTaskList.DataSource = _resultTask;
            dgvListUser.DataSource = _resultUser;

            if (dgvTaskList.Columns["User"] != null)
                dgvTaskList.Columns["User"].Visible = false;
            if (dgvListUser.Columns["Tasks"] != null)
                dgvListUser.Columns["Tasks"].Visible = false;
            if (dgvListUser.Columns["Categories"] != null)
                dgvListUser.Columns["Categories"].Visible = false;


            var listCate = _cate.GetAllCategory();
            cboCategory.DataSource = null;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.DataSource = listCate;
        }

        private void btnNewUser_Click(object sender, EventArgs e)
        {
            SignUp signUp = new();
            signUp.Show();
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            int id;
            if (string.IsNullOrWhiteSpace(txtUserIDD.Text) || !int.TryParse(txtUserIDD.Text, out id))
            {
                MessageBox.Show("Please select a user from the list to update!", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            UpdateAdmin update = new();
            update.UserID = Convert.ToInt32(txtUserIDD.Text);
            update.ShowDialog();


            UserService _service = new();
            var result = _service.GetAllUser();
            dgvListUser.DataSource = null;
            dgvListUser.DataSource = result;
            if (dgvListUser.Columns["Tasks"] != null)
                dgvListUser.Columns["Tasks"].Visible = false;
            if (dgvListUser.Columns["Categories"] != null)
                dgvListUser.Columns["Categories"].Visible = false;
        }

        private void DeleteUser_Click(object sender, EventArgs e)
        {
            UserService _service = new();
            int id;

            //Kiểm tra có ID hay không
            if (string.IsNullOrWhiteSpace(txtUserIDD.Text) || !int.TryParse(txtUserIDD.Text, out id))
            {
                MessageBox.Show("Please select a task to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this task?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _service.DeleteUser(id);
                var data = _service.GetAllUser();
                dgvListUser.DataSource = null;
                dgvListUser.DataSource = data;
                if (dgvListUser.Columns["Tasks"] != null)
                    dgvListUser.Columns["Tasks"].Visible = false;
                if (dgvListUser.Columns["Categories"] != null)
                    dgvListUser.Columns["Categories"].Visible = false;
            }
        }
    }
}
