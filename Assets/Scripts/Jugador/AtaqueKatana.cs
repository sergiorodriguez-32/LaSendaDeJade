using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Ataque con katana: al pulsar Atacar (clic izquierdo, Enter o X/□ del mando)
// golpea a todo lo que tenga "Vida" delante de la ninja, con tiempo de recarga.
// Cada golpe alterna el lado del tajo (derecha, izquierda...), como un combo.
public class AtaqueKatana : MonoBehaviour
{
    [Header("Ataque")]
    public int dano = 1;                 // Vida que quita cada golpe
    public float tiempoRecarga = 0.5f;   // Segundos entre golpe y golpe
    public float alcance = 1.2f;         // Distancia delante de la ninja
    public float radio = 1f;             // Tamaño de la zona de golpe

    [Header("Efecto visual (provisional hasta tener animaciones)")]
    public float duracionEfecto = 0.15f;                    // Segundos que se ve el tajo
    public Color colorEfecto = new Color(0.85f, 0.9f, 1f);  // Color del tajo (blanco azulado)
    public float anguloTajo = 45f;       // Inclinación del tajo (0 = horizontal, 90 = vertical)

    private InputAction accionAtacar;    // Acción "Attack" del Input System
    private Cooldown recarga;            // Controla el tiempo entre golpes
    private bool tajoHaciaLaDerecha = true;   // Alterna el lado en cada golpe (combo)

    // Busca la acción de atacar y prepara el tiempo de recarga
    void Start()
    {
        accionAtacar = InputSystem.actions.FindAction("Attack");
        recarga = new Cooldown(tiempoRecarga);
    }

    // Si se pulsa atacar y ha pasado el tiempo de recarga, ataca
    void Update()
    {
        if (accionAtacar != null && accionAtacar.WasPressedThisFrame() && recarga.IntentarUsar(Time.time))
            Atacar();
    }

    // Golpea a todo lo que haya dentro de una esfera delante de la ninja
    void Atacar()
    {
        Vector3 centro = CentroGolpe();

        // Busca todos los colliders dentro de la esfera.
        // ~0 = en todas las capas. Ignore = no cuenta los triggers (recogidas, tesoros...)
        Collider[] tocados = Physics.OverlapSphere(centro, radio, ~0, QueryTriggerInteraction.Ignore);

        // Un enemigo puede tener varios colliders: así solo recibe un golpe
        HashSet<Vida> golpeados = new HashSet<Vida>();

        foreach (Collider c in tocados)
        {
            if (c.transform.IsChildOf(transform)) continue;   // No golpearse a sí misma

            Vida vida = c.GetComponentInParent<Vida>();
            if (vida != null && golpeados.Add(vida))
                vida.RecibirDano(dano);
        }

        MostrarEfecto(centro);
    }

    // Centro de la zona de golpe: "alcance" metros delante de la ninja
    Vector3 CentroGolpe()
    {
        return transform.position + transform.forward * alcance;
    }

    // Un "tajo" blanco que aparece un momento delante de la ninja
    void MostrarEfecto(Vector3 centro)
    {
        // Un cubo muy fino y alargado, sin collider para que no choque con nada
        GameObject efecto = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(efecto.GetComponent<Collider>());
        efecto.name = "EfectoKatana";
        efecto.transform.position = centro;
        // Tajo en diagonal, alternando el lado en cada golpe
        float angulo = tajoHaciaLaDerecha ? anguloTajo : -anguloTajo;
        tajoHaciaLaDerecha = !tajoHaciaLaDerecha;
        efecto.transform.rotation = transform.rotation * Quaternion.Euler(0f, 0f, angulo);
        efecto.transform.localScale = new Vector3(radio * 2.2f, 0.06f, 0.06f);
        efecto.GetComponent<Renderer>().material.color = colorEfecto;
        Destroy(efecto, duracionEfecto);   // Desaparece solo al poco tiempo
    }

    // Dibuja la zona de golpe en la vista Scene al seleccionar a la jugadora
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(CentroGolpe(), radio);
    }
}
