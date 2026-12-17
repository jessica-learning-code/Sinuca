using UnityEngine;
using UnityEngine.SceneManagement;

public class Botao : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Cena2");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void QuitGame()
    {   
        Debug.Log("Saiu do jogo!");
        Application.Quit();
    }
}


