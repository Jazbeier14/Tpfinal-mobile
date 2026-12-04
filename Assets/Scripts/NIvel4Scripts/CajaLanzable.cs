using System.Collections;
using UnityEngine;

public class CajaLanzable : MonoBehaviour
{
    [Header("Configuración de Proyectil y Respawn")]
    public int danioAlJefe = 25;
    public float velocidadLanzamiento = 24f;
    public float tiempoReaparicion = 5f;
    public float distanciaImpacto = 2.5f;

    public bool EstaDisponible { get; private set; } = true;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private bool lanzada = false;
    private Transform objetivo;

    private Collider[] colliders;
    private Renderer[] renderers;

    void Awake()
    {
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        colliders = GetComponentsInChildren<Collider>();
        renderers = System.Array.FindAll(
        GetComponentsInChildren<Renderer>(),
        r => r.enabled
    );
    }

    void Update()
    {
        if (!lanzada)
            return;

        if (objetivo == null)
        {
            SoltarYReaparecer();
            return;
        }

        Vector3 destino = objetivo.position + Vector3.up * 1.5f;
        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidadLanzamiento * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destino) <= distanciaImpacto)
        {
            JefePirataIA jefe = objetivo.GetComponent<JefePirataIA>();
            if (jefe != null)
                jefe.RecibirDanio(danioAlJefe);

            SoltarYReaparecer();
        }
    }

    public void Recoger(Transform soporte)
    {
        EstaDisponible = false;
        lanzada = false;

        SetColisiones(false);
        transform.SetParent(soporte);
        transform.localPosition = new Vector3(0f, 1.5f, 0.8f);
    }

    public void LanzarHacia(Transform nuevoObjetivo)
    {
        transform.SetParent(null);
        objetivo = nuevoObjetivo;
        lanzada = true;
    }

    public void SoltarYReaparecer()
    {
        lanzada = false;
        objetivo = null;
        transform.SetParent(null);
        StartCoroutine(RutinaReaparicion());
    }

    IEnumerator RutinaReaparicion()
    {
        EstaDisponible = false;
        SetVisible(false);
        SetColisiones(false);

        yield return new WaitForSeconds(tiempoReaparicion);

        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;

        SetVisible(true);
        SetColisiones(true);
        EstaDisponible = true;
    }

    private void SetVisible(bool estado)
    {
        foreach (Renderer r in renderers)
            if (r != null) r.enabled = estado;
    }

    private void SetColisiones(bool estado)
    {
        foreach (Collider c in colliders)
            if (c != null) c.enabled = estado;
    }
}