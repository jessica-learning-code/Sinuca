using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    enum CurrentPlayer
    {
        Player1,
        Player2
    }

    CurrentPlayer currentPlayer;
    bool isWinningShotForPlayer1 = false;
    bool isWinningShotForPlayer2 = false;
    int player1BallsRemaining = 7;
    int player2BallsRemaining = 7;
    bool isWaitingForBallMovementToStop = false;
    bool isGameOver = false;
    bool willSwapePlayers = false;
    bool ballPocketed  = false;
    [SerializeField] float shotTimer = 3f;
    private float currentTimer;
    [SerializeField] float movementThreshold;

    [SerializeField] TextMeshProUGUI player1BallsText;
    [SerializeField] TextMeshProUGUI player2BallsText;
    [SerializeField] TextMeshProUGUI currentTurnText;
    [SerializeField] TextMeshProUGUI messageText;

    [SerializeField] GameObject restartButton;

    [SerializeField] Transform headPosition;

    [SerializeField] Camera cueStickCamera;
    [SerializeField] Camera overheadCamera;
    Camera cameraAtual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlayer = CurrentPlayer.Player1;
        currentCamera = cueStickCamera;
        currentTimer = shotTimer;
    }

    // Update is called once per frame
    void Update()
    {
        if (isWaitingForBallMovementToStop && !isGameOver)
        {   
            currentTimer -= Time.deltaTime;
            if(currentTimer > 0)
            {
                return;
            }

            bool allStopped = true;
            foreach(GameObject ball in GameObject.FindGameObjectsWithTag("Bola"))
            {
                if(ball.GetComponent<Rigidbody>().velocity.magnitude <= movementThreshold)
                {
                    allStopped = false;
                    break;
                }
            }
            if (allStopped)
            {
                isWaitingForBallMovementToStop = false;
                if (willSwapePlayers || ballPocketed)
                {
                    NextPlayerTurn();
                }
                else
                {
                    SwitchCameras();
                }
                currentTimer = shotTimer;
                ballPocketed = false;
                
            }
        }
    }

    public void SwitchCameras()
    {
        if (currentCamera == cueStickCamera)
        {
            cueStickCamera.enable = false;
            overheadCamera.enable = true;
            currentCamera = overheadCamera;
            isWaitingForBallMovementToStop = true;

        }

        else
        {
            cueStickCamera.enable = true;
            overheadCamera.enable = false;
            currentCamera = cueStickCamera;
            currentCamera.gameObject.GetComponent<ControlarCamera>().ResetCamera;

        }
    }
    

    public void RestartTheGame()
    {
        SceneManager.LoadScene(0);
    }

    bool Scratch()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            if (isWinningShotForPlayer1)
            {
                ScratchOnWinningShot("Player 1");
                return true;
            }
        }

       else

       {
        if (isWinningShotForPlayer2)
            {
                ScratchOnWinningShot("Player 2") ;
                return true;
            }
       }
       //NextPlayerTurn();
        isWaitingForBallMovementToStop = true;
        return false; 
    }

    void EarlyEightBall()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            Lose("Player 1 arremessou a Bola Oito antecipadamente e perdeu!");
        }
        else
        {
            Lose("Player 2 arremessou a Bola Oito antecipadamente e perdeu!");
        }
    }

    void ScratchOnWinningShot(string player)
    {
        Lose(player + "Cometeu falta na última tacada e perdeu!");
    }


    // A parte do checar bola deverá ser conectado ao script das bolas
    bool CheckBall(Ball ball)
    {
        if (ball.whiteBall())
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
        else if (ball.IsEightBall())
        {
            if (currentPlayer == CurrentPlayer.Player1)
            {
                if (isWinningShotForPlayer1)
                {
                    Win("Player 1");
                    return true;
                }
            }
            else
            {
                if (isWinningShotForPlayer2)
                {
                    Win("Player 2");
                    return true;
                }
            }
            EarlyEightBall();
        }
        else
        {
            //script do restante das bolas
            if (ball.redBall())
            {
                player1BallsRemaining--;
                player1BallsRemaining.text = "Bolas restantes Player 1:" + player1BallsRemaining;
                if (player1BallsRemaining <= 0)
                {
                    player1BallsRemaining = true;
                }
                if (currentPlayer != CurrentPlayer.Player1)
                {
                    willSwapePlayers = true;
                }
            }
            else
            {
                player2BallsRemaining--;
                player2BallsRemaining2.text = "Bolas restantes Player 2:" + player2BallsRemaining;
                if (player2BallsRemaining <= 0)
                {
                    isWinningShotForPlayer2 = true;
                }
                if (currentPlayer != CurrentPlayer.Player2)
                {
                    willSwapePlayers = true;
                }
            }
        }
        return true;
    }

    void Lose(string menssagem)
    {
        isGameOver = true;
        message.gameObject.SetActive(true);
        message.text = message;
        restartButton.SetActive(true); 
        
    }

    void Win(string player)

   {    isGameOver = true;
        message.gameObject.SetActive(true);
        message.text = player + "Ganhou!";
        restartButton.SetActive(true); 
    }

    void NextPlayerTurn()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            currentPlayer = CurrentPlayer.Player2;
            currentTurnText.TextMeshProUGUI = "Turno Atual: Player 2";
        }
        else
        {
            currentPlayer = CurrentPlayer.Player1;
            currentTurnText.TextMeshProUGUI = "Turno Atual: Player 1";
        }
        SwitchCameras();
    }

    private void OnTriggerEnter(Collider other)
    {
        ballPocketed = true;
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
