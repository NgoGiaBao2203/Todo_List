using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repository.Entities;

namespace TodoList.Repository
{
    public class TaskRepository
    {
        /// <summary>
        /// Hàm này lấy về địa chỉ Id của 1 task và trả về 1 where duy nhất
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Entities.Task? Get(int id)
        {
            TodoListDbContext _db = new();
            return _db.Tasks.FirstOrDefault(x => x.TaskId == id);
        }

        /// <summary>
        /// Hàm này trả về tất cả Table task 
        /// </summary>
        /// <returns></returns>
        public List<Entities.Task> GetAll()
        {
            TodoListDbContext _db = new();
            return _db.Tasks.Include(x => x.CategoryName).ToList();
        }
        /// <summary>
        /// Hàm này dùng để Thêm Task
        /// </summary>
        /// <param name="task"></param>
        public void Create(Entities.Task task)
        {
            TodoListDbContext _db = new();
            _db.Tasks.Add(task); //Insert into Book values(......)
            _db.SaveChanges();
        }
        /// <summary>
        /// Hàm này dùng để sửa task
        /// </summary>
        /// <param name="task"></param>
        public void Update(Entities.Task task)
        {
            TodoListDbContext _db = new();
            _db.Tasks.Update(task); //pdate Book set Name = 'Tên mới cho sách'
            _db.SaveChanges();
        }
        /// <summary>
        /// Hàm này dùng để xóa task
        /// </summary>
        /// <param name="id"></param>
        public void Delete(int id)
        {
            TodoListDbContext _db = new();
            var task = _db.Tasks.FirstOrDefault(b => b.TaskId == id);
            if (task != null)
            {
                _db.Tasks.Remove(task);
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// // Lấy danh sách Task theo UserId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<TodoList.Repository.Entities.Task> GetTasksByUserId(int userId)
        {
            TodoListDbContext _db = new();
            return _db.Tasks
                // SAI: .Include(t => t.CategoryName)
                // ĐÚNG: Bạn phải trỏ vào object Category
                .Include(t => t.CategoryName)
                .Where(t => t.UserId == userId)
                .ToList();
        }
    }
}
