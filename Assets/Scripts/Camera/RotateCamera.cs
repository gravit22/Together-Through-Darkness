using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    public Quaternion targetRotation;
    [SerializeField] private float rotateSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetRotation = gameObject.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        RotateCam();
    }

    private void RotateCam()
    {
        gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    public bool IsReachedDestination()
    {
        return Quaternion.Angle(gameObject.transform.rotation, targetRotation) < 0.1f;
    }
}
