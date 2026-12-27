using UnityEngine;
using UnityEngine.SceneManagement;

public class Level_Manager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private string mainMenuName;


    public void LoadScene(string sceneName) 
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void PauseLevel()
    {
        Time.timeScale = 0f;    
    }
    
    public void ContinueLevel()
    {
        Time.timeScale = 1f;    
    }

    public void LoadNextLevel(string sceneName)
    {
        Game_Session.GoldAtLevelStart = Game_Session.Gold;
        LoadScene(sceneName);
    }

    public void RestartLevel() 
    {
        Game_Session.Gold = Game_Session.GoldAtLevelStart;
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu() 
    {
        Game_Session.Gold = Game_Session.GoldAtLevelStart;
        LoadScene(mainMenuName);
    }

}
