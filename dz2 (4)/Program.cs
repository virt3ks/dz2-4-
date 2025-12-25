using System;
using System.Threading;

class Program
{
    static object consoleLock = new object();
    static Random random = new Random();

    const int horsesCount = 5;
    const int trackLength = 50;

    static int[] finishTimes = new int[horsesCount];
    static bool[] finished = new bool[horsesCount];

    static void Main()
    {
        Console.Clear();
        Console.WriteLine("Кінні перегони стартують!");
        Console.WriteLine("Натисніть Enter щоб почати гонку...");
        Console.ReadLine();

        for (int i = 0; i < horsesCount; i++)
        {
            Console.WriteLine($"Кінь #{i + 1}: [{new string('-', trackLength)}]");
        }

        Thread[] threads = new Thread[horsesCount];
        for (int i = 0; i < horsesCount; i++)
        {
            int horseIndex = i;
            threads[i] = new Thread(() => RunHorse(horseIndex));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        ShowResults();
    }

    static void RunHorse(int horseIndex)
    {
        int position = 0;
        var stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();

        while (position < trackLength)
        {
            int step = random.Next(1, 4);
            position += step;
            if (position > trackLength)
                position = trackLength;

            lock (consoleLock)
            {
                Console.SetCursorPosition(0, horseIndex + 2); 
                Console.Write($"Кінь #{horseIndex + 1}: [");
                Console.Write(new string('=', position));
                Console.Write(new string('-', trackLength - position));
                Console.Write("]");
            }

            Thread.Sleep(random.Next(100, 300)); 
        }

        stopwatch.Stop();
        finishTimes[horseIndex] = (int)stopwatch.ElapsedMilliseconds;
        finished[horseIndex] = true;
    }

    static void ShowResults()
    {
        Console.SetCursorPosition(0, horsesCount + 4);
        Console.WriteLine("\nРезультати гонки:");

        // Сортуємо за часом
        var results = new (int horse, int time)[horsesCount];
        for (int i = 0; i < horsesCount; i++)
            results[i] = (i + 1, finishTimes[i]);

        Array.Sort(results, (a, b) => a.time.CompareTo(b.time));

        Console.WriteLine("Місце\tКінь\tЧас (мс)");
        for (int i = 0; i < horsesCount; i++)
        {
            Console.WriteLine($"{i + 1}\t{results[i].horse}\t{results[i].time}");
        }
    }
}
