
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Nivel4Manager : MonoBehaviour
{
    public static Nivel4Manager Instance { get; private set; }

    [Header("Referencias del Jugador")]
    public VidaTiburon vidaTiburon;

    [Header("Paneles")]
    public GameObject hudJefeFinal;
    public GameObject panelVictoriaFinal;
    public GameObject panelDerrotaFinal;

    [Header("Controles Móviles")]
    public GameObject controlesTactiles;

    [Header("Inicio del Nivel")]
    public GameObject panelInicioNivel;
    public float duracionPanelInicio = 5f;

    private bool combateTerminado = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        if (GameManager.Instance != null && vidaTiburon != null)
        {
            vidaTiburon.vidas = GameManager.Instance.vidasActuales;
        }
    }

    void Start()
    {
        if (hudJefeFinal != null)
            hudJefeFinal.SetActive(true);

        if (controlesTactiles != null)
            controlesTactiles.SetActive(true);

        if (panelVictoriaFinal != null)
            panelVictoriaFinal.SetActive(false);

        if (panelDerrotaFinal != null)
            panelDerrotaFinal.SetActive(false);

        if (vidaTiburon != null && panelDerrotaFinal != null)
        {
            vidaTiburon.panelPerdiste = panelDerrotaFinal;
        }

        StartCoroutine(MostrarPanelInicio());
    }

    IEnumerator MostrarPanelInicio()
    {
        if (panelInicioNivel == null)
            yield break;

        Time.timeScale = 0f;

        panelInicioNivel.SetActive(true);

        if (hudJefeFinal != null)
            hudJefeFinal.SetActive(false);

        if (controlesTactiles != null)
            controlesTactiles.SetActive(false);

        yield return new WaitForSecondsRealtime(duracionPanelInicio);

        panelInicioNivel.SetActive(false);

        if (hudJefeFinal != null)
            hudJefeFinal.SetActive(true);

        if (controlesTactiles != null)
            controlesTactiles.SetActive(true);

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!combateTerminado && panelDerrotaFinal != null
            && panelDerrotaFinal.activeSelf)
        {
            DerrotaCombateFinal();
        }
    }

    public void VictoriaCombateFinal()
    {
        if (combateTerminado) return;

        combateTerminado = true;

        if (hudJefeFinal != null)
            hudJefeFinal.SetActive(false);

        if (controlesTactiles != null)
            controlesTactiles.SetActive(false);

        if (panelVictoriaFinal != null)
            panelVictoriaFinal.SetActive(true);

        Time.timeScale = 0f;
    }

    public void DerrotaCombateFinal()
    {
        if (combateTerminado) return;

        combateTerminado = true;

        if (hudJefeFinal != null)
            hudJefeFinal.SetActive(false);

        if (controlesTactiles != null)
            controlesTactiles.SetActive(false);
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

        SceneManager.LoadScene("MenuPrincipal");
    }
}
