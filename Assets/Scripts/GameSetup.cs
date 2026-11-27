using UnityEngine;

public class GameSetup : MonoBehaviour
{
    int redBallRemaining = 7;
    int blueBallRemaining = 7;
    int greenBallRemaining = 7;
    float ballRadius;
    float ballDiameter;

    [SerializeField] GameObject ballPrefab;
    [SerializeField] Transform cueBallPosition;
    [SerializeField] Transform headBallPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballRadius = ballPrefab.GetComponent<SphereCollider>().radius * 100f;
        ballDiameter = ballRadius * 2f;

        PlaceAllBalls();
    }

   void PlaceAllBalls()
    {
        PlaceCueBall();
        PlaceRandomBall();
    }

    void PlaceCueBall()
    {
        GameObject ball = Instantiate(ballPrefab, cueBallPosition.position, Quaternion.identity);
        ball.GetComponent<Ball>().MakeCueBall();    
    }

    void PlaceEightBall(Vector3 position)
    {
        GameObject ball = Instantiate(ballPrefab, position, Quaternion.identity);
        ball.GetComponent<Ball>().Make8Ball();
    }

    void PlaceRandomBall()
    {
        int numInThisRom = 1;
        int rand;

        Vector3 firstInRomPosition = headBallPosition.position;
        Vector3 currentPosition = firstInRomPosition;

        void PlaceRedBall(Vector3 position)
        {
            GameObject ball = Instantiate(ballPrefab, position, Quaternion.identity);
            ball.GetComponent<Ball>().BallSetup(true);
            redBallRemaining--;
        }

        void PlaceBlueBall(Vector3 position)
        {
            GameObject ball = Instantiate(ballPrefab, position, Quaternion.identity);
            ball.GetComponent<Ball>().BallSetup(false);
            blueBallRemaining--;
        }

        for(int i = 0; i < 5; i++)
        {
            for(int j = 0; j < numInThisRom; j++)
            {
                if(i == 2 && j ==1)
                {
                    PlaceEightBall(currentPosition);
                }
                else if(redBallRemaining > 0 && blueBallRemaining > 0)
                {
                    rand = Random.Range(0, 2);
                    if(rand == 0)
                    {
                        PlaceRedBall(currentPosition);
                    }
                    else
                    {
                        PlaceBlueBall(currentPosition);
                    }
                }
                else if(redBallRemaining > 0)
                {
                    PlaceRedBall(currentPosition);
                }
                else
                {
                    PlaceBlueBall(currentPosition);
                }

                currentPosition += new Vector3(1, 0, 0).normalized * ballDiameter;
            }

            firstInRomPosition += new Vector3(-1, 0, -1).normalized * ballDiameter;
            currentPosition = firstInRomPosition;
            numInThisRom++;
        }
    }
}
