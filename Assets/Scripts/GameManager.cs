using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Variables Acordadas (Economía y Mejoras)")]
    public int monedas = 0;
    public int vidasActuales = 3;
    public int tiempoExtra = 0;
    public int usosSinPeso = 0;
    public int transformacionesExtra = 0;

    [Header("Control de Progresión")]
    public string siguienteNivel = "Nivel2";
    public int vidasMaximas = 5;

    void Awake()
    {
        // Singleton: evitar duplicados al cambiar de escena
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Función acordada para que tu compañera sume monedas al abrir el cofre
    public void AgregarMonedas(int cantidad)
    {
        monedas += cantidad;
        Debug.Log($"Monedas actuales: {monedas}");
    }

    public bool IntentarGastarMonedas(int costo)
    {
        if (monedas < costo)
            return false;

        monedas -= costo;
        return true;
    }

    // Útil si el jugador reinicia toda la partida desde el menú principal
    public void ReiniciarDatosPartida()
    {
        monedas = 0;
        vidasActuales = 3;
        tiempoExtra = 0;
        usosSinPeso = 0;
        transformacionesExtra = 0;
        siguienteNivel = "Nivel2";
    }
}