using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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
    [SerializeField] private Image[] player1BallsIcons = new Image[7];
    [SerializeField] private Image[] player2BallsIcons = new Image[7];

    [SerializeField] private GameObject player1BallsPanel;
    [SerializeField] private GameObject player2BallsPanel;

    private Sprite[] solidSprites = new Sprite[7];
    private Sprite[] stripedSprites = new Sprite[7];

    BallGroup player1Group = BallGroup.None;
    BallGroup player2Group = BallGroup.None;

    private readonly List<Ball> pocketedBalls = new List<Ball>();//registra as bolas que caíram na tacada
    private readonly HashSet<int> processedBallNumbers = new HashSet<int>();//registar os números das bolas ja contabilizadas

    CurrentPlayer currentPlayer;
    bool isWinningShotForPlayer1 = false;
    bool isWinningShotForPlayer2 = false;
    int player1BallsRemaining = 7;
    int player2BallsRemaining = 7;
    bool isWaitingForBallMovementToStop = false;
    bool isGameOver = false;
    bool willSwapePlayers = false;
    bool ballPocketed  = false;
    bool isFoul = false;//controlar faltas
    bool isShotInProgress = false;//informar se existe tacada em andamento
    [SerializeField] float shotTimer = 3f;
    private float currentTimer;
   

    [SerializeField] TextMeshProUGUI player1BallsText;
    [SerializeField] TextMeshProUGUI player2BallsText;
    [SerializeField] TextMeshProUGUI currentTurnText;
    [SerializeField] TextMeshProUGUI messageText;

    [SerializeField] GameObject restartButton;

    [SerializeField] Transform headPosition;

    private ControlarCamera controlarCamera;

    public bool CanPlay
    {
        get
        {
            return !isShotInProgress && !isGameOver;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlayer = CurrentPlayer.Player1;
        currentTimer = shotTimer;

        controlarCamera = Object.FindAnyObjectByType<ControlarCamera>();

        for (int i = 0; i < 7; i++)
        {
            solidSprites[i] = player1BallsIcons[i].sprite;
            stripedSprites[i] = player2BallsIcons[i].sprite;
        }
        HideBallGroups();
    }

    // Update is called once per frame
    
void Update()
{
    if (isWaitingForBallMovementToStop && !isGameOver)
    {
        currentTimer -= Time.deltaTime;

        if (currentTimer > 0)
        {
            return;
        }

        if (AreBallsMoving())
        {
            return;
        }

        isWaitingForBallMovementToStop = false;

        FinishShot();

        currentTimer = shotTimer;
    }
}

    public void IniciarTacada()
    {
        if (!CanPlay)
        {
            return;
        }
           

        isShotInProgress = true;
        isWaitingForBallMovementToStop = true;
        currentTimer = shotTimer;
    }

    
    public void RestartTheGame()
    {
        SceneManager.LoadScene(0);
    }

    bool Scratch()
    {

        isFoul = true;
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
        Lose(player + " cometeu falta na última tacada e perdeu!");
    }


    void NoMoreBalls(CurrentPlayer player)
    {
        if (player == CurrentPlayer.Player1)
        {
            isWinningShotForPlayer1 = true;
        }
        else
        {
            isWinningShotForPlayer2 = true;
        }

    }

    // A parte do checar bola deverá ser conectado ao script das bolas
    bool CheckBall(Ball ball)
    {
        if (ball.IsCueBall())
        {
            Scratch();
            return true;
        }
        else if (ball.IsEightBall())
        {
            if (isFoul)
            {
                EarlyEightBall();
                return true;
            }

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
            return true;
        }
        else if (ball.IsSolid() || ball.IsStriped())
        {
            ProcessNumberedBall(ball);
            return true;
        }

        return false;
    }


    void RegisterPocketedBall(Ball ball)
    {
        if (ball == null || isGameOver)
        {
            return;
        }

        // evita de registrar a mesma bola
        if (!pocketedBalls.Contains(ball))
        {
            pocketedBalls.Add(ball);
        }
    }

    //checa se há bolas em movimento
    bool AreBallsMoving()
    {
        BallController[] balls =
            FindObjectsByType<BallController>(FindObjectsSortMode.None);

        foreach (BallController ball in balls)
        {
            if (ball != null && ball.IsMoving)
                return true;
        }

        return false;
    }


    void FinishShot()
    {
        ballPocketed = false;
        willSwapePlayers = false;
        isFoul = false;

        //processa bolas numeradas
        foreach (Ball ball in pocketedBalls)
        {
            if (ball == null || ball.IsCueBall() || ball.IsEightBall())
            {
                continue;
            }

            if (!isGameOver)
            {
                CheckBall(ball);
            }
            Destroy(ball.gameObject);
        }

        // processa bola branca
        foreach (Ball ball in pocketedBalls)
        {
            if (ball == null || !ball.IsCueBall())
            {
                continue;
            }
            if(!isGameOver)
            {
                CheckBall(ball);
            }

            
            RespawnCueBall(ball);
        }

        // processa bola preta após as numeradas
        foreach (Ball ball in pocketedBalls)
        {
            if (ball == null || !ball.IsEightBall())
            {
                continue;
            }
            if (!isGameOver)
            {
                 CheckBall(ball);
            }
           
            Destroy(ball.gameObject);
        }

        pocketedBalls.Clear();

        isShotInProgress = false;

        if (isGameOver)
        {
            return;
        }

        if (isFoul || !ballPocketed)
        {
           NextPlayerTurn();
        }
        if(controlarCamera != null)
        {
           controlarCamera.MostrarCameraDeMira();
        }

        
    }

    //recuperar bola branca dps de uma falta
    void RespawnCueBall(Ball ball)
    {
        ball.gameObject.SetActive(true);

        ball.transform.position = headPosition.position;

        Rigidbody rb = ball.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        foreach (Collider ballCollider in ball.GetComponents<Collider>())
        {
            ballCollider.enabled = true;
        }

        foreach (Renderer ballRenderer in ball.GetComponentsInChildren<Renderer>())
        {
            ballRenderer.enabled = true;
        }
    }

    void RemoveBallIcon(Ball ball)
    {
        if (ball.GetBallNumber() < 1 || ball.GetBallNumber() > 15)
        {
            return;
        }

        int number = ball.GetBallNumber();

        if (ball.IsSolid())
        {
            int index = number - 1;

            if (player1Group == BallGroup.Solid)
            {
                player1BallsIcons[index].enabled = false;
            }
            
            else
            {
                player2BallsIcons[index].enabled = false;
            }
                
        }
        else if (ball.IsStriped())
        {
            int index = number - 9;

            if (player1Group == BallGroup.Striped)
            {
                player1BallsIcons[index].enabled = false;
            }
                
            else
            {
                player2BallsIcons[index].enabled = false;
            }
                
        }
    }

    void Lose(string message)
    {
        isGameOver = true;
        messageText.gameObject.SetActive(true);
        messageText.text = message;
        restartButton.SetActive(true); 
        
    }

    void Win(string player)
    {       
        isGameOver = true;
        messageText.gameObject.SetActive(true);
        messageText.text = player + " ganhou!";
        restartButton.SetActive(true); 
    }

    void NextPlayerTurn()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            currentPlayer = CurrentPlayer.Player2;
            currentTurnText.text = "Turno Atual: Player 2";
        }
        else
        {
            currentPlayer = CurrentPlayer.Player1;
            currentTurnText.text= "Turno Atual: Player 1";
        }
        
    }


    private void OnTriggerEnter(Collider other)
    {
        Ball ball = other.GetComponent<Ball>();

        if (ball != null)
        {
            RegisterPocketedBall(ball);
            
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Desabilita temporariamente a física da bola e o movimento
        foreach (Collider ballCollider in other.GetComponents<Collider>())
        {
            ballCollider.enabled = false;
        }

        foreach (Renderer ballRenderer in other.GetComponentsInChildren<Renderer>())
        {
            ballRenderer.enabled = false;
        }
    }
    else
    {
        other.transform.position = headPosition.position;

        Rigidbody rb = other.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
    }
        


    void ProcessNumberedBall(Ball ball)
    {
        int ballNumber = ball.GetBallNumber();

        if (!processedBallNumbers.Add(ballNumber))
        {
            return;
        }

    // Define os grupos na primeira bola encaçapada.
    if (player1Group == BallGroup.None)
    {
        if (!ball.IsSolid() && !ball.IsStriped())
        {
            return;
        }

        DefineBallGroups(ball);
        ShowBallGroups();
    }

    RemoveBallIcon(ball);

    BallGroup currentGroup = currentPlayer == CurrentPlayer.Player1
        ? player1Group
        : player2Group;

    // Verifica se a bola pertence ao jogador atual.
    if (ball.IsSolid() && currentGroup == BallGroup.Solid)
    {
        ballPocketed = true;
        if (currentPlayer == CurrentPlayer.Player1)
        {
            player1BallsRemaining = Mathf.Max(0, player1BallsRemaining - 1);
            player1BallsText.text = "Bolas restantes Player 1: " + player1BallsRemaining;

            if (player1BallsRemaining == 0)
            {
                isWinningShotForPlayer1 = true;
            }
        }
        else
        {
            player2BallsRemaining = Mathf.Max(0, player2BallsRemaining - 1);
            player2BallsText.text = "Bolas restantes Player 2: " + player2BallsRemaining;

            if (player2BallsRemaining == 0)
            {
                isWinningShotForPlayer2 = true;
            }
        }
    }
    else if (ball.IsStriped() && currentGroup == BallGroup.Striped)
    {
        ballPocketed = true;
        if (currentPlayer == CurrentPlayer.Player1)
        {
            player1BallsRemaining = Mathf.Max(0, player1BallsRemaining - 1);
            player1BallsText.text = "Bolas restantes Player 1: " + player1BallsRemaining;

            if (player1BallsRemaining == 0)
            {
                isWinningShotForPlayer1 = true;
            }
        }
        else
        {
            player2BallsRemaining = Mathf.Max(0, player2BallsRemaining - 1);
            player2BallsText.text = "Bolas restantes Player 2: " + player2BallsRemaining;

            if (player2BallsRemaining == 0)
            {
                isWinningShotForPlayer2 = true;
            }
        }
    }
    else
    {
        willSwapePlayers = true;
    }
    } 


    void HideBallGroups()
    {
        player1BallsPanel.SetActive(false);
        player2BallsPanel.SetActive(false);
    }


    void ShowBallGroups()
    {
        player1BallsPanel.SetActive(true);
        player2BallsPanel.SetActive(true);

        for (int i = 0; i < 7; i++)
        {
            if (player1Group == BallGroup.Solid)
            {
                player1BallsIcons[i].sprite = solidSprites[i];
                player2BallsIcons[i].sprite = stripedSprites[i];
            }
            else
            {
                player1BallsIcons[i].sprite = stripedSprites[i];
                player2BallsIcons[i].sprite = solidSprites[i];
            }
        }
    }


    void DefineBallGroups(Ball ball)
    {
        if (player1Group != BallGroup.None)
        {
            return;
        }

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
                player1Group = BallGroup.Striped;
                player2Group = BallGroup.Solid;
            }
            else
            {
                player1Group = BallGroup.Solid;
                player2Group = BallGroup.Striped;
            }
        }        
    }
}
    