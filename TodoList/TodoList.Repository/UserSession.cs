using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.Repository
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string? UserName { get; set; }
    }
}
