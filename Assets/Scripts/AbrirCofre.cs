using UnityEngine;
using UnityEngine.UI;

public class AbrirCofre : MonoBehaviour
{
    public float tiempoParaAbrir = 4f;
    public float radioZona = 4f;

    [Header("Llaves necesarias")]
    public RecogerLlave[] llavesNecesarias;

    [Header("Jugador")]
    public Transform jugador;

    [Header("Interfaz")]
    public GameObject textoCofre;
    public GameObject panelGanaste;
    public GameObject panelHUD;
    public GameObject botonAbrir;
    public Image barraProgreso;

    private float progreso = 0f;
    private bool abierto = false;
    private bool presionando = false;

    void Start()
    {
        if (textoCofre != null)
            textoCofre.SetActive(false);

        if (botonAbrir != null)
            botonAbrir.SetActive(false);

        if (barraProgreso != null)
            barraProgreso.fillAmount = 0f;
    }

    bool TieneTodasLasLlaves()
    {
        if (llavesNecesarias == null ||
            llavesNecesarias.Length == 0)
            return false;

        foreach (RecogerLlave llave in llavesNecesarias)
        {
            if (llave == null || !llave.recogida)
                return false;
        }

        return true;
    }

    void Update()
    {
        if (abierto || jugador == null)
            return;

        Vector3 posicionJugador = jugador.position;
        Vector3 posicionCofre = transform.position;

        posicionJugador.y = 0;
        posicionCofre.y = 0;

        float distancia = Vector3.Distance(
            posicionJugador, posicionCofre
        );

        bool dentroZona = distancia <= radioZona;
        bool puedeAbrir = dentroZona && TieneTodasLasLlaves();

        if (textoCofre != null)
            textoCofre.SetActive(puedeAbrir);

        if (botonAbrir != null)
            botonAbrir.SetActive(puedeAbrir);

        if (!puedeAbrir)
        {
            presionando = false;
            ReiniciarProgreso();
            return;
        }

        if (presionando)
        {
            progreso += Time.deltaTime;

            if (barraProgreso != null)
                barraProgreso.fillAmount =
                    Mathf.Clamp01(progreso / tiempoParaAbrir);

            if (progreso >= tiempoParaAbrir)
            {
                abierto = true;
                presionando = false;

                if (textoCofre != null)
                    textoCofre.SetActive(false);

                if (botonAbrir != null)
                    botonAbrir.SetActive(false);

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
            ReiniciarProgreso();
        }
    }

    public void PresionarBoton()
    {
        presionando = true;
    }

    public void SoltarBoton()
    {
        presionando = false;
        ReiniciarProgreso();
    }

    void ReiniciarProgreso()
    {
        progreso = 0f;

        if (barraProgreso != null)
            barraProgreso.fillAmount = 0f;
    }
}