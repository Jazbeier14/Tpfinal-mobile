
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuJuego : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelHUD;
    public GameObject panelPerdiste;
    public GameObject panelGanaste;
    public GameObject panelInstrucciones;

    [Header("Inicio del nivel")]
    public InicioNivel inicioNivel;

    private static bool reiniciarDirectamente = false;

    public static void PrepararInicioDirecto()
    {
        reiniciarDirectamente = true;
        PortadaJuego.saltarPortada = true;
        PortadaJuego.volverAlMenu = false;
    }

    void Awake()
    {
        if (reiniciarDirectamente)
        {
            reiniciarDirectamente = false;

            if (inicioNivel != null)
                inicioNivel.inicioAutomatico = false;

            IniciarPartida();
        }
    }

    public void VolverAJugar()
    {
        Time.timeScale = 1f;

        PrepararInicioDirecto();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void IrAlMenu()
    {
        reiniciarDirectamente = false;

        PortadaJuego.saltarPortada = false;
        PortadaJuego.volverAlMenu = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }

    public void Jugar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    private void IniciarPartida()
    {
        panelMenu.SetActive(false);
        panelPerdiste.SetActive(false);
        panelGanaste.SetActive(false);
        panelInstrucciones.SetActive(false);

        panelHUD.SetActive(true);

        Time.timeScale = 1f;

        if (inicioNivel != null)
        {
            inicioNivel.MostrarInicioNivel();
        }
        else
        {
            Debug.LogError("Falta asignar InicioNivel en MenuManager");
        }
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
