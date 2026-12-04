
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(NavMeshAgent))]
public class JefePirataIA : MonoBehaviour
{
    public enum EstadoJefe
    {
        Persiguiendo,
        PreparandoAtaqueFuerte,
        Cansado,
        Derrotado
    }

    [Header("Vida del Jefe")]
    public int vidaMaxima = 100;
    public int vidaActual;

    [Header("UI del Jefe (HUDJefeFinal)")]
    public Slider barraVidaJefe;
    public TMP_Text textoEstadoJefe;

    [Header("Imagenes de Estados")]
    public Image imagenEstadoJefe;
    public Sprite imagenPirataGigante;
    public Sprite imagenAtaqueFuerte;
    public Sprite imagenCansado;
    public Sprite imagenDerrotado;

    [Header("Ataque Normal con Espada")]
    public float distanciaAtaqueNormal = 4.2f;
    public float tiempoEntreAtaquesNormales = 2f;

    [Header("Ataque Fuerte y Estado de Cansancio")]
    public float intervaloAtaqueFuerte = 8f;
    public float tiempoPreparacionFuerte = 1.2f;
    public float radioAtaqueFuerte = 6f;
    public int danioAtaqueFuerte = 2;
    public float duracionCansancio = 4.5f;

    [Header("Feedback Visual")]
    public Renderer modeloRenderer;
    public Color colorNormal = Color.white;
    public Color colorPreparando = Color.red;
    public Color colorCansado = Color.cyan;

    public EstadoJefe EstadoActual { get; private set; } 
        = EstadoJefe.Persiguiendo;

    private NavMeshAgent agente;
    private Animator animator;
    private Transform jugador;
    private VidaTiburon vidaJugador;

    private float proximoAtaqueNormal;
    private float temporizadorAtaqueFuerte;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        vidaActual = vidaMaxima;
        proximoAtaqueNormal = Time.time + 1f;
        temporizadorAtaqueFuerte = intervaloAtaqueFuerte;

        GameObject objJugador = 
            GameObject.FindGameObjectWithTag("Player");

        if (objJugador != null)
        {
            jugador = objJugador.transform;
            vidaJugador = objJugador.GetComponent<VidaTiburon>();
        }

        ActualizarUI();
    }

    void Update()
    {
        if (EstadoActual == EstadoJefe.Derrotado 
            || jugador == null || !agente.isOnNavMesh)
            return;

        if (EstadoActual != EstadoJefe.Persiguiendo)
            return;

        agente.isStopped = false;
        agente.SetDestination(jugador.position);

        float distancia = Vector3.Distance(
            transform.position, jugador.position);

        temporizadorAtaqueFuerte -= Time.deltaTime;

        if (temporizadorAtaqueFuerte <= 0f 
            && distancia <= radioAtaqueFuerte)
        {
            StartCoroutine(RutinaAtaqueFuerte());
            return;
        }

        if (distancia <= distanciaAtaqueNormal 
            && Time.time >= proximoAtaqueNormal)
        {
            MirarAlJugador();

            if (animator != null)
                animator.SetTrigger("Ataque");

            if (vidaJugador != null)
                vidaJugador.RecibirDanio(1);

            proximoAtaqueNormal = 
                Time.time + tiempoEntreAtaquesNormales;
        }
    }

    IEnumerator RutinaAtaqueFuerte()
    {
        EstadoActual = EstadoJefe.PreparandoAtaqueFuerte;
        agente.isStopped = true;

        MirarAlJugador();
        CambiarColor(colorPreparando);
        ActualizarUI();

        yield return new WaitForSeconds(tiempoPreparacionFuerte);

        if (animator != null)
            animator.SetTrigger("Ataque");

        float distancia = Vector3.Distance(
            transform.position, jugador.position);

        if (distancia <= radioAtaqueFuerte && vidaJugador != null)
        {
            vidaJugador.RecibirDanio(danioAtaqueFuerte);
        }

        EstadoActual = EstadoJefe.Cansado;

        CambiarColor(colorCansado);
        ActualizarUI();

        yield return new WaitForSeconds(duracionCansancio);

        if (EstadoActual != EstadoJefe.Derrotado)
        {
            EstadoActual = EstadoJefe.Persiguiendo;
            temporizadorAtaqueFuerte = intervaloAtaqueFuerte;

            CambiarColor(colorNormal);
            ActualizarUI();
        }
    }

    public void RecibirDanio(int cantidad)
    {
        if (EstadoActual == EstadoJefe.Derrotado)
            return;

        if (EstadoActual != EstadoJefe.Cansado)
            return;

        vidaActual = Mathf.Max(0, vidaActual - cantidad);
        ActualizarUI();

        if (vidaActual == 0)
        {
            EstadoActual = EstadoJefe.Derrotado;
            agente.isStopped = true;

            CambiarColor(colorNormal);
            ActualizarUI();

            if (Nivel4Manager.Instance != null)
                Nivel4Manager.Instance.VictoriaCombateFinal();
        }
    }

    private void MirarAlJugador()
    {
        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0f;

        if (direccion.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direccion);
    }

    private void CambiarColor(Color nuevoColor)
    {
        if (modeloRenderer != null)
            modeloRenderer.material.color = nuevoColor;
    }

    private void ActualizarUI()
    {
        if (barraVidaJefe != null)
        {
            barraVidaJefe.maxValue = vidaMaxima;
            barraVidaJefe.value = vidaActual;
        }

        Sprite imagenActual = null;
        string textoActual = "";

        switch (EstadoActual)
        {
            case EstadoJefe.Persiguiendo:
                imagenActual = imagenPirataGigante;
                textoActual = "PIRATA GIGANTE";
                break;

            case EstadoJefe.PreparandoAtaqueFuerte:
                imagenActual = imagenAtaqueFuerte;
                textoActual = "ATAQUE FUERTE";
                break;

            case EstadoJefe.Cansado:
                imagenActual = imagenCansado;
                textoActual = "CANSADO, ARROJALE BOMBAS";
                break;

            case EstadoJefe.Derrotado:
                imagenActual = imagenDerrotado;
                textoActual = "DERROTADO";
                break;
        }

        if (imagenEstadoJefe != null && imagenActual != null)
            imagenEstadoJefe.sprite = imagenActual;

        if (textoEstadoJefe != null)
            textoEstadoJefe.text = textoActual;
    }
}
