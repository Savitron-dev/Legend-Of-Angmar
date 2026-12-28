using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Pause_Panel : Menu_Panel
{
    [Header("Components")]
    [SerializeField] private InputActionReference pauseAction;    
    [SerializeField] private Player_Controller playerController;
    [SerializeField] private Health health;



    private bool isPaused;
    private bool wasLocked;

    protected override void Update()
    {
        base.Update();

        if (pauseAction.action.WasPressedThisFrame()) 
        {
            if (isPaused)
            {
                OnResume();
            }
            else 
            {
                TogglePause();
            }
        }

    }

    public void TogglePause() 
    {

        if (Time.timeScale == 0f || health.IsDead) // If another Menu frozed the Game OR Player is dead
        {
            return;
        }

        isPaused = true;
        wasLocked = playerController.ControlLocked; //To save the controller state, if another Menu already locked the controller
        playerController.ControlLocked = true;

        Open();

    }

    public void OnResume() 
    {
        if (!isPaused) 
        {
            return;
        }

        isPaused = false;
        Close();
        Time.timeScale = 1f;

        StartCoroutine(RestoreControlNextFrame()); //Stops from jump on Resume through gamepad

    }

    private IEnumerator RestoreControlNextFrame() 
    {
        yield return null;
        playerController.ControlLocked = wasLocked;
    }


    private void OnEnable()
    {
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        pauseAction.action.Disable();
    }
}
