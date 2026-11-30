
using UnityEngine;

public class RecogerLlave : MonoBehaviour
{
    public static bool tieneLlave = false;

    [Header("Interfaz")]
    public GameObject iconoLlave;
    public GameObject textoRecogerLlave;

    private bool jugadorCerca = false;

    void Start()
    {
        tieneLlave = false;

        if (iconoLlave != null)
            iconoLlave.SetActive(false);

        if (textoRecogerLlave != null)
            textoRecogerLlave.SetActive(false);
    }

    void Update()
    {
        if (textoRecogerLlave != null)
            textoRecogerLlave.SetActive(jugadorCerca && !tieneLlave);

        if (jugadorCerca && Input.GetKeyDown(KeyCode.F))
        {
            tieneLlave = true;

            if (iconoLlave != null)
                iconoLlave.SetActive(true);

            if (textoRecogerLlave != null)
                textoRecogerLlave.SetActive(false);

            Debug.Log("¡Conseguiste la llave!");

            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
            jugadorCerca = true;
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("Player"))
            jugadorCerca = false;
    }
}
