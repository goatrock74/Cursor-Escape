using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems; // 마우스 이벤트를 위해 필수
public class ButtonAimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform texttrm;

    [Header("Animation Settings")]
    [SerializeField] private float moveY = 20f; // Y로 움직이는 거리
    [SerializeField] private float time = 0.2f;  // 이동하는 시간

    private Vector2 originPosition; // text의 원래 위치

    private void Awake()
    {
        if (texttrm != null)
        {
            originPosition = texttrm.anchoredPosition;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (texttrm == null) return;
        texttrm.DOKill(); // 이전에 실행된 Do시리즈 다 제거하기
        Vector2 targetPosition = originPosition + new Vector2(0, moveY);
        texttrm.DOAnchorPos(targetPosition, time).SetEase(Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (texttrm == null) return;

        texttrm.DOKill(); // 이전에 실행된 Do시리즈 제거하기
        texttrm.DOAnchorPos(originPosition, time).SetEase(Ease.OutQuad);
    }
}