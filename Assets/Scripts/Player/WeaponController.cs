using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private bool flipWithPlayer = true; // если оружие ребЄнок игрока, можно просто довер€ть scale игрока

    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    private void Update()
    {
        RotateToMouse();
    }

    private void RotateToMouse()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = _transform.position.z;

        Vector3 dir = mouseWorld - _transform.position;
        if (dir.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // ѕоворот в 2D (ось Z)
        _transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        if (flipWithPlayer)
        {
            // если игрок смотрит влево, можно инвертировать по Y, чтобы спрайт оружи€ не был вверх ногами
            Vector3 localScale = _transform.localScale;
            localScale.y = angle > 90f || angle < -90f ? -Mathf.Abs(localScale.y) : Mathf.Abs(localScale.y);
            _transform.localScale = localScale;
        }
    }
}
