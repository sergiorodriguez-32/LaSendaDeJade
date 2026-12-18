using UnityEngine;
using UnityEngine.InputSystem;

// Lanza shurikens hacia donde mira la cámara al pulsar Lanzar
// (clic derecho o gatillo derecho RT/R2 del mando). Munición limitada.
public class LanzarShurikens : MonoBehaviour
{
    [Header("Munición")]
    public int municionMaxima = 10;      // Shurikens que se pueden llevar como máximo
    public int municionInicial = 5;      // Shurikens con los que empieza

    [Header("Lanzamiento")]
    public int dano = 1;                 // Vida que quita cada shuriken
    public float velocidadShuriken = 20f;   // Metros por segundo
    public float tiempoRecarga = 0.3f;   // Segundos entre lanzamiento y lanzamiento
    public float alcance = 30f;          // Metros que vuela antes de desaparecer

    [Header("Aviso sin munición")]
    public float duracionAviso = 1.5f;   // Segundos que se ve el aviso en pantalla

    [Header("Referencias")]
    public Transform camara;             // Si se deja vacío, usa la Main Camera

    // Munición actual. Es pública para que RecogidaShurikens pueda sumar shurikens.
    public Municion Municion { get; private set; }

    private InputAction accionLanzar;    // Acción "Lanzar" del Input System
    private Cooldown recarga;            // Controla el tiempo entre lanzamientos
    private GUIStyle estiloTexto;        // Estilo del contador (tamaño y color)
    private GUIStyle estiloAviso;        // Estilo del aviso "¡Sin shurikens!"
    private float finAviso = -1f;        // Momento en que deja de verse el aviso

    void Awake()
    {
        // En Awake para que la munición exista antes de que nada intente recogerla
        Municion = new Municion(municionMaxima, municionInicial);
    }

    // Busca la acción de lanzar, prepara la recarga y busca la cámara
    void Start()
    {
        accionLanzar = InputSystem.actions.FindAction("Lanzar");
        if (accionLanzar == null)
            Debug.LogWarning("No existe la acción 'Lanzar' en InputSystem_Actions");

        recarga = new Cooldown(tiempoRecarga);

        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;
    }

    // Al pulsar Lanzar: si ha pasado la recarga y queda munición, lanza un shuriken;
    // si no queda munición, muestra el aviso en pantalla
    void Update()
    {
        if (accionLanzar == null || !accionLanzar.WasPressedThisFrame()) return;   // No se ha pulsado
        if (!recarga.EstaListo(Time.time)) return;                                  // Aún recargando

        if (Municion.IntentarGastar())
        {
            recarga.IntentarUsar(Time.time);
            Lanzar();
        }
        else
        {
            Debug.Log("No te quedan shurikens");
            finAviso = Time.time + duracionAviso;   // Muestra el aviso en pantalla
        }
    }

    // Crea el shuriken delante de la ninja y lo lanza hacia donde mira la cámara
    void Lanzar()
    {
        Vector3 direccion = CalcularDireccionLanzamiento(camara.forward, transform.forward);

        // La ninja se gira de golpe hacia donde lanza
        transform.rotation = Quaternion.LookRotation(direccion);

        // Sale un poco por delante y a la altura del pecho
        Vector3 origen = transform.position + direccion * 0.8f + Vector3.up * 0.3f;
        Shuriken.Crear(origen, direccion, velocidadShuriken, dano, alcance / velocidadShuriken, transform);
    }

    // ---- Lógica separada para poder probarla con NUnit ----

    // Dirección horizontal hacia donde mira la cámara. Si la cámara mira recto
    // hacia arriba o hacia abajo, usa hacia donde mira la ninja.
    public static Vector3 CalcularDireccionLanzamiento(Vector3 adelanteCamara, Vector3 adelanteJugadora)
    {
        Vector3 direccion = adelanteCamara;
        direccion.y = 0f;

        if (direccion.sqrMagnitude < 0.0001f)
        {
            direccion = adelanteJugadora;
            direccion.y = 0f;
        }

        return direccion.normalized;
    }

    // Contador provisional en pantalla (en la iteración 3 se hará la interfaz de verdad).
    // OnGUI lo llama Unity solo para dibujar textos sencillos en pantalla.
    void OnGUI()
    {
        if (Municion == null) return;

        // Los estilos se crean una sola vez, la primera vez que se dibuja
        if (estiloTexto == null)
        {
            estiloTexto = new GUIStyle(GUI.skin.label);
            estiloTexto.fontSize = 24;
            estiloTexto.normal.textColor = Color.white;

            estiloAviso = new GUIStyle(GUI.skin.label);
            estiloAviso.fontSize = 32;
            estiloAviso.fontStyle = FontStyle.Bold;
            estiloAviso.alignment = TextAnchor.MiddleCenter;
            estiloAviso.normal.textColor = Color.red;
        }

        // El contador se pone rojo cuando no queda munición
        estiloTexto.normal.textColor = Municion.EstaVacia ? Color.red : Color.white;
        GUI.Label(new Rect(20, 20, 400, 40),
                  "Shurikens: " + Municion.Actual + " / " + Municion.Maxima, estiloTexto);

        // Aviso en el centro de la pantalla al intentar lanzar sin munición
        if (Time.time < finAviso)
            GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, 50), "¡Sin shurikens!", estiloAviso);
    }
}
