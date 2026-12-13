
using UnityEngine;

public class Ball : MonoBehaviour
{
    [Header("Identificação")]
    [SerializeField] private int ballNumber;

    [Header("Materiais")]
    [SerializeField] private Material cueBallMaterial;
    [SerializeField] private Material eightBallMaterial;

    // Materiais das bolas 1 a 7 e 9 a 15.
    // A bola 8 possui um material separado.
    [SerializeField] private Material[] ballMaterials = new Material[14];

    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer == null)
        {
            Debug.LogError("Mesh Renderer não encontrado na bola: " + gameObject.name);
        }
    }

    // Configura a bola branca.
    public void MakeCueBall()
    {
        ballNumber = 0;
        AplicarMaterial(cueBallMaterial);
    }

    // Configura a bola preta.
    public void Make8Ball()
    {
        ballNumber = 8;
        AplicarMaterial(eightBallMaterial);
    }

    // Configura uma bola numerada.
    public void SetupBall(int number)
    {
        ballNumber = number;

        if (number == 8)
        {
            Make8Ball();
            return;
        }

        if (number < 1 || number > 15)
        {
            Debug.LogError("Número de bola inválido: " + number);
            return;
        }

        // A bola 8 não ocupa posição no array.
        int materialIndex = number < 8 ? number - 1 : number - 2;

        if (ballMaterials == null || materialIndex >= ballMaterials.Length)
        {
            Debug.LogError("Material não configurado para a bola " + number);
            return;
        }

        AplicarMaterial(ballMaterials[materialIndex]);
    }

    // Aplica o material ao modelo da bola.
    private void AplicarMaterial(Material material)
    {
        if (meshRenderer == null || material == null)
        {
            Debug.LogWarning("Não foi possível aplicar o material da bola " + ballNumber);
            return;
        }

        meshRenderer.material = material;
    }

    // Identifica o tipo de bola.
    public bool IsCueBall()
    {
        return ballNumber == 0;
    }

    public bool IsEightBall()
    {
        return ballNumber == 8;
    }

    public bool IsSolid()
    {
        return ballNumber >= 1 && ballNumber <= 7;
    }

    public bool IsStriped()
    {
        return ballNumber >= 9 && ballNumber <= 15;
    }

    public int GetBallNumber()
    {
        return ballNumber;
    }

    // Mantido para compatibilidade com versões anteriores.
    public void BallSetup(bool isSolid)
    {
        Debug.LogWarning("Use SetupBall(int number) para configurar as bolas.");
    }
}