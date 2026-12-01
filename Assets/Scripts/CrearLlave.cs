
using UnityEngine;

public class LlaveAleatoria : MonoBehaviour
{
    public Transform[] puntosAparicion;

    void Start()
    {
        if (puntosAparicion.Length == 0)
            return;

        int numero = Random.Range(0, puntosAparicion.Length);

        transform.position = puntosAparicion[numero].position;
    }
}
