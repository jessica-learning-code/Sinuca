using UnityEngine;
using UnityEngine.SceneManagement;

public class Botao : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Cena2");
    }
    
    public void QuitGame()
    {   
        Debug.Log("Saiu do jogo!");
        Application.Quit();
    }
}


