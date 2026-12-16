// A

class ErrorA
{
    static void Main()
    {
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");

        uno.Run();
        dos.Run();

        Console.WriteLine("Los dos hilos han trabajado a la vez");
    }
}

// B

class ErrorB
{
    static void Main()
    {
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = 1;

        Sumador s = new Sumador(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();

        Console.WriteLine($"Suma: {s.Resultado} (esperado 5000000)");
    }
}

// C

class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();

    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            if (saldo < c)
                Monitor.Wait(cerrojo);
            saldo -= c;
        }
    }
}

// D

class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;

    public void Avisar()
    {
        listo = true;
        Monitor.PulseAll(cerrojo);
    }

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}

class ErrorD
{
    static void Main()
    {
        AvisoD a = new AvisoD();
        a.Avisar();
    }
}

// E

class ContadorE
{
    public int Valor;

    public void Incrementar()
    {
        lock (new object())
        {
            Valor++;
        }
    }
}

class ErrorE
{
    static void Main()
    {
        ContadorE c = new ContadorE();
        Thread[] t = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            t[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            t[i].Start();
        }
        foreach (Thread h in t) h.Join();
        Console.WriteLine($"Esperado: 400000  Obtenido: {c.Valor}");
    }
}

