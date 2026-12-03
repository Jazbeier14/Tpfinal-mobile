
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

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

    [Header("Seleccion de llaves")]
    public EventTrigger[] eventosLlaves;
    public GameObject[] crucesLlaves;
    public Image[] barrasProgreso;

    private int llaveCorrecta;
    private int llaveSeleccionada = -1;
    private bool[] llavesIncorrectas;

    private float progreso = 0f;
    private bool abierto = false;
    private bool presionando = false;
    private bool puedeAbrir = false;

    void Start()
    {
        llaveCorrecta = Random.Range(
            0, llavesNecesarias.Length
        );

        llavesIncorrectas =
            new bool[llavesNecesarias.Length];

        Debug.Log("Llave correcta: " + llaveCorrecta);

        if (textoCofre != null)
            textoCofre.SetActive(false);

        if (botonAbrir != null)
            botonAbrir.SetActive(false);

        foreach (EventTrigger evento in eventosLlaves)
        {
            if (evento != null)
                evento.enabled = true;
        }

        foreach (GameObject cruz in crucesLlaves)
        {
            if (cruz != null)
                cruz.SetActive(false);
        }

        ReiniciarProgreso();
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

        puedeAbrir = distancia <= radioZona &&
                     TieneTodasLasLlaves();

        if (textoCofre != null)
            textoCofre.SetActive(puedeAbrir);

        if (botonAbrir != null)
            botonAbrir.SetActive(puedeAbrir);

        if (!puedeAbrir)
        {
            SoltarBoton();
            return;
        }

        if (presionando)
        {
            progreso += Time.deltaTime;

            float cantidad = Mathf.Clamp01(
                progreso / tiempoParaAbrir
            );

            if (llaveSeleccionada >= 0 &&
                llaveSeleccionada < barrasProgreso.Length &&
                barrasProgreso[llaveSeleccionada] != null)
            {
                barrasProgreso[llaveSeleccionada]
                    .fillAmount = cantidad;
            }
            else if (barraProgreso != null)
            {
                barraProgreso.fillAmount = cantidad;
            }

            if (progreso >= tiempoParaAbrir)
                ComprobarLlave();
        }
    }

    public void PresionarBoton()
    {
        PresionarLlave(0);
    }

    public void PresionarLlave(int indice)
    {
        if (!puedeAbrir || abierto || presionando)
            return;

        if (indice < 0 ||
            indice >= llavesIncorrectas.Length)
            return;

        if (llavesIncorrectas[indice])
            return;

        ReiniciarProgreso();

        llaveSeleccionada = indice;
        presionando = true;

        Debug.Log("Llave seleccionada: " + indice);
    }

    public void SoltarBoton()
    {
        presionando = false;
        llaveSeleccionada = -1;
        ReiniciarProgreso();
    }

    void ComprobarLlave()
    {
        if (llaveSeleccionada == llaveCorrecta)
        {
            Ganar();
        }
        else
        {
            int indice = llaveSeleccionada;

            llavesIncorrectas[indice] = true;

            if (indice < eventosLlaves.Length &&
                eventosLlaves[indice] != null)
            {
                eventosLlaves[indice].enabled = false;
            }

            if (indice < crucesLlaves.Length &&
                crucesLlaves[indice] != null)
            {
                crucesLlaves[indice].SetActive(true);
            }

            Debug.Log("Llave incorrecta");

            SoltarBoton();
        }
    }

    void Ganar()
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

        Debug.Log("GANASTE");
    }

    void ReiniciarProgreso()
    {
        progreso = 0f;

        if (barraProgreso != null)
            barraProgreso.fillAmount = 0f;

        foreach (Image barra in barrasProgreso)
        {
            if (barra != null)
                barra.fillAmount = 0f;
        }
    }
}
