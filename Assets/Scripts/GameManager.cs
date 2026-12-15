using UnityEngine;
using UnityEngine.Serialization;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Permite que os outros scripts encontrem o GameManager da cena.
    public static GameManager Instance { get; private set; }

    enum CurrentPlayer { Player1, Player2 }
    enum BallGroup { None, Solid, Striped }

    
    [Header("Imagens das bolas")]
    [FormerlySerializedAs("player1BallIcons")]
    [SerializeField] private Image[] player1BallsIcons = new Image[7];
    [SerializeField] private Image[] player2BallsIcons = new Image[7];

    [FormerlySerializedAs("player1BallPanel")]
    [SerializeField] private GameObject player1BallsPanel;
    [SerializeField] private GameObject player2BallsPanel;

    [Header("Tempo de espera")]
    [SerializeField] private float shotTimer = 3f;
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

    private CurrentPlayer currentPlayer;
    private BallGroup player1Group = BallGroup.None;
    private BallGroup player2Group = BallGroup.None;

    private Sprite[] solidSprites = new Sprite[7];
    private Sprite[] stripedSprites = new Sprite[7];

    private bool isWinningShotForPlayer1 = false;
    private bool isWinningShotForPlayer2 = false;

    private int player1BallsRemaining = 7;
    private int player2BallsRemaining = 7;

    private bool isWaitingForBallMovementToStop = false;
    private bool isGameOver = false;
    private bool isShotInProgress = false; // existe tacada em andamento
    private bool isFoul = false;           // controla faltas
    private bool ballPocketed = false;     // acertou bola do próprio grupo
    private bool willSwapePlayers = false;

    // Registrados durante a tacada e julgados quando as bolas param
    private bool cueBallPocketed = false;
    private bool eightBallPocketed = false;

    private float currentTimer;
    

    public bool CanPlay
    {
        get { return !isShotInProgress && !isGameOver; }
    }

    
    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentPlayer = CurrentPlayer.Player1;
        currentTimer = shotTimer;

        // Garante que a câmera de tacada seja a inicial.
        if (cueStickCamera != null)
        {
            cueStickCamera.enabled = true;
            currentCamera = cueStickCamera;

            ControlarCamera controller = cueStickCamera.GetComponent<ControlarCamera>();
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

        // Guarda os sprites originais (P1 = lisas 1-7, P2 = listradas 9-15).
        int count = Mathf.Min(7, Mathf.Min(player1BallsIcons.Length, player2BallsIcons.Length));
        for (int i = 0; i < count; i++)
        {
            if (player1BallsIcons[i] != null) solidSprites[i] = player1BallsIcons[i].sprite;
            if (player2BallsIcons[i] != null) stripedSprites[i] = player2BallsIcons[i].sprite;
        }

        HideBallGroups();
    }

    void Update()
    {
        if (!isWaitingForBallMovementToStop || isGameOver) return;

        currentTimer -= Time.deltaTime;

        if (currentTimer > 0f) return;
        if (AreBallsMoving()) return;

        isWaitingForBallMovementToStop = false;
        currentTimer = shotTimer;

        ResolveShot();
    }
    //tacada
    // Chamado ao bater na bola (SwitchCameras também chama, então pode vir duas vezes sem problema).
    void BeginShot()
    {
        isShotInProgress = true;
        isWaitingForBallMovementToStop = true;
        currentTimer = shotTimer;

        ballPocketed = false;
        willSwapePlayers = false;
        isFoul = false;
        cueBallPocketed = false;
        eightBallPocketed = false;
    }

    // Mantido por compatibilidade, caso o ControlarCamera chame.
    public void IniciarTacada()
    {
        BeginShot();
    }

    // checa se há bolas em movimento
    bool AreBallsMoving()
    {
        foreach (GameObject ball in GameObject.FindGameObjectsWithTag("Bola"))
        {
            Rigidbody rb = ball.GetComponent<Rigidbody>();

            if (rb != null &&
                (rb.linearVelocity.magnitude > movementThreshold ||
                 rb.angularVelocity.magnitude > movementThreshold))
            {
                return true;
            }
        }

        return false;
    }

    // Equivalente ao seu FinishShot: branca (falta) -> bola 8 -> turno.
    void ResolveShot()
    {
        isShotInProgress = false;

        // processa bola branca
        if (cueBallPocketed)
        {
            Scratch();
        }

        // processa bola preta após as numeradas e a branca
        if (eightBallPocketed && !isGameOver)
        {
            CheckEightBall();
        }

        if (isGameOver) return;

        if (isFoul || !ballPocketed)
        {
            NextPlayerTurn();
        }

        SwitchCameras(); // volta para a câmera de tacada
    }

    void RespawnCueBall(Ball ball)
    {
        if (headPosition != null)
        {
            ball.transform.position = headPosition.position;

            Rigidbody rb = ball.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // Permite que a bola branca seja encaçapada novamente.
        ball.ResetPocketedState();
    }


    //Bolas encaçapadas
    // Chamado pelo script das caçapas.
    public void RegisterPocketedBall(Ball ball)
    {
        if (ball == null || isGameOver) return;

        if (ball.IsCueBall())
        {
            cueBallPocketed = true;   // falta, julgada em ResolveShot
            RespawnCueBall(ball);
            return;
        }

        if (ball.IsEightBall())
        {
            eightBallPocketed = true; // julgada em ResolveShot
            Destroy(ball.gameObject);
            return;
        }

        if (ball.IsSolid() || ball.IsStriped())
        {
            ProcessNumberedBall(ball);
        }

        Destroy(ball.gameObject);
    }
   

    //Regras (faltas e bola 8)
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
                ScratchOnWinningShot("Player 2");
                return true;
            }
        }

        return false;
    }

    // Antes era o trecho da bola 8 dentro do CheckBall.
    void CheckEightBall()
    {
        if (isFoul)
        {
            EarlyEightBall();
            return;
        }

        if (currentPlayer == CurrentPlayer.Player1)
        {
            if (isWinningShotForPlayer1)
            {
                Win("Player 1");
                return;
            }
        }
        else
        {
            if (isWinningShotForPlayer2)
            {
                Win("Player 2");
                return;
            }
        }

        EarlyEightBall();
    }

    void EarlyEightBall() // Bola preta 8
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

    void ProcessNumberedBall(Ball ball)
    {
        int ballNumber = ball.GetBallNumber();

        if (!processedBallNumbers.Add(ballNumber)) return;

        // Define os grupos na primeira bola encaçapada.
        if (player1Group == BallGroup.None)
        {
            if (!ball.IsSolid() && !ball.IsStriped()) return;

            DefineBallGroups(ball);
            ShowBallGroups();
        }

        ShowBallIcon(ball); // a bola APARECE no painel depois de encaçapada

        BallGroup currentGroup = currentPlayer == CurrentPlayer.Player1
            ? player1Group
            : player2Group;

        // Verifica se a bola pertence ao jogador atual.
        bool isOwnBall =
            (ball.IsSolid() && currentGroup == BallGroup.Solid) ||
            (ball.IsStriped() && currentGroup == BallGroup.Striped);

        if (isOwnBall)
        {
            ballPocketed = true;

            if (currentPlayer == CurrentPlayer.Player1)
            {
                player1BallsRemaining = Mathf.Max(0, player1BallsRemaining - 1);
                if (player1BallsRemaining == 0) isWinningShotForPlayer1 = true;
            }
            else
            {
                player2BallsRemaining = Mathf.Max(0, player2BallsRemaining - 1);
                if (player2BallsRemaining == 0) isWinningShotForPlayer2 = true;
            }

            UpdateBallCountTexts();
        }
            else
        {
            willSwapePlayers = true;

            // Bola do adversário: a contagem dele também diminui.
            if (currentPlayer == CurrentPlayer.Player1)
            {
                player2BallsRemaining = Mathf.Max(0, player2BallsRemaining - 1);
                if (player2BallsRemaining == 0) isWinningShotForPlayer2 = true;
            }
            else
            {
                player1BallsRemaining = Mathf.Max(0, player1BallsRemaining - 1);
                if (player1BallsRemaining == 0) isWinningShotForPlayer1 = true;
            }

            UpdateBallCountTexts();
        }
    }

    void DefineBallGroups(Ball ball)
    {
        if (player1Group != BallGroup.None) return;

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

    private readonly System.Collections.Generic.HashSet<int> processedBallNumbers =
        new System.Collections.Generic.HashSet<int>(); // números já contabilizados
   
   
    void HideBallGroups()
    {
        if (player1BallsPanel != null) player1BallsPanel.SetActive(false);
        if (player2BallsPanel != null) player2BallsPanel.SetActive(false);
    }

    // Mostra os painéis com o sprite do grupo de cada jogador, ícones ainda escondidos.
    void ShowBallGroups()
    {
        if (player1BallsPanel != null) player1BallsPanel.SetActive(true);
        if (player2BallsPanel != null) player2BallsPanel.SetActive(true);

        int count = Mathf.Min(7, Mathf.Min(player1BallsIcons.Length, player2BallsIcons.Length));
        bool p1Solid = player1Group == BallGroup.Solid;

        for (int i = 0; i < count; i++)
        {
            if (player1BallsIcons[i] != null)
            {
                player1BallsIcons[i].sprite = p1Solid ? solidSprites[i] : stripedSprites[i];
                player1BallsIcons[i].enabled = false;
            }

            if (player2BallsIcons[i] != null)
            {
                player2BallsIcons[i].sprite = p1Solid ? stripedSprites[i] : solidSprites[i];
                player2BallsIcons[i].enabled = false;
            }
        }
    }

    // Era RemoveBallIcon (desligava). Agora LIGA o ícone no painel do dono da bola.
    void ShowBallIcon(Ball ball)
    {
        int number = ball.GetBallNumber();
        if (number < 1 || number > 15) return;

        if (ball.IsSolid())
        {
            int index = number - 1;
            Image[] icons = player1Group == BallGroup.Solid ? player1BallsIcons : player2BallsIcons;

            if (index >= 0 && index < icons.Length && icons[index] != null)
                icons[index].enabled = true;
        }
        else if (ball.IsStriped())
        {
            int index = number - 9;
            Image[] icons = player1Group == BallGroup.Striped ? player1BallsIcons : player2BallsIcons;

            if (index >= 0 && index < icons.Length && icons[index] != null)
                icons[index].enabled = true;
        }
    }

    void UpdateBallCountTexts()
    {
        if (player1BallsText != null)
            player1BallsText.text = "Bolas restantes: " + player1BallsRemaining;

        if (player2BallsText != null)
            player2BallsText.text = "Bolas restantes: " + player2BallsRemaining;
    }
   
    void NextPlayerTurn()
    {
        if (currentPlayer == CurrentPlayer.Player1)
        {
            currentPlayer = CurrentPlayer.Player2;
            if (currentTurnText != null) currentTurnText.text = "Turno Atual: Player 2";
        }
        else
        {
            currentPlayer = CurrentPlayer.Player1;
            if (currentTurnText != null) currentTurnText.text = "Turno Atual: Player 1";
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
            // Tacada dada: vai para a câmera superior e começa a esperar as bolas pararem.
            cueStickCamera.enabled = false;
            overheadCamera.enabled = true;
            currentCamera = overheadCamera;

            BeginShot();
        }
        else
        {
            // Retorna à câmera de tacada.
            cueStickCamera.enabled = true;
            overheadCamera.enabled = false;
            currentCamera = cueStickCamera;

            ControlarCamera controller = cueStickCamera.GetComponent<ControlarCamera>();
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

    void Lose(string message)
    {
        isGameOver = true;
        isWaitingForBallMovementToStop = false;

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = message;
        }

        if (restartButton != null) restartButton.SetActive(true);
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

        if (restartButton != null) restartButton.SetActive(true);
    }
   
}