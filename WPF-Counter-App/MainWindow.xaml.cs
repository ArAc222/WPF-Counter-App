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

namespace WPF_Counter_App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private int counter = 0;

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            counter++;
            counterText.Text = counter.ToString();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            counter--;
            counterText.Text = counter.ToString();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            counter = 0;
            counterText.Text = counter.ToString();
        }

    }
}