using UnityEngine;

/// <summary>
/// Camera Top-down theo dõi mục tiêu (mặc định là An), có smooth follow và zoom.
/// Thiết kế mở rộng: có thể đổi target hoặc chuyển sang điều khiển pivot thủ công
/// cho chế độ Tactical RTS mà không cần viết lại class.
/// Gắn lên Main Camera.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Mục tiêu theo dõi")]
    [Tooltip("Transform mà camera sẽ theo dõi. Mặc định kéo An vào đây.")]
    [SerializeField] private Transform target;

    [Tooltip("Điểm camera nhìn vào, lệch so với vị trí target (thường là ngang ngực nhân vật).")]
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1f, 0f);

    [Header("Góc nhìn")]
    [Tooltip("Góc chếch xuống của camera (độ). 0 = nhìn ngang, 90 = nhìn thẳng đứng từ trên xuống.")]
    [Range(10f, 89f)]
    [SerializeField] private float pitchAngle = 50f;

    [Tooltip("Góc xoay ngang của camera (độ). 0 = camera đứng phía sau nhìn tới trước (+Z).")]
    [SerializeField] private float yawAngle = 0f;

    [Header("Khoảng cách & Zoom")]
    [Tooltip("Khoảng cách mặc định từ camera tới điểm nhìn.")]
    [Min(1f)]
    [SerializeField] private float defaultDistance = 12f;

    [Tooltip("Khoảng cách gần nhất khi zoom in.")]
    [Min(1f)]
    [SerializeField] private float minDistance = 6f;

    [Tooltip("Khoảng cách xa nhất khi zoom out.")]
    [Min(1f)]
    [SerializeField] private float maxDistance = 22f;

    [Tooltip("Tốc độ thay đổi khoảng cách zoom (mét/giây).")]
    [Min(0f)]
    [SerializeField] private float zoomSpeed = 10f;

    [Tooltip("Thời gian làm mượt zoom (giây). Càng nhỏ càng phản hồi nhanh.")]
    [Min(0f)]
    [SerializeField] private float zoomSmoothTime = 0.15f;

    [Header("Làm mượt theo dõi")]
    [Tooltip("Thời gian SmoothDamp khi bám theo target (giây).")]
    [Min(0f)]
    [SerializeField] private float followSmoothTime = 0.12f;

    [Tooltip("Tốc độ bám tối đa (m/s). Giới hạn để camera không bị vọt quá xa khi target dịch chuyển đột ngột.")]
    [Min(0f)]
    [SerializeField] private float maxFollowSpeed = 50f;

    private Camera _camera;
    private CameraInputReader _inputReader;

    // Khoảng cách hiện tại (đã smooth) và khoảng cách đích (do input điều khiển)
    private float _currentDistance;
    private float _targetDistance;
    private float _distanceVelocity;

    // Vị trí điểm nhìn hiện tại (đã smooth)
    private Vector3 _smoothedPivot;
    private Vector3 _pivotVelocity;

    // Chế độ điều khiển pivot thủ công (dùng cho Tactical RTS sau này)
    private bool _useManualPivot;
    private Vector3 _manualPivotWorldPos;

    private bool _initialized;

    /// <summary>Điểm nhìn hiện tại của camera trong world (đã smooth).</summary>
    public Vector3 FocusPoint => _smoothedPivot;

    /// <summary>Khoảng cách zoom hiện tại.</summary>
    public float CurrentDistance => _currentDistance;

    /// <summary>True nếu camera đang theo target; false nếu đang dùng manual pivot.</summary>
    public bool IsFollowingTarget => !_useManualPivot && target != null;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _inputReader = GetComponent<CameraInputReader>();
    }

    private void Start()
    {
        InitializeIfNeeded();
    }

    private void InitializeIfNeeded()
    {
        if (_initialized) return;

        _targetDistance = Mathf.Clamp(defaultDistance, minDistance, maxDistance);
        _currentDistance = _targetDistance;

        Vector3 initialPivot = ResolveDesiredPivot();
        _smoothedPivot = initialPivot;

        _initialized = true;

        // Áp dụng ngay trong frame đầu để camera không bị "trượt" từ vị trí cũ
        ApplyCameraTransform();
    }

    private void Update()
    {
        if (!_initialized) return;

        HandleZoomInput();
    }

    private void LateUpdate()
    {
        if (!_initialized) return;

        // 1. Xác định điểm nhìn đích
        Vector3 desiredPivot = ResolveDesiredPivot();

        // 2. Làm mượt vị trí pivot
        _smoothedPivot = Vector3.SmoothDamp(
            _smoothedPivot,
            desiredPivot,
            ref _pivotVelocity,
            followSmoothTime,
            maxFollowSpeed,
            Time.deltaTime
        );

        // 3. Làm mượt khoảng cách zoom
        _currentDistance = Mathf.SmoothDamp(
            _currentDistance,
            _targetDistance,
            ref _distanceVelocity,
            zoomSmoothTime,
            Mathf.Infinity,
            Time.deltaTime
        );

        // 4. Áp dụng vào transform camera
        ApplyCameraTransform();
    }

    /// <summary>
    /// Tính điểm nhìn đích: ưu tiên manual pivot (Tactical RTS),
    /// nếu không thì theo target (An).
    /// </summary>
    private Vector3 ResolveDesiredPivot()
    {
        if (_useManualPivot)
            return _manualPivotWorldPos + lookAtOffset;

        if (target != null)
            return target.position + lookAtOffset;

        // Không có target và không có manual pivot -> giữ nguyên vị trí hiện tại
        return _smoothedPivot;
    }

    /// <summary>
    /// Đọc input zoom và cập nhật khoảng cách đích.
    /// Cuộn lên = zoom in (giảm khoảng cách), cuộn xuống = zoom out (tăng khoảng cách).
    /// </summary>
    private void HandleZoomInput()
    {
        if (_inputReader == null) return;

        float zoomInput = _inputReader.ZoomDelta;
        if (Mathf.Approximately(zoomInput, 0f)) return;

        _targetDistance = Mathf.Clamp(
            _targetDistance - zoomInput * zoomSpeed * Time.deltaTime,
            minDistance,
            maxDistance
        );
    }

    /// <summary>
    /// Tính rotation và position camera từ pivot + khoảng cách hiện tại, rồi gán vào transform.
    /// </summary>
    private void ApplyCameraTransform()
    {
        Quaternion rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);

        // Camera nằm lùi về phía sau theo trục -Z cục bộ của rotation
        Vector3 offset = rotation * Vector3.back * _currentDistance;
        Vector3 camPosition = _smoothedPivot + offset;

        transform.SetPositionAndRotation(camPosition, rotation);
    }

    // ==================== API CÔNG KHAI (cho UI / Tactical RTS sau này) ====================

    /// <summary>Đổi mục tiêu camera đang theo dõi (ví dụ: chuyển từ An sang đội lính).</summary>
    public void SetFollowTarget(Transform newTarget)
    {
        target = newTarget;
        _useManualPivot = false;
    }

    /// <summary>
    /// Bật/tắt chế độ điều khiển pivot thủ công.
    /// Dùng cho Tactical RTS: tắt bám An, tự do di chuyển điểm nhìn bằng WASD/edge pan.
    /// </summary>
    public void SetManualPivot(bool enabled, Vector3 worldPosition = default)
    {
        _useManualPivot = enabled;
        if (enabled)
            _manualPivotWorldPos = worldPosition;
    }

    /// <summary>Cập nhật vị trí pivot thủ công (chỉ có tác dụng khi đang bật manual pivot).</summary>
    public void SetManualPivotPosition(Vector3 worldPosition)
    {
        _manualPivotWorldPos = worldPosition;
    }

    /// <summary>Đặt khoảng cách zoom trực tiếp (ví dụ: từ UI slider).</summary>
    public void SetZoomDistance(float distance)
    {
        _targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    /// <summary>Đặt zoom theo tỷ lệ 0..1 (0 = gần nhất, 1 = xa nhất).</summary>
    public void SetZoomNormalized(float normalized)
    {
        normalized = Mathf.Clamp01(normalized);
        SetZoomDistance(Mathf.Lerp(minDistance, maxDistance, normalized));
    }

    /// <summary>Thêm một lượng zoom (ví dụ: từ nút UI + / -).</summary>
    public void AddZoom(float deltaDistance)
    {
        SetZoomDistance(_targetDistance + deltaDistance);
    }

    // ==================== KIỂM TRA CẤU HÌNH ====================

    private void OnValidate()
    {
        // Đảm bảo min <= max và default nằm trong khoảng hợp lệ
        if (minDistance < 0.1f) minDistance = 0.1f;
        if (maxDistance < minDistance) maxDistance = minDistance;
        defaultDistance = Mathf.Clamp(defaultDistance, minDistance, maxDistance);
    }
}
