
using UnityEngine;
using TMPro;

public class ControlarCamera : MonoBehaviour
{
    [Header("Configurações da câmera")]
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private Vector3 OffSet = new Vector3(1.2f, 0.68f, 0f);
    [SerializeField] private float DownAngle = 15f;

    [Header("Configurações da tacada")]
    [SerializeField] private float power = 2f;
    [SerializeField] private GameObject cueStick;
    [SerializeField] private float maxDrawDistance = -5f;

    [Header("Interface")]
    [SerializeField] private TextMeshProUGUI powerText;

    private Transform cueBall;
    private Rigidbody cueRigidbody;
    private SphereCollider cueCollider;

    private GameManager gameManager;

    private float pullDistance = 0f;
    private bool TakingShot = true;
    private bool isPullingShot = false;
    private bool hasPositionedCamera = false;

    private float HorizontalInput;

    void Start()
    {
        GameObject managerObject =
            GameObject.FindGameObjectWithTag("GameManager");

        if (managerObject != null)
        {
            gameManager = managerObject.GetComponent<GameManager>();
        }

        FindCueBall();

        if (powerText != null)
        {
            powerText.text = "Força: 0%";
        }
    }

    void Update()
    {
        Camera attachedCamera = GetComponent<Camera>();

        if (attachedCamera == null || !attachedCamera.enabled)
            return;

        if (cueBall == null)
            FindCueBall();

        if (cueBall == null)
            return;

        if (!hasPositionedCamera)
            ResetCamera();

        if (TakingShot && !isPullingShot)
        {
            HorizontalInput =
                Input.GetAxis("Mouse X") *
                rotationSpeed *
                Time.deltaTime;

            transform.RotateAround(
                cueBall.position,
                Vector3.up,
                HorizontalInput
            );

            LookAtCueBall();
        }

        UpdateCueStick();
        Shoot();
    }

    void FindCueBall()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Bola");

        foreach (GameObject ball in balls)
        {
            Ball ballComponent = ball.GetComponent<Ball>();

            if (ballComponent != null && ballComponent.IsCueBall())
            {
                cueBall = ball.transform;
                cueRigidbody = ball.GetComponent<Rigidbody>();
                cueCollider = ball.GetComponent<SphereCollider>();
                break;
            }
        }
    }

    float GetBallRadius()
    {
        if (cueCollider != null)
        {
            Vector3 extents = cueCollider.bounds.extents;

            return Mathf.Max(
                extents.x,
                extents.y,
                extents.z
            );
        }

        return 1f;
    }

    public void ResetCamera()
    {
        if (cueBall == null)
            return;

        float radius = GetBallRadius();

        Vector3 horizontalDirection = transform.forward;
        horizontalDirection.y = 0f;

        if (horizontalDirection.sqrMagnitude < 0.001f)
            horizontalDirection = Vector3.forward;

        horizontalDirection.Normalize();

        float cameraDistance =
            radius * Mathf.Max(6f, Mathf.Abs(OffSet.x) * 8f);

        float angle = Mathf.Clamp(DownAngle, 5f, 45f);

        float cameraHeight =
            cameraDistance * Mathf.Tan(angle * Mathf.Deg2Rad)
            + radius * Mathf.Abs(OffSet.y) * 0.25f;

        transform.position =
            cueBall.position
            - horizontalDirection * cameraDistance
            + Vector3.up * cameraHeight;

        LookAtCueBall();

        TakingShot = true;
        isPullingShot = false;
        pullDistance = 0f;

        hasPositionedCamera = true;

        if (cueStick != null)
            cueStick.SetActive(true);

        if (powerText != null)
            powerText.text = "Força: 0%";
    }

    void LookAtCueBall()
    {
        if (cueBall == null)
            return;

        float radius = GetBallRadius();

        Vector3 targetPosition =
            cueBall.position + Vector3.up * (radius * 0.2f);

        transform.LookAt(targetPosition);
    }

    Vector3 GetShotDirection()
    {
        Vector3 direction = transform.forward;
        direction.y = 0f;

        return direction.normalized;
    }

    void UpdateCueStick()
    {
        if (cueStick == null || cueBall == null)
            return;

        if (!cueStick.activeSelf)
            cueStick.SetActive(true);

        float radius = GetBallRadius();

        Vector3 direction = GetShotDirection();

        float maximumDistance = Mathf.Max(
            0.1f,
            Mathf.Abs(maxDrawDistance)
        );

        float pullPercentage = Mathf.Clamp01(
            pullDistance / maximumDistance
        );

        // Distância entre a bola branca e a ponta do taco.
        float stickDistance =
            radius * (2.8f + pullPercentage * 1.2f);

        // Posiciona o objeto atrás da bola.
        cueStick.transform.position =
            cueBall.position
            - direction * stickDistance
            + Vector3.up * (radius * 0.2f);

        // Corrige a orientação: o modelo utiliza o eixo X
        // como eixo longitudinal, em vez do eixo Z.
        cueStick.transform.rotation =
            Quaternion.LookRotation(direction, Vector3.up);
    }

    void Shoot()
    {
        if (cueBall == null || cueRigidbody == null)
            return;

        if (Input.GetButtonDown("Fire1") && !isPullingShot)
        {
            isPullingShot = true;
            TakingShot = false;
            pullDistance = 0f;

            if (powerText != null)
                powerText.text = "Força: 0%";

            return;
        }

        if (!isPullingShot)
            return;

        float mouseVerticalInput = Input.GetAxis("Mouse Y");

        if (mouseVerticalInput < 0f)
        {
            float maximumDistance = Mathf.Max(
                0.1f,
                Mathf.Abs(maxDrawDistance)
            );

            pullDistance += Mathf.Abs(mouseVerticalInput);

            pullDistance = Mathf.Clamp(
                pullDistance,
                0f,
                maximumDistance
            );
        }

        float powerPercentage =
            Mathf.Clamp01(
                pullDistance / Mathf.Max(
                    0.1f,
                    Mathf.Abs(maxDrawDistance)
                )
            ) * 100f;

        if (powerText != null)
        {
            powerText.text =
                "Força: " + Mathf.RoundToInt(powerPercentage) + "%";
        }

        if (Input.GetButtonDown("Fire1"))
            ExecuteShot();
    }

    void ExecuteShot()
    {
        float radius = GetBallRadius();

        Vector3 hitDirection = GetShotDirection();

        // Força aumentada em relação à versão anterior.
        float shotForce =
            power * pullDistance * radius * 0.12f;

        cueRigidbody.AddForce(
            hitDirection * shotForce,
            ForceMode.Impulse
        );

        if (cueStick != null)
            cueStick.SetActive(false);

        isPullingShot = false;
        TakingShot = false;
        pullDistance = 0f;

        if (gameManager != null)
            gameManager.SwitchCameras();
    }
}
