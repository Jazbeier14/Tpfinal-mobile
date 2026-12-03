using UnityEngine;
using UnityEngine.UI;

public class VidaTiburon : MonoBehaviour
{
    public int vidas = 3;
    public Image[] corazones;
    public float tiempoInvulnerable = 1.2f;

    [Header("Pantalla de derrota")]
    public GameObject panelPerdiste;
    public GameObject panelHUD;

    private float timerInvulnerable = 0f;

    void Start()
    {
        ActualizarCorazones();

        if (panelPerdiste != null)
            panelPerdiste.SetActive(false);
    }

    void Update()
    {
        if (timerInvulnerable > 0f)
            timerInvulnerable -= Time.deltaTime;
    }

    public void RecibirDanio(int cantidad)
    {
        if (vidas <= 0 || timerInvulnerable > 0f)
            return;

        timerInvulnerable = tiempoInvulnerable;
        vidas = Mathf.Max(0, vidas - cantidad);
        ActualizarCorazones();

        if (vidas == 0)
            Morir();
    }

    void ActualizarCorazones()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
                corazones[i].enabled = i < vidas;
        }
    }

    void Morir()
    {
        if (panelHUD != null)
            panelHUD.SetActive(false);

        if (panelPerdiste != null)
            panelPerdiste.SetActive(true);

        if (Nivel4Manager.Instance != null)
            Nivel4Manager.Instance.DerrotaCombateFinal();

        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
}