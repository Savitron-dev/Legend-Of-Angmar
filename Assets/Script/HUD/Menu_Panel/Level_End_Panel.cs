 using UnityEngine;
using UnityEngine.EventSystems;

public class Level_End_Panel : Menu_Panel
{
    private string nextSceneName;

    public void Show(string nextScene, Player_Controller playerController) 
    {
        nextSceneName = nextScene;
        playerController.ControlLocked = true;

        Open();

    }


    public void OnNextLevel() 
    {
        levelManager.LoadNextLevel(nextSceneName);
    }

}
