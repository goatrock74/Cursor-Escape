using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위해 필수
using DG.Tweening; // DOTween 사용을 위해 필수

public class TextFadeEnding : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private CanvasGroup panel; // 연결할 판넬의 CanvasGroup
    [SerializeField] private float fadeDuration = 1.0f; // 페이드에 걸리는 시간
    [SerializeField] private int nextSceneIndex; // 이동할 다음 씬 인덱스

    private void Start()
    {

        // [초기화] 게임이 시작될 때는 화면을 완전히 가린 상태(알파값 1)로 시작합니다.
        panel.alpha = 1f;
        // 코루틴 실행
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        // 1. 화면이 선명해짐 (패널 투명화: 알파 1 -> 0)
        yield return panel.DOFade(0f, fadeDuration).WaitForCompletion();
    }
}
