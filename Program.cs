using System;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Task1();
        Task2();
        Task3();
    }

    // методи для завдання 1
    static int GetSmallNumber()
    {
        return random.Next(1, 11);
    }

    static int GetMediumNumber()
    {
        return random.Next(10, 101);
    }

    static int GetLargeNumber()
    {
        return random.Next(100, 1001);
    }

    // середнє арифметичне значень, які повертають делегати
    static double GetAverage(RandomValue[] delegates)
    {
        if (delegates == null || delegates.Length == 0)
        {
            Console.WriteLine(" Масив делегатів порожній");
            return 0;
        }

        int sum = 0;
        for (int i = 0; i < delegates.Length; i++)
        {
            int value = delegates[i]();
            Console.WriteLine(" Делегат " + (i + 1) + " повернув " + value);
            sum += value;
        }
        return (double)sum / delegates.Length;
    }

    // завдання 1
    static void Task1()
    {
        Console.WriteLine("Завдання 1");

        RandomValue[] delegates = { GetSmallNumber, GetMediumNumber, GetLargeNumber };
        double average = GetAverage(delegates);
        Console.WriteLine("Середнє арифметичне: " + average.ToString("F2"));

        Console.WriteLine("Перевірка порожнього масиву:");
        GetAverage(new RandomValue[0]);
        Console.WriteLine();
    }

    // завдання 2
    static void Task2()
    {
        Console.WriteLine("Завдання 2");

        RandomValue[] delegates = new RandomValue[3];
        delegates[0] = delegate { return random.Next(1, 11); };
        delegates[1] = delegate { return random.Next(10, 101); };
        delegates[2] = delegate { return random.Next(100, 1001); };

        double average = GetAverage(delegates);
        Console.WriteLine("Середнє арифметичне: " + average.ToString("F2"));
        Console.WriteLine();
    }

    // методи для завдання 3
    static void SayHello()
    {
        Console.WriteLine("Привіт!");
    }

    static void Greet(string name)
    {
        Console.WriteLine("Вітаю, " + name + "!");
    }

    static int Add(int a, int b)
    {
        return a + b;
    }

    // завдання 3
    static void Task3()
    {
        Console.WriteLine("Завдання 3");

        Button helloButton = new Button("Привітання", new Action(SayHello));
        Button greetButton = new Button("Привітати", new Action<string>(Greet));
        Button sumButton = new Button("Сума", new Func<int, int, int>(Add));
        Button randomButton = new Button("Випадкове число", new RandomValue(GetSmallNumber));
        Button anonymousButton = new Button("Анонімна дія", new Action(delegate
        {
            Console.WriteLine("виконано анонімний метод");
        }));
        Button emptyButton = new Button("Порожня", null);

        helloButton.Click();
        greetButton.Click("Олексій");
        sumButton.Click(5, 7);
        randomButton.Click();
        anonymousButton.Click();
        emptyButton.Click();
    }
}
