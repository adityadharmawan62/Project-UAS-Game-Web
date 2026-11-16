using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;

    [Header("Collision Detection (Wall/Block)")]
    [Tooltip("Layer khusus untuk objek dinding/block")]
    [SerializeField] private LayerMask obstacleLayer;
    [Tooltip("Ukuran kotak tabrakan (sesuaikan dengan ukuran sprite/badan player)")]
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.8f, 0.8f);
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

    private void Awake()
    {
        targetAngle = transform.eulerAngles.z;
        if (useBounds) transform.position = ClampToBounds(transform.position);
    }

    private void Update()
    {
        Vector2 displacement = moveDir * moveSpeed * Time.deltaTime;
        float moveDistance = displacement.magnitude;

        // Cek tabrakan sebelum bergerak (menggunakan BoxCast)
        if (moveDistance > 0f)
        {
            RaycastHit2D hit = Physics2D.BoxCast(transform.position, hitboxSize, 0f, moveDir, moveDistance + skinWidth, obstacleLayer);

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

    private Vector2 ClampToBounds(Vector2 pos)
    {
        Vector2 half = areaSize * 0.5f - padding;
        pos.x = Mathf.Clamp(pos.x, areaCenter.x - half.x, areaCenter.x + half.x);
        pos.y = Mathf.Clamp(pos.y, areaCenter.y - half.y, areaCenter.y + half.y);
        return pos;
    }

    private void OnDrawGizmosSelected()
    {
        if (useBounds)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(areaCenter, areaSize);
        }

        // Tampilkan Hitbox di editor untuk mempermudah pengaturan ukuran
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, hitboxSize);
    }
}