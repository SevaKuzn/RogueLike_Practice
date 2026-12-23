using UnityEngine;

public class DebugRayExample : MonoBehaviour
{
    public float maxDistance = 20f;
    public LayerMask layerMask;
    private void Start()
    {
        Ray ray = new Ray(transform.position, transform.forward); //
        Vector3 endPoint = transform.position + transform.forward * maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, layerMask)) //
        {
            endPoint = hit.point;
            Debug.DrawLine(ray.origin, hit.point, Color.red); //
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.green);
        }
    }
    void Update()
    {
        
    }
}
