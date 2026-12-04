
using UnityEngine;

public class RobotPartsController : MonoBehaviour
{
    [Header("Robot Parts")]
    public Transform body;
    public Transform robotHead;

    [Header("Body Animation")]
    public float bobSpeed = 2f;
    public float bobAmount = 0.06f;
    public float tiltAmount = 4f;

    [Header("Head Animation")]
    public float headTurnSpeed = 2f;
    public float headTurnAmount = 30f;

    private Vector3 bodyStartPosition;
    private Quaternion bodyStartRotation;
    private Quaternion headStartRotation;

    void Start()
    {
        if (body != null)
        {
            bodyStartPosition = body.localPosition;
            bodyStartRotation = body.localRotation;
        }

        if (robotHead != null)
            headStartRotation = robotHead.localRotation;
    }

    void Update()
    {
        AnimateBody();
        AnimateHead();
    }

    void AnimateBody()
    {
        if (body == null) return;

        float movement = Mathf.Sin(Time.time * bobSpeed);

        // Gentle floating movement
        body.localPosition = bodyStartPosition +
            Vector3.up * movement * bobAmount;

        // Gentle mechanical rocking
        body.localRotation = bodyStartRotation *
            Quaternion.Euler(0, 0, movement * tiltAmount);
    }

    void AnimateHead()
    {
        if (robotHead == null) return;

        float turn = Mathf.Sin(Time.time * headTurnSpeed)
                     * headTurnAmount;

        robotHead.localRotation = headStartRotation *
            Quaternion.Euler(0, turn, 0);
    }
}
