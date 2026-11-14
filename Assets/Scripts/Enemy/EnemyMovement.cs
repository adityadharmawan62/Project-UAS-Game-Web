using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Enemy Type")]
    [SerializeField] private EnemyType enemyType = EnemyType.Normal;

    [Header("AI Behaviour & Target")]
    [SerializeField] private TargetFocus targetFocus;
    
    [Header("Grid Attack System (Normal Enemy)")]
    [Tooltip("Jarak maksimal tembakan")]
    [SerializeField] private float attackDistance;
    [Tooltip("Toleransi lebar garis lurus (setengah dari lebar badan)")]
    [SerializeField] private float alignmentThreshold = 0.5f; 
    [Tooltip("Waktu jeda (diam) ketika target berhasil keluar dari garis tembak")]
    [SerializeField] private float chaseDelay = 1f;

    [Header("Obstacle Handling (Normal Enemy)")]
    [SerializeField] private LayerMask obstacleMask; 
    [SerializeField] private float obstacleCheckDistance;
    [SerializeField] private float evadeDuration; 

    [Header("Rotate")]
    [SerializeField] private bool rotateToDirection = true;
    [Tooltip("Arah hadap sprite asli: Kanan = 0, Atas = 90, Kiri = 180, Bawah = 270")]
    [SerializeField] private float spriteFacingAngle;

    [Header("Bounds Area 2D / Boss Patrol Area")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Vector2 areaSize;
    [SerializeField] private Vector2 padding;
    [Tooltip("Toleransi jarak saat mencapai sudut area (Khusus Boss)")]
    [SerializeField] private float waypointTolerance = 0.1f;

    private Vector2 areaCenter = Vector2.zero;
    private Vector2 moveDir;
    private Rigidbody2D rb;
    private EnemyShoot enemyShoot;
    private EnemyData enemyData;
    private Transform target;
    private float targetAngle;
    
    // Variabel Normal Enemy
    private bool isEvadingObstacle = false;
    private bool isWaiting = false;
    private bool wasAligned = false; 
    private bool isMovingHorizontal;

    // Variabel Boss
    private Vector2[] patrolCorners;
    private int currentCornerIndex = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyShoot = GetComponent<EnemyShoot>();
        enemyData = GetComponent<EnemyData>();
        targetAngle = rb.rotation;

        if (useBounds) rb.position = ClampToBounds(rb.position);

        if (enemyType == EnemyType.Boss)
        {
            InitializeBossPatrolArea();
        }
    }

    private void Start()
    {
        if (enemyType == EnemyType.Normal)
        {
            FindTarget();
        }
    }

    private void FixedUpdate()
    {
        if (enemyType == EnemyType.Boss)
        {
            HandleBossMovement();
        }
        else
        {
            HandleNormalMovement();
        }

        ApplyMovement();
    }

    // ==========================================
    // BEHAVIOUR: BOSS
    // ==========================================
    private void InitializeBossPatrolArea()
    {
        Vector2 half = areaSize * 0.5f - padding;
        patrolCorners = new Vector2[4];
        
        // Urutan Searah Jarum Jam (Clockwise) agar bergerak dari Kiri ke Kanan
        // 0. Kiri-Atas -> 1. Kanan-Atas -> 2. Kanan-Bawah -> 3. Kiri-Bawah
        patrolCorners[0] = new Vector2(areaCenter.x - half.x, areaCenter.y + half.y); // Top-Left
        patrolCorners[1] = new Vector2(areaCenter.x + half.x, areaCenter.y + half.y); // Top-Right
        patrolCorners[2] = new Vector2(areaCenter.x + half.x, areaCenter.y - half.y); // Bottom-Right
        patrolCorners[3] = new Vector2(areaCenter.x - half.x, areaCenter.y - half.y); // Bottom-Left

        // Cari sudut terdekat sebagai titik awal jalan
        float minDistance = float.MaxValue;
        int closestIndex = 0;
        
        for (int i = 0; i < patrolCorners.Length; i++)
        {
            float dist = Vector2.Distance(rb.position, patrolCorners[i]);
            if (dist < minDistance)
            {
                minDistance = dist;
                closestIndex = i;
            }
        }

        // 1. Langsung pindahkan (snap) posisi boss ke waypoint terdekat saat game mulai
        rb.position = patrolCorners[closestIndex];
        
        // 2. Set target pergerakan ke waypoint berikutnya
        // Jika terdekat Kiri-Atas (0), target berikutnya adalah Kanan-Atas (1) -> Bergerak dari Kiri ke Kanan
        currentCornerIndex = (closestIndex + 1) % 4;
    }

    private void HandleBossMovement()
    {
        if (patrolCorners == null || patrolCorners.Length == 0) return;

        Vector2 targetCorner = patrolCorners[currentCornerIndex];
        Vector2 dirToCorner = targetCorner - rb.position;

        // Jika sudah dekat dengan sudut saat ini, pindah ke sudut berikutnya
        if (dirToCorner.sqrMagnitude <= waypointTolerance * waypointTolerance)
        {
            currentCornerIndex = (currentCornerIndex + 1) % 4;
            targetCorner = patrolCorners[currentCornerIndex];
            dirToCorner = targetCorner - rb.position;
        }

        // Terapkan arah
        moveDir = dirToCorner.normalized;
        UpdateFacing(moveDir);

        // Default boss: Selalu menembak saat bergerak
        enemyShoot.Shoot();
    }

    // ==========================================
    // BEHAVIOUR: NORMAL ENEMY
    // ==========================================
    private void HandleNormalMovement()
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
        
        bool alignedX = Mathf.Abs(rawDir.x) <= alignmentThreshold;
        bool alignedY = Mathf.Abs(rawDir.y) <= alignmentThreshold;

        if (moveDir == Vector2.zero || (isMovingHorizontal && alignedX) || (!isMovingHorizontal && alignedY))
        {
            isMovingHorizontal = Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y);
        }

        Vector2 v = Vector2.zero;
        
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
                isMovingHorizontal = false;
            }
            else
            {
                moveDir = new Vector2(Random.value > 0.5f ? 1f : -1f, 0f);
                isMovingHorizontal = true; 
            }

            UpdateFacing(moveDir);
            yield return new WaitForSeconds(evadeDuration); 
        }

        isEvadingObstacle = false;
    }

    // ==========================================
    // MOVEMENT & UTILS
    // ==========================================
    private void ApplyMovement()
    {
        Vector2 velocity = moveDir * enemyData.data.moveSpeed;

        if (useBounds)
        {
            Vector2 next = ClampToBounds(rb.position + velocity * Time.fixedDeltaTime);
            velocity = (next - rb.position) / Time.fixedDeltaTime;
        }

        rb.linearVelocity = velocity; // Catatan: Unity lama gunakan rb.velocity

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
        if (!useBounds) return;
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);

        if (enemyType == EnemyType.Boss)
        {
            // Gambar jalur patroli Boss
            Gizmos.color = Color.magenta;
            Vector2 half = areaSize * 0.5f - padding;
            Vector2 tl = new Vector2(areaCenter.x - half.x, areaCenter.y + half.y); // Kiri-Atas
            Vector2 tr = new Vector2(areaCenter.x + half.x, areaCenter.y + half.y); // Kanan-Atas
            Vector2 br = new Vector2(areaCenter.x + half.x, areaCenter.y - half.y); // Kanan-Bawah
            Vector2 bl = new Vector2(areaCenter.x - half.x, areaCenter.y - half.y); // Kiri-Bawah

            // Menggambar garis sesuai jalur baru
            Gizmos.DrawLine(tl, tr);
            Gizmos.DrawLine(tr, br);
            Gizmos.DrawLine(br, bl);
            Gizmos.DrawLine(bl, tl);
        }
        else
        {
            // Gambar area serang Normal Enemy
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
        }
    }
}

public enum TargetFocus
{
    Player, 
    VIP
}

public enum EnemyType
{
    Normal,
    Boss
}