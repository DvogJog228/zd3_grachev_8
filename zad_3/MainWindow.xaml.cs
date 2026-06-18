using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using zad_3.Models;
using zad_3.Services;

namespace zad_3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CarManager _manager = new CarManager();
        public MainWindow()
        {
            InitializeComponent();
            // Привязка коллекции 2(ObservableCollection) к DataGrid
            DgCars.ItemsSource = _manager.CarsObservable;

            // Добавим тестовые данные для демонстрации
            _manager.AddCar(new Car("Lada", "White", 200000, 10));
            _manager.AddCar(new PassengerCar("BMW", "Black", 120000, 9, 2018, 4, true));
            _manager.AddCar(new PassengerCar("Toyota", "Red", 150000, 8.5, 2022, 5, true));
        }
        private void AddBaseCar_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TxtMileage.Text, out double m) && double.TryParse(TxtFuel.Text, out double f))
            {
                // Вызов перегрузки 2 (по параметрам)
                _manager.AddCar(TxtModel.Text, TxtColor.Text, m, f);
            }
        }

        private void AddDerivedCar_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TxtMileage.Text, out double m) && double.TryParse(TxtFuel.Text, out double f) && int.TryParse(TxtYear.Text, out int y))
            {
                var car = new PassengerCar(TxtModel.Text, TxtColor.Text, m, f, y, 4, true);
                // Вызов перегрузки 1 (по объекту)
                _manager.AddCar(car);
            }
        }

        private void RemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            if (DgCars.SelectedItem is Car selectedCar)
            {
                _manager.RemoveCar(selectedCar); // Перегрузка удаления 1
            }
        }

        // --Демонстрация LINQ ---
        private void LinqAverage_Click(object sender, RoutedEventArgs e)
        {
            TxtOutput.Text = $"Среднее качество Q: {_manager.GetAverageQ():F2}";
        }
        private void LinqTop3_Click(object sender, RoutedEventArgs e)
        {
            var topCars = _manager.GetTopCarsByQuality(3);
            TxtOutput.Text = "Топ-3 машины по качеству:\n" + string.Join("\n", topCars.Select(c => c.ToString()));
        }

        private void LinqModern_Click(object sender, RoutedEventArgs e)
        {
            var modern = _manager.GetModernPassengerCars(2015);
            TxtOutput.Text = "Современные легковые (>= 2015):\n" + string.Join("\n", modern.Select(c => c.ToString()));
        }

        private void LinqRemoveByModel_Click(object sender, RoutedEventArgs e)
        {
            int count = _manager.RemoveCarsByModel("Toyota"); // Перегрузка удаления 2 + LINQ
            TxtOutput.Text = $"Удалено машин по модели 'Toyota': {count}";
        }
    }
}

