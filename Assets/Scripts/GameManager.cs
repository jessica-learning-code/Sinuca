using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    enum CurrentPlayer
    {
        Player1,
        Player2
    }

    enum BallGroup
    {
        None,
        Solid,
        Striped
    }

    [Header("Imagens das bolas")]
    [SerializeField] private Image[]
    player1BallIcons = new Image[7];
    [SerializeField] private Image[]
    player2BallsIcons = new Image[7];

    [SerializeField] private GameObject
    player1BallPanel;
    [SerializeField] private GameObject
    player2BallsPanel;

    BallGroup player1Group = BallGroup.None;
    BallGroup player2Group = BallGroup.None;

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
    Camera currentCamera;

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
                if(ball.GetComponent<Rigidbody>().linearVelocity.magnitude <= movementThreshold)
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

    void DefineBallGroups(Ball ball)// Define qual jogador fica com as bolas lisas e listradas
    {
        if (player1Group != BallGroup.None)
        return;

        if (ball.IsSolid())
        {
            if (currentPlayer == CurrentPlayer.Player1)
            {
                player1Group = BallGroup.Solid;
                player2Group = BallGroup.Striped;
            }
            else
            {
                player1Group = BallGroup.Striped;
                player2Group = BallGroup.Solid;
            }
        }

        else if (ball.IsStriped())
        {
            if (currentPlayer == CurrentPlayer.Player1)
            {
                player1Group = BallGroup.Solid;
                player2Group = BallGroup.Striped;
            }
            else
            {
                player1Group = BallGroup.Solid;
                player2Group = BallGroup.Striped;
            }
        }


    }

    public void SwitchCameras()
    {
        if (currentCamera == cueStickCamera)
        {
            cueStickCamera.enabled = false;
            overheadCamera.enabled = true;
            currentCamera = overheadCamera;
            isWaitingForBallMovementToStop = true;

        }

        else
        {
            cueStickCamera.enabled = true;
            overheadCamera.enabled = false;
            currentCamera = cueStickCamera;
            currentCamera.gameObject.GetComponent<ControlarCamera>().ResetCamera();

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

    void EarlyEightBall()// Bola preta 8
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


    void NoMoreBalls(CurrentPlayer player)
    {
        if (player == currentPlayer.Player1)
        {
            isWinningShotForPlayer1 = true;
        }
        else
        {
            isWinningShotForPlayer2 = true;
        }

    }

    // A parte do checar bola deverá ser conectado ao script das bolas
    bool CheckBall(Ball ball)//bola branca
    {
        if (ball.IsCueBall())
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
            
        }
        return true;
    }

    void Lose(string message)
    {
        isGameOver = true;
        messageText.gameObject.SetActive(true);
        messageText.text = message;
        restartButton.SetActive(true); 
        
    }

    void Win(string player)

   {    isGameOver = true;
        messageText.gameObject.SetActive(true);
        messageText.text = player + "Ganhou!";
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
            if(CheckBall(other.gameObject.GetComponent<Ball>()))
            {
                Destroy(other.gameObject);
            }
        }
        else{

            other.gameObject.transform.position = headPosition.position;
            other.gameObject.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            other.gameObject.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    
        }
    }
}
