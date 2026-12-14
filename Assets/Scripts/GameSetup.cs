using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSetup : MonoBehaviour
{
    private float ballRadius;
    private float ballDiameter;
    private float ballDiameterWithBuffer;

    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform cueBallPosition;
    [SerializeField] private Transform headBallPosition;

    void Start()
    {
        if (ballPrefab == null ||
            cueBallPosition == null ||
            headBallPosition == null)
        {
            Debug.LogError("GameSetup precisa de todas as referências.", this);
            return;
        }

        SphereCollider sphereCollider =
            ballPrefab.GetComponent<SphereCollider>();

        if (sphereCollider == null)
        {
            Debug.LogError("O prefab precisa ter um SphereCollider.", ballPrefab);
            return;
        }

        // Considera a escala real do prefab.
        Vector3 scale = ballPrefab.transform.lossyScale;

        float largestScale = Mathf.Max(
            Mathf.Abs(scale.x),
            Mathf.Abs(scale.y),
            Mathf.Abs(scale.z)
        );

        ballRadius = sphereCollider.radius * largestScale;

        ballDiameter = ballRadius * 2f;

        ballDiameterWithBuffer = ballDiameter;

        PlaceAllBalls();
    }

    void PlaceAllBalls()
    {
        PlaceCueBall();
        PlaceRandomBalls();
    }

    void PlaceCueBall()
    {
        // A bola branca continua usando sua própria referência.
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
    }

    void PlaceEightBall(Vector3 position)
    {
        GameObject ball = Instantiate(
            ballPrefab,
            position,
            Quaternion.identity
        );

        Ball ballScript = ball.GetComponent<Ball>();

        if (ballScript != null)
        {
            ballScript.MakeEightBall();
        }
    }

    void PlaceRandomBalls()
    {
        int ballsInThisRow = 1;

        // Usa a posição e a orientação do RedBallPos.
        Vector3 firstInRowPosition = headBallPosition.position;
        Vector3 currentPosition = firstInRowPosition;

        // Direções locais do objeto transformadas para o mundo.
        Vector3 rowDirection =
            headBallPosition.TransformDirection(Vector3.right);

        Vector3 nextRowDirection =
            headBallPosition.TransformDirection(Vector3.back);

        Vector3 diagonalDirection =
            headBallPosition.TransformDirection(Vector3.left);

        int[] ballNumbers = new int[15];

        // Bola 8 no centro.
        ballNumbers[4] = 8;

        // Uma lisa e uma listrada nos cantos traseiros.
        int rearSolidNumber = Random.Range(1, 8);
        int rearStripedNumber = Random.Range(9, 16);

        ballNumbers[10] = rearSolidNumber;
        ballNumbers[14] = rearStripedNumber;

        List<int> remainingNumbers = new List<int>();

        for (int number = 1; number <= 15; number++)
        {
            if (number != 8 &&
                number != rearSolidNumber &&
                number != rearStripedNumber)
            {
                remainingNumbers.Add(number);
            }
        }

        // Embaralha as bolas restantes.
        for (int i = remainingNumbers.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temporaryNumber = remainingNumbers[i];

            remainingNumbers[i] = remainingNumbers[randomIndex];

            remainingNumbers[randomIndex] = temporaryNumber;
        }

        int nextNumberIndex = 0;
        int positionIndex = 0;

        // Cria as cinco fileiras da formação triangular.
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < ballsInThisRow; j++)
            {
                int number;

                if (positionIndex == 4)
                {
                    number = 8;
                }
                else if (positionIndex == 10)
                {
                    number = rearSolidNumber;
                }
                else if (positionIndex == 14)
                {
                    number = rearStripedNumber;
                }
                else
                {
                    number = remainingNumbers[nextNumberIndex];
                    nextNumberIndex++;
                }

                if (number == 8)
                {
                    PlaceEightBall(currentPosition);
                }
                else
                {
                    PlaceNumberedBall(number, currentPosition);
                }

                positionIndex++;

                // Distribui as bolas acompanhando a rotação do RedBallPos.
                currentPosition += rowDirection * ballDiameterWithBuffer;
            }

            // Desloca para a próxima fileira respeitando a orientação do objeto.
            firstInRowPosition +=
                nextRowDirection * (Mathf.Sqrt(3) * ballRadius)
                + diagonalDirection * ballRadius;

            currentPosition = firstInRowPosition;

            ballsInThisRow++;
        }
    }

    void PlaceNumberedBall(int number, Vector3 position)
    {
        GameObject ball = Instantiate(
            ballPrefab,
            position,
            Quaternion.identity
        );

        Ball ballScript = ball.GetComponent<Ball>();

        if (ballScript != null)
        {
            ballScript.BallSetup(number);
        }
    }
}
