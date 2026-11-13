using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;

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
    private Rigidbody2D rb;
    private float targetAngle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        targetAngle = rb.rotation;

        // Pastikan posisi awal berada di dalam area
        if (useBounds) rb.position = ClampToBounds(rb.position);
    }

    private void FixedUpdate()
    {
        Vector2 velocity = moveDir * moveSpeed;

        if (useBounds)
        {
            // Hitung posisi berikutnya, batasi ke area, lalu turunkan kembali jadi velocity
            Vector2 next = ClampToBounds(rb.position + velocity * Time.fixedDeltaTime);
            velocity = (next - rb.position) / Time.fixedDeltaTime;
        }

        rb.linearVelocity = velocity;

        if (rotateToDirection) rb.MoveRotation(targetAngle);
    }

    public void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>();

        // Mencegah pergerakan diagonal
        if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
        {
            v.y = 0f; 
        }
        else if (Mathf.Abs(v.y) > Mathf.Abs(v.x))
        {
            v.x = 0f; 
        }
        else if (v.sqrMagnitude > 0.01f)
        {
            // Jika ditekan bersamaan menggunakan keyboard (nilai X dan Y sama persis)
            // Prioritaskan pergerakan secara horizontal (atau ubah v.y ke v.x jika ingin prioritas vertikal)
            v.y = 0f; 
        }

        // Normalisasi vektor untuk menjaga kecepatan tetap konsisten
        if (v.sqrMagnitude > 0f)
        {
            v = v.normalized;
        }

        moveDir = v;
        UpdateFacing(v);
    }

    // Arah hadap hanya 4 arah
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

    // Menampilkan kotak area di Scene view
    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}