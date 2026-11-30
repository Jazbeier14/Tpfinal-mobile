
using UnityEngine;

public class AbrirCofre : MonoBehaviour
{
    public float tiempoParaAbrir = 4f;
    public float radioZona = 4f;

    [Header("Jugador")]
    public Transform jugador;

    [Header("Interfaz")]
    public GameObject textoCofre;
    public GameObject panelGanaste;
    public GameObject panelHUD;

    private float progreso = 0f;
    private bool abierto = false;

    void Start()
    {
        if (textoCofre != null)
            textoCofre.SetActive(false);
    }

    void Update()
    {
        if (abierto || jugador == null)
            return;

        // Comprobar si el tiburon esta dentro de la zona
        Vector3 posicionJugador = jugador.position;
        Vector3 posicionCofre = transform.position;

        posicionJugador.y = 0;
        posicionCofre.y = 0;

        float distancia = Vector3.Distance(
            posicionJugador, posicionCofre
        );

        bool dentroZona = distancia <= radioZona;
        bool puedeAbrir = dentroZona && RecogerLlave.tieneLlave;

        // Mostrar el cartel automaticamente
        if (textoCofre != null)
            textoCofre.SetActive(puedeAbrir);

        if (!puedeAbrir)
        {
            progreso = 0f;
            return;
        }

        // Mantener F durante 4 segundos
        if (Input.GetKey(KeyCode.F))
        {
            progreso += Time.deltaTime;

            if (progreso >= tiempoParaAbrir)
            {
                abierto = true;

                if (textoCofre != null)
                    textoCofre.SetActive(false);

                if (panelHUD != null)
                    panelHUD.SetActive(false);

                if (panelGanaste != null)
                    panelGanaste.SetActive(true);

                Time.timeScale = 0f;

                Debug.Log("¡GANASTE!");
            }
        }
        else
        {
            progreso = 0f;
        }
    }
}
