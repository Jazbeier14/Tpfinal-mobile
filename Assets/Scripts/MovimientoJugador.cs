
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;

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
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direccion = new Vector3(
            -horizontal, 0f, -vertical
        ).normalized;

        bool caminando = direccion.sqrMagnitude > 0.01f;

        if (caminando)
        {
            // Movimiento inmediato
            controller.Move(
                direccion * velocidad * Time.deltaTime
            );

            // Giro inmediato, sin hacer una U
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        if (animator != null)
        {
            animator.speed = caminando ? 1f : 0f;
        }
    }
}
