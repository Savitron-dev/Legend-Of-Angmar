using UnityEngine;
using UnityEngine.EventSystems;

public abstract class Menu_Panel : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] protected GameObject panel;
    [SerializeField] protected GameObject firstSelected;
    [SerializeField] protected Level_Manager levelManager;


    public bool IsOpened => panel.activeSelf;


    protected virtual void Update()
    {
        if (IsOpened && EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    protected void Open(bool freeze = true) 
    {
        if (freeze) 
        {
            Time.timeScale = 0f;
        }

        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstSelected);

    }

    protected void Close() 
    {
        panel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);

    }

    public void OnRestart()
    {
        levelManager.RestartLevel();
    }

    public void OnMainMenu()
    {
        levelManager.LoadMainMenu();
    }

}
