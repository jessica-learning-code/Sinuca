
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // Identifica os jogadores.
    private enum PlayerAtual
    {
        Player1,
        Player2
    }

    // Identifica o grupo de bolas de cada jogador.
    private enum GrupoBolas
    {
        Nenhum,
        Lisas,
        Listradas
    }

    [Header("Interface")]
    [SerializeField] private TextMeshProUGUI player1TextoBola;
    [SerializeField] private TextMeshProUGUI player2TextoBola;
    [SerializeField] private TextMeshProUGUI turnoAtualPlayer;
    [SerializeField] private TextMeshProUGUI mensagem;

    [Header("Botões")]
    [SerializeField] private GameObject botaoReiniciar;

    [Header("Posição da bola branca")]
    [SerializeField] private Transform posicaoInicial;

    [Header("Câmeras")]
    [SerializeField] private Camera cueStickCamera;
    [SerializeField] private Camera acimaDaCabeca;

    // Jogador que está realizando a tacada.
    private PlayerAtual playerAtual = PlayerAtual.Player1;

    // Grupo de bolas de cada jogador.
    private GrupoBolas grupoPlayer1 = GrupoBolas.Nenhum;
    private GrupoBolas grupoPlayer2 = GrupoBolas.Nenhum;

    // Quantidade de bolas coloridas que ainda faltam.
    private int restantePlayer1 = 7;
    private int restantePlayer2 = 7;

    // Informa se uma tacada está acontecendo.
    private bool tacadaEmAndamento = false;

    // Informa se a partida terminou.
    private bool partidaFinalizada = false;

    // Informa aos outros scripts se o jogador pode realizar uma tacada.
