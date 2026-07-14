using System.Collections;
using UnityEngine;
using Unity.Cinemachine; // 🔥 시네머신 카메라 제어를 위해 추가

public class PlayerDead : MonoBehaviour
{
    [SerializeField] private Transform startpoint;
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private DeadZone deadZoneScript;

    // 🔥 충돌 순간 1번 카메라의 추적을 완전히 끊기 위해 추가
    [SerializeField] private CinemachineCamera camera1;

    private bool _isDead = false;
    public bool IsDead => _isDead;

    private Rigidbody2D _rigid;
    private Collider2D _collider;
    private SpriteRenderer _sprite; // 🔥 플레이어를 화면에서 안 보이게 끄기 위해 추가
    private Player _playerScript;
    private RigidbodyConstraints2D _originalConstraints;

    private int _deathCount = 0;
    public int DeathCount => _deathCount;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _playerScript = GetComponent<Player>();
        _collider = GetComponent<Collider2D>();
        _sprite = GetComponent<SpriteRenderer>(); // 스프라이트 컴포넌트 가져오기

        if (_rigid)
        {
            _originalConstraints = _rigid.constraints;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Trap") && !_isDead)
        {
            _deathCount++;
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        _isDead = true;

        // 조작 잠금 및 트레일 끄기
        if (_playerScript) _playerScript.SetEnableMove(false);
        if (trail) trail.enabled = false;

        // ---------------- [🔥 핵심: 딱 '처음 죽었을 때만' 플레이어 끄기] ----------------
        if (_deathCount == 1)
        {
            // 1. 1번 카메라가 플레이어 타겟을 쫓아가지 못하도록 '그 즉시' null로 만듭니다. (카메라 내려감 방지)
            if (camera1) camera1.Follow = null;

            // 2. SetActive(false)와 동일한 효과를 냅니다. (코루틴 유지용)
            if (_sprite) _sprite.enabled = false;       // 플레이어 이미지를 꺼서 숨김
            if (_rigid) _rigid.simulated = false;       // 중력 및 물리 엔진을 완전히 꺼서 정지
            if (_collider) _collider.isTrigger = true;   // 충돌체 무력화

            // 브릿지 연출 시작
            if (deadZoneScript != null) deadZoneScript.ShowBridgeAnimate();

            // 플레이어가 완벽히 꺼진 상태로 2초 동안 브릿지 연출을 감상합니다.
            yield return new WaitForSeconds(2f);

            // 아무도 모르게 시작 지점으로 안전하게 이동
            transform.position = startpoint.position;

            // 화면이 2번 카메라에 가 있을 때, 1번 카메라가 시작 지점에 가 있는 플레이어를 다시 바라보게 설정합니다.
            if (camera1) camera1.Follow = transform;

            // 남은 연출 시간 대기 (총 5.2초)
            yield return new WaitForSeconds(3.2f);
        }
        // ---------------- [두 번째 이상 죽음] ----------------
        else
        {
            // 두 번째부터는 플레이어를 끄지 않고, 원래 기획하셨던 '아래로 떨어지며 암전' 연출을 사용합니다.
            if (camera1) camera1.Follow = null;

            if (_rigid)
            {
                _rigid.linearVelocity = Vector2.zero;
                _rigid.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            }
            if (_collider) _collider.isTrigger = true;

            FadeInOut1.instance.FadeOut();
            yield return new WaitForSeconds(2f); // 떨어지며 암전되는 시간

            if (_rigid) _rigid.simulated = false;
            if (_collider) _collider.isTrigger = false;

            transform.position = startpoint.position;
            if (camera1) camera1.Follow = transform;
        }

        // 3. 부활 (모든 세팅 완상복구하여 플레이어를 다시 켭니다)
        if (trail) trail.enabled = true;
        if (_playerScript) _playerScript.SetEnableMove(true);

        // 🔥 첫 번째 죽음 때 꺼놓았던 이미지와 물리를 다시 활성화합니다.
        if (_sprite) _sprite.enabled = true;
        if (_collider) _collider.isTrigger = false;
        if (_rigid)
        {
            _rigid.simulated = true;
            _rigid.constraints = _originalConstraints;
            _rigid.linearVelocity = Vector2.zero;
        }

        if (_deathCount > 1)
        {
            FadeInOut1.instance.FadeIn();
            yield return new WaitForSeconds(3f);
        }

        _isDead = false;
    }
}