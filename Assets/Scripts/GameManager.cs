using UnityEngine;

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

    [SerializedField] TextMeshProUGUI player1TextoBola;
    [SerializedField] TextMeshProUGUI player2TextoBola;
    [SerializedField] TextMeshProUGUI TurnoAtualPlayer;
    [SerializedField] TextMeshProUGUI menssagem;

    [SerializedField] GameObject botaoReiniciar;

    [SerializedField] Transform posicaoInicial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAtual = PlayerAtual.Player1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    bool Scratch()
    {

    }

    void EarlyEightBalls()
    {

    }

    void ArremesoDecisivo()
    {

    }

    void SemBolas()
    {

    }

    bool ChecarBola(Bola bola)
    {

    }

    void Perder(string menssagem)
    {

    }
}
