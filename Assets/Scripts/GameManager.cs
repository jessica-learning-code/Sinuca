using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    enum PlayerAtual
    {
        Player1,
        Player2
    }

    PlayerAtual playerAtual;
    bool arremessoDecisivoPlayer1 = false;
    bool arremessoDecisivoPlayer2 = false;
    int restanteDeBolasPlayer1 = 7;
    int restanteDeBolasPlayer2 = 7;

    [SerializeField] TextMeshProUGUI player1TextoBola;
    [SerializeField] TextMeshProUGUI player2TextoBola;
    [SerializeField] TextMeshProUGUI TurnoAtualPlayer;
    [SerializeField] TextMeshProUGUI menssagem;

    [SerializeField] GameObject botaoReiniciar;

    [SerializeField] Transform posicaoInicial;

    [SerializeField] Camera cueStickCamera;
    [SerializeField] Camera acimaDaCabeca;
    Camera cameraAtual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAtual = PlayerAtual.Player1;
        cameraAtual = cueStickCamera;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TrocarCameras()
    {
        if (cameraAtual == cueStickCamera)
        {
            cueStickCamera.enable = false;
            acimaDaCabeca.enable = true;
            cameraAtual = acimaDaCabeca;

        }

        else
        {
            cueStickCamera.enable = true;
            acimaDaCabeca.enable = false;
            cameraAtual = cueStickCamera;

        }
        }
    }

    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(0);
    }

    bool Scratch()
    {
        if (playerAtual == PlayerAtual.Player1)
        {
            if (arremessoDecisivoPlayer1)
            {
                ArremesoDecisivo("Player 1");
                return true;
            }
        }

       else

       {
        if (arremessoDecisivoPlayer2)
            {
                ArremesoDecisivo("Player 2") ;
                return true;
            }
       }
       RodadaProximoJogador();
        return false; 
    }

    void AcertouBolaPretaAntes()
    {
        if (playerAtual == PlayerAtual.Player1)
        {
            Perder("Player 1 arremessou a Bola Oito antecipadamente e perdeu!");
        }
        else
        {
            Perder("Player 2 arremessou a Bola Oito antecipadamente e perdeu!");
        }
    }

    void ArremesoDecisivo(string player)
    {
        Perder(player + "Cometeu falta na última tacada e perdeu!");
    }

    void SemBolas(PlayerAtual player)
    {
       if (player == PlayerAtual.Player1)
       {
            arremessoDecisivoPlayer1 = true;
       }
       else
       {
            arremessoDecisivoPlayer2 = true;
       }
    }

    // A parte do checar bola deverá ser conectado ao script das bolas
    bool ChecarBola(Bola bola)
    {
        if (bola.bolaBranca())
        {
            if (Scratch())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else if (bola.bolaPreta())
        {
            if (playerAtual == PlayerAtual.Player1)
            {
                if (arremessoDecisivoPlayer1)
                {
                    Ganhar("Player 1");
                    return true;
                }
            }
            else
            {
                if (arremessoDecisivoPlayer2)
                {
                    Ganhar("Player 2");
                    return true;
                }
            }
            AcertouBolaPretaAntes();
        }
        else
        {
            //script do restante das bolas
            if (bola.bolaVermelha())
            {
                restanteDeBolasPlayer1--;
                restanteDeBolasPlayer1.text = "Bolas restantes Player 1:" + restanteDeBolasPlayer1;
                if (restanteDeBolasPlayer1 <= 0)
                {
                    arremessoDecisivoPlayer1 = true;
                }
                if (playerAtual != PlayerAtual.Player1)
                {
                    RodadaProximoJogador();
                }
            }
            else
            {
                restanteDeBolasPlayer2--;
                restanteDeBolasPlayer2.text = "Bolas restantes Player 2:" + restanteDeBolasPlayer2;
                if (restanteDeBolasPlayer2 <= 0)
                {
                    arremessoDecisivoPlayer2 = true;
                }
                if (playerAtual != PlayerAtual.Player2)
                {
                    RodadaProximoJogador();
                }
            }
        }
        return true;
    }

    void Perder(string menssagem)
    {
        menssagem.gameObject.SetActive(true);
        menssagem.text = menssagem;
        botaoReiniciar.SetActive(true); 
        
    }

    void Ganhar(string player)
    {
        menssagem.gameObject.SetActive(true);
        menssagem.text = player + "Ganhou!";
        botaoReiniciar.SetActive(true); 
    }

    void RodadaProximoJogador()
    {
        if (playerAtual == PlayerAtual.Player1)
        {
            playerAtual = PlayerAtual.Player2;
            TurnoAtualPlayer.TextMeshProUGUI = "Turno Atual: Player 2";
        }
        else
        {
            playerAtual = PlayerAtual.Player1;
            TurnoAtualPlayer.TextMeshProUGUI = "Turno Atual: Player 1";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Bola")
        {
            if(ChecarBola(other.gameObject.GetComponent<Bola>()))
            {
                Destroy(other.gameObject);
            }
        }
        else{

            other.gameObject.trnsform.position = posicaoInicial.position;
        
            other.gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;





    
        }
    }
}
