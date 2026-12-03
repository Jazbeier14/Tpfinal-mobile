using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimientoTiburonFinal : MonoBehaviour
{
    public float velocidad = 5f;

    [Header("Nuevo Input System (Joystick Táctil + Teclado)")]
    public InputAction accionMover;

    private CharacterController controller;
    private Animator animator;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        // Configura automáticamente el joystick táctil (Left Stick) y teclado si no se asignaron en el Inspector
        if (accionMover == null || accionMover.bindings.Count == 0)
        {
            accionMover = new InputAction("Mover", InputActionType.Value);
            accionMover.AddBinding("<Gamepad>/leftStick");
            accionMover.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            accionMover.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
        }
    }

    void OnEnable()
    {
        accionMover?.Enable();
    }

    void OnDisable()
    {
        accionMover?.Disable();
    }

    void Update()
    {
        Vector2 input = accionMover.ReadValue<Vector2>();

        // Mantiene la misma orientación de cámara del script original
        Vector3 direccion = new Vector3(-input.x, 0f, -input.y).normalized;

        bool caminando = direccion.sqrMagnitude > 0.01f;

        if (caminando)
        {
            controller.Move(direccion * velocidad * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        if (animator != null)
        {
            animator.speed = caminando ? 1f : 0f;
        }
    }
}