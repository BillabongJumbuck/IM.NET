using System.Windows.Controls;

namespace IMClient.ViewModels
{
    public interface INavigationService
    {
        Frame? Frame { get; }
        void NavigateTo(string uri);
    }

    public class Navigation : INavigationService
    {
        private readonly Frame _frame;

        public Frame? Frame => _frame;

        public Navigation(Frame frame)
        {
            _frame = frame;
        }

        public void NavigateTo(string uri)
        {
            _frame.Navigate(new Uri(uri, UriKind.Relative));
        }
    }
}
