using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ControlarCamera : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private Camera cueStickCamera;
    [SerializeField] private Camera acimaDaCabeca;

    [Header("Configuração da mira")]
    [SerializeField] private float velocidadeRotacao = 3f;

    [Header("Configuração da tacada")]
    [SerializeField] private float poderMaximo = 60f;
    [SerializeField] private float sensibilidadeForca = 1.5f;

    [Header("Objetos e interface")]
    [SerializeField] private GameObject cueStick;
    [SerializeField] private TextMeshProUGUI poderTexto;

    // Imagem responsável pelo preenchimento da barra.
    [SerializeField] private Image barraForca;

    private GameManager gameManager;
    private Ball cueBall;

    private bool ajustandoForca = false;
    private float poderAtual = 0f;

    private void Start()
    {
        gameManager = Object.FindAnyObjectByType<GameManager>();

        if (cueStickCamera != null)
            cueStickCamera.enabled = true;

        if (acimaDaCabeca != null)
            acimaDaCabeca.enabled = false;

        if (cueStick != null)
            cueStick.SetActive(false);

        EncontrarBolaBranca();
        AtualizarInterfaceForca();
    }

    private void Update()
    {

        if (cueBall == null)
        {
            EncontrarBolaBranca();
            return;
        }

        if (gameManager == null || !gameManager.CanPlay)
        {
            return;

        }
        
        // Primeira etapa: controlar a direção da mira.
        if (!ajustandoForca)
        {
            ControlarMira();

            // Primeiro clique inicia o ajuste da força.
            if (Input.GetButtonDown("Fire1"))
            {
                IniciarAjusteForca();
            }
        }
        else
        {
            // Segunda etapa: ajustar a intensidade da tacada.
            ControlarForca();

            // Segundo clique executa a tacada.
            if (Input.GetButtonDown("Fire1"))
            {
                RealizarTacada();
            }
        }
    }

    // Localiza a bola branca.
    private void EncontrarBolaBranca()
    {
        Ball[] bolas = Object.FindObjectsByType<Ball>();

        foreach (Ball bola in bolas)
        {
            if (bola != null && bola.IsCueBall())
            {
                cueBall = bola;
                return;
            }
        }
    }

    // Gira a câmera ao redor da bola branca.
    private void ControlarMira()
    {
        if (cueStickCamera == null)
            return;

        float horizontalInput = Input.GetAxis("Mouse X");

        cueStickCamera.transform.RotateAround(
            cueBall.transform.position,
            Vector3.up,
            horizontalInput * velocidadeRotacao
        );
    }

    // Inicia a etapa de ajuste da força.
    private void IniciarAjusteForca()
    {
        if (gameManager == null || cueStickCamera == null)
            return;

        ajustandoForca = true;
        poderAtual = 0f;

        AtualizarInterfaceForca();

        if (cueStick != null)
            cueStick.SetActive(true);

        MostrarCameraSuperior();
    }

    // Controla a força utilizando o movimento vertical do mouse.
    private void ControlarForca()
    {
        float mouseY = Input.GetAxis("Mouse Y");

        // Puxar o mouse para baixo aumenta a força.
        poderAtual = Mathf.Clamp(
            poderAtual - mouseY * sensibilidadeForca,
            0f,
            poderMaximo
        );

        AtualizarInterfaceForca();
    }

    // Executa a tacada.
    private void RealizarTacada()
    {
        BallController ballController =
        cueBall.GetComponent<BallController>();

        if (ballController == null)
        {
            Debug.LogError("A bola branca não possui BallController!");
            return;
        }

        // Calcula a direção horizontal da tacada.
        Vector3 direcao = cueStickCamera.transform.forward;

        direcao.y = 0f;
        direcao.Normalize();

        // Impede uma tacada sem força.
        if (poderAtual <= 0f)
        {
            Debug.LogWarning("A força da tacada está zerada.");
            return;
        }

        // Informa ao GameManager que a tacada começou.
        gameManager.IniciarTacada();

        // Aplica a força na bola branca.
        ballController.ApplyForce(direcao, poderAtual);

        if (cueStick != null)
            cueStick.SetActive(false);

        ajustandoForca = false;

        // Volta para a câmera de mira.
        
    }

    // Atualiza o texto e a barra de força.
    private void AtualizarInterfaceForca()
    {
        if (poderTexto != null)
        {
            poderTexto.text =
                "Força: " + poderAtual.ToString("F1");
        }

        if (barraForca != null)
        {
            barraForca.fillAmount =
                poderAtual / poderMaximo;
        }
    }

    // Reposiciona a câmera de mira.
    public void ResetarCamera()
    {
        EncontrarBolaBranca();

        if (cueBall == null || cueStickCamera == null)
            return;

        Vector3 deslocamento =
            cueStickCamera.transform.position -
            cueBall.transform.position;

        cueStickCamera.transform.position =
            cueBall.transform.position + deslocamento;
    }

    // Exibe a câmera utilizada para mirar.
    public void MostrarCameraDeMira()
    {
        if (cueStickCamera == null || acimaDaCabeca == null)
            return;

        acimaDaCabeca.enabled = false;
        cueStickCamera.enabled = true;

        ResetarCamera();
    }

    // Exibe a câmera superior.
    public void MostrarCameraSuperior()
    {
        if (cueStickCamera == null || acimaDaCabeca == null)
            return;

        cueStickCamera.enabled = false;
        acimaDaCabeca.enabled = true;
    }
}