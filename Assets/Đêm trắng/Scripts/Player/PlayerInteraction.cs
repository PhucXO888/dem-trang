using UnityEngine;

/// <summary>
/// Phát hiện đối tượng IInteractable gần nhất quanh An và xử lý phím E.
/// Dùng Physics.OverlapSphere thay vì Trigger Collider để không đụng vật lý
/// của CharacterController.
/// Gắn lên cùng GameObject với An.
/// </summary>
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("Phát hiện")]
    [Tooltip("Bán kính tìm đối tượng tương tác (mét).")]
    [Min(0.1f)]
    [SerializeField] private float interactionRange = 2.5f;

    [Tooltip("Layer chứa các đối tượng có thể tương tác. Để Everything nếu chưa tạo Layer riêng.")]
    [SerializeField] private LayerMask interactableLayer = ~0;

    [Tooltip("Điểm xuất phát của vùng quét, lệch so với vị trí An (thường là tầm ngực).")]
    [SerializeField] private Vector3 checkOriginOffset = new Vector3(0f, 1f, 0f);

    [Tooltip("Số lượng collider tối đa quét được mỗi frame (tránh cấp phát bộ nhớ).")]
    [Min(1)]
    [SerializeField] private int maxOverlapResults = 16;

    private PlayerInputReader _inputReader;
    private Collider[] _overlapBuffer;
    private IInteractable _currentTarget;
    private readonly System.Collections.Generic.HashSet<int> _visitedIds = new System.Collections.Generic.HashSet<int>();

    /// <summary>Đối tượng tương tác gần nhất hiện tại (null nếu không có).</summary>
    public IInteractable CurrentTarget => _currentTarget;

    private void Awake()
    {
        _inputReader = GetComponent<PlayerInputReader>();
        _overlapBuffer = new Collider[Mathf.Max(1, maxOverlapResults)];
    }

    private void Update()
    {
        FindNearestInteractable();

        if (_inputReader.InteractPressed && _currentTarget != null && _currentTarget.CanInteract)
        {
            _currentTarget.Interact(gameObject);
        }
    }

    /// <summary>
    /// Quét các Collider trong bán kính, chọn IInteractable gần nhất và hợp lệ.
    /// </summary>
    private void FindNearestInteractable()
    {
        Vector3 origin = transform.position + checkOriginOffset;

        int hitCount = Physics.OverlapSphereNonAlloc(
            origin,
            interactionRange,
            _overlapBuffer,
            interactableLayer,
            QueryTriggerInteraction.Collide
        );

        IInteractable nearest = null;
        float nearestSqrDist = float.MaxValue;
        _visitedIds.Clear();

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _overlapBuffer[i];
            if (col == null) continue;

            // Tránh xử lý trùng 1 đối tượng nếu nó có nhiều Collider con
            int id = col.transform.root.GetInstanceID();
            if (!_visitedIds.Add(id)) continue;

            // Tìm IInteractable trên chính collider hoặc parent
            IInteractable interactable = col.GetComponentInParent<IInteractable>();
            if (interactable == null) continue;
            if (!interactable.CanInteract) continue;

            float sqrDist = (interactable.InteractionPoint - origin).sqrMagnitude;
            if (sqrDist < nearestSqrDist)
            {
                nearestSqrDist = sqrDist;
                nearest = interactable;
            }
        }

        if (!ReferenceEquals(nearest, _currentTarget))
        {
            _currentTarget = nearest;

            if (_currentTarget != null)
                EventBus.RaiseInteractionPromptChanged(true, _currentTarget.InteractionPrompt);
            else
                EventBus.RaiseInteractionPromptChanged(false, string.Empty);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + checkOriginOffset;
        Gizmos.DrawWireSphere(origin, interactionRange);
    }
}