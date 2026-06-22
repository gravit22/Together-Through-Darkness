using UnityEngine;

public class Rotating : MonoBehaviour
{
    private enum RotationAxis
    {
        X,
        Y,
        Z,
    }
    
    [SerializeField] private RotationAxis rotationAxis;
    [SerializeField] private float rotationSpeed = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch (rotationAxis)
        {
            case RotationAxis.X:
                transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
                break;
            case RotationAxis.Y:
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
                break;
            case RotationAxis.Z:
                transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
                break;
        }
    }
}
