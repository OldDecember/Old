using System;

namespace StudentFirstProject
{
    /// <summary>
    /// Главный класс программы.
    /// Демонстрирует базовые конструкции C#.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        static void Main(string[] args)
        {
            Console.Title = "Учебная программа студента 1 курса";

            // 1. Приветствие и ввод данных
            Console.WriteLine("Здравствуйте! Эта программа демонстрирует основы C#.\n");

            Console.Write("Введите ваше имя: ");
            string studentName = Console.ReadLine();

            Console.Write("Введите вашу группу: ");
            string groupName = Console.ReadLine();

            // 2. Работа с условным оператором
            Console.WriteLine($"\nПривет, {studentName} из группы {groupName}!");
            if (groupName.ToUpper().Contains("ИВБО") || groupName.ToUpper().Contains("ПМИ"))
            {
                Console.WriteLine("Отличный выбор направления! Учитесь усердно.\n");
            }
            else
            {
                Console.WriteLine("Интересное направление! Успехов в учебе.\n");
            }

            // 3. Работа с циклом for
            Console.WriteLine("Демонстрация цикла for (числа от 1 до 5):");
            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine("\n");

            // 4. Работа с массивом и циклом foreach
            Console.WriteLine("Демонстрация работы с массивом:");
            string[] subjects = { "Математика", "Информатика", "Физика", "История", "Английский язык" };

            Console.WriteLine("Список типичных предметов на 1 курсе:");
            foreach (string subject in subjects)
            {
                Console.WriteLine($"  - {subject}");
            }
            Console.WriteLine();

            // 5. Вызов метода (функции) с возвращаемым значением
            Console.WriteLine("Демонстрация работы метода (функции):");
            Console.Write("Введите первое число для сложения: ");
            double num1 = GetNumberFromUser();

            Console.Write("Введите второе число для сложения: ");
            double num2 = GetNumberFromUser();

            double sum = AddNumbers(num1, num2);
            Console.WriteLine($"Результат сложения: {num1} + {num2} = {sum:F2}\n");

            // 6. Работа со структурой (мини-класс)
            Console.WriteLine("Демонстрация работы со структурой (запись студента):");
            Student myRecord = new Student(studentName, groupName, 1);
            myRecord.DisplayInfo();

            // Завершение программы
            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("Демонстрация завершена. Спасибо за внимание!");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        /// <summary>
        /// Метод для безопасного ввода числа с консоли.
        /// Демонстрирует обработку исключительных ситуаций.
        /// </summary>
        /// <returns>Введенное пользователем число</returns>
        static double GetNumberFromUser()
        {
            double number;
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out number))
                {
                    return number;
                }
                else
                {
                    Console.Write("Ошибка! Введите корректное число: ");
                }
            }
        }

        /// <summary>
        /// Метод для сложения двух чисел.
        /// Демонстрирует функцию с параметрами и возвращаемым значением.
        /// </summary>
        /// <param name="a">Первое число</param>
        /// <param name="b">Второе число</param>
        /// <returns>Сумма двух чисел</returns>
        static double AddNumbers(double a, double b)
        {
            return a + b;
        }
    }

    /// <summary>
    /// Структура, описывающая запись о студенте.
    /// Демонстрирует инкапсуляцию данных.
    /// </summary>
    struct Student
    {
        // Поля (данные)
        public string FullName;
        public string Group;
        public int Course;

        // Конструктор
        public Student(string fullName, string group, int course)
        {
            FullName = fullName;
            Group = group;
            Course = course;
        }

        // Метод для вывода информации
        public void DisplayInfo()
        {
            Console.WriteLine("--- Запись студента ---");
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Группа: {Group}");
            Console.WriteLine($"Курс: {Course}");
            Console.WriteLine($"Статус: {(Course == 1 ? "Первокурсник" : "Старшекурсник")}");
        }
    }
}