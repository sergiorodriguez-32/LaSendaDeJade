using System;

// Lógica de la vida (sin nada de Unity) para poder probarla con NUnit.
// La usan los guardias y, más adelante, la ninja y el jefe.
public class SistemaVida
{
    public int VidaMaxima { get; }
    public int VidaActual { get; private set; }
    public bool EstaMuerto => VidaActual <= 0;

    public SistemaVida(int vidaMaxima)
    {
        if (vidaMaxima <= 0)
            throw new ArgumentException("La vida máxima tiene que ser mayor que 0");

        VidaMaxima = vidaMaxima;
        VidaActual = vidaMaxima;
    }

    public void RecibirDano(int cantidad)
    {
        if (cantidad <= 0 || EstaMuerto) return;
        VidaActual = Math.Max(0, VidaActual - cantidad);
    }

    // Servirá para la vida que se regenera (iteración 5)
    public void Curar(int cantidad)
    {
        if (cantidad <= 0 || EstaMuerto) return;
        VidaActual = Math.Min(VidaMaxima, VidaActual + cantidad);
    }
}
