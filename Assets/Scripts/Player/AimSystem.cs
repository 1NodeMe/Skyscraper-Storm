using UnityEngine;
using Unity.Cinemachine;

public class AimSystem : MonoBehaviour
{
    [Header("Cinemachine")]
    [SerializeField] public CinemachineCamera virtualCamera;

    [Header("Aim Offset")] 
    [SerializeField] private float maxOffsetDistance = 5f;    // насколько далеко камера уходит к мыши
    [SerializeField] private float offsetLerpSpeed = 5f;

    [Header("Zoom")] 
    [SerializeField] private float normalZoom = 8f;           // обычный OrthographicSize
    [SerializeField] private float aimZoom = 5f;              // зум при прицеле
    [SerializeField] private float zoomLerpSpeed = 5f;

    [Header("Input")] 
    [SerializeField] private KeyCode aimKey = KeyCode.Mouse1; // ПКМ

    public CinemachinePositionComposer framingTransposer;
    private float currentZoom;
    private Vector3 currentOffset;

    private void Awake()
    {
        if (virtualCamera == null)
        {
            virtualCamera = FindFirstObjectByType<CinemachineCamera>();
        }

        if (virtualCamera == null)
        {
            Debug.LogWarning("AimSystem: CinemachineVirtualCamera is not assigned.");
            return;
        }

        // Пытаемся взять FramingTransposer (для 2D это самый частый Body)
        framingTransposer = virtualCamera.GetComponent<CinemachinePositionComposer>();

        currentZoom = virtualCamera.Lens.OrthographicSize;
        if (Mathf.Approximately(currentZoom, 0f))
            currentZoom = normalZoom;
    }

    private void LateUpdate()
    {
        if (virtualCamera == null)
            return;

        bool isAiming = Input.GetKey(aimKey);

        UpdateCameraOffset(isAiming);
        UpdateCameraZoom(isAiming);
    }

    private void UpdateCameraOffset(bool isAiming)
    {
        Vector3 targetOffset = Vector3.zero;

        if (isAiming)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
                return;

            // Позиция мыши в мире
            Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = transform.position.z;

            Vector3 dir = mouseWorld - transform.position;
            float dist = Mathf.Clamp(dir.magnitude, 0f, maxOffsetDistance);
            if (dist > 0.001f)
            {
                dir.Normalize();
                Vector3 worldOffset = dir * dist;

                targetOffset = worldOffset;
            }
        }

        currentOffset = Vector3.Lerp(currentOffset, targetOffset, offsetLerpSpeed * Time.deltaTime);

        if (framingTransposer != null)
        {
            // Через FramingTransposer (Body = Framing Transposer)
            framingTransposer.TargetOffset = new Vector3(
                currentOffset.x,
                currentOffset.y,
                framingTransposer.TargetOffset.z
            );
        }
        else
        {
            // Если Body другой (например, в новой версии) — просто двигаем виртуальную камеру
            Transform camTransform = virtualCamera.transform;
            Vector3 basePos = transform.position;
            Vector3 targetPos = new Vector3(
                basePos.x + currentOffset.x,
                basePos.y + currentOffset.y,
                camTransform.position.z
            );
            camTransform.position = Vector3.Lerp(camTransform.position, targetPos, offsetLerpSpeed * Time.deltaTime);
        }
    }

    private void UpdateCameraZoom(bool isAiming)
    {
        float targetZoom = isAiming ? aimZoom : normalZoom;
        currentZoom = Mathf.Lerp(currentZoom, targetZoom, zoomLerpSpeed * Time.deltaTime);
        virtualCamera.Lens.OrthographicSize = currentZoom;
    }
}
