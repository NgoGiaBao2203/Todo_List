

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
using TodoList.Repository.Entities;
using TodoList.Services;

namespace TodoList.Forms
{
    public partial class Task : Form
    {
        public Task()
        {
            InitializeComponent();
        }

        private void Task_Load(object sender, EventArgs e)
        {
            int currentUserId = UserSession.UserId;
            TaskService _taskService = new();
            var _result = _taskService.GetTasksForUser(currentUserId);
            dgvTaskList.DataSource = null;
            dgvTaskList.DataSource = _result;

            if (dgvTaskList.Columns["CategoryId"] != null)
                dgvTaskList.Columns["CategoryId"].Visible = false;
            if (dgvTaskList.Columns["UserId"] != null)
                dgvTaskList.Columns["UserId"].Visible = false;
            if (dgvTaskList.Columns["User"] != null)
                dgvTaskList.Columns["User"].Visible = false;

            CategoryService _categoryService = new();
            var listCat = _categoryService.GetAllCategoryByUserId(currentUserId);
            cboCategory.DataSource = null;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.DataSource = listCat;
        }
        private void Task_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            TaskService _repo = new();
            CategoryService _category = new();
            cboCategory.DataSource = null;
            dgvTaskList.DataSource = null;

            dgvTaskList.DataSource = _repo.GetTasksForUser(UserSession.UserId);

            cboCategory.DataSource = _category.GetAllCategoryByUserId(UserSession.UserId);
            // 4. Thiết lập hiển thị cho ComboBox
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";

            // 5. Giấu các cột không cần thiết
            dgvTaskList.Columns["CategoryId"].Visible = false;
            dgvTaskList.Columns["UserId"].Visible = false;
            dgvTaskList.Columns["User"].Visible = false;
        }

        private void dgvTaskList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTaskList.SelectedRows.Count > 0)
            {
                var selectTask = (TodoList.Repository.Entities.Task)dgvTaskList.SelectedRows[0].DataBoundItem;
                txtID.Text = selectTask.TaskId.ToString();
                txtName.Text = selectTask.TaskName.ToString();
                txtStatus.Text = selectTask.Status;
                txtDecription.Text = selectTask.Description;
                dtpCreatedAt.Value = selectTask.CreatedAt ?? DateTime.Now;
                dtpDeadline.Value = selectTask.Deadline ?? DateTime.Now;
                cboCategory.Text = selectTask.CategoryName?.ToString();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you are ready to exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            TaskService _service = new();
            int id;

            //Kiểm tra có ID hay không
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("Please select a task to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this task?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _service.DeleteTask(id);
                MessageBox.Show("Delete successful!", "Success");
                var data = _service.GetTasksForUser(UserSession.UserId);
                dgvTaskList.DataSource = null;
                dgvTaskList.DataSource = data;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out id))
            {
                MessageBox.Show("Please select a task from the list to update!", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            AddOrUpdate update = new();
            update.taskID = Convert.ToInt32(txtID.Text);
            update.ShowDialog();
            TaskService _service = new TaskService();
            var result = _service.GetTasksForUser(UserSession.UserId);
            dgvTaskList.DataSource = null;
            dgvTaskList.DataSource = result;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TaskService _taskService = new();
            AddOrUpdate add = new();
            add.ShowDialog();
            var result = _taskService.GetTasksForUser(UserSession.UserId);
            dgvTaskList.DataSource = null;
            dgvTaskList.DataSource = result;
        }

        private void btnDeleteCategogy_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng đã chọn gì trong ComboBox chưa
            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category to delete!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idToDelete = (int)cboCategory.SelectedValue;
            string nameToDelete = cboCategory.Text;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete the category '{nameToDelete}'?","Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                CategoryService _service = new();
                string result = _service.DeleteCategoryById(idToDelete);

                if (result == "Success")
                {
                    MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Gọi hàm refresh lại dữ liệu trên Form sau khi xóa
                    btnRefresh_Click(sender, e);
                }
                else
                    MessageBox.Show(result, "Error delete data", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}