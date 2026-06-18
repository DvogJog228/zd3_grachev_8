using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3.Models
{
    /// <summary>
    /// Класс-потомок "Легковая машина"
    /// </summary>
    public class PassengerCar : Car
    {
        public int YearOfManufacture { get; set; } // Год выпуска

        // Еще 2 свойства
        public int NumberOfDoors { get; set; } // Количество дверей
        public bool HasClimateControl { get; set; }// Наличие климат-контроля

        public PassengerCar(string model, string color, double mileage, double fuelConsumption,
        int year, int doors, bool hasClimate)
        : base(model, color, mileage, fuelConsumption)
        {
            YearOfManufacture = year;
            NumberOfDoors = doors;
            HasClimateControl = hasClimate;
        }

        /// <summary>
        /// Перекрывает функцию качества базового класса
        /// Формула: Qp = Q * 1.15 * год выпуска
        /// </summary>
        public override double CalculateQ()
        {
            double baseQ = base.CalculateQ();
            return baseQ * 1.15 * YearOfManufacture;
        }

        public override string ToString()
        {
            return $"[Потомок] {Model} ({Color}) | Год: {YearOfManufacture} | Дверей: {NumberOfDoors} | Qp = {CalculateQ():F2}";
        }
    }
}

