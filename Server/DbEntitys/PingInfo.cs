using System.Collections.Generic;

namespace Server.DbEntitys
{
    public class PingEnt
    {
        public List<string> OnlineClient { get; set; } = new();
        public List<string> OfflineClient { get; set; } = new();
        public List<string> Messages { get; set; } = new();
    }
}
