
using UnityEngine;

public class RobotPartsController : MonoBehaviour
{
    [Header("Robot Parts")]
    public Transform legsPart;
    public Transform robotHead;

    [Header("Player")]
    public Transform player;

    [Header("Settings")]
    public float rotationSpeed = 8f;
    public float headTurnSpeed = 5f;

    private CharacterController controller;
    private Quaternion originalLegRotation;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (legsPart != null)
            originalLegRotation = legsPart.localRotation;
    }

    void Update()
    {
        RotateLegs();
        LookAtPlayer();
    }

    void RotateLegs()
    {
        if (legsPart == null || controller == null)
            return;

        bool moving = controller.velocity.magnitude > 0.1f;

        Quaternion targetRotation = moving
            ? originalLegRotation * Quaternion.Euler(0, 180, 0)
            : originalLegRotation;

        legsPart.localRotation = Quaternion.Slerp(
            legsPart.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void LookAtPlayer()
    {
        if (robotHead == null || player == null)
            return;

        Vector3 direction =
            player.position - robotHead.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion target = Quaternion.LookRotation(direction);

        robotHead.rotation = Quaternion.Slerp(
            robotHead.rotation,
            target,
            headTurnSpeed * Time.deltaTime
        );
    }
}
