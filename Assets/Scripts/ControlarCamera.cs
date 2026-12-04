using UnityEngine;

public class ControlarCamera : MonoBehaviour
{
    [SerializeField] float VelocidadeRotacao;
    [SerializeField] Vector3 OffSet;// distância entre a mesa e a câmera
    [SerializeField] float DownAngle;
    [SerializeField] float poder;
    [SerializeField] GameObject cueStick;
    private float HorizontalInput;// pegar o input do mouse para mover a câmera
    private bool TomandoTiro = false; // analisar se o jogador está perdendo ou ganhando
    [SerializeField] float DistanciaMaxima;
    private float SalvarPosicaoMouse;
    

    Transform cueBall;
    GameManager gameManager;
    [SerializeField] TextMeshProUGUI poderTexto;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.FindGameObjectsWithTag("GameController").GetComponent<GameManager>();
        foreach (GameObject bola in GameObject.FindGameObjectsWithTag("Bola"))
        {
            if (bola.GetComponent<Bola>().IsCueBall())
            {
                cueBall = bola.transform;
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cueBall != null && TomandoTiro)
        {
            HorizontalInput = Input.GetAxis("Mouse X") * VelocidadeRotacao * Time.deltaTime;

            transform.RotateAround(cueBall.position, Vector3.up, HorizontalInput);
        }

        Tiro();
    }

    public void ResetarCamera()
    {
        transform.position = cueBall.position + OffSet;
        transform.LookAt(cueBall.position);
        transform.localEulerAngles = new Vector3(DownAngle, transform.localEulerAngles.y, 0);
    }

    void Tiro()
    {
        if (gameObject.GetComponent<Camera>().enabled)
        {
            TomandoTiro = true;
            SalvarPosicaoMouse = 0f;
        }
        else if (TomandoTiro)
        {
            if (SalvarPosicaoMouse + Input.GetAxis("Mouse Y") <= 0)
            {
                SalvarPosicaoMouse += Input.GetAxis("Mouse Y");
                if (SalvarPosicaoMouse <= DistanciaMaxima)
                {
                    SalvarPosicaoMouse = DistanciaMaxima;
                }

                float poderValueNumer = ((SalvarPosicaoMouse - 0) / (DistanciaMaxima - 0) * (100 - 0) + 0);
                poderTexto.text = "Poder: "+ poderValueNumer.ToString() + "%";

            }    if (Input.GetButtonDown("Fire1"))
                {
                    Vector3 BaterEmDirecao = transform.forward;
                    BaterEmDirecao = new Vector3(BaterEmDirecao.x, 0, BaterEmDirecao.z).normalized;

                    cueBall.gameObject.GetComponent<Rigidbody>().AddForce(BaterEmDirecao * poder * Mathf.Abs(SalvarPosicaoMouse), ForceMode.Impulse);
                    cueStick.SetActive(false);
                    gameManager.SwitchCameras();
                    TomandoTiro = false;
                }

            }
        }
    }
}
