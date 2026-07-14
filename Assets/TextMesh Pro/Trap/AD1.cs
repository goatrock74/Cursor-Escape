using DG.Tweening;
using UnityEngine;

public class AD1 : MonoBehaviour
{
    [Header("장애물 설정")]
    [SerializeField] private float dropTime = 0.15f;
    [SerializeField] private float returnTime = 2f;
    [SerializeField] private float targetY = -2f;
    [SerializeField] private float delayTime = 2f;

    [Header("흔들림(Shake) 설정")]
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakePower = 0.5f;

    private Rigidbody2D rigid;
    public GameObject warning;

    private float startPosY;
    private float startPosX;

    // ★ 추가: 현재 실행 중인 시퀀스를 기억해서 겹치지 않게 관리
    private Sequence currentSeq;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        rigid.bodyType = RigidbodyType2D.Kinematic;

        startPosY = transform.position.y;
        startPosX = transform.position.x;

        if (warning != null) warning.SetActive(false);

        StartDropSequence();
    }

    private void StartDropSequence()
    {
        // ★ 핵심 해결책 1: 기존에 돌고 있는 애니메이션이 있다면 무조건 강제 종료! (중복 방지)
        if (currentSeq != null && currentSeq.IsActive())
        {
            currentSeq.Kill();
        }

        currentSeq = DOTween.Sequence();
        currentSeq.SetUpdate(UpdateType.Fixed); // 물리 엔진 타이밍에 맞춤

        float silentDelay = Mathf.Max(0f, delayTime - 1f);

        // 1. 대기
        currentSeq.AppendInterval(silentDelay);
        currentSeq.AppendCallback(() => { if (warning != null) warning.SetActive(true); });
        currentSeq.AppendInterval(0.5f);
        currentSeq.AppendCallback(() => { if (warning != null) warning.SetActive(false); });

        // 2. 팍! 떨어지기
        currentSeq.Append(rigid.DOMoveY(targetY, dropTime).SetEase(Ease.InExpo));

        // ★ 핵심 해결책 2: 바닥에 닿자마자 좌표를 강제로 묶어버림 (안 뚫리게)
        currentSeq.AppendCallback(() => {
            rigid.position = new Vector2(startPosX, targetY);
            transform.position = new Vector3(startPosX, targetY, transform.position.z);
        });

        // 3. 흔들리기 (X축으로만 흔들리게 강제 지정)
        currentSeq.Append(transform.DOShakePosition(shakeDuration, new Vector3(shakePower, 0, 0), 20));

        // ★ 핵심 해결책 3: 흔들림이 끝난 후 다시 한번 좌표 강제 고정
        currentSeq.AppendCallback(() => {
            rigid.position = new Vector2(startPosX, targetY);
            transform.position = new Vector3(startPosX, targetY, transform.position.z);
        });

        // 4. 올라가기
        currentSeq.Append(rigid.DOMoveY(startPosY, returnTime).SetEase(Ease.InOutSine));

        // 반복
        currentSeq.OnComplete(() => StartDropSequence());
    }

    // ★ 핵심 해결책 4: 오브젝트가 파괴되거나 비활성화될 때, 찌꺼기 애니메이션이 남지 않게 청소
    private void OnDisable()
    {
        if (currentSeq != null)
        {
            currentSeq.Kill();
        }
    }
}