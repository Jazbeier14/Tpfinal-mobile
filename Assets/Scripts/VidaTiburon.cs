
using UnityEngine;
using UnityEngine.UI;

public class VidaTiburon : MonoBehaviour
{
    public int vidas = 3;
    public Image[] corazones;

    [Header("Pantalla de derrota")]
    public GameObject panelPerdiste;
    public GameObject panelHUD;

    void Start()
    {
        ActualizarCorazones();

        if (panelPerdiste != null)
            panelPerdiste.SetActive(false);
    }

    public void RecibirDanio(int cantidad)
    {
        if (vidas <= 0)
            return;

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

        Time.timeScale = 0f;

        Debug.Log("GAME OVER");
    }
}
