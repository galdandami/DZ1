Task1();
Task2();
Task3();
Task4();
Task5();
Task6();
Task7();
Task8();
Task9();
Task10();
Task11();
Task12();
Task13();
Task14();
Task15();
Task16();
Task17();
Task18();
Task19();
Task20();

static void Task1()
{
    Console.WriteLine("Задача 1. Число e с точностью до десятых");
    Console.WriteLine(Math.Round(Math.E, 1));
}

static void Task2()
{
    Console.WriteLine("Задача 2. Числа 50 и 10 одно под другим");
    Console.WriteLine(50);
    Console.WriteLine(10);
}

static void Task3()
{
    Console.WriteLine("Задача 3. Четыре случайных числа столбиком");
    Random rnd = new Random();
    Console.WriteLine(rnd.Next(100));
    Console.WriteLine(rnd.Next(100));
    Console.WriteLine(rnd.Next(100));
    Console.WriteLine(rnd.Next(100));
}

static void Task4()
{
    Console.WriteLine("Задача 4. Число больше введённого на 10");
    Console.Write("Введите число: ");
    int n = int.Parse(Console.ReadLine());
    Console.WriteLine(n + 10);
}

static void Task5()
{
    Console.WriteLine("Задача 5. Значение y = cos(x)");
    Console.Write("Введите x: ");
    double x = double.Parse(Console.ReadLine());
    double y = Math.Cos(x);
    Console.WriteLine($"y = {y}");
}

static void Task6()
{
    Console.WriteLine("Задача 6. Периметр равнобедренной трапеции");
    Console.Write("Первое основание: ");
    double a = double.Parse(Console.ReadLine());
    Console.Write("Второе основание: ");
    double b = double.Parse(Console.ReadLine());
    Console.Write("Высота: ");
    double h = double.Parse(Console.ReadLine());

    double side = Math.Sqrt(h * h + Math.Pow((a - b) / 2, 2));
    Console.WriteLine($"Периметр: {a + b + 2 * side}");
}

static void Task7()
{
    Console.WriteLine("Задача 7. Три строки");
    Console.WriteLine("Мир");
    Console.WriteLine("Труд");
    Console.WriteLine("Май");
    Console.WriteLine();
    Console.WriteLine("Мир  Труд  Май");
}

static void Task8()
{
    Console.WriteLine("Задача 8. Поменять местами две переменные");
    Console.Write("Введите первое число: ");
    int a = int.Parse(Console.ReadLine());
    Console.Write("Введите второе число: ");
    int b = int.Parse(Console.ReadLine());

    int temp = a;
    a = b;
    b = temp;

    Console.WriteLine($"После обмена: a = {a}, b = {b}");
}

static void Task9()
{
    Console.WriteLine("Задача 9. Вывод числа по центру экрана");
    Console.Write("Введите число: ");
    int n = int.Parse(Console.ReadLine());
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("                     Вы ввели число " + n);
}

static void Task10()
{
    Console.WriteLine("Задача 10. Корень линейного уравнения k1 * x + k2 = 0");
    Console.Write("Введите k1: ");
    double k1 = double.Parse(Console.ReadLine());
    Console.Write("Введите k2: ");
    double k2 = double.Parse(Console.ReadLine());

    if (k1 == 0)
    {
        Console.WriteLine("Уравнение не имеет корня");
    }
    else
    {
        double x = -k2 / k1;
        Console.WriteLine($"x = {x}");
    }
}

static void Task11()
{
    Console.WriteLine("Задача 11. Среднее арифметическое и геометрическое двух чисел");
    Console.Write("Введите первое число: ");
    double a = double.Parse(Console.ReadLine());
    Console.Write("Введите второе число: ");
    double b = double.Parse(Console.ReadLine());

    Console.WriteLine($"Среднее арифметическое: {(a + b) / 2}");
    Console.WriteLine($"Среднее геометрическое: {Math.Sqrt(a * b)}");
}

static void Task12()
{
    Console.WriteLine("Задача 12. Расстояние между двумя точками");
    Console.Write("x1: ");
    double x1 = double.Parse(Console.ReadLine());
    Console.Write("y1: ");
    double y1 = double.Parse(Console.ReadLine());
    Console.Write("x2: ");
    double x2 = double.Parse(Console.ReadLine());
    Console.Write("y2: ");
    double y2 = double.Parse(Console.ReadLine());

    double d = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    Console.WriteLine($"Расстояние: {d}");
}

