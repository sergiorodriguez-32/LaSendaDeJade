using UnityEngine;
using UnityEngine.AI;

// Guardia que persigue a la jugadora cuando está cerca
// y vuelve a su puesto cuando se aleja.
[RequireComponent(typeof(NavMeshAgent))]
public class PersecucionGuardia : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform objetivo;              // Si se deja vacío, busca el objeto con la etiqueta "Player"

    [Header("Persecución")]
    public float radioDeteccion = 10f;      // A esta distancia empieza a perseguir
    public float distanciaParada = 1.5f;    // Se para a esta distancia de la jugadora

    private NavMeshAgent agente;
    private Vector3 posicionInicial;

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
    }

    void Update()
    {
        if (objetivo == null) return;

        if (DebePerseguir(transform.position, objetivo.position, radioDeteccion))
            agente.SetDestination(objetivo.position);   // La persigue
        else
            agente.SetDestination(posicionInicial);     // Vuelve a su puesto
    }

    // Lógica separada en un método estático para poder probarla con NUnit
    public static bool DebePerseguir(Vector3 posicionGuardia, Vector3 posicionJugadora, float radio)
    {
        return Vector3.Distance(posicionGuardia, posicionJugadora) <= radio;
    }

    // Dibuja el radio de detección en la vista Scene al seleccionar el guardia
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}
