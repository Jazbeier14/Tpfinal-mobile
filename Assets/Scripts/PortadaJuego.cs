
using UnityEngine;
using System.Collections;

public class PortadaJuego : MonoBehaviour
{
    public GameObject panelPortada;
    public GameObject panelMenu;
    public GameObject botonEmpezar;

    public static bool saltarPortada = false;
    public static bool volverAlMenu = false;

    void Start()
    {
        if (volverAlMenu)
        {
            volverAlMenu = false;
            saltarPortada = false;

            panelPortada.SetActive(false);
            botonEmpezar.SetActive(false);
            panelMenu.SetActive(true);

            Time.timeScale = 0f;
            return;
        }

        if (saltarPortada)
        {
            saltarPortada = false;

            panelPortada.SetActive(false);
            botonEmpezar.SetActive(false);

            return;
        }

        Time.timeScale = 0f;

        panelPortada.SetActive(true);
        panelMenu.SetActive(false);
        botonEmpezar.SetActive(false);

        StartCoroutine(MostrarBoton());
    }

    IEnumerator MostrarBoton()
    {
        yield return new WaitForSecondsRealtime(2f);

        botonEmpezar.SetActive(true);
    }

    public void Empezar()
    {
        panelPortada.SetActive(false);
        panelMenu.SetActive(true);
    }
}
