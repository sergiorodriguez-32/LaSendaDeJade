using System;

// Lógica de la vida (sin nada de Unity) para poder probarla con NUnit.
// La usan los guardias y, más adelante, la ninja y el jefe.
public class SistemaVida
{
    public int VidaMaxima { get; }                // Vida con la que empieza
    public int VidaActual { get; private set; }   // Vida que le queda
    public bool EstaMuerto => VidaActual <= 0;    // true cuando la vida llega a 0

    // Empieza con la vida llena. Lanza una excepción si la vida máxima es 0 o negativa.
    public SistemaVida(int vidaMaxima)
    {
        if (vidaMaxima <= 0)
            throw new ArgumentException("La vida máxima tiene que ser mayor que 0");

        VidaMaxima = vidaMaxima;
        VidaActual = vidaMaxima;
    }

    // Resta vida sin bajar de 0. Un daño de 0 o negativo no hace nada (no cura),
    // y si ya está muerto tampoco hace nada.
    public void RecibirDano(int cantidad)
    {
        if (cantidad <= 0 || EstaMuerto) return;
        VidaActual = Math.Max(0, VidaActual - cantidad);
    }

    // Suma vida sin pasar de la máxima. Si ya está muerto, no revive.
    // Servirá para la vida que se regenera (iteración 5).
    public void Curar(int cantidad)
    {
        if (cantidad <= 0 || EstaMuerto) return;
        VidaActual = Math.Min(VidaMaxima, VidaActual + cantidad);
    }
}
