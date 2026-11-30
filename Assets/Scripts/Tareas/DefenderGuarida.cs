
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DefenderGuarida : MonoBehaviour
{
    public Transform guarida;
    public float radioGuarida = 5f;
    public float velocidadDefensa = 12f;

    private Transform jugador;
    private NavMeshAgent agente;
    private PerseguirJugador persecucion;
    private TransformacionTiburon transformacion;
    private float velocidadOriginal;
    private bool defendiendo;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        persecucion = GetComponent<PerseguirJugador>();
        velocidadOriginal = agente.speed;

        GameObject objeto = GameObject.FindGameObjectWithTag("Player");

        if (objeto != null)
        {
            jugador = objeto.transform;
            transformacion =
                objeto.GetComponentInChildren<TransformacionTiburon>();
        }
    }

    void Update()
    {
        if (jugador == null || guarida == null ||
            !agente.isOnNavMesh)
            return;

        float distanciaPirataGuarida =
            Vector3.Distance(transform.position, guarida.position);

        float distanciaJugadorGuarida =
            Vector3.Distance(jugador.position, guarida.position);

        bool gigante = transformacion != null &&
                       transformacion.EsGigante;

        // Ataca solo si estaba en la guarida
        // y el tiburon se acerca sin estar gigante.
        if (!defendiendo &&
            distanciaPirataGuarida <= radioGuarida &&
            distanciaJugadorGuarida <= radioGuarida &&
            !gigante)
        {
            defendiendo = true;

            if (persecucion != null)
                persecucion.enabled = false;

            agente.speed = velocidadDefensa;
        }

        if (!defendiendo)
            return;

        agente.SetDestination(jugador.position);

        // AtaquePirata se encarga de quitar la vida.
        if (Vector3.Distance(transform.position, jugador.position) <= 2f)
        {
            TerminarDefensa();
        }
    }

    void TerminarDefensa()
    {
        defendiendo = false;
        agente.speed = velocidadOriginal;

        if (persecucion != null)
            persecucion.enabled = true;
    }
}
