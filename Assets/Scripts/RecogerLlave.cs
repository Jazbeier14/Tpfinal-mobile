using UnityEngine;

public class RecogerLlave : MonoBehaviour
{
    public static bool tieneLlave = false;

    [Header("Peso")]
    [Range(0f, 0.8f)]
    public float peso = 0.2f;

    [Header("Interfaz")]
    public GameObject iconoLlave;

    void Start()
    {
        tieneLlave = false;

        if (iconoLlave != null)
            iconoLlave.SetActive(false);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player") || tieneLlave)
            return;

        tieneLlave = true;

        MovimientoJugador movimiento =
            otro.GetComponent<MovimientoJugador>();

        if (movimiento != null)
            movimiento.AplicarPeso(peso);

        if (iconoLlave != null)
        {
            iconoLlave.SetActive(true);

            SpriteRenderer sprite =
                iconoLlave.GetComponent<SpriteRenderer>();

            if (sprite != null)
                sprite.enabled = true;
        }

        gameObject.SetActive(false);

        Debug.Log("¡Conseguiste la llave!");
    }
}