static void Task13()
{
    Console.WriteLine("Задача 13. Обмен значениями a, b, c");

    int a = 1;
    int b = 2;
    int c = 3;
    Console.WriteLine($"Было: a = {a}, b = {b}, c = {c}");

    int t = a;
    a = b;
    b = c;
    c = t;
    Console.WriteLine($"По варианту а (b<-c, a<-b, c<-a): a = {a}, b = {b}, c = {c}");

    a = 1;
    b = 2;
    c = 3;
    t = a;
    a = c;
    c = b;
    b = t;
    Console.WriteLine($"По варианту б (b<-a, c<-b, a<-c): a = {a}, b = {b}, c = {c}");
}

static void Task14()
{
    Console.WriteLine("Задача 14. Сколько прошло с начала суток");
    Console.Write("Введите количество секунд: ");
    int n = int.Parse(Console.ReadLine());

    Console.WriteLine($"Полных часов: {n / 3600}");
    Console.WriteLine($"Полных минут с начала очередного часа: {n % 3600 / 60}");
    Console.WriteLine($"Полных секунд с начала очередной минуты: {n % 60}");
}

static void Task15()
{
    Console.WriteLine("Задача 15. Квадраты из прямоугольника 543 x 130");
    int width = 543;
    int side = 130;
    Console.WriteLine($"Квадратов помещается: {width / side}");
}

static void Task16()
{
    Console.WriteLine("Задача 16. Зачеркнули последнюю цифру и приписали в начале");
    Console.Write("Введите пятизначное число: ");
    int n = int.Parse(Console.ReadLine());

    int last = n % 10;
    int rest = n / 10;
    Console.WriteLine($"Получилось: {last}{rest}");
}

static void Task17()
{
    Console.WriteLine("Задача 17. Число сотен и число тысяч");
    Console.Write("Введите число больше 999: ");
    int n = int.Parse(Console.ReadLine());

    Console.WriteLine($"Число сотен: {n / 100 % 10}");
    Console.WriteLine($"Число тысяч: {n / 1000 % 10}");
}

static void Task18()
{
    Console.WriteLine("Задача 18.");
    Console.Write("а) Введите имя: ");
    string name = Console.ReadLine();
    Console.WriteLine(name);

    Console.Write("б) Введите имя: ");
    name = Console.ReadLine();
    Console.WriteLine($"Привет, {name}");
}

static void Task19()
{
    Console.WriteLine("Задача 19. Разговор Гарри и дневника Тома Реддла");

    Console.Write("Вы: ");
    Console.ReadLine();
    Console.WriteLine("Дневник: Как тебя зовут?");

    Console.Write("Вы: ");
    string name = Console.ReadLine();
    Console.WriteLine($"Дневник: привет, {name}");

    Console.Write("Вы: ");
    Console.ReadLine();
    Console.WriteLine("Дневник: Да");

    Console.Write("Вы: ");
    Console.ReadLine();
    Console.WriteLine("Дневник молчит...");
    Thread.Sleep(5000);
    Console.WriteLine("Дневник: я могу показать!");

    Console.ForegroundColor = (ConsoleColor)new Random().Next(1, 15);
    Console.WriteLine("(цвет консоли изменился)");
    Console.ResetColor();
}

static void Task20()
{
    Console.WriteLine("Задача 20. Контрольная цифра штрихкода EAN13");

    Random rnd = new Random();
    string barcode = "";
    for (int i = 0; i < 12; i++)
    {
        barcode += rnd.Next(10);
    }
    Console.WriteLine($"а) Случайные 12 цифр: {barcode}, контрольная цифра: {ControlDigit(barcode)}");

    Console.Write("б) Введите 12 цифр: ");
    string input = Console.ReadLine();
    Console.WriteLine($"Контрольная цифра: {ControlDigit(input)}");
}

static int ControlDigit(string code)
{
    int sum = 0;
    for (int i = 0; i < 12; i++)
    {
        int digit = code[i] - '0';
        if (i % 2 == 1)
        {
            digit *= 3;
        }
        sum += digit;
    }

    int cd = 10 - sum % 10;
    if (cd == 10)
    {
        cd = 0;
    }
    return cd;
}
