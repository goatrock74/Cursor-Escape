using DG.Tweening;
using System.Security;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FadeInOut : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public UnityEvent OnStartFade;
    [SerializeField] private int tutorialNumder;
    [SerializeField] private int stage1Numder;
    private void Awake()
    {
        canvasGroup.DOFade(0f,3f);    
    }
   
    public void FadeInTutorial()
    {
            OnStartFade?.Invoke();
        canvasGroup.DOFade(1f, 1f).OnComplete(() =>
        {
            SceneManager.LoadScene(tutorialNumder);
        });
    }

    public void FadeInStage1()
    {
        OnStartFade?.Invoke();
        canvasGroup.DOFade(1f, 1f).OnComplete(() =>
        {
            SceneManager.LoadScene(stage1Numder);
        });
    }
}
