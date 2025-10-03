using System.Collections.Generic;

namespace Server.DbEntitys
{
    public class Users
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public List<Messages> Messages { get; set; } = new();
    }
}
