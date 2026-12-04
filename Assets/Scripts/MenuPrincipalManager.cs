
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipalManager : MonoBehaviour
{
    [Header("Botones de Niveles en orden (1, 2, 3, 4)")]
    public Button[] botonesNiveles;

    [Header("Nombres exactos de las escenas")]
    public string nombreEscenaTienda = "Tienda";

    void Start()
    {
        Time.timeScale = 1f;
        ActualizarEstadoNiveles();
    }

    public void ActualizarEstadoNiveles()
    {
        int nivelMaximoHabilitado =
            PlayerPrefs.GetInt("NivelDesbloqueado", 1);

        for (int i = 0; i < botonesNiveles.Length; i++)
        {
            if (botonesNiveles[i] != null)
            {
                bool desbloqueado = (i + 1) <= nivelMaximoHabilitado;
                botonesNiveles[i].interactable = desbloqueado;
            }
        }
    }

    public void CargarNivel(string nombreEscena)
    {
        Time.timeScale = 1f;

        if (nombreEscena == "SampleScene")
        {
            MenuJuego.PrepararInicioDirecto();
        }

        SceneManager.LoadScene(nombreEscena);
    }

    public void AbrirTienda()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaTienda);
    }
}
