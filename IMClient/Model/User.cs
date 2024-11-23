namespace IMClient.Model
{
    internal class User
    {
        public static string? UserId { get; set; }
        public static string? UserName { get; set; }
        public static string? UserAvatar { get; set; }


        public static string ToJson()
        {
            return "{\"userId\":\"" + UserId + "\",\"userName\":\"" + UserName + "\",\"userAvatar\":\"" + UserAvatar + "\"}";
        }
    }
}
