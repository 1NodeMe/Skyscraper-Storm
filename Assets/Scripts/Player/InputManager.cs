using UnityEngine;
using System;

public class InputManager : MonoBehaviour
{
    [Header("Axes Names")]
    [SerializeField] private string horizontalAxis = "Horizontal";

    [Header("Buttons Names")]
    [SerializeField] private string jumpButton = "Jump";
    [SerializeField] private string crouchButton = "Crouch";
    [SerializeField] private string runButton = "Fire3"; // по умолчанию LeftShift в Input Manager
    [SerializeField] private string fireButton = "Fire1";
    [SerializeField] private string aimButton = "Fire2";

    public float Horizontal { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool JumpReleased { get; private set; }
    public bool JumpHeld { get; private set; }
    public bool CrouchHeld { get; private set; }
    public bool RunHeld { get; private set; }
    public bool FirePressed { get; private set; }
    public bool FireHeld { get; private set; }
    public bool FireReleased { get; private set; }
    public bool AimHeld { get; private set; }

    public event Action OnJumpPressed;
    public event Action OnJumpReleased;
    public event Action OnFirePressed;
    public event Action OnFireReleased;

    void Update()
    {
        ReadAxes();
        ReadButtons();
    }

    private void ReadAxes()
    {
        Horizontal = Input.GetAxisRaw(horizontalAxis);
    }

    private void ReadButtons()
    {
        // Jump
        JumpPressed = Input.GetButtonDown(jumpButton);
        JumpReleased = Input.GetButtonUp(jumpButton);
        JumpHeld = Input.GetButton(jumpButton);

        if (JumpPressed)
            OnJumpPressed?.Invoke();
        if (JumpReleased)
            OnJumpReleased?.Invoke();

        // Crouch (дублируем на Ctrl/C, если нужно)
        CrouchHeld = Input.GetButton(crouchButton) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);

        // Run (обычно Shift)
        RunHeld = Input.GetButton(runButton) || Input.GetKey(KeyCode.LeftShift);

        // Fire / Aim
        FirePressed = Input.GetButtonDown(fireButton);
        FireReleased = Input.GetButtonUp(fireButton);
        FireHeld = Input.GetButton(fireButton);
        AimHeld = Input.GetButton(aimButton);

        if (FirePressed)
            OnFirePressed?.Invoke();
        if (FireReleased)
            OnFireReleased?.Invoke();

        if(Input.GetKey(KeyCode.Escape))
        {
            UIManager.Instance.pauseMenu.Toggle();
        }
    }
}
