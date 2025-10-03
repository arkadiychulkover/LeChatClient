namespace Server.DbEntitys
{
    public class Messages
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public int UserId { get; set; }
        public Users User { get; set; }
    }
}
