using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("AI Behaviour & Target")]
    [SerializeField] private TargetFocus targetFocus;
    
    [Header("Grid Attack System")]
    [Tooltip("Jarak maksimal tembakan")]
    [SerializeField] private float attackDistance;
    [Tooltip("Toleransi lebar garis lurus (setengah dari lebar badan)")]
    [SerializeField] private float alignmentThreshold = 0.5f; 
    [Tooltip("Waktu jeda (diam) ketika target berhasil keluar dari garis tembak")]
    [SerializeField] private float chaseDelay = 1f;

    [Header("Obstacle Handling")]
    [SerializeField] private LayerMask obstacleMask; // Layer untuk tembok/halangan
    [SerializeField] private float obstacleCheckDistance;
    [SerializeField] private float evadeDuration; // Waktu mencari jalan lain

    [Header("Rotate")]
    [SerializeField] private bool rotateToDirection = true;
    [Tooltip("Arah hadap sprite asli: Kanan = 0, Atas = 90, Kiri = 180, Bawah = 270")]
    [SerializeField] private float spriteFacingAngle;

    [Header("Bounds Area 2D")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Vector2 areaSize;
    [SerializeField] private Vector2 padding;

    private Vector2 areaCenter = Vector2.zero;
    private Vector2 moveDir;
    private Rigidbody2D rb;
    private EnemyShoot enemyShoot;
    private EnemyData enemyData;
    private Transform target;
    private float targetAngle;
    
    private bool isEvadingObstacle = false;
    private bool isWaiting = false;
    private bool wasAligned = false; 
    
    // Tambahan variabel untuk mengunci arah pergerakan
    private bool isMovingHorizontal;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyShoot = GetComponent<EnemyShoot>();
        enemyData = GetComponent<EnemyData>();
        targetAngle = rb.rotation;

        if (useBounds) rb.position = ClampToBounds(rb.position);
    }

    private void Start()
    {
        FindTarget();
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        bool currentlyAligned = CheckAlignmentWithTarget();

        if (currentlyAligned)
        {
            moveDir = Vector2.zero;
            FaceTargetDirectly();
            enemyShoot.Shoot();
            
            wasAligned = true; 
        }
        else
        {
            if (wasAligned)
            {
                wasAligned = false;
                StartCoroutine(WaitDelayBeforeChase());
            }

            if (!isWaiting && !isEvadingObstacle)
            {
                CalculateDirectionToTarget();
                CheckForObstacles();
            }
            else if (isWaiting)
            {
                moveDir = Vector2.zero;
            }
        }

        ApplyMovement();
    }

    private void FindTarget()
    {
        string targetTag = targetFocus == TargetFocus.Player ? "Player" : "VIP";
        GameObject targetObj = GameObject.FindGameObjectWithTag(targetTag);
        
        if (targetObj != null)
        {
            target = targetObj.transform;
        }
        else
        {
            Debug.LogWarning("Target dengan tag " + targetTag + " tidak ditemukan!");
        }
    }

    private bool CheckAlignmentWithTarget()
    {
        Vector2 myPos = rb.position;
        Vector2 targetPos = target.position;

        bool alignedX = Mathf.Abs(targetPos.x - myPos.x) <= alignmentThreshold;
        bool alignedY = Mathf.Abs(targetPos.y - myPos.y) <= alignmentThreshold;
        
        float distance = Vector2.Distance(myPos, targetPos);

        return (alignedX || alignedY) && distance <= attackDistance;
    }

    private IEnumerator WaitDelayBeforeChase()
    {
        isWaiting = true;
        yield return new WaitForSeconds(chaseDelay);
        isWaiting = false;
    }

    private void FaceTargetDirectly()
    {
        Vector2 rawDir = ((Vector2)target.position - rb.position);
        
        Vector2 faceDir = Vector2.zero;
        if (Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y))
        {
            faceDir = new Vector2(Mathf.Sign(rawDir.x), 0f);
        }
        else
        {
            faceDir = new Vector2(0f, Mathf.Sign(rawDir.y));
        }

        UpdateFacing(faceDir);
    }

    private void CalculateDirectionToTarget()
    {
        Vector2 rawDir = ((Vector2)target.position - rb.position);
        
        // Cek apakah posisi sudah sejajar dengan batas toleransi
        bool alignedX = Mathf.Abs(rawDir.x) <= alignmentThreshold;
        bool alignedY = Mathf.Abs(rawDir.y) <= alignmentThreshold;

        // Kita hanya mengizinkan pergantian sumbu pergerakan JIKA:
        // 1. Awal bergerak (moveDir = zero)
        // 2. Sedang gerak horizontal TAPI sudah sejajar (alignedX)
        // 3. Sedang gerak vertikal TAPI sudah sejajar (alignedY)
        if (moveDir == Vector2.zero || (isMovingHorizontal && alignedX) || (!isMovingHorizontal && alignedY))
        {
            // Kunci pergerakan ke arah sumbu yang jaraknya masih paling jauh
            isMovingHorizontal = Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y);
        }

        Vector2 v = Vector2.zero;
        
        // Terapkan vektor berdasarkan status penguncian sumbu
        if (isMovingHorizontal)
        {
            v.x = rawDir.x == 0f ? 0f : Mathf.Sign(rawDir.x);
        }
        else
        {
            v.y = rawDir.y == 0f ? 0f : Mathf.Sign(rawDir.y);
        }

        moveDir = v;
        UpdateFacing(v);
    }

    private void CheckForObstacles()
    {
        if (moveDir == Vector2.zero) return;

        RaycastHit2D hit = Physics2D.Raycast(rb.position, moveDir, obstacleCheckDistance, obstacleMask);
        
        if (hit.collider != null)
        {
            StartCoroutine(HandleObstacleBehaviour());
        }
    }

    private IEnumerator HandleObstacleBehaviour()
    {
        isEvadingObstacle = true;
        moveDir = Vector2.zero; 

        int randomAction = Random.Range(0, 2); 

        if (randomAction == 0)
        {
            enemyShoot.Shoot();
            yield return new WaitForSeconds(0.5f); 
        }
        else
        {
            Vector2 rawDir = ((Vector2)target.position - rb.position);
            
            if (Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y)) 
            {
                moveDir = new Vector2(0f, Random.value > 0.5f ? 1f : -1f);
                isMovingHorizontal = false; // Set sumbu aktif agar tidak bentrok
            }
            else
            {
                moveDir = new Vector2(Random.value > 0.5f ? 1f : -1f, 0f);
                isMovingHorizontal = true; // Set sumbu aktif agar tidak bentrok
            }

            UpdateFacing(moveDir);
            yield return new WaitForSeconds(evadeDuration); 
        }

        isEvadingObstacle = false;
    }

    private void ApplyMovement()
    {
        Vector2 velocity = moveDir * enemyData.data.moveSpeed;

        if (useBounds)
        {
            Vector2 next = ClampToBounds(rb.position + velocity * Time.fixedDeltaTime);
            velocity = (next - rb.position) / Time.fixedDeltaTime;
        }

        rb.linearVelocity = velocity; // Catatan: Jika menggunakan Unity versi di bawah 2023, gunakan rb.velocity

        if (rotateToDirection) rb.MoveRotation(targetAngle);
    }

    private void UpdateFacing(Vector2 input)
    {
        if (input.sqrMagnitude <= 0.01f) return;

        Vector2 facing = input.normalized;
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
        Gizmos.color = Color.red;
        
        Vector3 pos = transform.position;
        Gizmos.DrawLine(pos + Vector3.left * alignmentThreshold, pos + Vector3.left * attackDistance);
        Gizmos.DrawLine(pos + Vector3.right * alignmentThreshold, pos + Vector3.right * attackDistance);
        Gizmos.DrawLine(pos + Vector3.up * alignmentThreshold, pos + Vector3.up * attackDistance);
        Gizmos.DrawLine(pos + Vector3.down * alignmentThreshold, pos + Vector3.down * attackDistance);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)(moveDir * obstacleCheckDistance));
        }

        if (!useBounds) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}

public enum TargetFocus
{
    Player, 
    VIP
}