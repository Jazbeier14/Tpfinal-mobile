using UnityEngine;
using UnityEngine.SceneManagement;

public class Nivel4Manager : MonoBehaviour
{
    public static Nivel4Manager Instance { get; private set; }

    [Header("Referencias del Jugador")]
    public VidaTiburon vidaTiburon;

    [Header("Paneles Prefab (Provisionales o de compañera)")]
    public GameObject hudJefeFinal;
    public GameObject panelVictoriaFinal;
    public GameObject panelDerrotaFinal;

    private bool combateTerminado = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        // Cargar las vidas acumuladas antes de que VidaTiburon.Start() dibuje los corazones
        if (GameManager.Instance != null && vidaTiburon != null)
        {
            vidaTiburon.vidas = GameManager.Instance.vidasActuales;
        }
    }

    void Start()
    {
        if (hudJefeFinal != null) hudJefeFinal.SetActive(true);
        if (panelVictoriaFinal != null) panelVictoriaFinal.SetActive(false);
        if (panelDerrotaFinal != null) panelDerrotaFinal.SetActive(false);

        if (vidaTiburon != null && panelDerrotaFinal != null)
        {
            vidaTiburon.panelPerdiste = panelDerrotaFinal;
        }
    }

    public void VictoriaCombateFinal()
    {
        if (combateTerminado) return;
        combateTerminado = true;

        if (hudJefeFinal != null) hudJefeFinal.SetActive(false);
        if (panelVictoriaFinal != null) panelVictoriaFinal.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ReintentarNivel4()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel4");
    }

    public void VolverAlInicio()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.ReiniciarDatosPartida();

        SceneManager.LoadScene("Nivel1");
    }
}