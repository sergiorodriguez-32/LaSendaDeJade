using UnityEngine;

// Paquete de shurikens que hay por el mapa. Al pasar por encima la ninja los recoge.
// Si va llena, se queda en el suelo; si solo caben algunos, coge los que caben.
[RequireComponent(typeof(Collider))]
public class RecogidaShurikens : MonoBehaviour
{
    public int cantidad = 3;            // Shurikens que hay en el paquete
    public float velocidadGiro = 90f;   // Grados por segundo, para que se vea que se puede coger

    // Se ejecuta al añadir el script: marca el collider como Is Trigger automáticamente
    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    // Gira sin parar sobre sí mismo
    void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
    }

    // Unity lo llama cuando algo entra en el trigger del paquete
    void OnTriggerEnter(Collider otro)
    {
        // Solo lo puede recoger quien tenga LanzarShurikens (la ninja); los guardias no
        LanzarShurikens lanzador = otro.GetComponentInParent<LanzarShurikens>();
        if (lanzador == null) return;

        int recogidos = lanzador.Municion.Recoger(cantidad);
        if (recogidos == 0)
        {
            Debug.Log("Ya llevas el máximo de shurikens");
            return;
        }

        cantidad -= recogidos;   // Lo que no cabe se queda en el paquete
        Debug.Log("Recoges " + recogidos + " shurikens");

        if (cantidad <= 0)
            Destroy(gameObject);
    }
}
