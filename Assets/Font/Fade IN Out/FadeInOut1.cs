using DG.Tweening;
using UnityEngine;

public class FadeInOut1 : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public static FadeInOut1 instance;

    private void Awake()
    {
        instance = this;
        // 시작할 때 즉시(0초 동안) 화면을 검은색(알파 1)으로 채웁니다.
        canvasGroup.DOFade(1f, 0f);
    }

    private void Start()
    {
        FadeIn();
    }

    public void FadeIn()
    {
        canvasGroup.DOFade(0f, 3f);
    }

    public void FadeOut()
    {
        canvasGroup.DOFade(1f, 2f);
    }

    // [수정 완료] 죽었을 때 즉시 팍! 검은색으로 만드는 함수
    public void InstantBlack()
    {
        if (canvasGroup != null)
        {
            // DOTween을 사용해 0초 만에(즉시) 알파값을 1로 만듭니다.
            canvasGroup.DOFade(1f, 0.5f);

            // 만약 오브젝트 자체가 꺼져있을 상황을 대비한다면 아래 줄 유지
            canvasGroup.gameObject.SetActive(true);
        }
    }
}