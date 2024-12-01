namespace IMClient.Model.DataBase;

public class GroupDataBase
{
    public string UserId { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string GroupAvatar { get; set; } = string.Empty;
    public string Creator { get; set; } = string.Empty;
    public DateTime LastUpdateTime { get; set; }
}