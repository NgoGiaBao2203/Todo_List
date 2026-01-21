using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoList.Repository;
using TodoList.Repository.Entities;

namespace TodoList.Services
{
    public class CategoryService
    {
        /// <summary>
        /// Hàm này trả vê tất cả trong Table Caterogy
        /// </summary>
        /// <returns></returns>
        public List<Category> GetAllCategory()
        {
            CategoryRepository _reppo = new();
            return _reppo.GetAll();
        }

        /// <summary>
        /// hàm dùng để thêm Category
        /// </summary>
        /// <param name="cat"></param>
        public void AddCategory(Category cat)
        {
            CategoryRepository _repo = new();
            _repo.Create(cat);
        }

        /// <summary>
        /// Hàm nà dùng để xóa Category theo tên category
        /// </summary>
        /// <param name="name"></param>
        public string DeleteCategory(string name)
        {
            TodoListDbContext _db = new();
            var category = _db.Categories.FirstOrDefault(c => c.CategoryName == name);

            if (category == null)
                return "Category not found!";
            //Kiểm tra ràng buộc: Nếu có Task nào đang dùng CategoryId này thì không cho xóa
            bool hasTask = _db.Tasks.Any(t => t.CategoryId == category.CategoryId);
            if (hasTask)
            {
                return "Cannot delete! This category is currently linked to some tasks.";
            }
            _db.Categories.Remove(category);
            _db.SaveChanges();
            return "Success";
        }
        /// <summary>
        /// HÀm này show category theo ID người dùng nào đó
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Category> GetAllCategoryByUserId(int userId)
        {
            CategoryRepository _repo = new();
            return _repo.GetCategoriesByUserId(userId);
        }

        /// <summary>
        /// Hàm xóa category theo user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteCategoryById(int id)
        {
            TodoListDbContext _db = new();
            try
            {
                var category = _db.Categories.FirstOrDefault(c => c.CategoryId == id);

                if (category == null)
                {
                    return "Error: This category was not found in the system!";
                }

                bool hasTask = _db.Tasks.Any(t => t.CategoryId == id);
                if (hasTask)
                {
                    return "Cannot be deleted! This category contains tasks. You need to delete those tasks first.";
                }
                _db.Categories.Remove(category);
                _db.SaveChanges(); 
                return "Success";
            }
            catch (Exception ex)
            {
                return "Error " + ex.Message;
            }
        }
    }
}
