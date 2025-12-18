using System.Windows;

namespace DemoExamOld
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new PartnersPage(MainFrame));
        }
    }
}
