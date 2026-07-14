using System; // [추정] Action 이벤트를 사용하기 위해 반드시 필요합니다!
using System.Collections;
using UnityEngine;

public class PlayerDeadSTage1 : MonoBehaviour
{
    // [추가] 플레이어가 부활했을 때 전국의 모든 함정/몬스터에게 보낼 방송 신호(이벤트)
    public static event Action OnPlayerRespawned;

    [Header("Respawn Settings")]
    [SerializeField] private Transform startpoint;
    [SerializeField] private TrailRenderer trail;

    private bool _isDead = false;
    private Rigidbody2D _rigid;
    private Collider2D _collider;
    private SpriteRenderer _sprite;
    private Player _playerScript;

    private RigidbodyConstraints2D _originalConstraints;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _playerScript = GetComponent<Player>();
        _collider = GetComponent<Collider2D>();
        _sprite = GetComponent<SpriteRenderer>();

        if (_rigid) _originalConstraints = _rigid.constraints;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isDead) return;

        if (collision.gameObject.CompareTag("Trap"))
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        _isDead = true;

        // [추가] 플레이어가 죽을 때마다 PlayerPrefs에서 기존 값을 가져와 +1 한 뒤 저장합니다.
        // 첫 실행이라 저장된 값이 없다면 기본값 0에서 시작하여 1이 됩니다.
        int currentDeaths = PlayerPrefs.GetInt("DeathCount", 0);
        PlayerPrefs.SetInt("DeathCount", currentDeaths + 1);
        PlayerPrefs.Save(); // 데이터를 디스크에 즉시 안전하게 저장합니다.

        // 1. 죽음 처리 (조작 잠금 및 물리 정지)
        if (_playerScript) _playerScript.SetEnableMove(false);
        if (trail) trail.enabled = false;
        if (_rigid)
        {
            _rigid.linearVelocity = Vector2.zero;
            _rigid.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            _rigid.simulated = false; // 물리 시뮬레이션 일시 정지
        }
        if (_collider) _collider.isTrigger = true;
        if (_sprite) _sprite.enabled = false; // 죽었을 때 모습 감추기

        if (FadeManger.instance != null) FadeManger.instance.DoFadeOut();

        yield return new WaitForSeconds(1f);

        // 2. 위치 이동
        transform.position = startpoint.position;

        // 3. 부활 세팅 (모든 설정을 다시 원래대로 복구)
        if (_sprite) _sprite.enabled = true;
        if (_collider) _collider.isTrigger = false;
        if (_rigid)
        {
            _rigid.simulated = true; // 물리 다시 켜기
            _rigid.constraints = _originalConstraints;
            _rigid.linearVelocity = Vector2.zero;
        }
        if (trail) trail.enabled = true;
        if (_playerScript) _playerScript.SetEnableMove(true);

        // 부활 직후 상태 해제
        _isDead = false;

        // [수정] 특정 함정 하나만 리셋하던 기존 코드를 지우고, 
        // 이 이벤트를 구독한 모든 함정들에게 "나 부활했으니 다들 리셋해!"라고 방송을 보냅니다.
        OnPlayerRespawned?.Invoke();

        if (FadeManger.instance != null) FadeManger.instance.FadeIn();
    }
}