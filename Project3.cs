Task1();
Task2();
Task3();
Task4();
Task5();
Task6();

static void Task1()
{
    Console.WriteLine("Задача 1. Минимальное и максимальное значение каждого типа");
    Console.WriteLine($"sbyte   - {sbyte.MaxValue} - {sbyte.MinValue}");
    Console.WriteLine($"byte    - {byte.MaxValue} - {byte.MinValue}");
    Console.WriteLine($"short   - {short.MaxValue} - {short.MinValue}");
    Console.WriteLine($"ushort  - {ushort.MaxValue} - {ushort.MinValue}");
    Console.WriteLine($"int     - {int.MaxValue} - {int.MinValue}");
    Console.WriteLine($"uint    - {uint.MaxValue} - {uint.MinValue}");
    Console.WriteLine($"long    - {long.MaxValue} - {long.MinValue}");
    Console.WriteLine($"ulong   - {ulong.MaxValue} - {ulong.MinValue}");
    Console.WriteLine($"float   - {float.MaxValue} - {float.MinValue}");
    Console.WriteLine($"double  - {double.MaxValue} - {double.MinValue}");
    Console.WriteLine($"decimal - {decimal.MaxValue} - {decimal.MinValue}");
    Console.WriteLine($"char    - {(int)char.MaxValue} - {(int)char.MinValue}");
}

static void Task2()
{
    Console.WriteLine("Задача 2. Ввод данных пользователя");
    Console.Write("Введите имя: ");
    string name = Console.ReadLine();
    Console.Write("Введите город: ");
    string city = Console.ReadLine();
    Console.Write("Введите возраст: ");
    int age = int.Parse(Console.ReadLine());
    Console.Write("Введите PIN-код: ");
    string pin = Console.ReadLine();
    Console.WriteLine($"Вас зовут {name}, вам {age} лет, вы живёте в городе {city}. Ваш PIN-код: {pin}");
}

static void Task3()
{
    Console.WriteLine("Задача 3. Замена регистра букв");
    Console.Write("Введите строку: ");
    string s = Console.ReadLine();
    string result = "";
    foreach (char c in s)
    {
        if (char.IsUpper(c)) result += char.ToLower(c);
        else if (char.IsLower(c)) result += char.ToUpper(c);
        else result += c;
    }
    Console.WriteLine($"Результат: {result}");
}

static void Task4()
{
    Console.WriteLine("Задача 4. Сколько раз подстрока входит в строку");
    Console.Write("Введите строку: ");
    string text = Console.ReadLine().ToLower();
    Console.Write("Введите подстроку: ");
    string sub = Console.ReadLine().ToLower();

    int count = 0;
    int index = text.IndexOf(sub);
    while (index != -1)
    {
        count++;
        index = text.IndexOf(sub, index + 1);
    }
    Console.WriteLine($"Вхождений: {count}");
}

static void Task5()
{
    Console.WriteLine("Задача 5. Duty Free");
    Console.Write("Введите обычную цену бутылки: ");
    int price = int.Parse(Console.ReadLine());
    Console.Write("Введите скидку в процентах: ");
    int discount = int.Parse(Console.ReadLine());
    Console.Write("Введите стоимость отпуска: ");
    int holiday = int.Parse(Console.ReadLine());

    int saving = price * discount / 100;
    int bottles = holiday / saving;
    Console.WriteLine($"Ответ: {bottles} бутылок");
}

static void Task6()
{
    Console.WriteLine("Задача 6. Студенты и напитки");

    Student[] students =
    {
        new Student { Surname = "Иванов", Name = "Иван", Id = 1, Birth = new DateTime(2005, 3, 12), Category = Category.A, Drink = new Drink { Name = "Пиво", Percent = 5 }, Volume = 4.5 },
        new Student { Surname = "Петров", Name = "Пётр", Id = 2, Birth = new DateTime(2004, 7, 25), Category = Category.B, Drink = new Drink { Name = "Вино", Percent = 12 }, Volume = 2.0 },
        new Student { Surname = "Сидоров", Name = "Саша", Id = 3, Birth = new DateTime(2005, 11, 2), Category = Category.C, Drink = new Drink { Name = "Водка", Percent = 40 }, Volume = 0.5 },
        new Student { Surname = "Кузнецов", Name = "Олег", Id = 4, Birth = new DateTime(2004, 1, 30), Category = Category.B, Drink = new Drink { Name = "Виски", Percent = 43 }, Volume = 0.7 },
        new Student { Surname = "Смирнов", Name = "Дима", Id = 5, Birth = new DateTime(2005, 6, 18), Category = Category.D, Drink = new Drink { Name = "Кефир", Percent = 0 }, Volume = 3.0 }
    };

    double totalVolume = 0;
    double totalAlcohol = 0;
    foreach (Student s in students)
    {
        totalVolume += s.Volume;
        totalAlcohol += s.Volume * s.Drink.Percent / 100;
    }

    foreach (Student s in students)
    {
        double alcohol = s.Volume * s.Drink.Percent / 100;
        Console.WriteLine($"{s.Surname} {s.Name} (id {s.Id}, {s.Birth:dd.MM.yyyy}) - {s.Drink.Name} {s.Drink.Percent}%, выпил {s.Volume} л");
        Console.WriteLine($"   {s.Volume / totalVolume * 100:F1}% жидкости, {alcohol / totalAlcohol * 100:F1}% алкоголя");
    }

    Console.WriteLine($"Всего жидкости: {totalVolume:F1} л, алкоголя: {totalAlcohol:F2} л");
}

enum Category { A, B, C, D }

struct Drink
{
    public string Name;
    public double Percent;
}

struct Student
{
    public string Surname;
    public string Name;
    public int Id;
    public DateTime Birth;
    public Category Category;
    public Drink Drink;
    public double Volume;
}
