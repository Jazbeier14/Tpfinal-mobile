
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LlaveAleatoria : MonoBehaviour
{
    public Transform[] puntosAparicion;
    public float distanciaMinima = 2f;

    private static List<Vector3> puntosOcupados =
        new List<Vector3>();

    private static Scene escenaActual;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        puntosOcupados.Clear();
        escenaActual = default;
    }

    void Start()
    {
        Scene escena = gameObject.scene;

        if (escenaActual != escena)
        {
            puntosOcupados.Clear();
            escenaActual = escena;
        }

        List<Transform> disponibles =
            new List<Transform>();

        foreach (Transform punto in puntosAparicion)
        {
            if (punto == null)
                continue;

            bool ocupado = false;

            foreach (Vector3 posicion in puntosOcupados)
            {
                if (Vector3.Distance(
                    punto.position, posicion) < distanciaMinima)
                {
                    ocupado = true;
                    break;
                }
            }

            if (!ocupado)
                disponibles.Add(punto);
        }

        if (disponibles.Count == 0)
        {
            Debug.LogError(
                "No hay puntos libres para " + gameObject.name
            );

            return;
        }

        int numero = Random.Range(0, disponibles.Count);

        transform.position = disponibles[numero].position;

        puntosOcupados.Add(transform.position);

        Debug.Log(gameObject.name +
            " aparece en " + disponibles[numero].name);
    }
}
