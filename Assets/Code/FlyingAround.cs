
using UnityEngine;

public class DroneCircle : MonoBehaviour
{
    [Header("Circle Settings")]
    public float circleRadius = 4f;
    public float circleSpeed = 20f;
    public float flightHeight = 5f;

    private Vector3 centre;
    private float angle;

    void Start()
    {
        centre = transform.position;
        angle = 0f;
    }

    void Update()
    {
        angle += circleSpeed * Time.deltaTime;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * circleRadius;
        float z = Mathf.Sin(angle * Mathf.Deg2Rad) * circleRadius;

        Vector3 targetPosition = centre + new Vector3(
            x,
            flightHeight,
            z
        );

        transform.position = targetPosition;

        Vector3 direction = new Vector3(
            -Mathf.Sin(angle * Mathf.Deg2Rad),
            0,
            Mathf.Cos(angle * Mathf.Deg2Rad)
        );

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
