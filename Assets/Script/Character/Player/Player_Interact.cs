using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Interact : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Player_Controller playerController;
    [SerializeField] private Interact_Prompt interactPrompt;

    [Header("Player Attributes")]
    [SerializeField] private float interactRadius = 1f;

    private IInteractable interact;

    private void Update()
    {
        interact = null;

        Interact_Prompt foundPrompt = null;

        if (!playerController.ControlLocked) 
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRadius, LayerMask.GetMask("Interactable"));
            if (hit != null && hit.TryGetComponent(out IInteractable target) && target.CanInteract) 
            {
                interact = target;
                foundPrompt = hit.GetComponentInChildren<Interact_Prompt>();
            }            
        }

        if (foundPrompt != interactPrompt) 
        {
            if (interactPrompt)
            {
                interactPrompt.Show(false);
            }

            if (foundPrompt) 
            {
                foundPrompt.Show(true);
            }

            interactPrompt = foundPrompt;
        }

        if (interact != null && interactAction.action.WasPressedThisFrame()) 
        {
            interact.Interact(gameObject);
        }
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();
        if (interactPrompt)
        {
            interactPrompt.Show(false);
        }
        interactPrompt = null;
    }

}
