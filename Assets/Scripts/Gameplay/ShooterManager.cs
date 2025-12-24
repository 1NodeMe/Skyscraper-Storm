using Unity.VisualScripting;
using UnityEngine;

public class ShooterManager : MonoBehaviour
{
    [Header("Shooting Settings")] 
    public float shootRange = 100f;
    public float shootDamage = 25f;
    public float shootRate = 0.5f;

    [Header("References")] 
    public AimSystem aimSystem; // источник направлени€ прицела (камера/игрок)
    private ParticleSystem muzzleEffect;
    public Transform firePoint; // точка выстрела (ствол оружи€), опционально
    public bool isPlayer;
    private float nextShootTime;
        
    void Awake()
    {
        muzzleEffect = GetComponentInChildren<ParticleSystem>();
    }
    private void Update()
    {
        HandleShoot();
    }

    private void HandleShoot()
    {
        if (Time.time < nextShootTime)
            return;

        if (!Input.GetButtonDown("Fire1"))
            return;

        if (aimSystem == null)
        {
            Debug.LogWarning("ShooterManager: AimSystem reference is not set.");
            return;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("ShooterManager: Main Camera not found.");
            return;
        }

        // Ќаправление выстрела берЄм по положению мыши (то же, что использует AimSystem)
        Vector3 origin;
        if (firePoint != null)
            origin = firePoint.position;
        else
            origin = aimSystem.transform.position;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = origin.z;

        Vector3 direction = (mouseWorld - origin).normalized;

        Ray ray = new Ray(origin, direction);
        RaycastHit2D hit2D = Physics2D.Raycast(origin, direction, shootRange);

        if (hit2D.collider != null)
        {
            if (!hit2D.collider.CompareTag(gameObject.tag))
            {
                IDamage damageable = hit2D.collider.GetComponent<IDamage>();
                if (damageable != null)
                {
                    damageable.TakeDamage(shootDamage);
                }
            }
        }

        // Debug луч в сцене
        Debug.DrawRay(origin, direction * shootRange, Color.red, 0.2f);
        muzzleEffect.Play();
        nextShootTime = Time.time + shootRate;
    }
}
