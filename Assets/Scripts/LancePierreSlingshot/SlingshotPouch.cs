using UnityEngine;

public class SlingshotPouch : MonoBehaviour
{
    [Header("References")]
    public Transform slingshotRoot;  
    public Transform restAnchor;  
    public Transform projectileSpawn;  
    public Transform forkLeft;  
    public Transform forkRight;  

    [Header("Projectile")]
    public Rigidbody projectilePrefab;
    public float shootForce = 25f;
    public float maxPullDistance = 0.45f; 
    public float minShootPull = 0.10f;

    [Header("Tuning")]
    public float springBackSpeed = 25f; 

    private bool isPulled;
    private Transform pullingHand; 
    private Rigidbody loadedProjectile;

    public float Pull01 { get; private set; } 
    public Vector3 PouchWorldPos => transform.position;

    private Vector3 grabOffsetWorld;

    void Start()
    {
        transform.position = restAnchor.position;
        transform.rotation = restAnchor.rotation;
    }

    void Update()
    {
        if (isPulled && pullingHand != null)
        {
            Vector3 desired = pullingHand.position + grabOffsetWorld;
            Vector3 fromRest = desired - restAnchor.position;
            float dist = fromRest.magnitude;

            if (dist > maxPullDistance)
                desired = restAnchor.position + fromRest.normalized * maxPullDistance;

            transform.position = desired;

            Pull01 = Mathf.InverseLerp(
                0f,
                maxPullDistance,
                Vector3.Distance(restAnchor.position, transform.position)
            );

            if (loadedProjectile == null)
                LoadProjectile();

            if (loadedProjectile != null)
            {
                loadedProjectile.transform.position = projectileSpawn.position;
                loadedProjectile.transform.rotation = projectileSpawn.rotation;
            }
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                restAnchor.position,
                Time.deltaTime * springBackSpeed
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                restAnchor.rotation,
                Time.deltaTime * springBackSpeed
            );

            Pull01 = Mathf.InverseLerp(
                0f,
                maxPullDistance,
                Vector3.Distance(restAnchor.position, transform.position)
            );

            if (loadedProjectile != null && Pull01 < 0.02f)
            {
                Destroy(loadedProjectile.gameObject);
                loadedProjectile = null;
            }
        }
    }

    private void LoadProjectile()
    {
        Debug.Log("[SlingshotDebug] LoadProjectile called");

        loadedProjectile = Instantiate(projectilePrefab, projectileSpawn.position, projectileSpawn.rotation);

        Vector3 worldScale = loadedProjectile.transform.lossyScale;

        loadedProjectile.isKinematic = true;
        loadedProjectile.useGravity = false;
        loadedProjectile.detectCollisions = false;

        loadedProjectile.transform.SetParent(projectileSpawn, false);
        loadedProjectile.transform.localPosition = Vector3.zero;
        loadedProjectile.transform.localRotation = Quaternion.identity;

        SetWorldScale(loadedProjectile.transform, worldScale);
    }

    public void BeginPull(Transform hand)
    {
        Debug.Log("[SlingshotDebug] BeginPull called");
        pullingHand = hand;
        isPulled = true;
        grabOffsetWorld = transform.position - pullingHand.position;
    }

    public void EndPull()
    {
        Debug.Log("[SlingshotDebug] EndPull called");

        float pullDist = Vector3.Distance(restAnchor.position, transform.position);

        if (loadedProjectile != null && pullDist >= minShootPull)
        {
            Shoot(pullDist);
        }
        else
        {
            if (loadedProjectile != null)
            {
                Destroy(loadedProjectile.gameObject);
                loadedProjectile = null;
            }
        }

        isPulled = false;
        pullingHand = null;
    }

    private void Shoot(float pullDist)
    {
        Vector3 dir = (restAnchor.position - transform.position).normalized;

        loadedProjectile.detectCollisions = true;

        loadedProjectile.transform.SetParent(null, true);

        loadedProjectile.isKinematic = false;
        loadedProjectile.useGravity = true;

        loadedProjectile.linearVelocity = Vector3.zero;
        loadedProjectile.angularVelocity = Vector3.zero;

        float force01 = Mathf.InverseLerp(0f, maxPullDistance, pullDist);
        float speed = shootForce * force01;

        loadedProjectile.linearVelocity = dir * speed;

        loadedProjectile = null;
    }

    private static void SetWorldScale(Transform t, Vector3 worldScale)
    {
        var parent = t.parent;
        if (parent == null)
        {
            t.localScale = worldScale;
            return;
        }

        Vector3 parentScale = parent.lossyScale;
        t.localScale = new Vector3(
            worldScale.x / parentScale.x,
            worldScale.y / parentScale.y,
            worldScale.z / parentScale.z
        );
    }
}
