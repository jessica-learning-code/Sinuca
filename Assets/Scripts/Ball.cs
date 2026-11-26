using UnityEngine;

public class Ball : MonoBehaviour
{
    private bool isRed; // É uma bola vermelha
    private bool is8Ball = false; // É uma bola 8, inicialmente começada com false
    private bool isCueBall = false; //

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool IsBallRed() // Método para caso a bola seja vermelha, vai retornar um isRed(é vermelho)
    {
        return isRed;
    }

    public bool IsCueBall()
    {
        return isCueBall;
    }

    public bool Is8Ball()
    {
        return is8Ball;
    }
    private void BallSetup(bool red) // Método para conferir se é uma bola vermelha ou não
    {
        isRed = red;

        if(isRed)
        {
            GetComponent<Renderer>().material.color = Color.red;
        }
        else
        {
            GetComponent<Renderer>().material.color = Color.blue;
        }
    }

    private void MakeCueBall() // 
    {
        isCueBall = true;
    }

    private void Make8Ball() // Metodo para casa=o a bola seja a 8 torna a variavel verdadeira
    {
        is8Ball = true;
        GetComponent<Renderer>().material.color = Color.black;
    }
}
