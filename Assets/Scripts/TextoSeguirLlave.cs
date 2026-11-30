
using UnityEngine;

public class TextoSeguirLlave : MonoBehaviour
{
    public Transform llave;
    public Vector3 desplazamiento = new Vector3(0, 1.5f, 0);

    private Camera camara;
    private RectTransform rectTexto;
    private Canvas canvas;

    void Start()
    {
        camara = Camera.main;
        rectTexto = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    void LateUpdate()
    {
        if (llave == null || camara == null || canvas == null)
            return;

        Vector3 posicionPantalla =
            camara.WorldToScreenPoint(llave.position + desplazamiento);

        if (posicionPantalla.z <= 0)
        {
            rectTexto.anchoredPosition = new Vector2(-10000, -10000);
            return;
        }

        RectTransform rectCanvas = canvas.GetComponent<RectTransform>();

        Camera camaraUI = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectCanvas,
            posicionPantalla,
            camaraUI,
            out Vector2 posicionLocal))
        {
            rectTexto.anchoredPosition = posicionLocal;
        }
    }
}

