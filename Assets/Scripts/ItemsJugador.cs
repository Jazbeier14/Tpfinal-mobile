
using UnityEngine;
using UnityEngine.AI;
using TMPro;
using System.Collections;

public class ItemsJugador : MonoBehaviour
{
    [Header("Referencias")]
    public VidaTiburon vida;
    public MovimientoJugador movimiento;
    public TransformacionTiburon transformacion;
    public NavMeshAgent pirata;

    [Header("Cantidades disponibles")]
    public int cantidadCorazones = 1;
    public int cantidadTransformaciones = 1;
    public int cantidadBotas = 1;
    public int cantidadRalentizar = 1;

    [Header("Textos del HUD")]
    public TMP_Text textoCorazones;
    public TMP_Text textoTransformaciones;
    public TMP_Text textoBotas;
    public TMP_Text textoRalentizar;

    [Header("Configuracion de botas")]
    public float multiplicadorVelocidad = 1.5f;
    public float duracionBotas = 5f;

    [Header("Configuracion de ralentizacion")]
    public float multiplicadorRalentizar = 0.5f;
    public float duracionRalentizar = 8f;

    private bool botasActivas;
    private bool ralentizacionActiva;

    void Start()
    {
        ActualizarCantidades();
    }

    public void UsarCorazon()
    {
        if (vida == null ||
            cantidadCorazones <= 0 ||
            vida.vidas >= 3 ||
            vida.vidas <= 0)
            return;

        vida.vidas++;
        cantidadCorazones--;

        for (int i = 0; i < vida.corazones.Length; i++)
        {
            if (vida.corazones[i] != null)
                vida.corazones[i].enabled = i < vida.vidas;
        }

        ActualizarCantidades();
    }

    public void UsarTransformacion()
    {
        if (transformacion == null ||
            cantidadTransformaciones <= 0 ||
            transformacion.EsGigante)
            return;

        transformacion.usosRestantes =
            cantidadTransformaciones;

        transformacion.ActivarTransformacion();

        cantidadTransformaciones =
            transformacion.usosRestantes;

        ActualizarCantidades();
    }

    public void UsarBotas()
    {
        if (movimiento == null ||
            cantidadBotas <= 0 ||
            botasActivas)
            return;

        cantidadBotas--;
        ActualizarCantidades();

        StartCoroutine(ActivarBotas());
    }

    IEnumerator ActivarBotas()
    {
        botasActivas = true;

        float velocidadOriginal = movimiento.velocidad;

        movimiento.velocidad =
            velocidadOriginal * multiplicadorVelocidad;

        yield return new WaitForSeconds(duracionBotas);

        movimiento.velocidad = velocidadOriginal;

        botasActivas = false;
    }

    public void UsarRalentizar()
    {
        if (pirata == null ||
            cantidadRalentizar <= 0 ||
            ralentizacionActiva)
            return;

        cantidadRalentizar--;
        ActualizarCantidades();

        StartCoroutine(RalentizarPirata());
    }

    IEnumerator RalentizarPirata()
    {
        ralentizacionActiva = true;

        float velocidadOriginal = pirata.speed;

        pirata.speed =
            velocidadOriginal * multiplicadorRalentizar;

        yield return new WaitForSeconds(duracionRalentizar);

        pirata.speed = velocidadOriginal;

        ralentizacionActiva = false;
    }

    public void ActualizarCantidades()
    {
        if (textoCorazones != null)
            textoCorazones.text = "x" + cantidadCorazones;

        if (textoTransformaciones != null)
            textoTransformaciones.text =
                "x" + cantidadTransformaciones;

        if (textoBotas != null)
            textoBotas.text = "x" + cantidadBotas;

        if (textoRalentizar != null)
            textoRalentizar.text =
                "x" + cantidadRalentizar;
    }
}
