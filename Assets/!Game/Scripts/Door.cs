using System.Net;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _maxDistance;

    [SerializeField] private float _openAngle;
    [SerializeField] private float _openSpeed;
    public bool CanInteract => _isOpenable;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private bool _isOpenable;
    private bool _isOpen;
    void Start()
    {
        _closedRotation = transform.rotation;
        _openRotation = _closedRotation * Quaternion.Euler(0f, _openAngle, 0f);

        CheckForOpenable();
    }

    void Update()
    {
        if (_isOpen)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, _openRotation, Time.deltaTime * _openSpeed);
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, _closedRotation, Time.deltaTime * _openSpeed);
        }
        DebugRay();
    }

    public void Interact(Player player)
    {
        TryOpenDoor();
    }

    private void TryOpenDoor()
    {
        if (_isOpenable)
        {
            _isOpen = !_isOpen;
        }
    }
    private void CheckForOpenable()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        Vector3 endPoint = transform.position + transform.forward * _maxDistance;

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
            endPoint = hit.point;
            _isOpenable = true;
            Debug.DrawLine(ray.origin, hit.point, UnityEngine.Color.green);
        }
        else
        {
            _isOpenable = false;
            Debug.DrawRay(ray.origin, ray.direction * _maxDistance, UnityEngine.Color.red);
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