using System;
using System.Threading;

class Ej2
{
    static void Contar(int inicio, int limite)
    {
        for (int i = inicio; i <= limite; i += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread tPares = new Thread(() => Contar(0, 10)) { Name = "pares" };
        Thread tImpares = new Thread(() => Contar(1, 9)) { Name = "impares" };

        tPares.Start();
        tImpares.Start();

        tPares.Join();
        tImpares.Join();

        Console.WriteLine("Fin");
    }
}
