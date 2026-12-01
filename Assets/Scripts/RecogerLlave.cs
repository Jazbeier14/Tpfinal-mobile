using UnityEngine;

public class RecogerLlave : MonoBehaviour
{
    public enum TipoLlave
    {
        Trebol,
        Brujula,
        Calavera
    }

    public TipoLlave tipoLlave;

    public static bool tieneLlave = false;

    [Header("Peso")]
    [Range(0f, 0.8f)]
    public float peso = 0.10f;

    [Header("Interfaz")]
    public GameObject iconoLlave;

    public bool recogida = false;

    void Start()
    {
        tieneLlave = false;
        recogida = false;

        if (iconoLlave != null)
            iconoLlave.SetActive(false);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player") || recogida)
            return;

        recogida = true;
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

        Debug.Log("Conseguiste la llave: " + tipoLlave);
    }
}