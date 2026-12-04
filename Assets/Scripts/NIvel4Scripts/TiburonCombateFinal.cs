
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TiburonCombateFinal : MonoBehaviour
{
    [Header("Transformación Ilimitada con Recarga")]
    public float multiplicadorTamano = 2f;
    public float duracionTransformacion = 5f;
    public float tiempoRecarga = 3f;

    [Header("Recoger y Lanzar Cajas")]
    public Transform puntoSujecionCaja;
    public float radioRecogerCaja = 5f;
    public Transform objetivoJefe;

    [Header("Botones Táctiles")]
    public Button botonTransformar;
    public TMP_Text textoEstadoTransformacion;
    public Button botonCaja;
    public TMP_Text textoBotonCaja;

    [Header("Imagenes del boton caja")]
    public Image imagenBotonCaja;
    public Sprite imagenRecogerCaja;
    public Sprite imagenLanzarCaja;

    public bool EsGigante { get; private set; }
    public bool EnRecarga { get; private set; }

    private Vector3 escalaOriginal;
    private CajaLanzable cajaActual;
    private CharacterController cc;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Start()
    {
        escalaOriginal = transform.localScale;

        if (objetivoJefe == null)
        {
            JefePirataIA jefe = FindAnyObjectByType<JefePirataIA>();
            if (jefe != null)
                objetivoJefe = jefe.transform;
        }

        ActualizarUI();
    }

    void Update()
    {
        // Mantiene al tiburon pegado al suelo
        if (cc != null && cc.enabled && !cc.isGrounded)
        {
            cc.Move(Vector3.down * 9.8f * Time.deltaTime);
        }

        // Controles para probar en PC
        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
                ActivarTransformacion();

            if (Keyboard.current.fKey.wasPressedThisFrame)
                BotonAccionCaja();
        }

        ActualizarUI();
    }

    public void ActivarTransformacion()
    {
        if (EsGigante || EnRecarga)
            return;

        StartCoroutine(RutinaTransformacion());
    }

    IEnumerator RutinaTransformacion()
    {
        EsGigante = true;
        transform.localScale = escalaOriginal * multiplicadorTamano;

        ActualizarUI();

        yield return new WaitForSeconds(duracionTransformacion);

        if (cajaActual != null)
        {
            cajaActual.SoltarYReaparecer();
            cajaActual = null;
        }

        transform.localScale = escalaOriginal;
        EsGigante = false;
        EnRecarga = true;

        ActualizarUI();

        yield return new WaitForSeconds(tiempoRecarga);

        EnRecarga = false;

        ActualizarUI();
    }

    public void BotonAccionCaja()
    {
        if (!EsGigante)
            return;

        if (cajaActual == null)
            IntentarRecogerCajaCercana();
        else
            LanzarCajaAlJefe();

        ActualizarUI();
    }

    private void IntentarRecogerCajaCercana()
    {
        Collider[] cercanos = Physics.OverlapSphere(
            transform.position, radioRecogerCaja
        );

        CajaLanzable mejorCaja = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Collider col in cercanos)
        {
            CajaLanzable caja =
                col.GetComponentInParent<CajaLanzable>();

            if (caja != null && caja.EstaDisponible)
            {
                float d = Vector3.Distance(
                    transform.position,
                    caja.transform.position
                );

                if (d < menorDistancia)
                {
                    menorDistancia = d;
                    mejorCaja = caja;
                }
            }
        }

        if (mejorCaja != null)
        {
            cajaActual = mejorCaja;

            Transform soporte = puntoSujecionCaja != null
                ? puntoSujecionCaja
                : transform;

            cajaActual.Recoger(soporte);
        }
    }

    private void LanzarCajaAlJefe()
    {
        if (cajaActual == null || objetivoJefe == null)
            return;

        Vector3 dir = objetivoJefe.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir);

        cajaActual.LanzarHacia(objetivoJefe);
        cajaActual = null;
    }

    private void ActualizarUI()
    {
        if (botonTransformar != null)
            botonTransformar.interactable = !EsGigante && !EnRecarga;

        if (textoEstadoTransformacion != null)
        {
            if (EsGigante)
                textoEstadoTransformacion.text = "GIGANTE";
            else if (EnRecarga)
                textoEstadoTransformacion.text = "RECARGANDO...";
            else
                textoEstadoTransformacion.text = "TRANSFORMAR";
        }

        if (botonCaja != null)
            botonCaja.interactable = EsGigante;

        if (textoBotonCaja != null)
        {
            if (!EsGigante)
                textoBotonCaja.text = "SOLO GIGANTE";
            else if (cajaActual == null)
                textoBotonCaja.text = "RECOGER CAJA";
            else
                textoBotonCaja.text = "LANZAR CAJA";
        }

        // Cambio automatico de imagen
        if (imagenBotonCaja != null)
        {
            Sprite imagenActual = cajaActual == null
                ? imagenRecogerCaja
                : imagenLanzarCaja;

            if (imagenActual != null)
                imagenBotonCaja.sprite = imagenActual;
        }
    }
}
