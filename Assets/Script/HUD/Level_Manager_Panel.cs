 using UnityEngine;
using UnityEngine.EventSystems;

public class Level_Manager_Panel : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Level_Manager levelManager;
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject firstSelected;


    private string nextSceneName;

    public void Show(string nextScene, Player_Controller playerController) 
    {
        nextSceneName = nextScene;
        playerController.ControlLocked = true;
        Time.timeScale = 0f;

        panel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    private void Update()
    {
        if (panel.activeSelf && EventSystem.current.currentSelectedGameObject == null) 
        {
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    public void OnRestart() 
    {
        levelManager.RestartLevel();
    }

    public void OnNextLevel() 
    {
        levelManager.LoadNextLevel(nextSceneName);
    }

    public void OnMainMenu() 
    {
        levelManager.LoadMainMenu(); 
    }

}
