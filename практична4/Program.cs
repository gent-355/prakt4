using System;
using System.Text;

namespace Lab4_Variant15
{
    // Базовий клас для зберігання інформації про власника авто
    class CarOwner
    {
        public string Brand { get; set; }       // Марка автомобіля
        public string PlateNumber { get; set; } // Номер автомобіля
        public string Color { get; set; }       // Колір
        public string OwnerInfo { get; set; }   // Дані про власника

        // Конструктор без параметрів
        public CarOwner()
        {
            Brand = "Невідомо";
            PlateNumber = "Невідомо";
            Color = "Невідомо";
            OwnerInfo = "Невідомо";
        }

        // Конструктор з параметрами для швидкого заповнення записів
        public CarOwner(string brand, string plateNumber, string color, string ownerInfo)
        {
            Brand = brand;
            PlateNumber = plateNumber;
            Color = color;
            OwnerInfo = ownerInfo;
        }
    }

    class Program
    {
        // Підпрограма для початкового заповнення масиву (10 записів)
        static int InitDatabase(CarOwner[] db)
        {
            db[0] = new CarOwner("Toyota", "CE1234AA", "Чорний", "Коваленко Іван Петрович");
            db[1] = new CarOwner("BMW", "CE5678BB", "Білий", "Шевченко Олена Василівна");
            db[2] = new CarOwner("Toyota", "AA9012CC", "Білий", "Бойко Андрій Миколайович");
            db[3] = new CarOwner("Audi", "BC3456EE", "Сірий", "Мельник Марія Олександрівна");
            db[4] = new CarOwner("Toyota", "CE7890HH", "Чорний", "Ткаченко Дмитро Сергійович");
            db[5] = new CarOwner("Skoda", "KA1122II", "Синій", "Бондаренко Наталія Ігорівна");
            db[6] = new CarOwner("BMW", "CE3344KK", "Чорний", "Кравченко Олег Вікторович");
            db[7] = new CarOwner("Volkswagen", "AT5566MM", "Білий", "Олійник Юлія Володимирівна");
            db[8] = new CarOwner("Toyota", "CE7788OO", "Чорний", "Поліщук Максим Анатолійович");
            db[9] = new CarOwner("Renault", "BX9900PP", "Червоний", "Савченко Тетяна Юріївна");

            return 10; // Кількість створених записів
        }

        // Підпрограма перевірки введення з клавіатури (викидає виключення при помилці)
        static string ReadValidText(string prompt, bool allowDigits)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                throw new Exception("Помилка введення: рядок не може бути порожнім!");
            }

            if (!allowDigits)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    if (char.IsDigit(input[i]))
                    {
                        throw new Exception("Помилка введення: у цьому полі не повинно бути цифр!");
                    }
                }
            }

            return input.Trim();
        }

        // Підпрограма виведення шапки таблиці
        static void PrintTableHeader()
        {
            Console.WriteLine(new string('-', 85));
            Console.WriteLine("| {0,-12} | {1,-12} | {2,-12} | {3,-36} |",
                "Марка", "Номер авто", "Колір", "Дані про власника");
            Console.WriteLine(new string('-', 85));
        }

        // Підпрограма виведення одного рядка таблиці
        static void PrintCarRow(CarOwner car)
        {
            Console.WriteLine("| {0,-12} | {1,-12} | {2,-12} | {3,-36} |",
                car.Brand, car.PlateNumber, car.Color, car.OwnerInfo);
        }

        // Підпрограма виведення всієї бази даних
        static void ShowAll(CarOwner[] db, int count)
        {
            Console.WriteLine("\nУсі записи в базі даних:");
            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintCarRow(db[i]);
            }
            Console.WriteLine(new string('-', 85));
        }
        // Підпрограма пошуку за заданим кольором та маркою 
        static void SearchByColorAndBrand(CarOwner[] db, int count, string targetColor, string targetBrand)
        {
            bool found = false;

            Console.WriteLine($"\nРезультати пошуку (Марка: {targetBrand}, Колір: {targetColor}):");
            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                // Порівнюємо без урахування регістру (великі/малі літери)
                bool sameBrand = string.Equals(db[i].Brand, targetBrand, StringComparison.OrdinalIgnoreCase);
                bool sameColor = string.Equals(db[i].Color, targetColor, StringComparison.OrdinalIgnoreCase);

                if (sameBrand && sameColor)
                {
                    PrintCarRow(db[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("| {0,-81} |", "Автомобілів із заданими параметрами не знайдено.");
            }

            Console.WriteLine(new string('-', 85));
        }

        // Підпрограма додавання нового запису з клавіатури
        static int AddNewRecord(CarOwner[] db, int count)
        {
            if (count >= db.Length)
            {
                throw new Exception("Масив переповнений! Неможливо додати більше записів.");
            }

            string brand = ReadValidText("Введіть марку авто: ", false);
            string plate = ReadValidText("Введіть номер авто (наприклад, CE1234AA): ", true);
            string color = ReadValidText("Введіть колір авто: ", false);
            string owner = ReadValidText("Введіть ПІБ власника: ", false);

            db[count] = new CarOwner(brand, plate, color, owner);
            Console.WriteLine("Запис успішно додано!");
            return count + 1;
        }

        // Головна функція програми
        static void    Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Звичайний масив об'єктів класу 
            CarOwner[] database = new CarOwner[20];
            int count = InitDatabase(database);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== МЕНЮ (Варіант 15) ===");
                Console.WriteLine("1 - Показати всі записи");
                Console.WriteLine("2 - Знайти власників за кольором та маркою авто");
                Console.WriteLine("3 - Додати новий запис з клавіатури");
                Console.WriteLine("0 - Вихід");

                try
                {
                    Console.Write("Оберіть дію: ");
                    string choiceInput = Console.ReadLine();

                    int choice;
                    if (!int.TryParse(choiceInput, out choice))
                    {
                        throw new Exception("Помилка: потрібно ввести цифру від 0 до 3!");
                    }

                    switch (choice)
                    {
                        case 1:
                            ShowAll(database, count);
                            break;

                        case 2:
                            string searchColor = ReadValidText("Введіть колір (наприклад, Чорний): ", false);
                            string searchBrand = ReadValidText("Введіть марку (наприклад, Toyota): ", false);
                            SearchByColorAndBrand(database, count, searchColor, searchBrand);
                            break;

                        case 3:
                            count = AddNewRecord(database, count);
                            break;

                        case 0:
                            running = false;
                            break;
                        default:
                            throw new Exception("Помилка: такого пункту меню не існує!");
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
            }
        }
    }
}