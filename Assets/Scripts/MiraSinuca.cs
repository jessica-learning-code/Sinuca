using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class MiraSinuca : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private LineRenderer linha;

    [Header("Configuração da mira")]
    [SerializeField] private float distanciaMaxima = 10f;

    // Altura da linha em relação ao centro da bola.
    // Evita que a linha fique escondida dentro da mesa.
    [SerializeField] private float alturaLinha = 0.05f;

    // Raio aproximado da bola branca.
    // Utilizado para iniciar o Raycast fora da própria bola.
    [SerializeField] private float raioBola = 0.5f;

    [SerializeField] private float distanciaInicial = 0.02f;

    [Header("Camadas que a mira pode detectar")]
    [SerializeField] private LayerMask camadasDetectaveis = ~0;

    // Referência à bola branca.
    private Transform bolaBranca;

    // Referência à câmera que controla a direção da tacada.
    private Transform cameraMira;

    private void Awake()
    {
        // Busca o LineRenderer no próprio objeto.
        if (linha == null)
        {
            linha = GetComponent<LineRenderer>();
        }

        // A mira começa desligada.
        linha.enabled = false;

        // A linha terá somente dois pontos:
        // início e fim da trajetória.
        linha.positionCount = 2;

        // As posições serão calculadas no espaço 3D.
        linha.useWorldSpace = true;
    }

    private void Update()
    {
        // Não desenha a trajetória se a mira estiver desligada.
        if (!linha.enabled)
            return;

        // Verifica se as referências foram configuradas.
        if (bolaBranca == null || cameraMira == null)
        {
            linha.enabled = false;
            return;
        }

        AtualizarMira();
    }

    // Recebe as referências necessárias para desenhar a mira.
    public void ConfigurarMira(
        Transform bola,
        Transform camera
    )
    {
        bolaBranca = bola;
        cameraMira = camera;
    }

    // Liga ou desliga a trajetória.
    public void AtivarMira(bool ativar)
    {
        if (linha != null)
        {
            linha.enabled = ativar;
        }
    }

    private void AtualizarMira()
    {
        // Obtém a direção para a qual a câmera está olhando.
        Vector3 direcao = cameraMira.forward;

        // Remove a inclinação vertical.
        // A bola deve se movimentar sobre a superfície da mesa.
        direcao.y = 0f;
        direcao.Normalize();

        // Define o início visual da linha.
        Vector3 inicio =
            bolaBranca.position +
            Vector3.up * alturaLinha;

        // O Raycast começa um pouco à frente da bola branca,
        // evitando detectar o próprio colisor dela.
        Vector3 origemRaycast =
            bolaBranca.position +
            direcao * (raioBola + distanciaInicial) +
            Vector3.up * alturaLinha;

        Vector3 fim;

        // Verifica se existe alguma bola ou objeto
        // no caminho da trajetória.
        if (Physics.Raycast(
            origemRaycast,
            direcao,
            out RaycastHit hit,
            distanciaMaxima,
            camadasDetectaveis,
            QueryTriggerInteraction.Ignore))
        {
            // Se encontrar um objeto, a linha termina nele.
            fim = hit.point;
        }
        else
        {
            // Caso não encontre nada, utiliza a distância máxima.
            fim = origemRaycast + direcao * distanciaMaxima;
        }

        // Atualiza os dois pontos da linha.
        linha.SetPosition(0, inicio);
        linha.SetPosition(1, fim);
    }
}
