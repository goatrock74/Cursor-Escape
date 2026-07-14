using DG.Tweening;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    [SerializeField] private RectTransform button;
    [SerializeField]private float MoveX = -621f;
    [SerializeField] private float time = 1f;
    private Vector2 originPos;
    public static StartButton instance;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        originPos = transform.localPosition;
    }

    public void MoveStart()
    {
        if (button == null) return;
        button.DOKill();
        Vector2 targetPosition = originPos + new Vector2 (MoveX, 0);
        button.DOAnchorPos(targetPosition, time).SetEase(Ease.OutQuad);
    }

    public void MoveEnd()
    {
        if(button == null) return;
        button.DOKill();
        button.DOAnchorPos(originPos, time).SetEase(Ease.OutQuad);
    }
}
