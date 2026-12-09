
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    // Referência ao Rigidbody responsável pela física da bola.
    private Rigidbody rb;

    [Header("Identificação da bola")]
    [SerializeField] private string ballName;

    [Header("Configurações de movimento")]
    [SerializeField] private float movementThreshold = 0.02f;

    // Permite consultar o Rigidbody por outros scripts.
    public Rigidbody Rigidbody => rb;

    // Informa se a bola ainda está em movimento.
    public bool IsMoving
    {
        get
        {
            if (rb == null)
                return false;

            bool movimentoLinear =
                rb.linearVelocity.sqrMagnitude >
                movementThreshold * movementThreshold;

            bool movimentoAngular =
                rb.angularVelocity.sqrMagnitude >
                movementThreshold * movementThreshold;

            return movimentoLinear || movimentoAngular;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Impede que a bola pule durante as colisões.
        // Ela continuará podendo rolar e girar normalmente.
        rb.constraints |= RigidbodyConstraints.FreezePositionY;

        // Melhora a detecção de colisões durante movimentos rápidos.
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        // Suaviza visualmente o movimento.
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    // Para completamente a bola.
    public void StopBall()
    {
        if (rb == null)
            return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.Sleep();
    }

    // Aplica a força recebida na direção da tacada.
    public void ApplyForce(Vector3 direction, float force)
    {
        if (rb == null)
            return;

        // Impede qualquer componente vertical na tacada.
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        rb.WakeUp();

        rb.AddForce(
            direction.normalized * force,
            ForceMode.Impulse
        );
    }
}
