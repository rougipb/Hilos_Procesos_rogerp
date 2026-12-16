using System;

public class Lector
{
    private readonly BufferTransacciones buffer;
    private readonly int totalTransferencias;
    private readonly int numTrabajadores;

    public Lector(BufferTransacciones buffer, int total, int trabajadores)
    {
        this.buffer = buffer;
        totalTransferencias = total;
        numTrabajadores = trabajadores;
    }

    public void Run()
    {
        for (int i = 0; i < totalTransferencias; i++)
        {
            int origen = Random.Shared.Next(5);
            int destino;
            do { destino = Random.Shared.Next(5); } while (destino == origen);
            int cantidad = Random.Shared.Next(1, 601);

            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        // Marca de fin (null) para cada trabajador
        for (int i = 0; i < numTrabajadores; i++)
            buffer.Almacenar(null);
    }
}