using UnityEngine;
using TMPro;

public class ControlarCamera : MonoBehaviour
{
    [SerializeField] float rotationSpeed;
    [SerializeField] Vector3 OffSet;// distância entre a mesa e a câmera
    [SerializeField] float DownAngle;
    [SerializeField] float power;
    [SerializeField] GameObject cueStick;
    private float HorizontalInput;// pegar o input do mouse para mover a câmera
    private bool TakingShot = false; // analisar se o jogador está perdendo ou ganhando
    [SerializeField] float maxDrawDistance;
    private float salveMousePosition;
    

    Transform cueBall;
    GameManager gameManager;
    [SerializeField] TextMeshProUGUI powerText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        foreach (GameObject ball in GameObject.FindGameObjectsWithTag("Bola"))
        {
            if (ball.GetComponent<Ball>().IsCueBall())
            {
                cueBall = ball.transform;
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cueBall != null && TakingShot)
        {
            HorizontalInput = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

            transform.RotateAround(cueBall.position, Vector3.up, HorizontalInput);
        }

        Shoot();
    }

    public void ResetCamera()
    {
        transform.position = cueBall.position + OffSet;
        transform.LookAt(cueBall.position);
        transform.localEulerAngles = new Vector3(DownAngle, transform.localEulerAngles.y, 0);
    }

    void Shoot()
    {
        if (gameObject.GetComponent<Camera>().enabled)
        {
            if (Input.GetButtonDown("Fire1") && TakingShot)
            {
                TakingShot = true;
                salveMousePosition = 0f;
            }
            else if (TakingShot)
        {
            if (salveMousePosition + Input.GetAxis("Mouse Y") <= 0)
            {
                salveMousePosition += Input.GetAxis("Mouse Y");
                if (salveMousePosition <= maxDrawDistance)
                {
                    salveMousePosition = maxDrawDistance;
                }

                float powerValueNumer = ((salveMousePosition - 0) / (maxDrawDistance - 0)) * (100 - 0) + 0;
                int powerValueInt = Mathf.RoundToInt(powerValueNumer);
                powerText.text = "Power: " + powerValueInt.ToString() + "%";
            }
            if (Input.GetButtonDown("Fire1"))
            {
                Vector3 hitDirection = transform.forward;
                hitDirection = new Vector3(hitDirection.x, 0, hitDirection.z).normalized;

                cueBall.gameObject.GetComponent<Rigidbody>().AddForce(hitDirection * power * Mathf.Abs(salveMousePosition), ForceMode.Impulse);
                cueStick.SetActive(false);
                gameManager.SwitchCameras();
                TakingShot = false;
            }

                   
                }    
            }
        }
    }

