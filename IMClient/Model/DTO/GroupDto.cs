

namespace IMClient.Model.DTO
{
    public class Group
    {
        public string GroupId { get; set; } = null!;

        public string GroupName { get; set; } = null!;

        public string Avatar { get; set; } = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/group_default.png";

        public string Creator { get; set; } = null!;  // 群主
        
        public string[] AdminId { get; set; } = Array.Empty<string>();

        public string[] Members { get; set; } = Array.Empty<string>();
    }
}
