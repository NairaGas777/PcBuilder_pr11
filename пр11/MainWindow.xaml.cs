using System.Windows;
using PcBuilder.Pages;

namespace PcBuilder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new BuilderPage());
        }

        private void BtnBuilder_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BuilderPage());
        }

        private void BtnSaved_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new SavedAssembliesPage());
        }
    }
}