// Só permite jogar quando não existe uma tacada em andamento
// e a partida ainda não terminou.
    public bool PodeJogar
    {
        get
        {
            return !tacadaEmAndamento && !partidaFinalizada;
        }
    }   

    // Registra as bolas que caíram durante a tacada.
    private readonly List<Ball> bolasEncaçapadas = new List<Ball>();

    // Tempo utilizado para confirmar que todas as bolas pararam.
    private float tempoSemMovimento = 0f;

    // Pequena margem para evitar trocar o turno
    // antes que a física termine completamente.
    [SerializeField] private float tempoParaFinalizarTacada = 0.5f;

    private void Start()
    {
        // O jogador 1 começa.
        playerAtual = PlayerAtual.Player1;

        // A câmera de mira começa ligada.
        if (cueStickCamera != null)
            cueStickCamera.enabled = true;

        // A câmera superior começa desligada.
        if (acimaDaCabeca != null)
            acimaDaCabeca.enabled = false;

        // O botão de reiniciar só aparece ao terminar a partida.
        if (botaoReiniciar != null)
            botaoReiniciar.SetActive(false);

        // A mensagem de vitória ou derrota começa escondida.
        if (mensagem != null)
            mensagem.gameObject.SetActive(false);

        // Encontra todas as caçapas e registra os eventos.
        PocketDetector[] caçapas = Object.FindObjectsByType<PocketDetector>();

        foreach (PocketDetector caçapa in caçapas)
        {
            caçapa.OnBallPocketed += RegistrarBolaEncaçapada;
        }

        AtualizarInterface();
    }

    private void Update()
    {
        // Não verifica o movimento se não houver uma tacada.
        if (!tacadaEmAndamento || partidaFinalizada)
            return;

        // Verifica se ainda existe alguma bola em movimento.
        if (ExistemBolasEmMovimento())
        {
            tempoSemMovimento = 0f;
            return;
        }

        // As bolas pararam. Começa a contar o tempo de segurança.
        tempoSemMovimento += Time.deltaTime;

        // Aguarda um pequeno intervalo antes de processar a tacada.
        if (tempoSemMovimento >= tempoParaFinalizarTacada)
        {
            FinalizarTacada();
        }
    }

    // Chamado pelo ControlarCamera quando o jogador realiza a tacada.
    public void IniciarTacada()
    {
        if (partidaFinalizada || tacadaEmAndamento)
            return;

        tacadaEmAndamento = true;
        tempoSemMovimento = 0f;

        // Limpa os registros da tacada anterior.
        bolasEncaçapadas.Clear();
    }

    // Recebe o aviso de uma caçapa quando uma bola entra nela.
    private void RegistrarBolaEncaçapada(Ball bola)
    {
        if (bola == null || partidaFinalizada)
            return;

        // Evita registrar a mesma bola mais de uma vez.
        if (!bolasEncaçapadas.Contains(bola))
        {
            bolasEncaçapadas.Add(bola);
        }
    }

    // Verifica se alguma bola ainda está se movimentando.
    private bool ExistemBolasEmMovimento()
    {
        BallController[] bolas =
        Object.FindObjectsByType<BallController>();

        foreach (BallController bola in bolas)
        {
            if (bola == null || !bola.gameObject.activeInHierarchy)
                continue;

            // Uma bola que já caiu na caçapa não deve impedir
            // a finalização da tacada.
            Ball identificacao = bola.GetComponent<Ball>();

            if (identificacao != null &&
                bolasEncaçapadas.Contains(identificacao))
            {
                continue;
            }

            if (bola.IsMoving)
                return true;
        }

        return false;
    }

    // Processa todas as bolas que caíram depois que a física terminou.
    
    private void FinalizarTacada()
    {
        tacadaEmAndamento = false;
        tempoSemMovimento = 0f;

        bool encaçapouBolaBranca = false;
        bool encaçapouBolaPreta = false;
        bool encaçapouBolaDoProprioGrupo =   false;

        foreach (Ball bola in bolasEncaçapadas)
        {
            if (bola == null)
                continue;

            if (bola.IsCueBall())
            {
                encaçapouBolaBranca = true;
                continue;
            }

            if (bola.Is8Ball())
            {
                encaçapouBolaPreta = true;
                continue;
            }

            if (bola.IsSolid())
            {
                ProcessarBolaColorida(bola, GrupoBolas.Lisas);
            }
            else if (bola.IsStriped())
            {
                ProcessarBolaColorida(bola, GrupoBolas.Listradas);
            }

            if (GrupoDoJogadorAtual() == GrupoBolas.Lisas &&
            bola.IsSolid())
            {
                encaçapouBolaDoProprioGrupo = true;
            }
            else if (GrupoDoJogadorAtual() == GrupoBolas.Listradas && bola.IsStriped())
            {
                encaçapouBolaDoProprioGrupo = true;
            }
        }

        // Destrói somente as bolas coloridas comuns.
        foreach (Ball bola in bolasEncaçapadas)
        {
            if (bola == null)
                continue;

            if (!bola.IsCueBall() && !bola.Is8Ball())
            {
                Destroy(bola.gameObject);
            }
        }

        // A bola 8 é verificada antes de ser destruída.
        if (encaçapouBolaPreta)
        {
            VerificarBolaPreta(encaçapouBolaBranca);
            return;
        }

        if (encaçapouBolaBranca)
        {
            ReposicionarBolaBranca();
            RodadaProximoJogador();
        }
        else if             (!encaçapouBolaDoProprioGrupo)
        {
            RodadaProximoJogador();
        }

        AtualizarInterface();
        TrocarParaCameraDeMira();
    }

    // Define os grupos e atualiza a quantidade de bolas.
    
    private void ProcessarBolaColorida(Ball bola, GrupoBolas grupo)
    {
        // Os grupos são definidos na primeira bola colorida
        // encaçapada legalmente, para o jogador que está na vez.
        if (grupoPlayer1 == GrupoBolas.Nenhum &&
        grupoPlayer2 == GrupoBolas.Nenhum)
        {
            if (playerAtual == PlayerAtual.Player1)
            {
                grupoPlayer1 = grupo;
                grupoPlayer2 = grupo == GrupoBolas.Lisas ? GrupoBolas.Listradas : GrupoBolas.Lisas;
            }
            else
            {
                grupoPlayer2 = grupo;
                grupoPlayer1 = grupo == GrupoBolas.Lisas ? GrupoBolas.Listradas : GrupoBolas.Lisas;
            }
        }

        // Atualiza a quantidade de bolas do grupo encaçapado.
        if (grupo == grupoPlayer1)
        {
            restantePlayer1--;
        }
        else if (grupo == grupoPlayer2)
        {
            restantePlayer2--;
        }
    }

    // Retorna o grupo do jogador que está jogando.
    private GrupoBolas GrupoDoJogadorAtual()
    {
        return playerAtual == PlayerAtual.Player1
            ? grupoPlayer1
            : grupoPlayer2;
    }

    // Verifica se o jogador pode encaçapar a bola 8.
    private void VerificarBolaPreta(bool houveFalta)
    {
        int bolasRestantes = playerAtual == PlayerAtual.Player1
            ? restantePlayer1
            : restantePlayer2;

        if (bolasRestantes == 0 && !houveFalta)
        {
            Ganhar(NomeJogadorAtual());
        }
        else
        {
            Perder(
                NomeJogadorAtual() +
                " encaçapou a bola 8 antes de eliminar seu grupo e perdeu!"
            );
        }
    }

    // Reposiciona a bola branca depois de uma falta.
    
    // Reposiciona a bola branca depois de uma falta.
    private void ReposicionarBolaBranca()
    {
        BallController[] bolas =
            Object.FindObjectsByType<BallController>();

        foreach (BallController controlador in bolas)
        {
            Ball bola = controlador.GetComponent<Ball>();

            if (bola == null || !bola.IsCueBall())
            continue;

            // Para completamente a bola.
            controlador.StopBall();

            // Retorna a bola à posição inicial configurada.
            controlador.transform.position = posicaoInicial.position;

            // Reativa todos os colisores, inclusive os filhos.
            Collider[] colisores = controlador.GetComponentsInChildren<Collider>(true);

            foreach (Collider colisor in colisores)
            {
                colisor.enabled = true;
            }

            // Reativa todos os elementos visuais.
            Renderer[] visuais = controlador.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer visual in visuais)
            {
                visual.enabled = true;
            }

            // Garante que o objeto esteja ativo.
            controlador.gameObject.SetActive(true);

            // Atualiza a física após alterar a posição.
            Physics.SyncTransforms();

            return;
        }

        Debug.LogError("Não foi possível encontrar a bola branca.");
    }


    // Alterna entre os jogadores.
    private void RodadaProximoJogador()
    {
        playerAtual = playerAtual == PlayerAtual.Player1
            ? PlayerAtual.Player2
            : PlayerAtual.Player1;

        AtualizarInterface();
    }

    private string NomeJogadorAtual()
    {
        return playerAtual == PlayerAtual.Player1
            ? "Player 1"
            : "Player 2";
    }

    // Atualiza os textos da interface.
    private void AtualizarInterface()
    {
        if (player1TextoBola != null)
        {
            player1TextoBola.text =
                "Player 1: " + restantePlayer1 + " bolas restantes";
        }

        if (player2TextoBola != null)
        {
            player2TextoBola.text =
                "Player 2: " + restantePlayer2 + " bolas restantes";
        }

        if (turnoAtualPlayer != null)
        {
            turnoAtualPlayer.text =
                "Turno atual: " + NomeJogadorAtual();
        }
    }

    // Exibe a mensagem de derrota.
    private void Perder(string texto)
    {
        partidaFinalizada = true;

        if (mensagem != null)
        {
            mensagem.gameObject.SetActive(true);
            mensagem.text = texto;
        }

        if (botaoReiniciar != null)
            botaoReiniciar.SetActive(true);
    }

    // Exibe a mensagem de vitória.
    private void Ganhar(string jogador)
    {
        partidaFinalizada = true;

        if (mensagem != null)
        {
            mensagem.gameObject.SetActive(true);
            mensagem.text = jogador + " ganhou!";
        }

        if (botaoReiniciar != null)
            botaoReiniciar.SetActive(true);
    }

    // Alterna as câmeras.
    public void TrocarCameras()
    {
        if (cueStickCamera == null || acimaDaCabeca == null)
            return;

        bool cameraDeMiraAtiva = cueStickCamera.enabled;

        cueStickCamera.enabled = !cameraDeMiraAtiva;
        acimaDaCabeca.enabled = cameraDeMiraAtiva;
    }

    // Garante que a câmera de mira esteja ativa.
    private void TrocarParaCameraDeMira()
    {
        if (cueStickCamera == null || acimaDaCabeca == null)
            return;

        cueStickCamera.enabled = true;
        acimaDaCabeca.enabled = false;
    }

    // Botão de reiniciar.
    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void OnDestroy()
    {
        // Remove as inscrições nos eventos das caçapas.
        PocketDetector[] caçapas =
        Object.FindObjectsByType<PocketDetector>();

        foreach (PocketDetector caçapa in caçapas)
        {
            caçapa.OnBallPocketed -= RegistrarBolaEncaçapada;
        }
    }
}
