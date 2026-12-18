// Tiempo de recarga (cooldown) reutilizable: katana, shurikens, ataques del jefe...
// Es una clase normal de C# (no MonoBehaviour) para poder probarla con NUnit.
public class Cooldown
{
    public float Duracion { get; }   // Segundos que hay que esperar entre un uso y el siguiente

    // Momento del último uso. Empieza en "menos infinito" para que
    // el primer uso esté siempre disponible, sin tener que esperar.
    private float ultimoUso = float.NegativeInfinity;

    // Crea un cooldown con la duración indicada en segundos.
    public Cooldown(float duracion)
    {
        Duracion = duracion;
    }

    // ¿Ha pasado ya el tiempo de recarga? (tiempoActual: en el juego se pasa Time.time)
    public bool EstaListo(float tiempoActual)
    {
        return tiempoActual - ultimoUso >= Duracion;
    }

    // Si está listo, lo usa y devuelve true. Si no, devuelve false.
    public bool IntentarUsar(float tiempoActual)
    {
        if (!EstaListo(tiempoActual))
            return false;

        ultimoUso = tiempoActual;
        return true;
    }
}
