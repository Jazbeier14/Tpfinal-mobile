
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PerseguirJugador : MonoBehaviour
{
    public float distanciaDeteccion = 8f;
    public float radioPatrulla = 5f;

    [Header("Miedo al tiburon gigante")]
    public float distanciaMiedo = 5f;
    public Transform escondite;
    public float velocidadHuida = 8f;

    private NavMeshAgent agente;
    private Transform jugador;
    private TransformacionTiburon transformacion;
    private Vector3 origenPatrulla;

    private bool persiguiendo;
    private bool huyendo;
    private float velocidadOriginal;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        origenPatrulla = transform.position;
        velocidadOriginal = agente.speed;

        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;

            transformacion =
                objetoJugador.GetComponentInChildren<
                    TransformacionTiburon>();
        }

        if (agente.isOnNavMesh)
            Patrullar();
    }

    void Update()
    {
        if (jugador == null || !agente.isOnNavMesh)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        bool tiburonGigante =
            transformacion != null &&
            transformacion.EsGigante;

        // Si el tiburon gigante esta cerca, huye
        if (tiburonGigante &&
            distancia <= distanciaMiedo &&
            escondite != null)
        {
            huyendo = true;
            persiguiendo = false;
            agente.speed = velocidadHuida;
            agente.SetDestination(escondite.position);
            return;
        }

        // Sigue huyendo hasta llegar al escondite
        if (huyendo)
        {
            if (agente.pathPending ||
                agente.remainingDistance >
                agente.stoppingDistance + 0.3f)
            {
                return;
            }

            // Si sigue gigante, espera escondido
            if (tiburonGigante)
            {
                agente.ResetPath();
                return;
            }

            huyendo = false;
            agente.speed = velocidadOriginal;
            Patrullar();
            return;
        }

        // Persecucion normal
        if (distancia <= distanciaDeteccion)
        {
            persiguiendo = true;
            agente.SetDestination(jugador.position);
        }
        else
        {
            if (persiguiendo)
            {
                persiguiendo = false;
                Patrullar();
            }
            else if (!agente.pathPending &&
                     agente.remainingDistance <=
                     agente.stoppingDistance)
            {
                Patrullar();
            }
        }
    }

    void Patrullar()
    {
        if (!agente.isOnNavMesh)
            return;

        for (int i = 0; i < 10; i++)
        {
            Vector3 punto = origenPatrulla +
                Random.insideUnitSphere * radioPatrulla;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                punto,
                out hit,
                2f,
                NavMesh.AllAreas))
            {
                NavMeshPath ruta = new NavMeshPath();

                if (agente.CalculatePath(
                    hit.position, ruta) &&
                    ruta.status ==
                    NavMeshPathStatus.PathComplete)
                {
                    agente.SetDestination(hit.position);
                    return;
                }
            }
        }
    }
}
