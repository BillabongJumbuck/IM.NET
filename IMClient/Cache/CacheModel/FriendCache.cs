using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMClient.Cache.CacheModel
{
    [Table("friend_cache")]
    public class FriendCache
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("user_id")]
        public string UserId { get; set; } = string.Empty;  // 当前登录用户的ID

        [Required]
        [Column("friend_id")]
        public string FriendId { get; set; } = string.Empty;

        [Required]
        [Column("friend_name")]
        public string FriendName { get; set; } = string.Empty;

        [Column("friend_avatar")]
        public string? FriendAvatar { get; set; }

        [Column("last_update_time")]
        public DateTime LastUpdateTime { get; set; }
    }
}