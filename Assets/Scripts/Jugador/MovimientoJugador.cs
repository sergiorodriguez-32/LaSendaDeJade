using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento de la ninja en tercera persona: camina en la dirección
// de la cámara, gira hacia donde se mueve y salta con gravedad.
[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float velocidadGiro = 10f;

    [Header("Salto")]
    public float alturaSalto = 1.5f;
    public float gravedad = -20f;

    [Header("Referencias")]
    public Transform camara;   // Si se deja vacío, usa la Main Camera

    private CharacterController controller;
    private InputAction accionMover;
    private InputAction accionSaltar;
    private float velocidadVertical;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Acciones del Input System del proyecto (WASD, mando y, más adelante, joystick táctil)
        accionMover = InputSystem.actions.FindAction("Move");
        accionSaltar = InputSystem.actions.FindAction("Jump");

        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;
    }

    void Update()
    {
        Vector2 entrada = accionMover.ReadValue<Vector2>();

        // Dirección relativa a la cámara (W = hacia donde mira la cámara)
        Vector3 direccion = CalcularDireccion(entrada, camara.forward, camara.right);

        // Girar suavemente hacia donde se mueve
        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo,
                                                  velocidadGiro * Time.deltaTime);
        }

        // Gravedad y salto
        if (controller.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -2f;   // La mantiene pegada al suelo

        if (controller.isGrounded && accionSaltar.WasPressedThisFrame())
            velocidadVertical = CalcularVelocidadSalto(alturaSalto, gravedad);

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccion * velocidad + Vector3.up * velocidadVertical;
        controller.Move(movimiento * Time.deltaTime);
    }

    // ---- Lógica separada en métodos estáticos para poder probarla con NUnit ----

    // Convierte la entrada (WASD o joystick) en una dirección horizontal relativa a la cámara.
    public static Vector3 CalcularDireccion(Vector2 entrada, Vector3 adelanteCamara, Vector3 derechaCamara)
    {
        Vector3 adelante = adelanteCamara;
        adelante.y = 0f;
        adelante.Normalize();

        Vector3 derecha = derechaCamara;
        derecha.y = 0f;
        derecha.Normalize();

        Vector3 direccion = adelante * entrada.y + derecha * entrada.x;
        if (direccion.magnitude > 1f)
            direccion.Normalize();   // En diagonal no va más rápido

        return direccion;
    }

    // Velocidad vertical inicial necesaria para alcanzar una altura de salto concreta.
    public static float CalcularVelocidadSalto(float alturaSalto, float gravedad)
    {
        return Mathf.Sqrt(alturaSalto * -2f * gravedad);
    }
}
