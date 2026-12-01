using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    public Joystick joystick;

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
        float horizontal = joystick.Horizontal;
        float vertical = joystick.Vertical;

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
        multiplicadorPeso = Mathf.Clamp(1f - peso, 0.2f, 1f);
    }
}