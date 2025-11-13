using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp15
{
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
                MainFrame.Navigate(new ImagesPage()); // דף התחלתי
            }

            private void BackButton_Click(object sender, RoutedEventArgs e)
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
            }

            private void ForwardButton_Click(object sender, RoutedEventArgs e)
            {
                if (MainFrame.CanGoForward)
                    MainFrame.GoForward();
            }

            private void ImagesButton_Click(object sender, RoutedEventArgs e)
            {
                MainFrame.Navigate(new ImagesPage());
            }

            private void ListViewButton_Click(object sender, RoutedEventArgs e)
            {
                MainFrame.Navigate(new ListViewPage());
            }

            private void CalendarButton_Click(object sender, RoutedEventArgs e)
            {
                MainFrame.Navigate(new CalendarPage());
            }

            private void TextBlockButton_Click(object sender, RoutedEventArgs e)
            {
                MainFrame.Navigate(new TextBlockPage());
            }
        }
    }
