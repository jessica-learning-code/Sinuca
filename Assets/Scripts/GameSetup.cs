
using UnityEngine;
using System.Collections.Generic;

public class GameSetup : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform cueBallPosition;
    [SerializeField] private Transform headBallPosition;

    [Header("Configuração do triângulo")]
    [SerializeField] private float spacingMultiplier = 1.01f;

    private float ballDiameter;

    private void Start()
    {
        if (ballPrefab == null || cueBallPosition == null || headBallPosition == null)
        {
            Debug.LogError("Configure todas as referências do GameSetup!");
            return;
        }

        CalcularDiametro();
        PlaceAllBalls();
    }

    // Calcula o diâmetro real da bola.
    private void CalcularDiametro()
    {
        SphereCollider sphere = ballPrefab.GetComponent<SphereCollider>();

        if (sphere == null)
        {
            Debug.LogError("O prefab Pool Ball precisa ter Sphere Collider!");
            return;
        }

        Vector3 escala = ballPrefab.transform.localScale;

        float maiorEscala = Mathf.Max(
            Mathf.Abs(escala.x),
            Mathf.Abs(escala.y),
            Mathf.Abs(escala.z)
        );

        float raio = sphere.radius * maiorEscala;

        ballDiameter = raio * 2f * spacingMultiplier;
    }

    // Posiciona a bola branca e monta o triângulo.
    private void PlaceAllBalls()
    {
        PlaceCueBall();
        PlaceRack();
    }

    // Cria a bola branca.
    private void PlaceCueBall()
    {
        GameObject ball = Instantiate(
            ballPrefab,
            cueBallPosition.position,
            Quaternion.identity
        );

        Ball ballScript = ball.GetComponent<Ball>();

        if (ballScript != null)
        {
            ballScript.MakeCueBall();
        }
        else
        {
            Debug.LogError("O prefab não possui o script Ball!");
        }
    }

    // Monta as 15 bolas numeradas.
    private void PlaceRack()
    {
        List<int> numbers = new List<int>();

        // Adiciona todas as bolas, exceto a preta.
        for (int i = 1; i <= 15; i++)
        {
            if (i != 8)
            {
                numbers.Add(i);
            }
        }

        // Escolhe uma bola sólida e uma listrada para os cantos.
        int solidCorner = Random.Range(1, 8);
        int stripedCorner = Random.Range(9, 16);

        numbers.Remove(solidCorner);
        numbers.Remove(stripedCorner);

        // Embaralha as demais bolas.
        for (int i = 0; i < numbers.Count; i++)
        {
            int randomIndex = Random.Range(i, numbers.Count);

            int temporary = numbers[i];
            numbers[i] = numbers[randomIndex];
            numbers[randomIndex] = temporary;
        }

        int nextNumberIndex = 0;

        // Monta as cinco fileiras do triângulo.
        for (int row = 0; row < 5; row++)
        {
            for (int column = 0; column <= row; column++)
            {
                Vector3 position = GetBallPosition(row, column);

                int number;

                // A bola 8 fica no centro do triângulo.
                if (row == 2 && column == 1)
                {
                    number = 8;
                }
                // Um canto da última fileira recebe uma sólida.
                else if (row == 4 && column == 0)
                {
                    number = solidCorner;
                }
                // O outro canto recebe uma listrada.
                else if (row == 4 && column == 4)
                {
                    number = stripedCorner;
                }
                else
                {
                    number = numbers[nextNumberIndex];
                    nextNumberIndex++;
                }

                PlaceNumberedBall(position, number);
            }
        }

        Debug.Log("Triângulo montado com 15 bolas numeradas.");
    }

    // Calcula a posição de cada bola respeitando a orientação do marcador.
    private Vector3 GetBallPosition(int row, int column)
    {
        Vector3 forwardDirection = headBallPosition.forward;
        Vector3 sideDirection = headBallPosition.right;

        float horizontalOffset = (column - row / 2f) * ballDiameter;

        Vector3 position =
            headBallPosition.position +
            forwardDirection * (row * ballDiameter) +
            sideDirection * horizontalOffset;

        return position;
    }

    // Instancia uma bola e configura seu número.
    private void PlaceNumberedBall(Vector3 position, int number)
    {
        GameObject ball = Instantiate(
            ballPrefab,
            position,
            Quaternion.identity
        );

        Ball ballScript = ball.GetComponent<Ball>();

        if (ballScript != null)
        {
            ballScript.SetupBall(number);
        }
        else
        {
            Debug.LogError("A bola criada não possui o script Ball!");
        }
    }
}
