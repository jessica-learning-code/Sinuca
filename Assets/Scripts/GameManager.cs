
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Permite que os outros scripts encontrem o GameManager da cena.
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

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
    [SerializeField] private Image[] player1BallIcons = new Image[7];
    [SerializeField] private Image[] player2BallsIcons = new Image[7];

    [SerializeField] private GameObject player1BallPanel;
    [SerializeField] private GameObject player2BallsPanel;

    private BallGroup player1Group = BallGroup.None;
    private BallGroup player2Group = BallGroup.None;

    private CurrentPlayer currentPlayer;

    private bool isWinningShotForPlayer1 = false;
    private bool isWinningShotForPlayer2 = false;

    private int player1BallsRemaining = 7;
    private int player2BallsRemaining = 7;

    private bool isWaitingForBallMovementToStop = false;
    private bool isGameOver = false;
    private bool willSwapePlayers = false;
    private bool ballPocketed = false;

    [Header("Tempo de espera")]
    [SerializeField] private float shotTimer = 3f;

    private float currentTimer;

    [SerializeField] private float movementThreshold = 0.02f;

    [Header("Interface")]
    [SerializeField] private TextMeshProUGUI player1BallsText;
    [SerializeField] private TextMeshProUGUI player2BallsText;
    [SerializeField] private TextMeshProUGUI currentTurnText;
    [SerializeField] private TextMeshProUGUI messageText;

    [SerializeField] private GameObject restartButton;

    [Header("Posição da bola branca")]
    [SerializeField] private Transform headPosition;

    [Header("Câmeras")]
    [SerializeField] private Camera cueStickCamera;
    [SerializeField] private Camera overheadCamera;

    private Camera currentCamera;

    void Start()
    {
        currentPlayer = CurrentPlayer.Player1;

        currentTimer = shotTimer;

        // Garante que a câmera de tacada seja a inicial.
        if (cueStickCamera != null)
        {
            cueStickCamera.enabled = true;
            currentCamera = cueStickCamera;

            ControlarCamera controller =
                cueStickCamera.GetComponent<ControlarCamera>();

            if (controller != null)
            {
                controller.ResetCamera();
            }
        }

        if (overheadCamera != null)
        {
            overheadCamera.enabled = false;
        }

        UpdateBallCountTexts();

        if (currentTurnText != null)
        {
            currentTurnText.text = "Turno Atual: Player 1";
        }
    }

    void Update()
    {
        if (!isWaitingForBallMovementToStop || isGameOver)
        {
            return;
        }

        currentTimer -= Time.deltaTime;

        if (currentTimer > 0f)
        {
            return;
        }

        bool allStopped = true;

        foreach (GameObject ball in GameObject.FindGameObjectsWithTag("Bola"))
        {
            Rigidbody ballRigidbody = ball.GetComponent<Rigidbody>();

            if (ballRigidbody != null && (ballRigidbody.linearVelocity.magnitude > movementThreshold || ballRigidbody.angularVelocity.magnitude > movementThreshold))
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
            willSwapePlayers = false;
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

    void RegisterPocketedGroupBall(Ball ball)
    {
        DefineBallGroups(ball);

        if (ball.IsSolid())
        {
            if (player1Group == BallGroup.Solid &&
                player1BallsRemaining > 0)
            {
                player1BallsRemaining--;
            }
            else if (player2Group == BallGroup.Solid &&
                     player2BallsRemaining > 0)
            {
                player2BallsRemaining--;
            }
        }
        else if (ball.IsStriped())
        {
            if (player1Group == BallGroup.Striped &&
                player1BallsRemaining > 0)
            {
                player1BallsRemaining--;
            }
            else if (player2Group == BallGroup.Striped &&
                     player2BallsRemaining > 0)
            {
                player2BallsRemaining--;
            }
        }

        if (player1BallsRemaining == 0)
        {
            NoMoreBalls(CurrentPlayer.Player1);
        }

        if (player2BallsRemaining == 0)
        {
            NoMoreBalls(CurrentPlayer.Player2);
        }

        UpdateBallCountTexts();
    }

    void UpdateBallCountTexts()
    {
        if (player1BallsText != null)
        {
            player1BallsText.text =
                "Bolas restantes: " + player1BallsRemaining;
        }

        if (player2BallsText != null)
        {
            player2BallsText.text =
                "Bolas restantes: " + player2BallsRemaining;
        }
    }

    public void SwitchCameras()
    {
        if (cueStickCamera == null || overheadCamera == null)
        {
            Debug.LogError("As duas câmeras precisam estar configuradas.", this);
            return;
        }

        if (currentCamera == cueStickCamera)
        {
            // Sai da câmera de tacada e ativa a câmera superior.
            cueStickCamera.enabled = false;
            overheadCamera.enabled = true;

            currentCamera = overheadCamera;

            isWaitingForBallMovementToStop = true;

            currentTimer = shotTimer;
        }
        else
        {
            // Retorna à câmera de tacada.
            cueStickCamera.enabled = true;
            overheadCamera.enabled = false;

            currentCamera = cueStickCamera;

            ControlarCamera controller =
                cueStickCamera.GetComponent<ControlarCamera>();

            if (controller != null)
            {
                controller.ResetCamera();
            }
        }
    }

    public void RestartTheGame()
    {
        SceneManager.LoadScene(0);
    }

    bool Scratch()
    {
        if (currentPlayer == CurrentPlayer.Player1 &&
            isWinningShotForPlayer1)
        {
            ScratchOnWinningShot("Player 1");
            return true;
        }

        if (currentPlayer == CurrentPlayer.Player2 &&
            isWinningShotForPlayer2)
        {
            ScratchOnWinningShot("Player 2");
            return true;
        }

        isWaitingForBallMovementToStop = true;

        return false;
    }

    void EarlyEightBall()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            Lose("Player 1 encaçapou a bola 8 antes da hora e perdeu!");
        }
        else
        {
            Lose("Player 2 encaçapou a bola 8 antes da hora e perdeu!");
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

    bool CheckBall(Ball ball)
    {
        if (ball.IsCueBall())
        {
            Scratch();
            return false;
        }

        if (ball.IsEightBall())
        {
            if (currentPlayer == CurrentPlayer.Player1 &&
                isWinningShotForPlayer1)
            {
                Win("Player 1");
                return true;
            }

            if (currentPlayer == CurrentPlayer.Player2 &&
                isWinningShotForPlayer2)
            {
                Win("Player 2");
                return true;
            }

            EarlyEightBall();

            return true;
        }

        if (ball.IsSolid() || ball.IsStriped())
        {
            RegisterPocketedGroupBall(ball);
        }

        return true;
    }

    void Lose(string message)
    {
        isGameOver = true;

        isWaitingForBallMovementToStop = false;

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = message;
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    void Win(string player)
    {
        isGameOver = true;

        isWaitingForBallMovementToStop = false;

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = player + " ganhou!";
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }

    void NextPlayerTurn()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            currentPlayer = CurrentPlayer.Player2;

            if (currentTurnText != null)
            {
                currentTurnText.text = "Turno Atual: Player 2";
            }
        }
        else
        {
            currentPlayer = CurrentPlayer.Player1;

            if (currentTurnText != null)
            {
                currentTurnText.text = "Turno Atual: Player 1";
            }
        }

        SwitchCameras();
    }

    // Recebe a bola que entrou em uma das caçapas.
    public void RegisterPocketedBall(Ball ball)
    {
        if (ball == null || isGameOver)
        {
            return;
        }

        ballPocketed = true;

        if (ball.IsCueBall())
        {
            CheckBall(ball);

            // Recoloca a bola branca na posição inicial.
            if (headPosition != null)
            {
                ball.transform.position = headPosition.position;

                Rigidbody cueRigidbody =
                    ball.GetComponent<Rigidbody>();

                if (cueRigidbody != null)
                {
                    cueRigidbody.linearVelocity = Vector3.zero;
                    cueRigidbody.angularVelocity = Vector3.zero;
                }
            }

            // Permite que a bola branca seja encaçapada novamente.
            ball.ResetPocketedState();

            return;
        }

        // Verifica as regras e remove a bola encaçapada.
        if (CheckBall(ball))
        {
            Destroy(ball.gameObject);
        }
    }
}
