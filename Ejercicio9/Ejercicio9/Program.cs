using System.Threading;

class Program
{
    static void Main()
    {
        const int NUM_TRABAJADORES = 3;
        Banco banco = new Banco(5, 1000);
        BufferTransacciones buffer = new BufferTransacciones(10);

        Lector lector = new Lector(buffer, 200, NUM_TRABAJADORES);
        Thread hiloLector = new Thread(lector.Run);

        Thread[] hilosTrabajadores = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            Trabajador trab = new Trabajador(buffer, banco);
            hilosTrabajadores[i] = new Thread(trab.Run);
        }

        hiloLector.Start();
        foreach (Thread t in hilosTrabajadores) t.Start();

        hiloLector.Join();
        foreach (Thread t in hilosTrabajadores) t.Join();

        banco.MostrarResumen();
    }
}