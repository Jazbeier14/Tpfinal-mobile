using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarNivel : MonoBehaviour
{
    public string siguienteNivel = "Nivel2";

    public void Continuar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(siguienteNivel);
    }
}