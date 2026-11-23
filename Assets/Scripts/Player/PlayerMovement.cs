using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;

    [Header("Collision Detection (Wall/Block)")]
    [Tooltip("Layer khusus untuk objek dinding/block")]
    [SerializeField] private LayerMask obstacleLayer;
    [Tooltip("Jarak batas toleransi berhenti di depan dinding agar tidak nempel/nyangkut")]
    [SerializeField] private float skinWidth = 0.05f;

    [Header("Rotate")]
    [SerializeField] private bool rotateToDirection = true;
    [Tooltip("Arah hadap sprite asli: Kanan = 0, Atas = 90, Kiri = 180, Bawah = 270")]
    [SerializeField] private float spriteFacingAngle;

    [Header("Bounds Area 2D")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Vector2 areaSize;
    [Tooltip("Jarak tambahan dari tepi area (biasanya setengah ukuran sprite)")]
    [SerializeField] private Vector2 padding;

    private Vector2 areaCenter = Vector2.zero;
    private Vector2 moveDir;
    private float targetAngle;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        targetAngle = transform.eulerAngles.z;
        if (useBounds) transform.position = ClampToBounds(transform.position);
    }

    private void Update()
    {
        Vector2 displacement = moveDir * moveSpeed * Time.deltaTime;
        float moveDistance = displacement.magnitude;

        // Cek tabrakan sebelum bergerak (BoxCast mengikuti BoxCollider2D)
        if (moveDistance > 0f)
        {
            RaycastHit2D hit = CastBox(moveDir, moveDistance + skinWidth);

            if (hit.collider != null)
            {
                // Jika terdeteksi tembok, kurangi jarak gerak agar berhenti tepat di depan tembok
                moveDistance = Mathf.Max(0f, hit.distance - skinWidth);
                displacement = moveDir * moveDistance;
            }
        }

        if (useBounds)
        {
            Vector2 nextPos = ClampToBounds((Vector2)transform.position + displacement);
            transform.position = nextPos;
        }
        else
        {
            transform.Translate(displacement, Space.World);
        }

        if (rotateToDirection)
        {
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }
    }

    public void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>();

        if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) v.y = 0f;
        else if (Mathf.Abs(v.y) > Mathf.Abs(v.x)) v.x = 0f;
        else if (v.sqrMagnitude > 0.01f) v.y = 0f;

        if (v.sqrMagnitude > 0f) v = v.normalized;

        SetMoveInput(v);
    }

    public void MoveUp() => SetMoveInput(Vector2.up);
    public void MoveDown() => SetMoveInput(Vector2.down);
    public void MoveLeft() => SetMoveInput(Vector2.left);
    public void MoveRight() => SetMoveInput(Vector2.right);
    public void StopMove() => SetMoveInput(Vector2.zero);

    private void SetMoveInput(Vector2 v)
    {
        moveDir = v;
        UpdateFacing(v);
    }

    private void UpdateFacing(Vector2 input)
    {
        if (input.sqrMagnitude <= 0.01f) return;

        float absX = Mathf.Abs(input.x);
        float absY = Mathf.Abs(input.y);

        if (Mathf.Approximately(absX, absY)) return;

        Vector2 facing = absX > absY
            ? new Vector2(Mathf.Sign(input.x), 0f)
            : new Vector2(0f, Mathf.Sign(input.y));

        targetAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg - spriteFacingAngle;
    }

    // BoxCast dengan posisi, ukuran, dan rotasi yang sama dengan BoxCollider2D saat ini
    private RaycastHit2D CastBox(Vector2 dir, float distance)
    {
        Vector3 scale = transform.lossyScale;
        Vector2 size = new Vector2(
            boxCollider.size.x * Mathf.Abs(scale.x),
            boxCollider.size.y * Mathf.Abs(scale.y));
        Vector2 center = transform.TransformPoint(boxCollider.offset);

        return Physics2D.BoxCast(center, size, transform.eulerAngles.z, dir, distance, obstacleLayer);
    }

    private Vector2 ClampToBounds(Vector2 pos)
    {
        Vector2 half = areaSize * 0.5f - padding;
        pos.x = Mathf.Clamp(pos.x, areaCenter.x - half.x, areaCenter.x + half.x);
        pos.y = Mathf.Clamp(pos.y, areaCenter.y - half.y, areaCenter.y + half.y);
        return pos;
    }

    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}