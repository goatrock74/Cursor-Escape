using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainSceneButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform tmp;
    public void OnPointerEnter(PointerEventData eventData)
    {
        tmp.DOComplete();
        tmp.DOKill();
        tmp.DOScale(Vector3.one * 1.2f, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tmp.DOComplete();
        tmp.DOKill();
        tmp.DOScale(Vector3.one * 1, 0.5f);
    }
}
