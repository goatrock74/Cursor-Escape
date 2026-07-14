using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextManger : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private int sceneNumder;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            panel.DOFade(1f, 1f)
                .OnComplete(() =>
                {
                    SceneManager.LoadScene(sceneNumder);
                });
        }
    }
}
