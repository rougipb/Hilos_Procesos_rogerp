// Versión 1: Protegida con lock
class ContadorLock
{
    private readonly object cerrojo = new object();
    public int Valor;

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}




// Versión 2: Protegida con Interlocked
class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}
