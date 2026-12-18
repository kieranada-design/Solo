using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    
    
    public void PlayGame()
    {
            SceneManager.LoadScene("GameScene"); //This is called from a button in the main menu to start the game
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");   //This is called from a button at the end of the game to go back to the main menu
    }

}
