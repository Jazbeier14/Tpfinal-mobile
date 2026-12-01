
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuJuego : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelHUD;
    public GameObject panelPerdiste;
    public GameObject panelGanaste;
    public GameObject panelInstrucciones;

    private static bool reiniciarDirectamente = false;

    void Awake()
    {
        if (reiniciarDirectamente)
        {
            reiniciarDirectamente = false;
            IniciarPartida();
        }
    }

    public void VolverAJugar()
    {
        reiniciarDirectamente = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void IrAlMenu()
    {
        reiniciarDirectamente = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void Jugar()
    {
        IniciarPartida();
    }

    private void IniciarPartida()
    {
        panelMenu.SetActive(false);
        panelPerdiste.SetActive(false);
        panelGanaste.SetActive(false);
        panelInstrucciones.SetActive(false);
        panelHUD.SetActive(true);

        Time.timeScale = 1f;
    }

    public void AbrirInstrucciones()
    {
        panelMenu.SetActive(false);
        panelInstrucciones.SetActive(true);
    }

    public void VolverDesdeInstrucciones()
    {
        panelInstrucciones.SetActive(false);
        panelMenu.SetActive(true);
    }

    public void Salir()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
    