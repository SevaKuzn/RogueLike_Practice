using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _maxDistance;

    [Header("Настройки открытия")]
    [SerializeField] private float _openAngle = -90f; // Отрицательный = внутрь (при петлях справа)
    [SerializeField] private float _openSpeed = 5f;

    [Header("Настройки петель")]
    [Tooltip("Смещение точки петель. Для петель СПРАВА (если смотреть на дверь лицом) используйте положительный X")]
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
            Debug.Log("Дверь заперта! Сначала устраните угрозу в комнате.");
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

    private void OnDrawGizmosSelected()
    {
        // 1. Точка петель (жёлтая сфера)
        Vector3 hingeWorld = transform.TransformPoint(_hingeOffset);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(hingeWorld, 0.15f);

        // 2. Вектор от петли к центру двери
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(hingeWorld, transform.position);

        // 3. Стрелка, показывающая КУДА откроется дверь (зелёная = открытое положение)
        Gizmos.color = Color.green;
        Quaternion previewRotation = Quaternion.AngleAxis(_openAngle, Vector3.up);
        Vector3 previewOffset = previewRotation * (transform.position - hingeWorld);
        Vector3 previewPosition = hingeWorld + previewOffset;
        Gizmos.DrawLine(hingeWorld, previewPosition);

        // Метка "OPEN" в точке, куда откроется дверь
        UnityEditor.Handles.Label(previewPosition, "OPEN →");

        // 4. Зона проверки _isOpenable
        Gizmos.color = _isOpenable ? Color.green : Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * _maxDistance);
    }
}