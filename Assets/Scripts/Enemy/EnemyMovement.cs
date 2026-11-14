using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Enemy Type")]
    [SerializeField] private EnemyType enemyType = EnemyType.Normal;

    [Header("AI Behaviour & Target")]
    [SerializeField] private TargetFocus targetFocus;
    
    [Header("Grid Attack System (Normal Enemy)")]
    [SerializeField] private float attackDistance;
    [SerializeField] private float alignmentThreshold = 0.5f; 
    [SerializeField] private float chaseDelay = 1f;

    [Header("Obstacle Handling & Collision")]
    [Tooltip("Layer untuk mendeteksi dinding/rintangan")]
    [SerializeField] private LayerMask obstacleMask; 
    [Tooltip("Jarak deteksi AI untuk menghindari dinding (Evasion)")]
    [SerializeField] private float obstacleCheckDistance;
    [SerializeField] private float evadeDuration; 
    [Tooltip("Ukuran kotak fisik musuh agar tidak menembus dinding")]
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.8f, 0.8f);
    [Tooltip("Jarak batas toleransi berhenti di depan dinding")]
    [SerializeField] private float skinWidth = 0.05f;

    [Header("Rotate")]
    [SerializeField] private bool rotateToDirection = true;
    [SerializeField] private float spriteFacingAngle;

    [Header("Bounds Area 2D / Boss Patrol Area")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Vector2 areaSize;
    [SerializeField] private Vector2 padding;
    [SerializeField] private float waypointTolerance = 0.1f;

    private Vector2 areaCenter = Vector2.zero;
    private Vector2 moveDir;
    private EnemyShoot enemyShoot;
    private EnemyData enemyData;
    private Transform target;
    private float targetAngle;
    
    private bool isEvadingObstacle = false;
    private bool isWaiting = false;
    private bool wasAligned = false; 
    private bool isMovingHorizontal;

    private Vector2[] patrolCorners;
    private int currentCornerIndex = 0;

    private void Awake()
    {
        enemyShoot = GetComponent<EnemyShoot>();
        enemyData = GetComponent<EnemyData>();
        targetAngle = transform.eulerAngles.z;

        if (useBounds) transform.position = ClampToBounds(transform.position);

        if (enemyType == EnemyType.Boss)
        {
            InitializeBossPatrolArea();
        }
    }

    private void Start()
    {
        if (enemyType == EnemyType.Normal) FindTarget();
    }

    private void Update()
    {
        if (enemyType == EnemyType.Boss) HandleBossMovement();
        else HandleNormalMovement();

        ApplyMovement();
    }

    private void InitializeBossPatrolArea()
    {
        Vector2 half = areaSize * 0.5f - padding;
        patrolCorners = new Vector2[4];
        
        patrolCorners[0] = new Vector2(areaCenter.x - half.x, areaCenter.y + half.y); 
        patrolCorners[1] = new Vector2(areaCenter.x + half.x, areaCenter.y + half.y); 
        patrolCorners[2] = new Vector2(areaCenter.x + half.x, areaCenter.y - half.y); 
        patrolCorners[3] = new Vector2(areaCenter.x - half.x, areaCenter.y - half.y); 

        float minDistance = float.MaxValue;
        int closestIndex = 0;
        
        for (int i = 0; i < patrolCorners.Length; i++)
        {
            float dist = Vector2.Distance((Vector2)transform.position, patrolCorners[i]);
            if (dist < minDistance)
            {
                minDistance = dist;
                closestIndex = i;
            }
        }

        transform.position = patrolCorners[closestIndex];
        currentCornerIndex = (closestIndex + 1) % 4;
    }

    private void HandleBossMovement()
    {
        if (patrolCorners == null || patrolCorners.Length == 0) return;

        Vector2 targetCorner = patrolCorners[currentCornerIndex];
        Vector2 dirToCorner = targetCorner - (Vector2)transform.position;

        if (dirToCorner.sqrMagnitude <= waypointTolerance * waypointTolerance)
        {
            currentCornerIndex = (currentCornerIndex + 1) % 4;
            targetCorner = patrolCorners[currentCornerIndex];
            dirToCorner = targetCorner - (Vector2)transform.position;
        }

        moveDir = dirToCorner.normalized;
        UpdateFacing(moveDir);
        enemyShoot.Shoot();
    }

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
        if (targetObj != null) target = targetObj.transform;
    }

    private bool CheckAlignmentWithTarget()
    {
        Vector2 myPos = transform.position;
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
        Vector2 rawDir = ((Vector2)target.position - (Vector2)transform.position);
        Vector2 faceDir = Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y) 
            ? new Vector2(Mathf.Sign(rawDir.x), 0f) 
            : new Vector2(0f, Mathf.Sign(rawDir.y));
        UpdateFacing(faceDir);
    }

    private void CalculateDirectionToTarget()
    {
        Vector2 rawDir = ((Vector2)target.position - (Vector2)transform.position);
        
        bool alignedX = Mathf.Abs(rawDir.x) <= alignmentThreshold;
        bool alignedY = Mathf.Abs(rawDir.y) <= alignmentThreshold;

        if (moveDir == Vector2.zero || (isMovingHorizontal && alignedX) || (!isMovingHorizontal && alignedY))
        {
            isMovingHorizontal = Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y);
        }

        Vector2 v = Vector2.zero;
        if (isMovingHorizontal) v.x = rawDir.x == 0f ? 0f : Mathf.Sign(rawDir.x);
        else v.y = rawDir.y == 0f ? 0f : Mathf.Sign(rawDir.y);

        moveDir = v;
        UpdateFacing(v);
    }

    private void CheckForObstacles()
    {
        if (moveDir == Vector2.zero) return;
 
        // Ini memastikan jarak deteksi selalu diukur dari luar kotak badan (hitbox) musuh,
        // sehingga dinding pasti terdeteksi walau obstacleCheckDistance nilainya kecil.
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, hitboxSize, 0f, moveDir, obstacleCheckDistance, obstacleMask);
        
        if (hit.collider != null)
        {
            StartCoroutine(HandleObstacleBehaviour());
        }
    }

    private IEnumerator HandleObstacleBehaviour()
    {
        isEvadingObstacle = true;
        
        // Simpan arah bergerak terakhir sebelum di-nol-kan.
        // Tujuannya agar saat menembak, musuh benar-benar menghadap ke blok yang menghalanginya.
        Vector2 previousMoveDir = moveDir;
        moveDir = Vector2.zero; 

        int randomAction = Random.Range(0, 2); 

        if (randomAction == 0)
        {
            // Memaksa musuh menghadap dinding secara presisi lalu menembak
            UpdateFacing(previousMoveDir);
            enemyShoot.Shoot();
            yield return new WaitForSeconds(0.5f); 
        }
        else
        {
            Vector2 rawDir = ((Vector2)target.position - (Vector2)transform.position);
            Vector2 evadeDir = Vector2.zero;
            
            if (Mathf.Abs(rawDir.x) > Mathf.Abs(rawDir.y)) 
            {
                evadeDir = new Vector2(0f, Random.value > 0.5f ? 1f : -1f);
                isMovingHorizontal = false;
            }
            else
            {
                evadeDir = new Vector2(Random.value > 0.5f ? 1f : -1f, 0f);
                isMovingHorizontal = true; 
            }

            // PERBAIKAN 3: Cek jalur Evasion. Jika arah menghindar yang terpilih
            // secara acak ternyata juga terhalang dinding, putar balik arahnya!
            RaycastHit2D evadeHit = Physics2D.BoxCast(transform.position, hitboxSize, 0f, evadeDir, obstacleCheckDistance, obstacleMask);
            if (evadeHit.collider != null)
            {
                evadeDir = -evadeDir; // Balik arah (misal awalnya ke kiri jadi ke kanan)
            }

            moveDir = evadeDir;
            UpdateFacing(moveDir);
            yield return new WaitForSeconds(evadeDuration); 
        }

        isEvadingObstacle = false;
    }

    private void ApplyMovement()
    {
        Vector2 displacement = moveDir * enemyData.data.moveSpeed * Time.deltaTime;
        float moveDistance = displacement.magnitude;

        // Cek BoxCast agar tidak menembus dinding secara fisik
        if (moveDistance > 0f)
        {
            RaycastHit2D hit = Physics2D.BoxCast(transform.position, hitboxSize, 0f, moveDir, moveDistance + skinWidth, obstacleMask);
            
            if (hit.collider != null)
            {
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
        if (useBounds)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(areaCenter, areaSize);
        }

        // Gambar BoxCast ukuran badan karakter
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, hitboxSize);

        if (enemyType == EnemyType.Boss)
        {
            Gizmos.color = Color.magenta;
            Vector2 half = areaSize * 0.5f - padding;
            Vector2 tl = new Vector2(areaCenter.x - half.x, areaCenter.y + half.y); 
            Vector2 tr = new Vector2(areaCenter.x + half.x, areaCenter.y + half.y); 
            Vector2 br = new Vector2(areaCenter.x + half.x, areaCenter.y - half.y); 
            Vector2 bl = new Vector2(areaCenter.x - half.x, areaCenter.y - half.y); 
            Gizmos.DrawLine(tl, tr); Gizmos.DrawLine(tr, br); Gizmos.DrawLine(br, bl); Gizmos.DrawLine(bl, tl);
        }
        else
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