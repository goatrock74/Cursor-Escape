using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class PanelMove : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float moveX = -250f;
    [SerializeField] private float time = 0.5f;
    private Vector2 originPos;
    private void Awake()
    {
        if (panel != null)
        {
            originPos = panel.anchoredPosition;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(panel ==null) return;
        panel.DOKill(); // 이전에 실행된 Do시리즈 다 제거하기
        Vector2 targetPosition = originPos + new Vector2(moveX,0);
        panel.DOAnchorPos(targetPosition, time).SetEase(Ease.OutQuad);
        StartButton.instance.MoveStart();
        ImageMove.Instance.MoveStart();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (panel == null) return;

        panel.DOKill(); // 이전에 실행된 Do시리즈 제거하기
        panel.DOAnchorPos(originPos, time).SetEase(Ease.OutQuad);
        StartButton.instance.MoveEnd();
        ImageMove.Instance.MoveEnd();
    }
}
