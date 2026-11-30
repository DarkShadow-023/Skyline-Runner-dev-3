
using UnityEngine;

public class RotatePartWhenWalking : MonoBehaviour
{
    public Transform partToRotate;

    public float rotationSpeed = 8f;

    private CharacterController controller;
    private Quaternion originalRotation;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (partToRotate != null)
        {
            originalRotation = partToRotate.localRotation;
        }
    }

    void Update()
    {
        if (partToRotate == null || controller == null)
            return;

        bool isWalking = controller.velocity.magnitude > 0.1f;

        Quaternion targetRotation;

        if (isWalking)
        {
            targetRotation = originalRotation *
                Quaternion.Euler(0, 180, 0);
        }
        else
        {
            targetRotation = originalRotation;
        }

        partToRotate.localRotation = Quaternion.Slerp(
            partToRotate.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
