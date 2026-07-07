using System.Windows;
using System.Windows.Input;

namespace Autorization.Views
{
    /// <summary>
    /// Interaction logic for PositiveResponseWnd.xaml
    /// </summary>
    public partial class PositiveResponseWnd : Window
    {
        public PositiveResponseWnd()
        {
            InitializeComponent();
        }
        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
