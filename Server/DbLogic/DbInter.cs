using Server.DbEntitys;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Server.DbLogic
{
    public interface DbInter
    {
        Task<bool> AddUser(Users user);
        Task<bool> UpdateUser(Users user);
        Task<bool> DeleteUser(Users user);
        Task<Users?> GetUser(string userName);
        Task<List<string>> GetAllMessages();
        Task<List<string>> GetAllUsers();
        public Task<bool> AddMessage(string userName, string messageText);
    }
}
