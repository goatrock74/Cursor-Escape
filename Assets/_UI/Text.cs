using System.Collections;
using TMPro;
using UnityEngine;

public class Text : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
    [SerializeField] private float fadeSpeed = 0.5f; // 초당 감소량

    private void Start()
    {
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        while (text.color.a > 0f)
        {
            Color textColor = text.color;
            textColor.a -= fadeSpeed * Time.deltaTime; // 매 프레임 조금씩 감소
            textColor.a = Mathf.Clamp01(textColor.a);  // 0 아래로 안 내려가게 고정
            text.color = textColor;

            yield return null;
        }
    }
}