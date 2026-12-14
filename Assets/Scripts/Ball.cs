
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private int ballNumber = -1;

    private bool isRed;
    private bool is8Ball = false;
    private bool isCueBall = false;

    // Impede que a mesma bola seja registrada mais de uma vez
    // enquanto estiver dentro do colisor da caçapa.
    private bool hasBeenPocketed = false;

    [SerializeField] private Material[] numberedBallMaterials = new Material[16];

    private Rigidbody rb;
    private Renderer ballRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();

        if (rb != null)
        {
            // Reduz a resistência ao movimento.
            rb.linearDamping = 0.40f;

            // Mantém a resistência à rotação.
            rb.angularDamping = 0.50f;
        }
    }

    private void FixedUpdate()
    {
        if (rb != null && rb.linearVelocity.y > 0)
        {
            Vector3 newVelocity = rb.linearVelocity;
            newVelocity.y = 0f;
            rb.linearVelocity = newVelocity;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se a bola já foi encaçapada ou se o objeto
        // que ela encontrou não pertence a uma caçapa.
        if (hasBeenPocketed || !IsPocketTrigger(other))
        {
            return;
        }

        // Verifica se existe um GameManager na cena.
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado na cena.", this);
            return;
        }

        // Impede que a mesma bola seja registrada novamente.
        hasBeenPocketed = true;

        // Informa ao GameManager que a bola entrou na caçapa.
        GameManager.Instance.RegisterPocketedBall(this);
    }

    private bool IsPocketTrigger(Collider other)
    {
        // Somente colisores configurados como Trigger podem
        // ser considerados caçapas.
        if (!other.isTrigger)
        {
            return false;
        }

        // Percorre a hierarquia para verificar se o colisor
        // está dentro do objeto chamado Pockets.
        Transform current = other.transform;

        while (current != null)
        {
            if (current.name.ToLower() == "pockets")
            {
                return true;
            }

            current = current.parent;
        }

        return false;
    }

    // Permite que a bola branca seja detectada novamente
    // depois de retornar à mesa.
    public void ResetPocketedState()
    {
        hasBeenPocketed = false;
    }

    public bool IsBallRed()
    {
        return isRed;
    }

    public bool IsCueBall()
    {
        return isCueBall;
    }

    public bool IsEightBall()
    {
        return is8Ball;
    }

    public int GetBallNumber()
    {
        return ballNumber;
    }

    public bool IsSolid()
    {
        return ballNumber >= 1 && ballNumber <= 7;
    }

    public bool IsStriped()
    {
        return ballNumber >= 9 && ballNumber <= 15;
    }

    public void BallSetup(int number)
    {
        if (number < 1 || number > 15)
        {
            Debug.LogError("O número da bola deve estar entre 1 e 15.", this);
            return;
        }

        SetBallNumber(number);
    }

    public void MakeCueBall()
    {
        SetBallNumber(0);
    }

    public void MakeEightBall()
    {
        SetBallNumber(8);
    }

    private void SetBallNumber(int number)
    {
        ballNumber = number;

        isCueBall = number == 0;
        is8Ball = number == 8;

        isRed = IsSolid();

        ApplyBallAppearance();
    }

    private void ApplyBallAppearance()
    {
        if (ballRenderer == null)
        {
            ballRenderer = GetComponent<Renderer>();
        }

        if (ballRenderer == null)
        {
            return;
        }

        if (numberedBallMaterials != null &&
            ballNumber >= 0 &&
            ballNumber < numberedBallMaterials.Length &&
            numberedBallMaterials[ballNumber] != null)
        {
            ballRenderer.sharedMaterial = numberedBallMaterials[ballNumber];
            return;
        }

        ballRenderer.material.color = GetFallbackColor();
    }

    private Color GetFallbackColor()
    {
        if (ballNumber == 0)
        {
            return Color.white;
        }

        if (ballNumber == 8)
        {
            return Color.black;
        }

        int colorNumber = ballNumber > 8 ? ballNumber - 8 : ballNumber;

        switch (colorNumber)
        {
            case 1: return new Color(1f, 0.85f, 0f);
            case 2: return Color.blue;
            case 3: return Color.red;
            case 4: return new Color(0.45f, 0.1f, 0.65f);
            case 5: return new Color(1f, 0.4f, 0f);
            case 6: return Color.green;
            case 7: return new Color(0.45f, 0.15f, 0.08f);
            default: return Color.white;
        }
    }
}
