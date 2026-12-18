using UnityEngine;

// Proyectil que vuela en línea recta girando. Al tocar algo, si tiene Vida le hace daño,
// y después desaparece. Se crea por código con Shuriken.Crear (no hace falta prefab).
public class Shuriken : MonoBehaviour
{
    private int dano;             // Vida que quita al acertar
    private Transform lanzador;   // Quien lo lanza: no se hace daño a sí mismo

    // Crea un shuriken en la escena y lo lanza.
    //   posicion:  dónde aparece
    //   direccion: hacia dónde vuela (tiene que medir 1)
    //   velocidad: metros por segundo
    //   dano:      vida que quita al acertar
    //   duracion:  segundos que vuela antes de desaparecer si no toca nada
    //   lanzador:  quién lo lanza, para no hacerse daño a sí mismo
    public static Shuriken Crear(Vector3 posicion, Vector3 direccion, float velocidad,
                                 int dano, float duracion, Transform lanzador)
    {
        GameObject obj = new GameObject("Shuriken");
        obj.transform.position = posicion;
        obj.transform.rotation = Quaternion.LookRotation(direccion);

        // Forma provisional: dos barras cruzadas, planas, como una estrella de 4 puntas
        for (int i = 0; i < 2; i++)
        {
            GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DestroyImmediate(barra.GetComponent<Collider>());   // Solo es la forma
            barra.transform.SetParent(obj.transform, false);
            barra.transform.localRotation = Quaternion.Euler(0f, 45f + 90f * i, 0f);
            barra.transform.localScale = new Vector3(0.4f, 0.03f, 0.08f);
            barra.GetComponent<Renderer>().material.color = new Color(0.25f, 0.25f, 0.3f);
        }

        // Collider que detecta los impactos
        SphereCollider zona = obj.AddComponent<SphereCollider>();
        zona.isTrigger = true;
        zona.radius = 0.25f;

        // Rigidbody sin gravedad: vuela recto y gira sobre sí mismo
        Rigidbody rb = obj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        rb.linearVelocity = direccion * velocidad;
        rb.angularVelocity = Vector3.up * 25f;

        Shuriken shuriken = obj.AddComponent<Shuriken>();
        shuriken.dano = dano;
        shuriken.lanzador = lanzador;

        Destroy(obj, duracion);   // Si no toca nada, desaparece al rato
        return shuriken;
    }

    // Unity lo llama cuando el shuriken toca otro collider
    void OnTriggerEnter(Collider otro)
    {
        if (otro.isTrigger) return;   // Ignora zonas invisibles (recogidas, tesoros...)
        if (lanzador != null && otro.transform.IsChildOf(lanzador)) return;   // No darse a sí misma

        // Busca Vida en el objeto tocado o en sus padres (por si toca la nariz del guardia)
        Vida vida = otro.GetComponentInParent<Vida>();
        if (vida != null)
            vida.RecibirDano(dano);

        Destroy(gameObject);   // Se rompe al chocar con cualquier cosa (enemigo o pared)
    }
}
