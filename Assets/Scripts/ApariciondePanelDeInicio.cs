
using UnityEngine;
using System.Collections;

public class InicioNivel : MonoBehaviour
{
    public GameObject panelInicioNivel;
    public CanvasGroup canvasGroup;

    public float duracion = 3f;
    public float tiempoTransicion = 0.3f;

    [Header("Configuración")]
    public bool inicioAutomatico = false;

    void Start()
    {
        if (inicioAutomatico)
        {
            MostrarInicioNivel();
        }
    }

    public void MostrarInicioNivel()
    {
        StartCoroutine(MostrarCartel());
    }

    IEnumerator MostrarCartel()
    {
        Time.timeScale = 0f;

        canvasGroup.alpha = 0f;
        panelInicioNivel.SetActive(true);

        yield return Transicion(0f, 1f);

        yield return new WaitForSecondsRealtime(duracion);

        yield return Transicion(1f, 0f);

        panelInicioNivel.SetActive(false);

        Time.timeScale = 1f;
    }

    IEnumerator Transicion(float desde, float hasta)
    {
        float tiempo = 0f;

        while (tiempo < tiempoTransicion)
        {
            tiempo += Time.unscaledDeltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                desde, hasta, tiempo / tiempoTransicion
            );

            yield return null;
        }

        canvasGroup.alpha = hasta;
    }
}
