using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Componente de vida para cualquier personaje (guardias, jefe, ninja).
// Parpadea en rojo al recibir daño y desaparece al morir.
public class Vida : MonoBehaviour
{
    public int vidaMaxima = 3;
    public bool destruirAlMorir = true;
    public Color colorDano = Color.red;
    public UnityEvent alMorir;   // Para enganchar cosas al morir (sonido, puntos...)

    public SistemaVida Sistema { get; private set; }

    private Renderer rend;
    private Color colorOriginal;

    void Awake()
    {
        Sistema = new SistemaVida(vidaMaxima);
        rend = GetComponent<Renderer>();
        if (rend != null)
            colorOriginal = rend.material.color;
    }

    public void RecibirDano(int cantidad)
    {
        if (Sistema.EstaMuerto) return;

        Sistema.RecibirDano(cantidad);
        Debug.Log(name + " recibe " + cantidad + " de daño. Vida: " + Sistema.VidaActual + "/" + Sistema.VidaMaxima);

        if (rend != null)
            StartCoroutine(Parpadeo());

        if (Sistema.EstaMuerto)
            Morir();
    }

    IEnumerator Parpadeo()
    {
        rend.material.color = colorDano;
        yield return new WaitForSeconds(0.1f);
        if (rend != null)
            rend.material.color = colorOriginal;
    }

    void Morir()
    {
        Debug.Log(name + " ha sido derrotado");
        alMorir?.Invoke();

        if (destruirAlMorir)
            Destroy(gameObject, 0.1f);   // Un pequeño retraso para que se vea el parpadeo
    }
}
