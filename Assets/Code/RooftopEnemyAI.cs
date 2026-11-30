
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RooftopEnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseSpeed = 5f;
    public float rotationSpeed = 360f;
    public float gravity = -20f;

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

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        Debug.DrawLine(
            transform.position,
            player.position,
            Color.red
        );

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = direction * chaseSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }
}
