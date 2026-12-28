using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class Game_Over_Panel : Menu_Panel
{
    [Header("Components")]
    [SerializeField] private Player_Controller playerController;
    [SerializeField] private Health health;
    [SerializeField] private float showDelay = 1.5f;


    private void HandleDied() 
    {
        playerController.ControlLocked = true;
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay() 
    {
        yield return new WaitForSeconds(showDelay);

        Open();
    }

    private void OnEnable()
    {
        health.OnDied += HandleDied;
    }

    private void OnDisable()
    {
        health.OnDied -= HandleDied;
    }

}
