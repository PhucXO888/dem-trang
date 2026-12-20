using UnityEngine;

/// <summary>
/// Điều khiển nhân vật An: di chuyển WASD, chạy nhanh Shift (có giới hạn stamina),
/// xoay mặt, trọng lực. Dùng CharacterController để xử lý va chạm.
/// Đọc input từ PlayerInputReader (cùng GameObject).
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(StaminaSystem))]
[RequireComponent(typeof(HealthSystem))]
public class PlayerController : MonoBehaviour
{
    [Header("Tốc độ di chuyển")]
    [Tooltip("Tốc độ đi bộ (m/s).")]
    [Min(0f)] public float walkSpeed = 3.5f;

    [Tooltip("Tốc độ chạy nhanh khi giữ Shift (m/s).")]
    [Min(0f)] public float sprintSpeed = 6.0f;

    [Header("Xoay")]
    [Tooltip("Tốc độ xoay mặt theo hướng di chuyển (độ/giây).")]
    [Min(0f)] public float rotationSpeed = 720f;

    [Header("Trọng lực")]
    [Tooltip("Gia tốc trọng lực (m/s²).")]
    public float gravity = -9.81f;

    [Tooltip("Vận tốc rơi tối đa (m/s) — giới hạn để không rơi quá nhanh.")]
    [Min(0f)] public float terminalVelocity = -50f;

    private CharacterController _controller;
    private PlayerInputReader _inputReader;
    private StaminaSystem _staminaSystem;
    private HealthSystem _healthSystem;

    // Vận tốc dọc (trọng lực) tích lũy theo thời gian
    private float _verticalVelocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _inputReader = GetComponent<PlayerInputReader>();
        _staminaSystem = GetComponent<StaminaSystem>();
        _healthSystem = GetComponent<HealthSystem>();
    }

    private void Update()
    {
        ApplyGravity();
        HandleMovement();
    }

    /// <summary>
    /// Cập nhật vận tốc dọc (trọng lực) dựa trên trạng thái chạm đất.
    /// </summary>
    private void ApplyGravity()
    {
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            // -2f thay vì 0f để CharacterController luôn "dính" đất (tránh nhảy lên khi đi dốc)
            _verticalVelocity = -2f;
        }
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
            if (_verticalVelocity < terminalVelocity)
                _verticalVelocity = terminalVelocity;
        }
    }

    /// <summary>
    /// Xử lý di chuyển ngang, xoay mặt, và gọi CharacterController.Move.
    /// </summary>
    private void HandleMovement()
    {
        // 0. Nếu An đã chết -> không cho di chuyển ngang, chỉ áp dụng trọng lực
        if (_healthSystem != null && _healthSystem.IsDead)
        {
            _controller.Move(new Vector3(0f, _verticalVelocity, 0f) * Time.deltaTime);
            return;
        }

        // 1. Lấy input
        Vector2 input = _inputReader.MoveInput;

        // 2. Chuyển input 2D sang hướng 3D trong world (camera-relative)
        Vector3 moveDir = GetCameraRelativeDirection(input);

        // 3. Báo cho StaminaSystem biết phím Shift có đang được giữ hay không.
        _staminaSystem.NotifySprintHeld(_inputReader.SprintHeld);

        // 4. Xác định có đang chạy nhanh hay không
        bool hasMoveInput = moveDir.sqrMagnitude > 0.001f;
        bool wantsToSprint = hasMoveInput && _inputReader.SprintHeld;
        bool isSprinting = wantsToSprint && _staminaSystem.CanSprint;

        // 5. Nếu đang sprint thì tiêu hao thể lực
        if (isSprinting)
            _staminaSystem.DrainForSprint(Time.deltaTime);

        // 6. Chọn tốc độ theo trạng thái sprint thực tế
        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // 7. Tổng hợp vận tốc ngang + dọc
        Vector3 horizontalVelocity = moveDir * targetSpeed;
        Vector3 totalVelocity = new Vector3(horizontalVelocity.x, _verticalVelocity, horizontalVelocity.z);

        // 8. Di chuyển — CharacterController tự xử lý va chạm
        _controller.Move(totalVelocity * Time.deltaTime);

        // 9. Xoay mặt theo hướng di chuyển (chỉ khi có input)
        if (hasMoveInput)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    /// <summary>
    /// Chuyển input 2D (màn hình) sang hướng 3D trong world, tương đối với camera.
    /// </summary>
    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.001f) return Vector3.zero;

        Camera cam = Camera.main;
        if (cam == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cam.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 dir = camForward * input.y + camRight * input.x;
        return dir.normalized;
    }
}