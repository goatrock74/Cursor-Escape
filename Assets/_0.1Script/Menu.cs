using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Menu : MonoBehaviour
{
    private RectTransform rect;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        StartCoroutine(MoveX());
    }   

    private IEnumerator MoveX()
    {
        rect.DOAnchorPosX(691f, 0.7f);
        yield return null;
    }
}
