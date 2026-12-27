using UnityEngine;

public class Level_End : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private string nextSceneName;

    [Header("Components")]
    [SerializeField] private Level_Manager_Panel levelManagerPanel;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) 
        {
            return;
        }

        Rigidbody2D body = collision.attachedRigidbody;

        if (body == null || !body.TryGetComponent(out Player_Controller playerController)) 
        {
            return;
        }

        triggered = true;
        levelManagerPanel.Show(nextSceneName, playerController);

    }

}
