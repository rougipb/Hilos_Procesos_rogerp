using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;
    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        Thread t1 = new Thread(a.Run);
        Thread t2 = new Thread(b.Run);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("Fin de Main");
    }
}
