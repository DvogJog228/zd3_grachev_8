using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using zad_3.Models;


namespace zad_3.Services
{
    public class CarManager
    {
        // Коллекция 1: List<T> для внутренней логики и LINQ-запросов
        private List<Car> _carsList = new List<Car>();

        // Коллекция 2: ObservableCollection<T> для привязки данных в WPF (INotifyCollectionChanged)
        public ObservableCollection<Car> CarsObservable { get; } = new ObservableCollection<Car>();

        #region Методы добавления (2 перегрузки)

        // Перегрузка 1: Добавление готового объекта
        public void AddCar(Car car)
        {
            if (car == null) throw new ArgumentNullException(nameof(car));
            _carsList.Add(car);
            CarsObservable.Add(car);
        }

        // Перегрузка 2: Добавление по параметрам базового класса
        public void AddCar(string model, string color, double mileage, double fuelConsumption)
        {
            var newCar = new Car(model, color, mileage, fuelConsumption);
            AddCar(newCar);
        }
        #endregion

        #region Методы удаления (2 перегрузки)

        // Перегрузка 1: Удаление по ссылке на объект
        public bool RemoveCar(Car car)
        {
            bool removed = _carsList.Remove(car);
            if (removed) CarsObservable.Remove(car);
            return removed;
        }

        // Перегрузка 2: Удаление по модели (с использованием LINQ)
        public int RemoveCarsByModel(string model)
        {
            // LINQ: поиск объектов для удаления
            var carsToRemove = _carsList.Where(c => c.Model.Equals(model, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var car in carsToRemove)
            {
                _carsList.Remove(car);
                CarsObservable.Remove(car);
            }
            return carsToRemove.Count;
        }
        #endregion

        #region Методы LINQ

        // LINQ: Получить средний показатель качества Q
        public double GetAverageQ()
        {
            if (!_carsList.Any()) return 0;
            return _carsList.Average(c => c.CalculateQ());
        }

        // LINQ: Получить топ-N машин с наибольшим Q
        public IEnumerable<Car> GetTopCarsByQuality(int count)
        {
            return _carsList
            .OrderByDescending(c => c.CalculateQ())
            .Take(count);
        }

        // LINQ: Фильтрация только машин-потомков, выпущенных после заданного года
        public IEnumerable<PassengerCar> GetModernPassengerCars(int minYear)
        {
            return _carsList
            .OfType<PassengerCar>() // LINQ фильтрация по типу
            .Where(pc => pc.YearOfManufacture >= minYear);
        }
        #endregion
    }
}

