using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System;
using zad_3.Models;
using zad_3.Services;

namespace Cars.Tests
{
    [TestClass]
    public class UnitTest1
    {
        // Тест 1: Проверка формулы Q базового класса
        [TestMethod]
        public void CalculateQ_BaseClass_ReturnsCorrectValue()
        {
            // Arrange
            Car car = new Car("Test", "Blue", 100, 10);
            // Act
            double q = car.CalculateQ();
            // Assert
            Assert.AreEqual(10.0, q, 0.001); // 100 / 10 = 10
        }
        // Тест 2: Проверка формулы Qp класса-потомка
        [TestMethod]
        public void CalculateQ_DerivedClass_ReturnsCorrectValue()
        {
            // Arrange
            // Q = 100 / 10 = 10. Qp = 10 * 1.15 * 2020 = 23230
            PassengerCar pCar = new PassengerCar("Test", "Red", 100, 10, 2020, 4, true);
            // Act
            double qp = pCar.CalculateQ();
            // Assert
            Assert.AreEqual(23230.0, qp, 0.001);
        }
        // Тест 3: Проверка перегрузок методов добавления и удаления
        [TestMethod]
        public void AddRemove_Overloads_WorkCorrectly()
        {
            // Arrange
            CarManager manager = new CarManager();
            Car car1 = new Car("A", "B", 10, 2);
            // Act (Перегрузка 1)
            manager.AddCar(car1);
            // Act (Перегрузка 2)
            manager.AddCar("C", "D", 20, 4);
            int countBeforeRemove = manager.CarsObservable.Count;
            // Act (Удаление по объекту)
            manager.RemoveCar(car1);
            // Act (Удаление по модели)
            int removedCount = manager.RemoveCarsByModel("C");
            // Assert
            Assert.AreEqual(2, countBeforeRemove);
            Assert.AreEqual(1, removedCount);
            Assert.AreEqual(0, manager.CarsObservable.Count);
        }
        // Тест 4: Проверка LINQ методов
        [TestMethod]
        public void LinqMethods_FilterAndAggregate_WorkCorrectly()
        {
            // Arrange
            CarManager manager = new CarManager();
            manager.AddCar(new PassengerCar("New", "W", 100, 10, 2020, 4, true));
            manager.AddCar(new PassengerCar("Old", "B", 100, 10, 2000, 4, false));
            manager.AddCar(new Car("Base", "R", 50, 5));
            // Act
            var modernCars = manager.GetModernPassengerCars(2015).ToList();
            double avgQ = manager.GetAverageQ();
            // Assert
            Assert.AreEqual(1, modernCars.Count); // Только машина 2020 года
            Assert.AreEqual("New", modernCars[0].Model);
            Assert.IsTrue(avgQ > 0); // Среднее должно рассчитаться без ошибок
        }
    }
}

