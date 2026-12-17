// Tiempo de recarga (cooldown) reutilizable: katana, shurikens, ataques del jefe...
// Es una clase normal de C# (no MonoBehaviour) para poder probarla con NUnit.
public class Cooldown
{
    public float Duracion { get; }
    private float ultimoUso = float.NegativeInfinity;

    public Cooldown(float duracion)
    {
        Duracion = duracion;
    }

    // ¿Ha pasado ya el tiempo de recarga?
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
