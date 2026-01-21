using Microsoft.EntityFrameworkCore;
using TodoList.Repository.Entities;

namespace TodoList.Repository
{
    public class UserRepository
    {
        /// <summary>
        /// Hàm này xác nhận coi name và email có giống với DB không
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        public User? Get (string name, string email)
        {
            TodoListDbContext db = new TodoListDbContext ();
            return db.Users.FirstOrDefault(x => x.Name == name || x.Email == email);
        }

        /// <summary>
        /// Hàm này trả về tất cả user
        /// </summary>
        /// <returns></returns>
        public List<User> GetAll()
        {
            TodoListDbContext _db = new();
            return _db.Users.ToList();
        }
        /// <summary>
        /// Hàm này xóa theo ID
        /// </summary>
        /// <param name="id"></param>
        public void Delete(int id)
        {
            TodoListDbContext _db = new();
            var user = _db.Users.FirstOrDefault(b => b.UserId == id);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }
        }
        /// <summary>
        /// Hàm để cập nhật user
        /// </summary>
        /// <param name="user"></param>
        public void Update(User user)
        {
            TodoListDbContext _db = new();
            _db.Users.Update(user); 
            _db.SaveChanges();
        }
    }
}
