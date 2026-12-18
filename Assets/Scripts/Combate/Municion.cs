using System;

// Munición limitada (shurikens y, si hace falta, otras armas).
// Clase normal de C# (no MonoBehaviour) para poder probarla con NUnit.
public class Municion
{
    public int Maxima { get; }                   // Lo máximo que se puede llevar
    public int Actual { get; private set; }      // Lo que se lleva ahora mismo
    public bool EstaVacia => Actual <= 0;        // true si no queda nada
    public bool EstaLlena => Actual >= Maxima;   // true si ya no cabe más

    // Crea la munición. Si la inicial es mayor que la máxima (o negativa), se ajusta.
    // Lanza una excepción si la máxima es 0 o negativa, porque no tendría sentido.
    public Municion(int maxima, int inicial)
    {
        if (maxima <= 0)
            throw new ArgumentException("La munición máxima tiene que ser mayor que 0");

        Maxima = maxima;
        Actual = Math.Max(0, Math.Min(inicial, maxima));
    }

    // Gasta una unidad. Devuelve false si no queda munición.
    public bool IntentarGastar()
    {
        if (EstaVacia) return false;
        Actual--;
        return true;
    }

    // Suma munición sin pasar del máximo. Devuelve cuántas se han recogido de verdad.
    public int Recoger(int cantidad)
    {
        if (cantidad <= 0) return 0;

        int recogidas = Math.Min(cantidad, Maxima - Actual);
        Actual += recogidas;
        return recogidas;
    }
}
