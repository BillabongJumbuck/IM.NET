using System.Windows.Controls;

namespace IMClient.View
{
    public partial class ChatPage : Page
    {
        private static ChatPageViewModel? _viewModel;

        public ChatPage()
        {
            InitializeComponent();
            if (_viewModel == null)
            {
                _viewModel = new ChatPageViewModel();
            }
            DataContext = _viewModel;
        }

        public static ChatPageViewModel? GetViewModel()
        {
            if (_viewModel == null)
            {
                _viewModel = new ChatPageViewModel();
            }
            return _viewModel;
        }
    }
}
