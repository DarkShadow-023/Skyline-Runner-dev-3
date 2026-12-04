
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RobotLaserAttack : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public GameObject deathScreen;

    [Header("Robot Vision")]
    public Transform viewOrigin;
    public Transform laserOrigin;
    public float viewDistance = 6f;
    [Range(1f, 180f)]
    public float fieldOfView = 60f;

    [Header("Laser Settings")]
    public float fireRate = 1f;
    public float laserDuration = 0.15f;
    public float laserWidth = 0.025f;

    [Header("Player Health")]
    public int maxHits = 3;

    private int hitsTaken = 0;
    private bool playerDefeated = false;

    private LineRenderer laser;
    private float nextFireTime;
    private float laserOffTime;
    private bool laserVisible;

    void Start()
    {
        laser = GetComponent<LineRenderer>();

        laser.positionCount = 2;
        laser.useWorldSpace = true;
        laser.startWidth = laserWidth;
        laser.endWidth = laserWidth;
        laser.enabled = false;
    }

    void Update()
    {
        if (player == null || viewOrigin == null || laserOrigin == null)
            return;

        if (playerDefeated)
            return;

        if (PlayerIsVisible() && Time.time >= nextFireTime)
        {
            FireLaser();
            nextFireTime = Time.time + fireRate;
        }

        if (laserVisible && Time.time >= laserOffTime)
        {
            laser.enabled = false;
            laserVisible = false;
        }
    }

    bool PlayerIsVisible()
    {
        Vector3 direction = player.position - viewOrigin.position;

        if (direction.magnitude > viewDistance)
            return false;

        float angle = Vector3.Angle(viewOrigin.forward, direction);

        return angle <= fieldOfView / 2f;
    }

    void FireLaser()
    {
        Vector3 targetPosition = player.position;

        Collider playerCollider = player.GetComponentInChildren<Collider>();

        if (playerCollider != null)
            targetPosition = playerCollider.bounds.center;

        Vector3 direction = (targetPosition - laserOrigin.position).normalized;

        RaycastHit[] hits = Physics.RaycastAll(
            laserOrigin.position,
            direction,
            viewDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Vector3 laserEnd = targetPosition;
        bool hitPlayer = false;

        foreach (RaycastHit hit in hits)
        {
            laserEnd = hit.point;

            if (hit.transform == player || hit.transform.IsChildOf(player))
                hitPlayer = true;

            // Stop at the first object hit
            break;
        }

        // Display laser
        laser.SetPosition(0, laserOrigin.position);
        laser.SetPosition(1, laserEnd);
        laser.enabled = true;

        laserVisible = true;
        laserOffTime = Time.time + laserDuration;

        // Damage player
        if (hitPlayer)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        hitsTaken++;

        Debug.Log("Player hit! Hits taken: " + hitsTaken + " / " + maxHits);

        if (hitsTaken >= maxHits)
        {
            playerDefeated = true;

            if (deathScreen != null)
            {
                PlayerDeath.Die(deathScreen);
            }
            else
            {
                Debug.LogError("Robot Laser Attack: Assign the Death Screen!");
            }
        }
    }
}
