using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [Header("Chest Components")]
    [SerializeField] private Enemy_Drop enemyDrop;
    [SerializeField] private Animator animator;


    [Header("Chest Attributes")]
    [SerializeField] private float dropDelay = 0.3f;
    

    private bool isOpened;

    public bool CanInteract => !isOpened;

    public void Interact(GameObject interactor) 
    {
        if (isOpened)
        {
            return;
        }

        isOpened = true;

        animator.Play("Open");

        StartCoroutine(DropAfterDelay());
    }

    public IEnumerator DropAfterDelay() 
    {
        yield return new WaitForSeconds(dropDelay);
        enemyDrop.Drop();
    }
}
