
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RooftopEnemyAI : MonoBehaviour
{
    public Transform player;

    public float chaseSpeed = 5f;
    public float rotationSpeed = 360f;
    public float gravity = -20f;
    public float stopDistance = 1.5f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (player == null)
            return;

        // Find direction towards player
        Vector3 direction = player.position - transform.position;

        // Ignore height difference
        direction.y = 0f;

        float distance = direction.magnitude;

        // Rotate towards player
        if (distance > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction.normalized);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // Chase player
        Vector3 movement = Vector3.zero;

        if (distance > stopDistance)
        {
            movement = direction.normalized * chaseSpeed;
        }

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }
}
