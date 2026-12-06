using System.Collections;
using UnityEngine;

public class Player_Respawn : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Player_Controller player_Controller;
    [SerializeField] private Transform groundCheck;

    [Header("Respawn Attributes")]
    [SerializeField] private float edgeCheckOffset = 0.5f;
    [SerializeField] private float edgeCheckDistance = 0.6f;
    [SerializeField] private float hazardCheckRadius = 1.5f;
    [SerializeField] private float respawnLockTime = 0.4f;

    private Vector2 lastSafePosition;
    private bool isRespawning;

    private void Start()
    {
        lastSafePosition = rb.position;
    }

    private void FixedUpdate()
    {
        UpdateSafePosition();
    }

    private void UpdateSafePosition()
    {
        if (isRespawning || !player_Controller.IsGrounded) return;

        if (HasGroundOnBothSides() && !IsHazardNearby())
            lastSafePosition = rb.position;
    }

    private bool HasGroundOnBothSides()
    {
        Vector2 origin = groundCheck.position;
        bool left = Physics2D.Raycast(origin + Vector2.left * edgeCheckOffset, Vector2.down, edgeCheckDistance, LayerMask.GetMask("Ground"));
        bool right = Physics2D.Raycast(origin + Vector2.right * edgeCheckOffset, Vector2.down, edgeCheckDistance, LayerMask.GetMask("Ground"));
        return left && right;
    }

    private bool IsHazardNearby()
    {
        return Physics2D.OverlapCircle(rb.position, hazardCheckRadius, LayerMask.GetMask("Hazard")) != null;
    }

    public void Respawn()
    {
        if (isRespawning) return; // ignore repeat triggers while already respawning
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        player_Controller.ControlLocked = true;

        rb.linearVelocity = Vector2.zero;
        rb.position = lastSafePosition;
        transform.position = lastSafePosition; // so triggers and the camera see the new spot immediately

        yield return new WaitForSeconds(respawnLockTime);

        player_Controller.ControlLocked = false;
        isRespawning = false;
    }

}
