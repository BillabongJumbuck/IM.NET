using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models
{
    public class Group
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("groupId")]
        public string GroupId { get; set; } = null!;

        [BsonElement("groupName")]
        public string GroupName { get; set; } = null!;

        [BsonElement("avatar")]
        public string Avatar { get; set; } = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/group_default.png";

        [BsonElement("adminId")]
        public string AdminId { get; set; } = null!;

        [BsonElement("members")]
        public string[] Members { get; set; } = Array.Empty<string>();

        public void GenerateGroupId()
        {
            if (GroupId == null)
            {
                string timestamp = DateTime.UtcNow.Ticks.ToString().Substring(8, 6);
                string randomNum = new Random().Next(10000, 100000).ToString().Substring(1, 4);
                this.GroupId = timestamp + randomNum;
            }
        }

        // 获取群组成员列表
        public string[] GetMembers()
        {
            return Members ?? Array.Empty<string>();
        }

        // 检查用户是否是群组成员
        public bool IsMember(string userId)
        {
            return Members?.Contains(userId) ?? false;
        }

        // 检查用户是否是管理员
        public bool IsAdmin(string userId)
        {
            return AdminId == userId;
        }
    }
}
