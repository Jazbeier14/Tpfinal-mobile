
using UnityEngine;

public class AtaquePirata : MonoBehaviour
{
    public float distanciaAtaque = 3.5f;
    public float tiempoEntreAtaques = 2f;

    private Transform jugador;
    private VidaTiburon vidaJugador;
    private TransformacionTiburon transformacion;
    private float proximoAtaque;
    private Animator animator;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();

        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador == null)
            return;

        jugador = objetoJugador.transform;
        vidaJugador = objetoJugador.GetComponent<VidaTiburon>();

        transformacion =
            objetoJugador.GetComponentInChildren<TransformacionTiburon>();
    }

    void Update()
    {
        if (jugador == null || vidaJugador == null)
            return;

        // No ataca cuando el tiburon es gigante
        if (transformacion != null && transformacion.EsGigante)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        if (distancia <= distanciaAtaque &&
            Time.time >= proximoAtaque)
        {
            // Reproducir animacion del espadazo
            if (animator != null)
                animator.SetTrigger("Ataque");

            vidaJugador.RecibirDanio(1);

            proximoAtaque = Time.time + tiempoEntreAtaques;

            Debug.Log("¡El pirata ataco al tiburon!");
        }
    }
}
