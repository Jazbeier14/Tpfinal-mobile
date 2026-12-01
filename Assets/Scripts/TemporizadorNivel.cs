using UnityEngine;
using TMPro;

public class TemporizadorNivel : MonoBehaviour
{
    public float tiempoRestante = 50f;

    public TMP_Text textoTiempo;
    public GameObject panelPerdiste;
    public GameObject panelHUD;

    void Update()
    {
        tiempoRestante -= Time.deltaTime;
        tiempoRestante = Mathf.Max(0, tiempoRestante);

        int segundos = Mathf.CeilToInt(tiempoRestante);

        textoTiempo.text = "00:" + segundos.ToString("00");

        if (tiempoRestante <= 0)
        {
            panelHUD.SetActive(false);
            panelPerdiste.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}