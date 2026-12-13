using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PcBuilder.Pages
{
    public partial class BuilderPage : Page
    {
        private List<basepart_> _allParts;
        private ObservableCollection<basepart_> _selectedParts = new ObservableCollection<basepart_>();

        public BuilderPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allParts = AppData.Context.basepart_.ToList();

            var categories = new List<parttype_> { new parttype_ { id = 0, name = "Все категории" } };
            categories.AddRange(AppData.Context.parttype_.ToList());
            CbCategory.ItemsSource = categories;
            CbCategory.SelectedIndex = 0;

            var brands = new List<manufacturer_> { new manufacturer_ { id = 0, name = "Все производители" } };
            brands.AddRange(AppData.Context.manufacturer_.ToList());
            CbManufacturer.ItemsSource = brands;
            CbManufacturer.SelectedIndex = 0;

            LvSelected.ItemsSource = _selectedParts;
            ApplyFilters();
            UpdateBuildSummary();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allParts == null) return;

            IEnumerable<basepart_> filtered = _allParts;

            if (!string.IsNullOrWhiteSpace(TbSearch.Text))
            {
                string query = TbSearch.Text.Trim().ToLower();
                filtered = filtered.Where(p => p.name.ToLower().Contains(query));
            }

            if (CbCategory.SelectedItem is parttype_ cat && cat.id != 0)
            {
                filtered = filtered.Where(p => p.parttypeid == cat.id);
            }

            if (CbManufacturer.SelectedItem is manufacturer_ brand && brand.id != 0)
            {
                filtered = filtered.Where(p => p.manufacturerid == brand.id);
            }

            LvCatalog.ItemsSource = filtered.ToList();
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is basepart_ part)
            {
                if (part.parttypeid != 8)
                {
                    var existing = _selectedParts.FirstOrDefault(p => p.parttypeid == part.parttypeid);
                    if (existing != null)
                        _selectedParts.Remove(existing);
                }

                _selectedParts.Add(part);
                UpdateBuildSummary();
            }
        }

        private void BtnRemovePart_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is basepart_ part)
            {
                _selectedParts.Remove(part);
                UpdateBuildSummary();
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _selectedParts.Clear();
            UpdateBuildSummary();
        }

        private void UpdateBuildSummary()
        {
            decimal total = _selectedParts.Sum(p => p.price);
            TbTotalPrice.Text = $"{total:N0} руб.";

            var errors = CheckCompatibility();
            if (errors.Count == 0)
            {
                BorderStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7"));
                TbStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#166534"));
                TbStatus.Text = _selectedParts.Count == 0
                    ? "Выберите комплектующие из каталога слева"
                    : "✓ Все выбранные комплектующие совместимы!";
            }
            else
            {
                BorderStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                TbStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#991B1B"));
                TbStatus.Text = "Ошибки совместимости:\n" + string.Join("\n", errors.Select(err => "• " + err));
            }
        }

        private List<string> CheckCompatibility()
        {
            var errors = new List<string>();

            var cpu = _selectedParts.FirstOrDefault(p => p.cpu_ != null)?.cpu_;
            var mb = _selectedParts.FirstOrDefault(p => p.motherboard_ != null)?.motherboard_;
            var cooler = _selectedParts.FirstOrDefault(p => p.processorcooler_ != null)?.processorcooler_;
            var pcCase = _selectedParts.FirstOrDefault(p => p.case_ != null)?.case_;
            var ram = _selectedParts.FirstOrDefault(p => p.ram_ != null)?.ram_;
            var gpu = _selectedParts.FirstOrDefault(p => p.gpu_ != null)?.gpu_;
            var psu = _selectedParts.FirstOrDefault(p => p.powersupply_ != null)?.powersupply_;

            if (cpu != null && mb != null && cpu.socketid != mb.socketid)
                errors.Add($"Сокет процессора ({cpu.socket_.name}) не подходит к материнской плате ({mb.socket_.name}).");

            if (cpu != null && cooler != null)
            {
                bool coolerSupportsCpu = cooler.socketprocessorcooler_.Any(s => s.socketid == cpu.socketid);
                if (!coolerSupportsCpu)
                    errors.Add($"Кулер не поддерживает сокет процессора ({cpu.socket_.name}).");
            }

            if (mb != null && cooler != null)
            {
                bool coolerSupportsMb = cooler.socketprocessorcooler_.Any(s => s.socketid == mb.socketid);
                if (!coolerSupportsMb)
                    errors.Add($"Кулер не поддерживает сокет материнской платы ({mb.socket_.name}).");
            }

            if (mb != null && pcCase != null)
            {
                bool caseSupportsMb = pcCase.boardformfactorcase_.Any(f => f.formfactorid == mb.formfactorid);
                if (!caseSupportsMb)
                    errors.Add($"Форм-фактор платы ({mb.formfactor_.name}) не помещается в выбранный корпус.");
            }

            if (mb != null && ram != null && mb.memorytypeid != ram.memorytypeid)
                errors.Add($"Тип памяти ОЗУ ({ram.memorytype_.name}) не подходит к материнской плате ({mb.memorytype_.name}).");

            if (gpu != null && psu != null && gpu.recommendpower.HasValue && psu.power < gpu.recommendpower.Value)
                errors.Add($"Мощности БП ({psu.power} Вт) недостаточно для видеокарты (нужно от {gpu.recommendpower.Value} Вт).");

            return errors;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedParts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно комплектующее в сборку!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TbAssemblyName.Text) || string.IsNullOrWhiteSpace(TbAuthor.Text))
            {
                MessageBox.Show("Укажите название сборки и имя автора!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var errors = CheckCompatibility();
            if (errors.Count > 0)
            {
                var res = MessageBox.Show("В сборке есть ошибки совместимости! Всё равно сохранить?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (res != MessageBoxResult.Yes) return;
            }

            try
            {
                var newAssembly = new assembly_
                {
                    name = TbAssemblyName.Text.Trim(),
                    author = TbAuthor.Text.Trim()
                };

                AppData.Context.assembly_.Add(newAssembly);
                AppData.Context.SaveChanges();

                foreach (var part in _selectedParts)
                {
                    AppData.Context.partassembly_.Add(new partassembly_
                    {
                        assemblyid = newAssembly.id,
                        partid = part.id
                    });
                }

                AppData.Context.SaveChanges();
                MessageBox.Show("Сборка успешно сохранена!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                TbAssemblyName.Clear();
                TbAuthor.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
