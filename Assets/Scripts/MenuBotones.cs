using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuBotones : MonoBehaviour
{
   public void Instrucciones()
    {
        SceneManager.LoadScene("Instrucciones");
    }

    public void Salir()
    {
        Application.Quit();
    }
    public void JugarNaves()
    {
        SceneManager.LoadScene("Game");
    }

}