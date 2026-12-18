using UnityEngine;
using UnityEngine.AI;

// Guardia que persigue a la jugadora cuando está cerca
// y vuelve a su puesto cuando se aleja.
// Si le golpean (por ejemplo, con un shuriken desde lejos), se pone en alerta
// y va a por la jugadora aunque esté fuera de su radio durante unos segundos.
[RequireComponent(typeof(NavMeshAgent))]
public class PersecucionGuardia : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform objetivo;              // Si se deja vacío, busca el objeto con la etiqueta "Player"

    [Header("Persecución")]
    public float radioDeteccion = 10f;      // A esta distancia empieza a perseguir
    public float distanciaParada = 1.5f;    // Se para a esta distancia de la jugadora

    [Header("Alerta")]
    public float duracionAlerta = 6f;       // Segundos que persigue a la jugadora después de recibir un golpe

    private NavMeshAgent agente;        // Componente que calcula el camino por el NavMesh
    private Vector3 posicionInicial;    // Su puesto, al que vuelve cuando la jugadora se aleja
    private float finAlerta = -1f;      // Momento en que se le acaba la alerta (-1 = sin alerta)

    // Prepara el agente, guarda su puesto y busca a la jugadora si no se ha asignado
    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.stoppingDistance = distanciaParada;
        posicionInicial = transform.position;

        if (objetivo == null)
        {
            GameObject jugadora = GameObject.FindWithTag("Player");
            if (jugadora != null)
                objetivo = jugadora.transform;
        }

        // Si el guardia tiene Vida, cada vez que reciba un golpe se pondrá en alerta
        Vida vida = GetComponent<Vida>();
        if (vida != null)
            vida.alRecibirDano.AddListener(Alertar);
    }

    // Lo pone en alerta durante "duracionAlerta" segundos. Cada golpe nuevo reinicia la cuenta.
    public void Alertar()
    {
        finAlerta = Time.time + duracionAlerta;
    }

    // Cada fotograma decide si persigue a la jugadora o vuelve a su puesto
    void Update()
    {
        if (objetivo == null) return;   // No hay jugadora en la escena

        bool cerca = DebePerseguir(transform.position, objetivo.position, radioDeteccion);
        bool alerta = EstaEnAlerta(Time.time, finAlerta);

        if (cerca || alerta)
            agente.SetDestination(objetivo.position);   // La persigue
        else
            agente.SetDestination(posicionInicial);     // Vuelve a su puesto
    }

    // Lógica separada en un método estático para poder probarla con NUnit.
    // Devuelve true si la jugadora está a una distancia igual o menor que el radio.
    public static bool DebePerseguir(Vector3 posicionGuardia, Vector3 posicionJugadora, float radio)
    {
        return Vector3.Distance(posicionGuardia, posicionJugadora) <= radio;
    }

    // Devuelve true mientras no haya llegado el momento en que se acaba la alerta.
    public static bool EstaEnAlerta(float tiempoActual, float finAlerta)
    {
        return tiempoActual < finAlerta;
    }

    // Dibuja el radio de detección en la vista Scene al seleccionar el guardia
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}
