
using UnityEngine;
using System.Collections.Generic;

public class LlaveAleatoria : MonoBehaviour
{
    public Transform[] puntosAparicion;

    private static HashSet<Vector3> puntosOcupados =
        new HashSet<Vector3>();

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        puntosOcupados.Clear();
    }

    void Awake()
    {
        puntosOcupados.Clear();
    }

    void Start()
    {
        List<Transform> disponibles = new List<Transform>();

        foreach (Transform punto in puntosAparicion)
        {
            if (punto != null &&
                !puntosOcupados.Contains(punto.position))
            {
                disponibles.Add(punto);
            }
        }

        if (disponibles.Count == 0)
        {
            Debug.LogWarning("No hay puntos disponibles");
            return;
        }

        int numero = Random.Range(0, disponibles.Count);

        transform.position = disponibles[numero].position;

        puntosOcupados.Add(transform.position);
    }
}