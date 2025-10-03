using Server.DbEntitys;
using Server.DbLogic;
using System.Net;

namespace Server
{
    internal class Program
    {
        static void Main()
        {
            var context = new AppDbContext();
            context.Database.EnsureCreated();

            var dbMan = new DbMan(context);
            var listener = new System.Net.Sockets.TcpListener(IPAddress.Any, 8000);
            var network = new Networkk(listener, dbMan);
            network.Listen();

            Console.WriteLine("Server started...");
            Console.ReadLine();
        }
    }
}
