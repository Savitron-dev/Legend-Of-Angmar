using UnityEngine;

public class Moving_Platform : MonoBehaviour
{
    [Header("Platform Components")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Platform Attributes")]
    [SerializeField] private float moveSpeed = 2f;


    private Vector3 nextPosition;


    private void Start()
    {
        nextPosition = pointB.transform.position;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);

        if (transform.position == nextPosition) 
        {
            nextPosition = (nextPosition == pointB.transform.position) ? pointA.transform.position : pointB.transform.position;
        }
    }
}
