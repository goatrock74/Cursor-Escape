using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerOppsite : MonoBehaviour
{
    private Rigidbody2D _rigid;
    private TrailRenderer _trail;
    public Vector2 _moveDir { get; private set; }

    [Header("Movement")]
    [SerializeField] private float _speed = 8f;
    [SerializeField] private float jumpPower = 12f;
    private float lastmoveDir = 1f;
    private bool enableMove = true;
    private float originalGravity;

    [Header("Jump Extra")]
    private bool isGrounded = false;
    private bool canDoubleJump = false;

    [Header("Dash")]
    [SerializeField] private float dashPower = 20f;
    [SerializeField] private AnimationCurve dashCurve;
    [SerializeField] private float dashDuration = 0.3f; // ★ 대시 지속 시간: 0.3초
    [SerializeField] private float dashCooldown = 1f;   // ★ 대시 쿨타임: 1초

    private float dashTimer = 0f;
    private float cooldownTimer = 0f;
    private bool isDashing = false;

    [Header("Ground Check")]
    [SerializeField] private Transform groundChecker;
    [SerializeField] private Vector2 boxSize;
    [SerializeField] private LayerMask whatIsGround;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _trail = GetComponent<TrailRenderer>();
        if (_trail) _trail.emitting = false;
        originalGravity = _rigid.gravityScale;
    }

    private void Update()
    {
        // 1. 대시 타이머 처리 (Update에서 Time.deltaTime으로 깎아 프레임과 정확히 동기화)
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                EndDash();
            }
            return; // 대시 중에는 아래의 입력 로직을 무시
        }

        // 2. 쿨타임 타이머 처리
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (!enableMove) return;

        // 실시간 땅 체크
        isGrounded = Physics2D.OverlapBox(groundChecker.position, boxSize, 0, whatIsGround);

        if (isGrounded) canDoubleJump = false;

        // 대시 입력 (쿨타임이 0 이하일 때만 발동)
        if (Keyboard.current.shiftKey.wasPressedThisFrame && cooldownTimer <= 0)
        {
            StartDash();
        }

        // 점프 입력 (점프는 그대로 유지)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isGrounded)
            {
                ExecuteJump();
            }
            else if (canDoubleJump)
            {
                ExecuteJump();
                canDoubleJump = false;
                Debug.Log("보너스 공중 점프 발동!");
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            // 타이머 관리는 Update로 넘겼으므로, 여기서는 현재 진행도(progress)만 계산하여 속도를 적용합니다.
            // Mathf.Clamp01을 사용해 값이 0~1 사이를 벗어나지 않게 안전장치를 둡니다.
            float progress = Mathf.Clamp01(1f - (dashTimer / dashDuration));
            // 반대로 뒤집힌 lastmoveDir에 의해 대시 방향도 자동으로 반대가 됩니다.
            _rigid.linearVelocity = new Vector2(lastmoveDir * dashPower * dashCurve.Evaluate(progress), 0f);
        }
        else if (enableMove)
        {
            _rigid.linearVelocityX = _moveDir.x * _speed;
        }
    }

    private void ExecuteJump()
    {
        _rigid.linearVelocity = new Vector2(_rigid.linearVelocity.x, 0f);
        _rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }

    private void StartDash()
    {
        isDashing = true;
        enableMove = false;
        dashTimer = dashDuration; // 0.3초 장전
        _rigid.gravityScale = 0f;
        _rigid.linearVelocity = Vector2.zero;
        if (_trail) _trail.emitting = true;
    }

    private void EndDash()
    {
        isDashing = false;
        enableMove = true;
        cooldownTimer = dashCooldown; // ★ 대시가 끝난 "바로 그 순간"부터 1초 쿨타임 시작!
        _rigid.gravityScale = originalGravity;

        // 대시가 끝난 후 뚝 끊기지 않고 현재 이동 방향 속도를 자연스럽게 이어받도록 수정
        _rigid.linearVelocity = new Vector2(_moveDir.x * _speed, 0f);

        if (_trail) _trail.emitting = false;
        UpdateCurrentInput();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("JumpPlus"))
        {
            canDoubleJump = true;
            Debug.Log("점프 보너스 획득! 공중 점프 가능");
        }
    }

    public void SetEnableMove(bool enable)
    {
        enableMove = enable;
        if (!enable)
        {
            isDashing = false;
            _moveDir = _rigid.linearVelocity = Vector2.zero;
            _rigid.gravityScale = originalGravity;
            if (_trail) { _trail.emitting = false; _trail.Clear(); }
        }
        else UpdateCurrentInput();
    }

    // ★ 수정된 부분 1: 입력값의 X축 방향을 반대로 뒤집음
    private void OnMove(InputValue value)
    {
        if (!enableMove || isDashing) { _moveDir = Vector2.zero; return; }

        Vector2 inputVector = value.Get<Vector2>();
        // X축 방향을 반대로 뒤집어 저장 (-1을 곱함)
        _moveDir = new Vector2(-inputVector.x, inputVector.y);

        if (_moveDir.x != 0) lastmoveDir = Mathf.Sign(_moveDir.x);
    }

    // ★ 수정된 부분 2: 직접 키 입력을 체크할 때 방향 연산을 반대로 뒤집음
    private void UpdateCurrentInput()
    {
        float moveX = 0f;
        // 왼쪽 키를 누르면 오른쪽(+1), 오른쪽 키를 누르면 왼쪽(-1)으로 이동하도록 수정
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX += 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX -= 1f;

        _moveDir = new Vector2(moveX, 0f);
        if (moveX != 0) lastmoveDir = Mathf.Sign(moveX);
    }

    private void OnDrawGizmos() => Gizmos.DrawWireCube(groundChecker.position, boxSize);
}