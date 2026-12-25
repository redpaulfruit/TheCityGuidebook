using System.Windows;

namespace TheCityGuidebook.Services
{
    public sealed class WPFNotificationService : INotificationService
    {
        public void ShowInformation(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
