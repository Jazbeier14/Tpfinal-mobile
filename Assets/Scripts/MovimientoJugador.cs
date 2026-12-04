using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    public Joystick joystick;

    private float pesoTotal = 0f;
    private float multiplicadorPeso = 1f;

    private CharacterController controller;
    private Animator animator;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;
    }

    void Update()
    {
        float horizontal = joystick != null ? joystick.Horizontal : 0f;
        float vertical = joystick != null ? joystick.Vertical : 0f;

        // Soporte para pruebas en PC con WASD o flechas
        if (Keyboard.current != null)
        {
            float tecladoH = 0f;
            float tecladoV = 0f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) tecladoH -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) tecladoH += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) tecladoV -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) tecladoV += 1f;

            if (Mathf.Abs(tecladoH) > 0.01f) horizontal = tecladoH;
            if (Mathf.Abs(tecladoV) > 0.01f) vertical = tecladoV;
        }

        Vector3 direccion = new Vector3(
            -horizontal, 0f, -vertical
        ).normalized;

        bool caminando = direccion.sqrMagnitude > 0.01f;

        if (caminando)
        {
            controller.Move(
                direccion * velocidad * multiplicadorPeso * Time.deltaTime
            );

            transform.rotation = Quaternion.LookRotation(direccion);
        }

        if (animator != null)
            animator.speed = caminando ? multiplicadorPeso : 0f;
    }

    public void AplicarPeso(float peso)
    {
        pesoTotal += peso;
        ActualizarPeso();
    }

    public void QuitarPeso(float peso)
    {
        pesoTotal = Mathf.Max(0f, pesoTotal - peso);
        ActualizarPeso();
    }

    private void ActualizarPeso()
    {
        multiplicadorPeso = Mathf.Clamp(1f - pesoTotal, 0.2f, 1f);
    }
}