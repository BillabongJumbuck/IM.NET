using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model.Message;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.Model.UI
{
    public partial class GroupViewModel : ChatParticipantViewModel
    {
        [ObservableProperty]
        private string groupId = string.Empty;
    }
}
