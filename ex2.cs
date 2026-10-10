class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
    }

    static void Task1()
    {
        Console.WriteLine("Задача 1. Проверка, упорядочены ли 10 чисел по возрастанию");
        Console.WriteLine("Введите 10 чисел (после каждого Enter):");

        int prev = int.Parse(Console.ReadLine());
        int badIndex = 0;

        for (int i = 2; i <= 10; i++)
        {
            int current = int.Parse(Console.ReadLine());
            if (current < prev)
            {
                badIndex = i;
                break;
            }
            prev = current;
        }

        if (badIndex == 0)
        {
            Console.WriteLine("Последовательность упорядочена");
        }
        else
        {
            Console.WriteLine($"Последовательность нарушена на номере {badIndex}");
        }
        Console.WriteLine();
    }

    static void Task2()
    {
        Console.WriteLine("Задача 2. Достоинство карты по её номеру (от 6 до 14)");
        Console.Write("Введите номер карты: ");
        int k = int.Parse(Console.ReadLine());

        try
        {
            if (k < 6 || k > 14)
            {
                throw new Exception("карты с таким номером нет");
            }

            string card = "";
            if (k == 11) card = "валет";
            else if (k == 12) card = "дама";
            else if (k == 13) card = "король";
            else if (k == 14) card = "туз";
            else card = k.ToString();

            Console.WriteLine($"Карта: {card}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Программа закончила работу");
        }
        Console.WriteLine();
    }

    static void Task3()
    {
        Console.WriteLine("Задача 3. Что пить по профессии");
        Console.Write("Кто ты: ");
        string who = Console.ReadLine();

        string drink = "Beer";
        if (who == "Jabroni") drink = "Patron Tequila";
        else if (who == "School Counselor") drink = "Anything with Alcohol";
        else if (who == "Programmer") drink = "Hipster Craft Beer";
        else if (who == "Bike Gang Member") drink = "Moonshine";
        else if (who == "Politician") drink = "Your tax dollars";
        else if (who == "Rapper") drink = "Cristal";

        Console.WriteLine($"Тебе: {drink}");
        Console.WriteLine();
    }

    static void Task4()
    {
        Console.WriteLine("Задача 4. Название дня недели по его номеру (от 1 до 7)");
        Console.Write("Введите номер дня: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 1 || n > 7)
        {
            Console.WriteLine("Такого дня нет");
            return;
        }

        Day day = (Day)(n - 1);
        Console.WriteLine($"Это {day}");
        Console.WriteLine();
    }

    static void Task5()
    {
        Console.WriteLine("Задача 5. Складываем Hello Kitty и Barbie doll в сумку");

        string[] toys = { "Hello Kitty", "Barbie doll", "Dog", "Hello Kitty", "Cat", "Barbie doll", "Hello Kitty", "Ball" };

        int inBag = 0;
        foreach (string toy in toys)
        {
            if (toy == "Hello Kitty" || toy == "Barbie doll")
            {
                inBag++;
            }
        }

        Console.WriteLine($"В сумке {inBag} кукол");
    }
}

enum Day { понедельник, вторник, среда, четверг, пятница, суббота, воскресенье }
