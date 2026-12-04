using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TiendaManager : MonoBehaviour
{
    public enum TipoItem
    {
        Ninguno,
        Corazon,
        Transformacion,
        SinPeso,
        Tiempo
    }

    [Header("Precios (según ilustración)")]
    public int precioCorazon = 100;
    public int precioTransformacion = 100;
    public int precioSinPeso = 120;
    public int precioTiempo = 150;

    [Header("UI General")]
    public TMP_Text textoMonedas;

    [Header("Panel de Descripción al Tocar")]
    public GameObject panelDescripcion;
    public TMP_Text textoTituloItem;
    public TMP_Text textoDescripcionItem;
    public TMP_Text textoCantidadActual;
    public TMP_Text textoFeedback;
    public Button btnComprarSeleccionado;
    public TMP_Text textoBotonComprar;

    private TipoItem itemSeleccionado = TipoItem.Ninguno;

    void Start()
    {
        Time.timeScale = 1f;

        if (panelDescripcion != null)
            panelDescripcion.SetActive(false);

        ActualizarMonedasUI();
    }

    // --- Conectar estos 4 métodos a los 4 botones invisibles ---

    public void SeleccionarCorazon()
    {
        itemSeleccionado = TipoItem.Corazon;
        MostrarDescripcion(
            "CORAZÓN PIRATA",
            "Recupera +1 vida adicional para sobrevivir más golpes.",
            precioCorazon
        );
    }

    public void SeleccionarTransformacion()
    {
        itemSeleccionado = TipoItem.Transformacion;
        MostrarDescripcion(
            "POCIÓN DE GIGANTE",
            "Agrega +1 uso adicional de transformación en tiburón gigante.",
            precioTransformacion
        );
    }

    public void SeleccionarSinPeso()
    {
        itemSeleccionado = TipoItem.SinPeso;
        MostrarDescripcion(
            "BOTAS LIGERAS",
            "Anula el peso de las llaves durante 5 segundos al activarlas.",
            precioSinPeso
        );
    }

    public void SeleccionarTiempo()
    {
        itemSeleccionado = TipoItem.Tiempo;
        MostrarDescripcion(
            "POCIÓN DE RALENTIZACION",
            "Reduce la velocidad del Pirata por 5 segundos.",
            precioTiempo
        );
    }

    // --- Conectar al botón COMPRAR dentro de PanelDescripcion ---

    public void ComprarItemSeleccionado()
    {
        if (GameManager.Instance == null || itemSeleccionado == TipoItem.Ninguno)
            return;

        switch (itemSeleccionado)
        {
            case TipoItem.Corazon:
                if (GameManager.Instance.vidasActuales >= GameManager.Instance.vidasMaximas)
                {
                    MostrarFeedback("¡Ya tienes el máximo de vidas!");
                    return;
                }
                if (GameManager.Instance.IntentarGastarMonedas(precioCorazon))
                {
                    GameManager.Instance.vidasActuales++;
                    MostrarFeedback("¡Compraste +1 Vida!");
                    SeleccionarCorazon(); // Refrescar datos
                }
                else
                {
                    MostrarFeedback("Monedas insuficientes.");
                }
                break;

            case TipoItem.Transformacion:
                if (GameManager.Instance.IntentarGastarMonedas(precioTransformacion))
                {
                    GameManager.Instance.transformacionesExtra++;
                    MostrarFeedback("¡Compraste +1 Transformación!");
                    SeleccionarTransformacion();
                }
                else
                {
                    MostrarFeedback("Monedas insuficientes.");
                }
                break;

            case TipoItem.SinPeso:
                if (GameManager.Instance.IntentarGastarMonedas(precioSinPeso))
                {
                    GameManager.Instance.usosSinPeso++;
                    MostrarFeedback("¡Compraste +1 uso Sin Peso!");
                    SeleccionarSinPeso();
                }
                else
                {
                    MostrarFeedback("Monedas insuficientes.");
                }
                break;

            case TipoItem.Tiempo:
                if (GameManager.Instance.IntentarGastarMonedas(precioTiempo))
                {
                    GameManager.Instance.tiempoExtra += 10;
                    MostrarFeedback("¡Compraste +10 segundos!");
                    SeleccionarTiempo();
                }
                else
                {
                    MostrarFeedback("Monedas insuficientes.");
                }
                break;
        }

        ActualizarMonedasUI();
    }

    // --- Conectar al botón invisible de la flecha arriba a la izquierda ---

    public void ContinuarSiguienteNivel()
    {
        Time.timeScale = 1f;

        string destino = GameManager.Instance != null
            ? GameManager.Instance.siguienteNivel
            : "MenuPrincipal";

        SceneManager.LoadScene(destino);
    }

    private void MostrarDescripcion(string titulo, string descripcion, int precio)
    {
        if (panelDescripcion != null)
            panelDescripcion.SetActive(true);

        if (textoTituloItem != null)
            textoTituloItem.text = titulo;

        if (textoDescripcionItem != null)
            textoDescripcionItem.text = descripcion;

        if (textoBotonComprar != null)
            textoBotonComprar.text = $"COMPRAR ({precio})";

        int monedas = GameManager.Instance != null ? GameManager.Instance.monedas : 0;
        bool alcanzaDinero = monedas >= precio;

        if (GameManager.Instance != null && textoCantidadActual != null)
        {
            switch (itemSeleccionado)
            {
                case TipoItem.Corazon:
                    textoCantidadActual.text = $"Vidas actuales: {GameManager.Instance.vidasActuales}/{GameManager.Instance.vidasMaximas}";
                    if (GameManager.Instance.vidasActuales >= GameManager.Instance.vidasMaximas)
                        alcanzaDinero = false;
                    break;
                case TipoItem.Transformacion:
                    textoCantidadActual.text = $"Usos extra guardados: {GameManager.Instance.transformacionesExtra}";
                    break;
                case TipoItem.SinPeso:
                    textoCantidadActual.text = $"Usos Sin Peso guardados: {GameManager.Instance.usosSinPeso}";
                    break;
                case TipoItem.Tiempo:
                    textoCantidadActual.text = $"Tiempo extra acumulado: +{GameManager.Instance.tiempoExtra}s";
                    break;
            }
        }

        if (btnComprarSeleccionado != null)
            btnComprarSeleccionado.interactable = alcanzaDinero;
    }

    private void ActualizarMonedasUI()
    {
        if (textoMonedas != null && GameManager.Instance != null)
            textoMonedas.text = GameManager.Instance.monedas.ToString();
    }

    private void MostrarFeedback(string mensaje)
    {
        if (textoFeedback != null)
            textoFeedback.text = mensaje;
    }
}