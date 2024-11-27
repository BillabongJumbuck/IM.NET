using IMClient.Model.DTO;
using IMClient.Model.UI;
using IMClient.Model.DataBase;

namespace IMClient.Model.Mappers
{
    public static class FriendMapper
    {
        public static FriendViewModel ToViewModel(FriendDto dto)
        {
            return new FriendViewModel
            {
                Id = dto.UserId,
                Name = dto.UserName,
                Avatar = dto.Avatar,
                IsFriend = true,
                ButtonText = "已是好友"
            };
        }

        public static FriendDataBase ToEntity(FriendDto dto, string userId)
        {
            return new FriendDataBase
            {
                UserId = userId,
                FriendId = dto.UserId,
                FriendName = dto.UserName,
                FriendAvatar = dto.Avatar,
                LastUpdateTime = DateTime.Now
            };
        }

        public static FriendViewModel ToViewModel(FriendDataBase entity)
        {
            return new FriendViewModel
            {
                Id = entity.FriendId,
                Name = entity.FriendName,
                Avatar = entity.FriendAvatar ?? string.Empty,
                IsFriend = true,
                ButtonText = "已是好友"
            };
        }
    }
}
