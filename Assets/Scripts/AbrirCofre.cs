
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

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

    [Header("Monedas")]
    public int recompensaMonedas = 100;
    public TMP_Text textoMonedas;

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
        int cantidadLlaves = llavesNecesarias != null ? llavesNecesarias.Length : 0;

        llaveCorrecta = cantidadLlaves > 0 ? Random.Range(0, cantidadLlaves) : 0;
        llavesIncorrectas = new bool[cantidadLlaves];

        Debug.Log("Llave correcta: " + llaveCorrecta);

        if (textoCofre != null)
            textoCofre.SetActive(false);

        if (botonAbrir != null)
            botonAbrir.SetActive(false);

        if (eventosLlaves != null)
        {
            foreach (EventTrigger evento in eventosLlaves)
            {
                if (evento != null)
                    evento.enabled = true;
            }
        }

        if (crucesLlaves != null)
        {
            foreach (GameObject cruz in crucesLlaves)
            {
                if (cruz != null)
                    cruz.SetActive(false);
            }
        }

        ReiniciarProgreso();
    }

    bool TieneTodasLasLlaves()
    {
        if (llavesNecesarias == null || llavesNecesarias.Length == 0)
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

            if (barrasProgreso != null &&
                llaveSeleccionada >= 0 &&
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

        if (llavesIncorrectas == null ||
            indice < 0 ||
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

            if (llavesIncorrectas != null &&
                indice >= 0 &&
                indice < llavesIncorrectas.Length)
            {
                llavesIncorrectas[indice] = true;
            }

            if (eventosLlaves != null &&
                indice >= 0 &&
                indice < eventosLlaves.Length &&
                eventosLlaves[indice] != null)
            {
                eventosLlaves[indice].enabled = false;
            }

            if (crucesLlaves != null &&
                indice >= 0 &&
                indice < crucesLlaves.Length &&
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
        if (abierto)
            return;

        abierto = true;
        presionando = false;

        // Sumar y guardar monedas
        if (GameManager.Instance != null)
        {
        GameManager.Instance.AgregarMonedas(recompensaMonedas);

        if (textoMonedas != null)
            textoMonedas.text = recompensaMonedas.ToString();
        }
        else
        {
        Debug.LogError("No se encontro el GameManager");
        }

        if (textoCofre != null)
            textoCofre.SetActive(false);

        if (botonAbrir != null)
            botonAbrir.SetActive(false);

        if (panelHUD != null)
            panelHUD.SetActive(false);

        if (panelGanaste != null)
            panelGanaste.SetActive(true);

        string escenaActual = SceneManager.GetActiveScene().name;
        int siguienteNivel = 2;

        if (escenaActual.Contains("1")) siguienteNivel = 2;
        else if (escenaActual.Contains("2")) siguienteNivel = 3;
        else if (escenaActual.Contains("3")) siguienteNivel = 4;

        if (PlayerPrefs.GetInt("NivelDesbloqueado", 1) < siguienteNivel)
        {
            PlayerPrefs.SetInt("NivelDesbloqueado", siguienteNivel);
            PlayerPrefs.Save();
        }

        Time.timeScale = 0f;

        Debug.Log("GANASTE");
    }

    public void VolverAlMapa()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    void ReiniciarProgreso()
    {
        progreso = 0f;

        if (barraProgreso != null)
            barraProgreso.fillAmount = 0f;

        if (barrasProgreso != null)
        {
            foreach (Image barra in barrasProgreso)
            {
                if (barra != null)
                    barra.fillAmount = 0f;
            }
        }
    }
}
