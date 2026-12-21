using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Interact : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private Player_Controller playerController;

    [Header("Player Attributes")]
    [SerializeField] private float interactRadius = 1f;

    private IInteractable interact;

    private void Update()
    {
        interact = FindInteractable();

        if (playerController.ControlLocked || interact == null) 
        {
            return;
        }

        if (interactAction.action.WasPressedThisFrame()) 
        {
            interact.Interact(gameObject);
        }
    }

    private IInteractable FindInteractable() 
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRadius, LayerMask.GetMask("Interactable"));
        if (hit != null && hit.TryGetComponent(out IInteractable target) && target.CanInteract) 
        {
            return target;
        }
        return null;
    }

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.Disable();        
    }

}
