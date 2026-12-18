using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Componente de vida para cualquier personaje (guardias, jefe, ninja).
// Parpadea en rojo al recibir daño y desaparece al morir.
// La katana y los shurikens buscan este componente para hacer daño.
// La lógica (restar vida, saber si ha muerto...) está en SistemaVida.
public class Vida : MonoBehaviour
{
    public int vidaMaxima = 3;            // Golpes que aguanta (con daño 1)
    public bool destruirAlMorir = true;   // Si se desmarca, el objeto no desaparece al morir
    public Color colorDano = Color.red;   // Color del parpadeo al recibir un golpe
    public UnityEvent alRecibirDano = new UnityEvent();   // Se avisa en cada golpe (el guardia se pone en alerta)
    public UnityEvent alMorir;   // Para enganchar cosas al morir (sonido, puntos...)

    public SistemaVida Sistema { get; private set; }   // La lógica de la vida

    private Renderer rend;          // Para cambiar el color al parpadear
    private Color colorOriginal;    // Color al que vuelve después del parpadeo

    // Se ejecuta al crear el objeto: prepara la vida y guarda su color original
    void Awake()
    {
        Sistema = new SistemaVida(vidaMaxima);
        rend = GetComponent<Renderer>();
        if (rend != null)
            colorOriginal = rend.material.color;
    }

    // La llaman la katana y los shurikens al golpear. Resta vida, parpadea y,
    // si la vida llega a 0, muere.
    public void RecibirDano(int cantidad)
    {
        if (Sistema.EstaMuerto) return;   // A un muerto no se le puede seguir golpeando

        Sistema.RecibirDano(cantidad);
        Debug.Log(name + " recibe " + cantidad + " de daño. Vida: " + Sistema.VidaActual + "/" + Sistema.VidaMaxima);

        alRecibirDano?.Invoke();   // Avisa a quien esté escuchando (por ejemplo, PersecucionGuardia)

        if (rend != null)
            StartCoroutine(Parpadeo());

        if (Sistema.EstaMuerto)
            Morir();
    }

    // Corrutina: pone el color de daño, espera 0,1 segundos y vuelve al color original
    IEnumerator Parpadeo()
    {
        rend.material.color = colorDano;
        yield return new WaitForSeconds(0.1f);
        if (rend != null)   // Por si el objeto se ha destruido mientras esperaba
            rend.material.color = colorOriginal;
    }

    // Avisa a quien esté enganchado al evento alMorir y, si toca, destruye el objeto
    void Morir()
    {
        Debug.Log(name + " ha sido derrotado");
        alMorir?.Invoke();

        if (destruirAlMorir)
            Destroy(gameObject, 0.1f);   // Un pequeño retraso para que se vea el parpadeo
    }
}
