using CommunityToolkit.Mvvm.ComponentModel;

namespace IMClient.Model.UI;
public partial class FriendNotification : ObservableObject
{
    [ObservableProperty]
    private string? name;

    [ObservableProperty]
    private string? avatar;

    [ObservableProperty]
    private string? action;

    [ObservableProperty]
    private string? time;

    [ObservableProperty]
    private string? message;

    [ObservableProperty]
    private string? status;

    [ObservableProperty]
    private string? senderId;
    
    [ObservableProperty]
    private string requestMessageId = null!;
}
