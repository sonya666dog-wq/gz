using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

//  ЗАДАНИЕ 1.1 (Коллекции + LINQ) 
public class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }
    public Student(string name, int grade) { Name = name; Grade = grade; }
    public override string ToString() => $"{Name} - {Grade}";
}

//  ЗАДАНИЕ 1.2 (Перечисление Season и структура WeatherRecord) 
enum Season { Весна, Лето, Осень, Зима }
struct WeatherRecord
{
    public DateTime Date;
    public double Temperature;
    public Season Season;
    public WeatherRecord(DateTime date, double temperature, Season season)
    { Date = date; Temperature = temperature; Season = season; }
    public override string ToString() => $"{Date:dd.MM.yyyy} | {Temperature}°C | {Season}";
}

//  ЗАДАНИЕ 2.1 (Класс Product для группировки) 
class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public Product(string name, string category, decimal price)
    { Name = name; Category = category; Price = price; }
}

// ЗАДАНИЕ 2.2 (Класс Student для файлов) 
class StudentFile
{
    public string Name { get; set; }
    public int Grade { get; set; }
    public StudentFile(string name, int grade) { Name = name; Grade = grade; }
    public override string ToString() => $"{Name},{Grade}";
    public static StudentFile FromString(string line)
    {
        var parts = line.Split(',');
        return new StudentFile(parts[0], int.Parse(parts[1]));
    }
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Выберите задание для выполнения:");
            Console.WriteLine("1 - Задание 1.1 (Студенты, топ-3, средний балл, ниже среднего)");
            Console.WriteLine("2 - Задание 1.2 (Погода: записи с температурой ниже нуля)");
            Console.WriteLine("3 - Задание 1.3 (Создать папку notes, записать и прочитать 3 файла)");
            Console.WriteLine("4 - Задание 2.1 (Группировка товаров по категориям, средняя цена)");
            Console.WriteLine("5 - Задание 2.2 (Запись/чтение студентов из файла, лучший студент)");
            Console.WriteLine("6 - Задание 2.3 (Текущее время в городе с учётом часового пояса)");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": Task1_1(); break;
                case "2": Task1_2(); break;
                case "3": Task1_3(); break;
                case "4": Task2_1(); break;
                case "5": Task2_2(); break;
                case "6": Task2_3(); break;
                case "0": return;
                default: Console.WriteLine("Неверный ввод. Нажмите любую клавишу..."); Console.ReadKey(); break;
            }
        }
    }

    //  ЗАДАНИЕ 1.1 
    static void Task1_1()
    {
        string filePath = "students.txt";
        if (!File.Exists(filePath))
        {
            File.WriteAllLines(filePath, new[]
            {
                "Анна,85", "Борис,92", "Виктор,78",
                "Галина,96", "Дмитрий,88", "Елена,91"
            });
        }

        var students = new List<Student>();
        foreach (var line in File.ReadAllLines(filePath))
        {
            var parts = line.Split(',');
            if (parts.Length == 2 && int.TryParse(parts[1], out int grade))
                students.Add(new Student(parts[0], grade));
        }

        if (students.Count == 0) { Console.WriteLine("Нет данных."); Console.ReadKey(); return; }

        Console.WriteLine("Топ-3 студента:");
        foreach (var s in students.OrderByDescending(s => s.Grade).Take(3))
            Console.WriteLine($"  {s}");

        double avg = students.Average(s => s.Grade);
        Console.WriteLine($"\nСредняя оценка: {avg:F2}");

        Console.WriteLine("\nСтуденты ниже среднего:");
        foreach (var s in students.Where(s => s.Grade < avg))
            Console.WriteLine($"  {s}");

        Console.ReadKey();
    }

    // ЗАДАНИЕ 1.2 
    static void Task1_2()
    {
        WeatherRecord[] records = new WeatherRecord[]
        {
            new WeatherRecord(new DateTime(2026,1,15), -10.5, Season.Зима),
            new WeatherRecord(new DateTime(2026,3,20), 5.2, Season.Весна),
            new WeatherRecord(new DateTime(2026,6,10), 22.0, Season.Лето),
            new WeatherRecord(new DateTime(2026,10,5), 8.3, Season.Осень),
            new WeatherRecord(new DateTime(2026,2,1), -15.0, Season.Зима),
            new WeatherRecord(new DateTime(2026,4,12), -2.1, Season.Весна),
            new WeatherRecord(new DateTime(2026,7,25), 30.5, Season.Лето)
        };

        Console.WriteLine("Записи с температурой ниже нуля:");
        foreach (var r in records.Where(r => r.Temperature < 0))
            Console.WriteLine(r);
        Console.ReadKey();
    }

    //  ЗАДАНИЕ 1.3 
    static void Task1_3()
    {
        string dir = "notes";
        Directory.CreateDirectory(dir);

        var files = new[]
        {
            new { Name = "file1.txt", Content = "Привет мир. Это пример текста." },
            new { Name = "file2.txt", Content = "Дополнительное задание по .NET. Нужно посчитать слова." },
            new { Name = "file3.txt", Content = "Один, два, три! Проверка: знаки препинания." }
        };

        foreach (var f in files)
            File.WriteAllText(Path.Combine(dir, f.Name), f.Content);

        foreach (string file in Directory.GetFiles(dir))
        {
            string content = File.ReadAllText(file);
            int wordCount = content.Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            Console.WriteLine($"{Path.GetFileName(file)} -> слов: {wordCount}");
        }
        Console.ReadKey();
    }

    //  ЗАДАНИЕ 2.1
    static void Task2_1()
    {
        List<Product> products = new List<Product>
        {
            new Product("Ноутбук", "Электроника", 75000m),
            new Product("Мышь", "Электроника", 1200m),
            new Product("Клавиатура", "Электроника", 3500m),
            new Product("Диван", "Мебель", 45000m),
            new Product("Стул", "Мебель", 8500m),
            new Product("Книга 'C# для профи'", "Книги", 1800m),
            new Product("Книга 'LINQ в действии'", "Книги", 2100m),
            new Product("Футболка", "Одежда", 1500m),
            new Product("Джинсы", "Одежда", 4500m)
        };

        foreach (var group in products.GroupBy(p => p.Category))
            Console.WriteLine($"Категория: {group.Key} | Средняя цена: {(double)group.Average(p => p.Price):F2} руб.");
        Console.ReadKey();
    }

    // ЗАДАНИЕ 2.2 
    static void Task2_2()
    {
        string file = "students2.txt";
        List<StudentFile> toWrite = new List<StudentFile>
        {
            new StudentFile("Анна", 85), new StudentFile("Борис", 92),
            new StudentFile("Виктор", 78), new StudentFile("Галина", 96),
            new StudentFile("Дмитрий", 88)
        };

        using (StreamWriter sw = new StreamWriter(file))
            foreach (var s in toWrite) sw.WriteLine(s);

        var loaded = new List<StudentFile>();
        using (StreamReader sr = new StreamReader(file))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
                loaded.Add(StudentFile.FromString(line));
        }

        var best = loaded.OrderByDescending(s => s.Grade).First();
        Console.WriteLine($"Лучший студент: {best.Name} с оценкой {best.Grade}");
        Console.ReadKey();
    }

    //  ЗАДАНИЕ 2.3 
    static void Task2_3()
    {
        Console.Write("Введите город (Москва, Лондон, Токио, Нью-Йорк): ");
        string city = Console.ReadLine();

        string tzId = city switch
        {
            "Москва" => "Russian Standard Time",
            "Лондон" => "GMT Standard Time",
            "Токио" => "Tokyo Standard Time",
            "Нью-Йорк" => "Eastern Standard Time",
            _ => null
        };

        if (tzId == null)
        {
            Console.WriteLine("Ошибка: неизвестный город.");
            Console.ReadKey();
            return;
        }

        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);
            var localTime = TimeZoneInfo.ConvertTime(DateTime.Now, tz);
            Console.WriteLine($"Текущее время в {city}: {localTime:HH:mm:ss}");
        }
        catch (TimeZoneNotFoundException)
        {
            Console.WriteLine($"Часовой пояс для {city} не найден.");
        }
        Console.ReadKey();
    }
}