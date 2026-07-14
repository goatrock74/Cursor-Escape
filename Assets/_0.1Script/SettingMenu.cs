using DG.Tweening;
using JetBrains.Annotations;
using System.Collections;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class SettingMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private int sceneNumder;
    [SerializeField] private float startPos;
    [SerializeField] private float endPos;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = new Vector2(startPos,rectTransform.anchoredPosition.y); 
    }

    public void MoveStart()
    {
        StartCoroutine(MoveSettingStart());
    }

    public void MoveEnd()
    {
        StartCoroutine(MoveSettingEnd());
    }

    private IEnumerator MoveSettingStart()
    {
        yield return rectTransform.DOAnchorPosX(endPos, 0.7f);
    }

    private IEnumerator MoveSettingEnd()
    {
        yield return rectTransform.DOAnchorPosX(startPos, 0.7f);
    }
    public void GoHome()
    {
        StartCoroutine(FadeOUt());
    }
    private IEnumerator FadeOUt()
    {

        yield return panel.DOFade(1f, 1f)
            .OnComplete(() =>
            {
                SceneManager.LoadScene(sceneNumder);
            });
    }
}
