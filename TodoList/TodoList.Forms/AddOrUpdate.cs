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
    public partial class AddOrUpdate : Form
    {
        public int taskID { get; set; } = 0;
        public int ownerID { get; set; } = 0;

        private TaskService _taskService = new();
        private CategoryService _categoryService = new();

        public AddOrUpdate()
        {
            InitializeComponent();
        }

        private void AddOrUpdate_Load(object sender, EventArgs e)
        {
            // Admin (UserId = 1) hiện tất cả Category của hệ thống
            if (UserSession.UserId == 1)
            {
                cboCategory.DataSource = _categoryService.GetAllCategory();
            }
            else
            {             
                cboCategory.DataSource = _categoryService.GetAllCategoryByUserId(UserSession.UserId);
            }
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";

            if (taskID > 0)
            {
                lblAdOrUpdate.Text = "Update Task Information";
                var taskObj = _taskService.GetTask(taskID);
                if (taskObj != null)
                {
                    txtName.Text = taskObj.TaskName ?? "";
                    txtStatus.Text = taskObj.Status ?? "";
                    txtDecription.Text = taskObj.Description ?? "";
                    dtpCreatedAt.Value = taskObj.CreatedAt ?? DateTime.Now;
                    dtpDeadline.Value = taskObj.Deadline ?? DateTime.Now;
                    cboCategory.SelectedValue = taskObj.CategoryId;
                    // Gán lại ownerID từ database để Admin không sửa nhầm chủ sở hữu
                    this.ownerID = taskObj.UserId;
                }
            }
            else
            {
                lblAdOrUpdate.Text = "Add a New Task...";
                dtpCreatedAt.Value = DateTime.Now;
                dtpDeadline.Value = DateTime.Now;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string inputCatName = cboCategory.Text.Trim();
            if (string.IsNullOrEmpty(inputCatName))
            {
                MessageBox.Show("Please select or enter a Category!");
                return;
            }
            // Nếu Admin sửa Task là chủ cũ. Nếu tạo mới thì là chính Admin/User đó.
            int targetUserId = (taskID > 0) ? this.ownerID : UserSession.UserId;
            // Tìm Category hiện có
            var existingCat = _categoryService.GetAllCategory()
                .FirstOrDefault(x => x.CategoryName.ToLower() == inputCatName.ToLower() && x.UserId == targetUserId);

            int finalCatId;
            if (existingCat == null)
            {
                Category newCat = new Category { CategoryName = inputCatName, UserId = targetUserId };
                _categoryService.AddCategory(newCat);
                finalCatId = newCat.CategoryId;
            }
            else
            {
                finalCatId = existingCat.CategoryId;
            }
            TodoList.Repository.Entities.Task currentTask;

            if (taskID > 0)
            {
                var dbTask = _taskService.GetTask(taskID);
                if (dbTask == null) return;
                currentTask = dbTask;
            }
            else
            {
                currentTask = new TodoList.Repository.Entities.Task
                {
                    CreatedAt = DateTime.Now,
                    UserId = targetUserId
                };
            }
            currentTask.TaskName = txtName.Text.Trim();
            currentTask.Description = txtDecription.Text.Trim();
            currentTask.Status = txtStatus.Text.Trim();
            currentTask.Deadline = dtpDeadline.Value;
            currentTask.CategoryId = finalCatId;
            currentTask.UserId = targetUserId;
            try
            {
                if (taskID > 0)
                    _taskService.UpdateTask(currentTask);
                else
                    _taskService.AddTask(currentTask);

                MessageBox.Show("Save successful!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}