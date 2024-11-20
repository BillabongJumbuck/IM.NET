using CommunityToolkit.Mvvm.ComponentModel;

namespace IMClient.Model
{
    public partial class Friend : ObservableObject
    {
        private string? FriendId { get; set; } = null!;
        [ObservableProperty]
        private string? name;

        [ObservableProperty]
        private string? avatar;

        [ObservableProperty]
        private bool? isFriend;

        [ObservableProperty]
        private string buttonText = "添加";
    }
}