using System;
using System.Diagnostics;
using System.Threading;
//11. Створити три процеси. Циклічно отримувати стан процесів кожні 0.1 секунди та
//виводити у консоль. Якщо натиснута клавіша 1, 2 або 3, завершити або запустити
//відповідний процес. ESC – завершити програму і закрити усі працюючі процеси.
class Program
{
    static void Main()
    {
        ProcessStartInfo si1 = new ProcessStartInfo()
        {
            FileName = "C:\\Users\\Ксеня\\sustemprogram\\ConsoleProcess03\\bin\\Debug\\net8.0\\ConsoleTest.exe",
            UseShellExecute = true,
            CreateNoWindow = false,
            Arguments = "a1 a2 a3"
        };

        ProcessStartInfo si2 = new ProcessStartInfo()
        {
            FileName = "C:\\Users\\Ксеня\\sustemprogram\\ConsoleProcess03\\bin\\Debug\\net8.0\\ConsoleTest.exe",
            UseShellExecute = true,
            CreateNoWindow = false,
            Arguments = "b2 b1"
        };

        ProcessStartInfo si3 = new ProcessStartInfo()
        {
            FileName = "C:\\Users\\Ксеня\\sustemprogram\\ConsoleProcess03\\bin\\Debug\\net8.0\\ConsoleTest.exe",
            UseShellExecute = true,
            CreateNoWindow = false,
            Arguments = "с2 с1"
        };

        Process? p1 = null;
        Process? p2 = null;
        Process? p3 = null;

        while (true)
        {
            Console.Clear();

            Console.WriteLine(p1 == null ? "Процес 1: не запущений"
                : p1.HasExited ? "Процес 1: завершений"
                : "Процес 1: працює");

            Console.WriteLine(p2 == null ? "Процес 2: не запущений"
                : p2.HasExited ? "Процес 2: завершений"
                : "Процес 2: працює");

            Console.WriteLine(p3 == null ? "Процес 3: не запущений"
                : p3.HasExited ? "Процес 3: завершений"
                : "Процес 3: працює");

            Console.WriteLine("\n1 2 3 — старт/стоп процесів");
            Console.WriteLine("ESC — вихід");

            for (int i = 0; i < 10; i++) // 0.1 сек
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.D1) Toggle(ref p1, si1);
                    if (key == ConsoleKey.D2) Toggle(ref p2, si2);
                    if (key == ConsoleKey.D3) Toggle(ref p3, si3);

                    if (key == ConsoleKey.Escape)
                    {
                        Stop(p1);
                        Stop(p2);
                        Stop(p3);
                        return;
                    }
                }

                Thread.Sleep(10);
            }
        }
    }

    static void Toggle(ref Process? p, ProcessStartInfo si)
    {
        if (p == null || p.HasExited)
            p = Process.Start(si);
        else
            p.Kill();
    }

    static void Stop(Process? p)
    {
        if (p != null && !p.HasExited)
            p.Kill();
    }
}