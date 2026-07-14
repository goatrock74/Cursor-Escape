using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class Shine : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private Vector2 startPos;
    [SerializeField] private Vector2 endPos;
    [SerializeField] private RectTransform image;
    private bool ismove=false;
    private void Awake()
    {
        image.anchoredPosition = startPos;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!ismove)
        {
            StartCoroutine(ShineText());
        }
    }

    public IEnumerator ShineText()
    {
        ismove = true;
        yield return image.DOAnchorPosX(endPos.x,0.7f).WaitForCompletion();
        image.anchoredPosition = startPos;
        ismove = false;
    }
}
