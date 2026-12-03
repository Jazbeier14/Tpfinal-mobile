
using System.Collections;
using UnityEngine;
using TMPro;

public class TransformacionTiburon : MonoBehaviour
{
    public float multiplicadorTamano = 2f;
    public float duracion = 5f;
    public int usosRestantes = 3;

    [Header("Interfaz")]
    public TMP_Text textoTransformacion;

    public bool EsGigante { get; private set; }

    private Vector3 escalaOriginal;
    private float alturaOriginal;

    void Start()
    {
        escalaOriginal = transform.localScale;
        alturaOriginal = transform.localPosition.y;
        ActualizarUI();
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.E))
        {
            ActivarTransformacion();
        }
#endif
    }

    public void ActivarTransformacion()
    {
        if (usosRestantes > 0 && !EsGigante)
        {
            StartCoroutine(Transformarse());
        }
    }

    IEnumerator Transformarse()
    {
        EsGigante = true;
        usosRestantes--;
        ActualizarUI();

        transform.localScale =
            escalaOriginal * multiplicadorTamano;

        yield return new WaitForSeconds(duracion);

        transform.localScale = escalaOriginal;

        Vector3 posicion = transform.localPosition;
        posicion.y = alturaOriginal;
        transform.localPosition = posicion;

        EsGigante = false;
    }

    void ActualizarUI()
    {
        if (textoTransformacion != null)
            textoTransformacion.text = "x" + usosRestantes;
    }
}
