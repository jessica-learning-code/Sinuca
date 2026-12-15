using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlarCamera : MonoBehaviour
{
    [Header("Configurações da câmera")]
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private Vector3 OffSet = new Vector3(1.2f, 0.68f, 0f);
    [SerializeField] private float DownAngle = 15f;

    [Header("Configurações da tacada")]
    [SerializeField] private float maxShotSpeed = 15f;      // NOVO: velocidade da bola com 100% de força
    [SerializeField] private float pullSensitivity = 1f;    // NOVO: velocidade com que a força sobe
    [SerializeField] private GameObject cueStick;
    [SerializeField] private float maxDrawDistance = -5f;

    [Header("Interface")]
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private Slider powerSlider;            // NOVO: arraste a BarraForça aqui

    private Transform cueBall;
    private Rigidbody cueRigidbody;
    private SphereCollider cueCollider;

    private GameManager gameManager;

    private float pullDistance = 0f;
    private bool TakingShot = true;
    private bool isPullingShot = false;
    private bool hasPositionedCamera = false;

    private float HorizontalInput;
    private string lastWarning = "";

    void Start()
    {
        gameManager = GameManager.Instance; // NOVO: não depende mais da Tag

        FindCueBall();
        ShowPower(0f);
    }

    // NOVO: avisa no Console por que o script parou (só quando a mensagem muda)
    void Warn(string msg)
    {
        if (msg == lastWarning) return;
        lastWarning = msg;
        Debug.Log("[ControlarCamera] " + msg, this);
    }

    void Update()
    {
        Camera attachedCamera = GetComponent<Camera>();

        if (gameManager == null) gameManager = GameManager.Instance;

        if (attachedCamera == null || !attachedCamera.enabled)
        {
            Warn("câmera desligada ou sem componente Camera");
            return;
        }

        if (cueBall == null)
            FindCueBall();

        if (cueBall == null)
        {
            Warn("NÃO achei a bola branca (precisa da Tag 'Bola' no prefab e do script Ball)");
            return;
        }

        if (gameManager != null && !gameManager.CanPlay)
        {
            Warn("GameManager.CanPlay = false (tacada em andamento ou jogo terminado)");
            return;
        }

        Warn("rodando normalmente");

        if (!hasPositionedCamera)
            ResetCamera();

        // TESTE TEMPORÁRIO: ESPAÇO dá uma tacada com 100% de força. Apague depois.
        if (Input.GetKeyDown(KeyCode.Space) && cueRigidbody != null)
        {
            pullDistance = Mathf.Abs(maxDrawDistance);
            ExecuteShot();
            return;
        }

        if (TakingShot && !isPullingShot)
        {
            HorizontalInput = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

            transform.RotateAround(cueBall.position, Vector3.up, HorizontalInput);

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

            return Mathf.Max(extents.x, extents.y, extents.z);
        }

        return 1f;
    }

    public void ResetCamera()
    {
        if (cueBall == null)
        {
            return;
        }

        float radius = GetBallRadius();

        Vector3 horizontalDirection = transform.forward;
        horizontalDirection.y = 0f;

        if (horizontalDirection.sqrMagnitude < 0.001f)
        {
            horizontalDirection = Vector3.forward;
        }

        horizontalDirection.Normalize();

        float cameraDistance = radius * Mathf.Max(6f, Mathf.Abs(OffSet.x) * 8f);

        float angle = Mathf.Clamp(DownAngle, 5f, 45f);

        float cameraHeight = cameraDistance * Mathf.Tan(angle * Mathf.Deg2Rad) + radius * Mathf.Abs(OffSet.y) * 0.25f;

        transform.position = cueBall.position - horizontalDirection * cameraDistance + Vector3.up * cameraHeight;

        LookAtCueBall();

        TakingShot = true;
        isPullingShot = false;
        pullDistance = 0f;

        hasPositionedCamera = true;

        if (cueStick != null)
        {
            cueStick.SetActive(true);
        }

        ShowPower(0f);
    }

    void LookAtCueBall()
    {
        if (cueBall == null)
        {
            return;
        }

        float radius = GetBallRadius();

        Vector3 targetPosition = cueBall.position + Vector3.up * (radius * 0.2f);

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
        {
            return;
        }

        if (!cueStick.activeSelf)
        {
            cueStick.SetActive(true);
        }

        float radius = GetBallRadius();

        Vector3 direction = GetShotDirection();

        float maximumDistance = Mathf.Max(0.1f, Mathf.Abs(maxDrawDistance));

        float pullPercentage = Mathf.Clamp01(pullDistance / maximumDistance);

        // Distância entre a bola branca e a ponta do taco.
        float stickDistance = radius * (2.8f + pullPercentage * 1.2f);

        // Posiciona o objeto atrás da bola.
        cueStick.transform.position = cueBall.position - direction * stickDistance + Vector3.up * (radius * 0.2f);

        // Corrige a orientação: o modelo utiliza o eixo X
        // como eixo longitudinal, em vez do eixo Z.
        cueStick.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    // NOVO: atualiza texto e barra de força de uma vez
    void ShowPower(float percent)
    {
        if (powerText != null)
        {
            powerText.text = "Força: " + Mathf.RoundToInt(percent) + "%";
        }

        if (powerSlider != null)
        {
            powerSlider.value = Mathf.Lerp(powerSlider.minValue, powerSlider.maxValue, percent / 100f);
        }
    }

    void Shoot()
    {
        if (cueBall == null || cueRigidbody == null)
        {
            return;
        }

        // 1º clique: começa a puxar o taco.
        if (Input.GetButtonDown("Fire1") && !isPullingShot)
        {
            isPullingShot = true;
            TakingShot = false;
            pullDistance = 0f;

            ShowPower(0f);

            return;
        }

        if (!isPullingShot)
        {
            return;
        }

        float maximumDistance = Mathf.Max(0.1f, Mathf.Abs(maxDrawDistance));

        // NOVO: mouse para baixo aumenta a força, para cima diminui.
        pullDistance -= Input.GetAxis("Mouse Y") * pullSensitivity;
        pullDistance = Mathf.Clamp(pullDistance, 0f, maximumDistance);

        ShowPower(pullDistance / maximumDistance * 100f);

        // 2º clique: bate na bola.
        if (Input.GetButtonDown("Fire1"))
        {
            ExecuteShot();
        }
    }

    void ExecuteShot()
    {
        float maximumDistance = Mathf.Max(0.1f, Mathf.Abs(maxDrawDistance));
        float power01 = Mathf.Clamp01(pullDistance / maximumDistance);

        // NOVO: sem força suficiente, cancela a tacada (não gasta a vez).
        if (power01 < 0.02f)
        {
            isPullingShot = false;
            TakingShot = true;
            pullDistance = 0f;
            ShowPower(0f);
            return;
        }

        Vector3 hitDirection = GetShotDirection();

        // NOVO: força não depende mais do tamanho da bola.
        cueRigidbody.AddForce(hitDirection * (maxShotSpeed * power01), ForceMode.VelocityChange);

        Debug.Log("Tacada: força=" + Mathf.RoundToInt(power01 * 100f) + "% velocidade=" + (maxShotSpeed * power01));

        if (cueStick != null)
        {
            cueStick.SetActive(false);
        }

        isPullingShot = false;
        TakingShot = false;
        pullDistance = 0f;

        ShowPower(0f);

        if (gameManager != null)
        {
            gameManager.IniciarTacada();
            gameManager.SwitchCameras();
        }
        else
        {
            Debug.LogWarning("[ControlarCamera] GameManager não encontrado: a vez não vai trocar.", this);
        }
    }
}