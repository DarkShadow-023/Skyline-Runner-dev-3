
using UnityEngine;

public class RotorSpin : MonoBehaviour
{
    [Header("Rotor Settings")]
    public float spinSpeed = 1500f;
    public Vector3 spinAxis = Vector3.up;

    void Update()
    {
        transform.Rotate(
            spinAxis,
            spinSpeed * Time.deltaTime,
            Space.Self
        );
    }
}
