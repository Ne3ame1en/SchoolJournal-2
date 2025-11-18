using System;

class Program
{
    static void Main()
    {
        int choice = -1;

        while (choice != 0)
        {
            Console.Clear();
            Console.WriteLine("=== Головне меню ===");
            Console.WriteLine("1. Переглянути список учнів");
            Console.WriteLine("2. Додати нового учня");
            Console.WriteLine("3. Розрахунок середнього балу (ЛР1)");
            Console.WriteLine("4. Інформація про журнал");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Помилка! Введіть число.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    ShowStudents();
                    break;

                case 2:
                    AddStudent();
                    break;

                case 3:
                    RunLab1(); // підключили код з ЛР1
                    break;

                case 4:
                    Info();
                    break;

                case 0:
                    Console.WriteLine("Вихід...");
                    break;

                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }

    // ======== Функції =========

    static void ShowStudents()
    {
        Console.WriteLine("\n=== Список учнів ===");
        Console.WriteLine("Функція в розробці...");
    }

    static void AddStudent()
    {
        Console.WriteLine("\n=== Додавання учня ===");
        Console.WriteLine("Функція в розробці...");
    }

    static void Info()
    {
        Console.WriteLine("\n=== Інформація ===");
        Console.WriteLine("Це шкільний електронний журнал. В розробці...");
    }

    // ========= Код ЛР1 (тут має бути твій робочий код) =========

    static void RunLab1()
    {
        Console.WriteLine("\n=== Розрахунок середнього балу (ЛР1) ===");

        Console.Write("Введіть ім'я учня: ");
        string name = Console.ReadLine();

        Console.Write("Оцінка з математики: ");
        double math = double.Parse(Console.ReadLine());

        Console.Write("Оцінка з української: ");
        double ukr = double.Parse(Console.ReadLine());

        Console.Write("Оцінка з історії: ");
        double hist = double.Parse(Console.ReadLine());

        double avg = Math.Round((math + ukr + hist) / 3, 2);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nСередній бал учня {name}: {avg}");
        Console.ResetColor();
    }
}
