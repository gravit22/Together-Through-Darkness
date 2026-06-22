using UnityEngine;
using UnityEngine.InputSystem;

public class Throw : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform throwOrigin;
    public float throwSpeed = 15f;
    public float maxRayDistance = 100f;
    
    public LayerMask raycastMask = ~0; // everything by default
    public Camera cam;

    private FaceMouse _faceMouse;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _faceMouse = GetComponent<FaceMouse>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMouseTarget();
    }

    public void ThrowObject()
    {
        ThrowAt(_faceMouse.currentTargetPoint);
    }
    
    private void UpdateMouseTarget()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, raycastMask))
        {
            _faceMouse.currentTargetPoint = hit.point;
            _faceMouse.hasTarget = true;
        }
        else
        {
            _faceMouse.currentTargetPoint = ray.origin + ray.direction * maxRayDistance;
            _faceMouse.hasTarget = true;
        }
    }
    
    private void ThrowAt(Vector3 targetPoint)
    {
        if (projectilePrefab == null || throwOrigin == null) return;

        GameObject proj = Instantiate(projectilePrefab, throwOrigin.position, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();

        Vector3 velocity = CalculateThrowVelocity(throwOrigin.position, targetPoint, throwSpeed);
        rb.linearVelocity = velocity;
    }

    Vector3 CalculateThrowVelocity(Vector3 origin, Vector3 target, float speed)
    {
        Vector3 toTarget = target - origin;
        Vector3 toTargetXZ = new Vector3(toTarget.x, 0f, toTarget.z);

        float y = toTarget.y;
        float xz = toTargetXZ.magnitude;
        float gravity = Mathf.Abs(Physics.gravity.y);

        float speedSquared = speed * speed;
        float underSqrt = (speedSquared * speedSquared) - gravity * (gravity * xz * xz + 2 * y * speedSquared);

        if (underSqrt < 0f)
        {
            Debug.LogWarning("Target unreachable at current throwSpeed; using direct fallback arc.");
            return (toTarget.normalized * speed);
        }

        float sqrtPart = Mathf.Sqrt(underSqrt);
        float angle = Mathf.Atan((speedSquared - sqrtPart) / (gravity * xz));

        Vector3 dirXZ = toTargetXZ.normalized;
        Vector3 launchVelocity = dirXZ * speed * Mathf.Cos(angle);
        launchVelocity.y = speed * Mathf.Sin(angle);

        return launchVelocity;
    }
}
