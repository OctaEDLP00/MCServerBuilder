using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MCServerBuilder.Views
{
    public partial class MessageBoxWindow : Window
    {
        public string Message
        {
          set => MessageText.Text = value;
        }

        public MessageBoxWindow()
        {
          InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
          Close();
        }
    }
}
