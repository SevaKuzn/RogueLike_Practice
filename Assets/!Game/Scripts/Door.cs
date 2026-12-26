using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _maxDistance;
    [SerializeField] private float _openAngle = -90f;
    [SerializeField] private float _openSpeed = 5f;
    [SerializeField] private Vector3 _hingeOffset = new Vector3(0.5f, 0f, 0f);

    private Quaternion _closedRotation;
    private bool _isOpenable;
    private bool _isOpen;
    private bool _isLocked;

    private Vector3 _hingePoint;
    private Vector3 _offsetFromHinge;
    private float _currentAngle;

    public bool CanInteract => _isOpenable && !_isLocked;

    void Start()
    {
        _closedRotation = transform.rotation;
        _hingePoint = transform.TransformPoint(_hingeOffset);
        _offsetFromHinge = transform.position - _hingePoint;
        _currentAngle = 0f;

        CheckForOpenable();
    }

    void Update()
    {
        float targetAngle = _isOpen ? _openAngle : 0f;
        _currentAngle = Mathf.Lerp(_currentAngle, targetAngle, Time.deltaTime * _openSpeed);
        ApplyHingeRotation();
        DebugRay();
    }

    private void ApplyHingeRotation()
    {
        Quaternion rotation = Quaternion.AngleAxis(_currentAngle, Vector3.up);
        transform.position = _hingePoint + rotation * _offsetFromHinge;
        transform.rotation = _closedRotation * rotation;
    }

    public void Interact(Player player)
    {
        TryOpenDoor();
    }

    private void TryOpenDoor()
    {
        if (_isLocked)
        {
            return;
        }

        if (_isOpenable)
        {
            _isOpen = !_isOpen;
        }
    }

    public void Lock()
    {
        _isLocked = true;
        _isOpen = false;
    }

    public void Unlock()
    {
        _isLocked = false;
    }

    private void CheckForOpenable()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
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
        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
            Debug.DrawLine(ray.origin, hit.point, UnityEngine.Color.green);
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * _maxDistance, UnityEngine.Color.red);
        }
    }
}