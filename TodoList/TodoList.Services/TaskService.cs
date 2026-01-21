using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repository;
using TodoList.Repository.Entities;

namespace TodoList.Services
{
    public class TaskService
    {
        /// <summary>
        /// Hàm này trả về tất cả trong table Task
        /// </summary>
        /// <returns></returns>
        public List<Repository.Entities.Task> GetAllTask()
        {
            TaskRepository _repo = new();
            return _repo.GetAll();
        }

        /// <summary>
        /// Hàm này dùng để lấy 1 task cụ thể dựa trên ID để hiển thị lên Form Update
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Repository.Entities.Task? GetTask(int id)
        {
            TaskRepository _repo = new();
            return _repo.Get(id);
        }

        /// <summary>
        /// Hàm dùng để xóa task
        /// </summary>
        /// <param name="id"></param>
        public void DeleteTask(int id)
        {
            TaskRepository _repo = new();
            _repo.Delete(id);
        }

        /// <summary>
        /// Hàm này dùng để tạo task mới
        /// </summary>
        /// <param name="task"></param>
        public void AddTask(Repository.Entities.Task task)
        {
            TaskRepository _repo = new();
            _repo.Create(task);
        }

        /// <summary>
        /// Hàm này dùng để cập nhật task
        /// </summary>
        /// <param name=""></param>
        public void UpdateTask(Repository.Entities.Task task)
        {
            TaskRepository _repo = new();
            _repo.Update(task);
        }


        public List<TodoList.Repository.Entities.Task> GetTasksForUser(int userId)
        {
            TaskRepository _repo = new();
            return _repo.GetTasksByUserId(userId);
        }
    }
}
