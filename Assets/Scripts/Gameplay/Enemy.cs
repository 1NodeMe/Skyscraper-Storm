using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Detection")] 
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float shootCooldown = 0.5f;

    [Header("Shooting")] 
    [SerializeField] private Transform firePoint;           // ����� �����

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private int direction = 1; // 1 ������, -1 �����
    private float lastShootTime;
    private Transform player;
    public ParticleSystem pt;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        pt = GetComponentInChildren<ParticleSystem>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        Patrol();
        DetectAndShootPlayer();
    }

    private void Patrol()
    {
        // ������� �������� ����-���� ������������ ��������� �������
        float offsetFromStart = transform.position.x - startPosition.x;
        if (Mathf.Abs(offsetFromStart) >= patrolDistance)
        {
            direction *= -1;
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // �������� �������
        if (direction > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (direction < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void DetectAndShootPlayer()
    {
        if (player == null)
            return;

        // ����������� ������� ����� (����������� �������� �� X)
        Vector2 lookDir = new Vector2(direction, 0f);
        Vector2 origin = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(origin, lookDir, detectionRange, playerLayer);
        Debug.DrawRay(origin, lookDir * detectionRange, Color.yellow);

        if (hit.collider != null && hit.collider.transform == player)
        {
            // ����� � ���� ��������� �� ����
            if (Time.time >= lastShootTime + shootCooldown)
            {
                // ��������� �������: ���������� ShooterManager � ������������ �� ������
                ShootAtPlayer();
                lastShootTime = Time.time;
            }
        }
    }

    private void ShootAtPlayer()
    {
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        Vector3 dir = (player.position - origin).normalized;

        RaycastHit2D hit2D = Physics2D.Raycast(origin, dir, 20f);
        Debug.DrawRay(origin, dir * 10f, Color.red, 0.2f);
        pt.Play();

        if (hit2D.collider != null)
        {
            if (!hit2D.collider.CompareTag(gameObject.tag))
            {
                IDamage damageable = hit2D.collider.GetComponent<IDamage>();
                if (damageable != null)
                {
                    damageable.TakeDamage(10);
                }
            }
        }
    }
}
