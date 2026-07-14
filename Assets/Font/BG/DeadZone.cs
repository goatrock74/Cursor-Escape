using System.Collections;
using UnityEngine;
using DG.Tweening;

public class DeadZone : MonoBehaviour
{
    [SerializeField] private GameObject bridge;

    [Header("카메라 연출 설정")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeStrength = 0.4f;

    private bool isBridgeSpawned = false;
    private Vector3 originalScale; // 브릿지의 진짜 원래 크기를 기억할 변수

    private void Awake()
    {
        if (bridge != null)
        {
            // 인스펙터에 설정된 브릿지의 진짜 크기를 저장합니다 (1,1,0 버그 해결)
            originalScale = bridge.transform.localScale;

            bridge.SetActive(false);
            bridge.transform.localScale = Vector3.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ShowBridgeAnimate();
        }
    }

    public void ShowBridgeAnimate()
    {
        if (bridge == null) return;
        if (isBridgeSpawned) return;

        isBridgeSpawned = true;

        bridge.transform.DOKill();
        if (cameraPivot != null) cameraPivot.DOKill();

        bridge.SetActive(true);
        bridge.transform.localScale = Vector3.zero;

        // 1. 카메라도 브릿지 쪽으로 슬쩍 당겨지는 연출
        if (cameraPivot != null)
        {
            Vector3 directionToBridge = (bridge.transform.position - cameraPivot.position).normalized;
            cameraPivot.DOPunchPosition(directionToBridge * 0.3f, 0.8f, 2, 0.5f);
        }

        // 2. 브릿지 스케일 업 애니메이션 (originalScale로 변경!)
        bridge.transform.DOScale(originalScale, 0.8f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => {

                // 3. 브릿지가 다 커진 순간 (쿵!) -> 브릿지와 카메라 동시 흔들기
                bridge.transform.DOPunchPosition(new Vector3(0, 0.3f, 0), 0.5f, 10, 1);

                if (cameraPivot != null)
                {
                    cameraPivot.DOShakePosition(shakeDuration, shakeStrength, 15, 90f, false, true);
                    cameraPivot.DOShakeRotation(shakeDuration, 1.5f, 15, 90f, true);
                }
            });
    }

    public void ResetBridge()
    {
        isBridgeSpawned = false;
        if (bridge != null)
        {
            bridge.transform.DOKill();
            bridge.transform.localScale = Vector3.zero;
            bridge.SetActive(false);
        }
    }
}