using DG.Tweening;
using UnityEngine;
using TMPro;

public class FontMove : MonoBehaviour
{
    public RectTransform textRectTransform;

    // 월드 좌표 기준이므로 0.1 ~ 0.5 사이의 작은 값을 넣어야 조금만 움직입니다.
    public float moveDistance = 0.2f;
    public float duration = 1f;

    void Start()
    {
        // 만약 인스펙터에서 컴포넌트를 안 넣었다면 자동으로 찾아줍니다.
        if (textRectTransform == null)
        {
            textRectTransform = GetComponent<RectTransform>();
        }

        // 현재 내 월드 Y축 위치(position.y)에서 moveDistance만큼 더한 곳으로 이동합니다.
        textRectTransform.DOMoveY(textRectTransform.position.y + moveDistance, duration)
            .SetEase(Ease.InOutQuad)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
