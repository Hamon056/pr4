using System;

namespace InheritanceExample
{
    // Базовый класс
    public class Vehicle
    {
        public string Brand = "Общий транспорт";

        public void DisplayInfo()
        {
            Console.WriteLine($"Тип: {Brand}");
        }
    }

    // Подкласс, который наследуется от Vehicle
    // Мы помечаем его ключевым словом sealed, чтобы запретить дальнейшее наследование
    public sealed class Car : Vehicle
    {
        public int Speed = 120;

        public void Drive()
        {
            Console.WriteLine($"Машина {Brand} едет со скоростью {Speed} км/ч.");
        }
    }

    /* ПОПЫТКА НАСЛЕДОВАНИЯ:
       Если мы попробуем раскомментировать код ниже, программа НЕ СКОМПИЛИРУЕТСЯ.
       Ошибка CS0509: 'SportCar': нельзя наследоваться от запечатанного типа 'Car'.
    */

    // public class SportCar : Car 
    // { 
    // }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Демонстрация работы классов ---\n");

            // 1. Создаем объект базового класса
            Vehicle genericVehicle = new Vehicle();
            genericVehicle.DisplayInfo();

            // 2. Создаем объект подкласса
            Car myCar = new Car();
            myCar.Brand = "Toyota"; // Изменяем переменную, унаследованную от Vehicle
            myCar.DisplayInfo();    // Вызываем метод базового класса
            myCar.Drive();          // Вызываем собственный метод класса Car

            Console.WriteLine("\n--- Демонстрация запрета наследования ---");
            Console.WriteLine("Класс 'Car' помечен как 'sealed'.");
            Console.WriteLine("Любая попытка создать 'class SportCar : Car' приведет к ошибке компиляции.");

            // Завершение работы
            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}