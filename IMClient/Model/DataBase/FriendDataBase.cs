namespace IMClient.Model.DataBase
{
    public class FriendDataBase
    {
        public string UserId { get; set; } = string.Empty;
        public string FriendId { get; set; } = string.Empty;
        public string FriendName { get; set; } = string.Empty;
        public string FriendAvatar { get; set; } = string.Empty;
        public DateTime LastUpdateTime { get; set; }
    }
}