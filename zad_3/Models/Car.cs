using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3.Models
{
    /// <summary>
    /// Базовый класс "Машина" (Вариант 8)
    /// </summary>
    public class Car
    {
        // Поля из задания
        public double Mileage { get; set; } // Пробег
        public double FuelConsumption { get; set; } // Расход на км

        // 2 своих дополнительных поля
        public string Model { get; set; } // Модель
        public string Color { get; set; } // Цвет

        // Конструктор
        public Car(string model, string color, double mileage, double fuelConsumption)
        {
            Model = model;
            Color = color;
            Mileage = mileage;
            FuelConsumption = fuelConsumption;
        }

        /// <summary>
        /// Функция определяет качество объекта Q
        /// Формула: Q = пробег / расход на км
        /// </summary>
        public virtual double CalculateQ()
        {
            if (FuelConsumption == 0) return 0; // Защита от деления на ноль
            return Mileage / FuelConsumption;
        }

        /// <summary>
        /// Вывод информации об объекте
        /// </summary>
        public override string ToString()
        {
            return $"[Базовая] {Model} ({Color}) | Пробег: {Mileage} км | Расход: {FuelConsumption} л/км | Q = {CalculateQ():F2}";
        }
    }
}

