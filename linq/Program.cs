using System;
using System.Linq;

namespace linq
{
    class Program
    {
        static void Main()
        {

            // Task 1
            var Employee = new[]
            {
                new { Position = "developer", Age = 25, Name = "Ivan" },
                new { Position = "nanager", Age = 34, Name = "Alice" },
                new { Position = "diretor", Age = 67, Name = "Maxm" }
            };

            var result_1 = Employee.OrderBy(n => n.Age);
            var emp_max = Employee.Max(n => n.Age);
            var emp_min = Employee.Min(n => n.Age);

            Console.WriteLine("Сотрудники по возрастанию: ");
            foreach (var emp in result_1)
            {
                Console.WriteLine($"Имя: {emp.Name}, Возраст: {emp.Age}, Должность: {emp.Position}");
            }
            Console.WriteLine($"\nМаксимальный возраст сотрудника {emp_max}" +
                $"\nМинимальный возраст сотрудника {emp_min}");

            //Task 2
            List<string> words = new List<string> { "apple", "orange", "cat", "juice", "cloud", "sheep", "pink", "window", "strawberry", "man" };

            var result_2 = words.Count();
            var result_sum = words.Where(w => w.Length > 8).Count();

            Console.WriteLine($"Общее кол-во слов: {result_2}" +
                $"\nКол-во слов размером больше 8: {result_sum}\n");

            //Task 3

            var Products = new[]
            {
                new{Title="apple", Category="fruits", Price= 25.76 },
                new{Title="potato", Category="vegetables", Price=45.06 },
                new{Title="orange", Category="fruits", Price= 12.45},
                new{Title="carrot", Category="vegetables", Price=10.87 },
                new{Title="banana", Category="fruits", Price=15.4 },
                new{Title="chiken", Category="meat", Price=70.9}
            };

            var result_3 = Products.OrderBy(n => n.Price);

            Console.WriteLine("Продукты по убывнию стоимости: ");
            foreach (var p in result_3)
            {
                Console.WriteLine($"Название: {p.Title}, категория: {p.Category}, цена: {p.Price}");
            }

            var countMeat = Products.Where(n => n.Category == "meat").Count();
            var countFruit = Products.Where(n => n.Category == "fruits").Count();
            var countVeg = Products.Where(n => n.Category == "vegetables").Count();

            Console.WriteLine();

            Console.WriteLine("Количество продуктов по категориям: ");
            Console.WriteLine($"Мясо: {countMeat} шт.\nФрукты: {countFruit} шт.\nОвощи: {countVeg} шт.");
        }
    }
}