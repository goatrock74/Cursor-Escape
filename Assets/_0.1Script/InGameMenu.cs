using DG.Tweening;
using System.Collections;
using UnityEngine;

public class InGameMenu : MonoBehaviour
{
    private RectTransform rect;
    private bool isshow = true;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // ESC를 누르면 판넬의 위치만 부드럽게 왔다 갔다 합니다.
        // 게임 정지/해제 기능과 일시정지 중 애니메이션 재생(.SetUpdate)만 남겨둡니다.
        if (Input.GetKeyDown(KeyCode.Escape) && isshow)
        {
            isshow = false;
            rect.DOAnchorPosX(691f, 0.7f).SetUpdate(true);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) && !isshow)
        {
            isshow = true;
            rect.DOAnchorPosX(1700f, 0.7f).SetUpdate(true);
            return;
        }
    }
}