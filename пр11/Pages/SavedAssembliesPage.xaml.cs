using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PcBuilder.Pages
{
    public partial class SavedAssembliesPage : Page
    {
        public SavedAssembliesPage()
        {
            InitializeComponent();
            LoadAssemblies();
        }

        private void LoadAssemblies()
        {
            LvAssemblies.ItemsSource = AppData.Context.assembly_.ToList();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is assembly_ item)
            {
                if (MessageBox.Show($"Удалить сборку «{item.name}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    AppData.Context.partassembly_.RemoveRange(item.partassembly_);
                    AppData.Context.assembly_.Remove(item);
                    AppData.Context.SaveChanges();
                    LoadAssemblies();
                }
            }
        }
    }
}
