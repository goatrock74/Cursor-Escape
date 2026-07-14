using DG.Tweening;
using System.Collections;
using UnityEngine;

public class TrapRight : MonoBehaviour
{
    // [수정] 처음 위치의 '좌표값(Vector3)'을 정확히 기억하기 위한 변수
    private Vector3 startPos;

    [Header("Trap Settings")]
    [SerializeField] private Vector2 boxpos;
    [SerializeField] private Vector2 boxSize;
    [SerializeField] private LayerMask targetlayer;
    [SerializeField] private float xpos=-10;
    [SerializeField] private float speed = 0.7f;

    private bool istouch;
    private bool isMoving = false; // 함정이 이미 움직이고 있는지 체크하는 변수

    private void Awake()
    {
        // [수정] 게임이 시작될 때 현재 위치의 '값'을 복사해서 저장합니다.
        startPos = transform.position;
    }

    private void Start()
    {
        // [구독] 플레이어가 부활할 때(OnPlayerRespawned), 나의 ResetTrap 메서드가 실행되도록 등록합니다.
        PlayerDeadSTage1.OnPlayerRespawned += ResetTrap;
    }

    private void OnDestroy()
    {
        // [구독 취소] 게임이 꺼지거나 다른 맵으로 넘어가서 이 함정이 파괴될 때 구독을 해제합니다.
        PlayerDeadSTage1.OnPlayerRespawned -= ResetTrap;
    }

    private void Update()
    {
        // 이미 움직이고 있다면 중복 실행을 막기 위해 아래 코드를 실행하지 않습니다.
        if (isMoving) return;

        istouch = Physics2D.OverlapBox(boxpos, boxSize, 0, targetlayer);
        if (istouch)
        {
            // [수정] Update에서 코루틴을 올바르게 실행하기 위해 StartCoroutine을 사용합니다.
            StartCoroutine(MoveTrapRoutine());
        }
    }

    private IEnumerator MoveTrapRoutine()
    {
        isMoving = true; // 함정이 작동 중임을 표시 (중복 실행 방지)

        // DOTween이 끝날 때까지 코루틴이 기다리도록 .WaitForCompletion()을 붙여줍니다.
        yield return transform.DOMoveX(xpos, speed).WaitForCompletion();
    }

    // [수정] 유니티 기본 메서드인 Reset()과 충돌을 피하기 위해 이름을 ResetTrap으로 변경했습니다.
    public void ResetTrap()
    {
        // 1. 혹시 DOTween이 이동 중이었다면 즉시 멈춥니다.
        transform.DOKill();

        // 2. Awake에서 기억해두었던 처음 위치(값)로 정확하게 되돌립니다.
        transform.position = startPos;

        // 3. 다시 작동할 수 있도록 상태 변수들을 초기화합니다.
        isMoving = false;
        istouch = false;

        Debug.Log("함정이 처음 위치로 안전하게 리셋되었습니다.");
    }

    // 에디터 뷰에서 충돌 박스 크기를 시각적으로 확인하기 위한 코드 (기존과 동일)
    private void OnDrawGizmosSelected()
    {
        if (boxpos == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxpos, boxSize);
    }
}
