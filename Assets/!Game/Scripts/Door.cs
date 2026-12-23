using System.Drawing;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _maxDistance;
    public bool _isOpenable;
    void Start()
    {
        CheckForOpenable();
    }

    void Update()
    {
        DebugRay();
    }

    private void CheckForOpenable()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        Vector3 endPoint = transform.position + transform.forward * _maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
            endPoint = hit.point;
            _isOpenable = false;
            //Debug.DrawLine(ray.origin, hit.point, UnityEngine.Color.green);
        }
        else
        {
            _isOpenable = true;
            //Debug.DrawRay(ray.origin, ray.direction * _maxDistance, UnityEngine.Color.red);
        }
    }

    private void DebugRay()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        Vector3 endPoint = transform.position + transform.forward * _maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
            endPoint = hit.point;
            Debug.DrawLine(ray.origin, hit.point, UnityEngine.Color.green);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * _maxDistance, UnityEngine.Color.red);
        }
    }
}