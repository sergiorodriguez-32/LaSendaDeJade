using UnityEngine;

// Muestra los controles táctiles solo en el móvil.
// En el editor se pueden ver para probarlos con el ratón.
public class ControlesTactiles : MonoBehaviour
{
    [Tooltip("Mostrar los controles en el editor de Unity para probarlos con el ratón")]
    public bool mostrarEnEditor = true;

    void Awake()
    {
        bool mostrar = Application.isMobilePlatform || (Application.isEditor && mostrarEnEditor);
        gameObject.SetActive(mostrar);
    }
}
