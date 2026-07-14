using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Coroutine을 쓰기 위해 추가

public class FadeManger : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private int sceneNumder;
    public static FadeManger instance;

    private void Awake()
    {
        instance = this;

        // 1. 게임이 시작되자마자 화면을 무조건 강제로 까맣게(알파 1) 만듭니다.
        if (panel != null)
        {
            panel.alpha = 1f;
        }
    }

    private void Start()
    {
        // 2. 화면 준비가 끝나는 Start 단계에서 페이드인을 실행합니다.
        FadeIn();
    }

    public void FadeIn()
    {
        // 3. 혹시 모를 타이밍 문제를 방지하기 위해 코루틴으로 안전하게 실행합니다.
        StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        // 아주 잠깐(한 프레임) 대기하여 유니티가 UI를 완전히 그리도록 만듭니다.
        yield return null;

        // 1초 동안 알파 값을 0으로 만들며 선명해집니다.
        panel.DOFade(0f, 1f);
    }

    public void DoFadeoutNext()
    {
        panel.DOFade(1f, 1f)
             .OnComplete(() =>
             {
                 SceneManager.LoadScene(sceneNumder);
             });
    }

    public void DoFadeOut()
    {
        panel.DOFade(1f, 1f);
    }
}