using UnityEngine;

[DefaultExecutionOrder(-100)]
public class InputReader : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";

    [SerializeField] private KeyCode _jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode _attackKey = KeyCode.J;

    private bool _jumpPressed;
    private bool _attackPressed;

    public float HorizontalInput { get; private set; }

    private void Update()
    {
        HorizontalInput = Input.GetAxisRaw(HorizontalAxis);

        if (Input.GetKeyDown(_jumpKey))
            _jumpPressed = true;

        if (Input.GetKeyDown(_attackKey))
            _attackPressed = true;
    }

    public bool ConsumeJumpPress()
    {
        bool wasPressed = _jumpPressed;
        _jumpPressed = false;
        return wasPressed;
    }

    public bool ConsumeAttackPress()
    {
        bool wasPressed = _attackPressed;
        _attackPressed = false;
        return wasPressed;
    }
}