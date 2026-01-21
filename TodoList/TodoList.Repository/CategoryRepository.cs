using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repository.Entities;

namespace TodoList.Repository
{
    public class CategoryRepository
    {
        /// <summary>
        /// Hàm này trả vê tất cả trong Table Caterogy
        /// </summary>
        /// <returns></returns>
        public List<Category> GetAll()
        {
            TodoListDbContext _db = new();
            return _db.Categories.ToList();
        }

        /// <summary>
        /// Hàm dùng để tạo task mới
        /// </summary>
        /// <param name="cat"></param>
        public void Create(Category cat)
        {
            TodoListDbContext _db = new();
            _db.Categories.Add(cat);
            _db.SaveChanges(); // SQL sẽ tự sinh ID tại đây
        }

        /// <summary>
        /// Hàm này để xóa category
        /// </summary>
        /// <param name="name"></param>
        public void Delete (string name)
        {
            TodoListDbContext _db = new();
            var item = _db.Categories.FirstOrDefault(x => x.CategoryName == name);

            if (item != null)
            {
                _db.Categories.Remove(item);
                _db.SaveChanges(); 
            }

        }
        /// <summary>
        ///   // Chỉ lấy những danh mục thuộc về người dùng nào đó
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Category> GetCategoriesByUserId(int userId)
        {
            TodoListDbContext _db = new();
            return _db.Categories
                  .Where(c => c.UserId == userId)
                  .ToList();
        }
    }
}
