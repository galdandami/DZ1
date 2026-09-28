class Program
{
    static void Main()
    {
        Upr41();
        Upr42();
        Dz41();
    }

    static void Upr41()
    {
        Console.WriteLine("Упражнение 4.1. Номер дня в году переводится в месяц и день");
        Console.Write("Номер дня в году (1-365): ");
        int day = int.Parse(Console.ReadLine());

        string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        int month = 0;
        while (day > days[month])
        {
            day -= days[month];
            month++;
        }

        Console.WriteLine($"Это {day} {months[month]}");
        Console.WriteLine();
    }

    static void Upr42()
    {
        Console.WriteLine("Упражнение 4.2. То же, но с проверкой числа");
        Console.Write("Номер дня в году (1-365): ");
        int day = int.Parse(Console.ReadLine());

        try
        {
            if (day < 1 || day > 365)
            {
                throw new Exception($"Число {day} не входит в диапазон от 1 до 365");
            }

            string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
            int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            int month = 0;
            while (day > days[month])
            {
                day -= days[month];
                month++;
            }

            Console.WriteLine($"Это {day} {months[month]}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void Dz41()
    {
        Console.WriteLine("Домашнее задание 4.1. То же, но учитывает високосный год");
        Console.Write("Год: ");
        int year = int.Parse(Console.ReadLine());
        Console.Write("Номер дня в году: ");
        int day = int.Parse(Console.ReadLine());

        bool leap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

        string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        if (leap) days[1] = 29;

        int max = 365;
        if (leap) max = 366;

        if (day < 1 || day > max)
        {
            Console.WriteLine($"Число {day} не входит в диапазон от 1 до {max}");
            return;
        }

        int month = 0;
        while (day > days[month])
        {
            day -= days[month];
            month++;
        }

        Console.WriteLine($"Это {day} {months[month]}");
    }
}
