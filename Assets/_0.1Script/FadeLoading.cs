using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // 씬 전환을 위해 필수
using DG.Tweening; // DOTween 사용을 위해 필수

public class FadeLoading : MonoBehaviour
{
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

        // 2. 선명해진 채로 5초 동안 대기
        yield return new WaitForSeconds(3f);

        // 3. 화면이 다시 흐려짐/어두워짐 (패널 불투명화: 알파 0 -> 1)
        yield return panel.DOFade(1f, fadeDuration).WaitForCompletion();

        // 부드러운 전환을 위해 암전된 상태로 잠시 대기 (0.5초)
        yield return new WaitForSeconds(0.5f);

        // 4. 다음 씬으로 전환
            SceneManager.LoadScene(nextSceneIndex);
    }
}