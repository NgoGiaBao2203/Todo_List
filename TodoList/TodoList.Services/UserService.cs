using TodoList.Repository;
using TodoList.Repository.Entities;

namespace TodoList.Services
{
    public class UserService
    {
        /// <summary>
        /// Hàm này dùng để check thông tin đăng nhập
        /// </summary>
        /// <param name="name"></param>
        /// <param name="email"></param>
        /// <param name="pass"></param>
        /// <returns></returns>
        public User? CheckLogin(string name, string email, string pass)
        {
            UserRepository repo = new();
            User? account = repo.Get(name, email);
            if (account == null)
                return null; // không tồn tại Email or Name
            if (account.Password == pass)
                return account;
            return null;
        }
        
        /// <summary>
        /// Hàm này trả về tất cả user
        /// </summary>
        /// <returns></returns>
        public List<User> GetAllUser()
        {
            UserRepository repo = new();
            return repo.GetAll();
        }
        /// <summary>
        /// Hàm này xóa theo ID
        /// </summary>
        /// <param name="id"></param>
        public void DeleteUser(int id)
        {
            UserRepository _repo = new();
            _repo.Delete(id);
        }
        /// <summary>
        /// Hàm để cập nhật user
        /// </summary>
        /// <param name="user"></param>
        public void UpdateUser(User user)
        {
            UserRepository _repo = new();
            _repo.Update(user);
        }
    }
}
