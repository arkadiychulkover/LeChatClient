using Microsoft.EntityFrameworkCore;
using Server.DbEntitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Server.DbLogic
{
    public class DbMan : DbInter
    {
        private readonly AppDbContext _context;

        public DbMan(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddUser(Users user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(Users user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUser(Users user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Users?> GetUser(string userName)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == userName);
        }

        public async Task<List<string>> GetAllMessages()
        {
            return await _context.Messages
                .Include(m => m.User)
                .Select(m => $"{m.User.Name}: {m.Message}")
                .ToListAsync();
        }

        public async Task<List<string>> GetAllUsers()
        {
            return await _context.Users
                .Select(u => u.Name)
                .ToListAsync();
        }

        public async Task<bool> AddMessage(string userName, string message)
        {
            var user = await GetUser(userName);
            if (user != null)
            {
                var msg = new Messages
                {
                    User = user,
                    Message = message
                };
                await _context.Messages.AddAsync(msg);
                await _context.SaveChangesAsync();

                Console.WriteLine(message + userName);
                return true;
            }
            Console.WriteLine(message);
            return false;
        }

    }
}
