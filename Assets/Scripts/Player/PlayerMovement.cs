using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rotate")]
    [SerializeField] private bool rotateToDirection = true;
    [Tooltip("Arah hadap sprite asli: Kanan = 0, Atas = 90, Kiri = 180, Bawah = 270")]
    [SerializeField] private float spriteFacingAngle = 90f;

    [Header("Bounds Area 2D")]
    [SerializeField] private bool useBounds = true;
    [SerializeField] private Vector2 areaSize = new Vector2(16f, 9f);
    [Tooltip("Jarak tambahan dari tepi area (biasanya setengah ukuran sprite)")]
    [SerializeField] private Vector2 padding = new Vector2(0.5f, 0.5f);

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
        moveDir = v;

        // Perbarui arah hadap hanya saat ada input, jadi saat berhenti player tetap menghadap arah terakhir
        if (v.sqrMagnitude > 0.01f)
        {
            targetAngle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - spriteFacingAngle;
        }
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