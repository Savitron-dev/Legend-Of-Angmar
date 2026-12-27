using System.Collections;
using UnityEngine;

public class Level_End : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float delayBeforeClose = 0.3f;
    [SerializeField] private float delayAfterClose = 0.5f;

    [Header("Components")]
    [SerializeField] private Level_Manager_Panel levelManagerPanel;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject closedSprite;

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

        StartCoroutine(EndSequence(playerController));
    }

    private IEnumerator EndSequence(Player_Controller playerController) 
    {
        playerController.ControlLocked = true;

        if (playerController.TryGetComponent(out Health health) )
        {
            health.Invulnerable = true;
        }

        playerController.TryGetComponent(out SpriteRenderer spriteRenderer);

        yield return new WaitForSeconds(delayBeforeClose);
        //closedSprite.SetActive(true);
        animator.Play("Close");
        yield return null;

        spriteRenderer.enabled = false;

        float clipLength = animator.GetCurrentAnimatorClipInfo(0).Length;

        yield return new WaitForSeconds(clipLength + delayAfterClose);

        levelManagerPanel.Show(nextSceneName, playerController);
    }

}
