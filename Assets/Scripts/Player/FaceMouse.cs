using UnityEngine;
using UnityEngine.InputSystem;

public class FaceMouse : MonoBehaviour
{
    public Camera cam;
    public float rotationSpeed = 10f;
    public LayerMask raycastMask = ~0; // everything by default
    public float maxRayDistance = 100f;
    
    public Vector3 currentTargetPoint;
    public bool hasTarget;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMouseTarget();
        FaceTarget();
    }
    
    void UpdateMouseTarget()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, raycastMask))
        {
            currentTargetPoint = hit.point;
            hasTarget = true;
        }
        else
        {
            currentTargetPoint = ray.origin + ray.direction * maxRayDistance;
            hasTarget = true;
        }
    }

    void FaceTarget()
    {
        if (!hasTarget) return;

        Vector3 lookPos = currentTargetPoint - transform.position;
        lookPos.y = 0f;

        if (lookPos.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(lookPos);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}
