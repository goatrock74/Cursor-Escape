using DG.Tweening;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ImageMove : MonoBehaviour
{
    [SerializeField] private RectTransform image;
    public static ImageMove Instance;
    private Vector2 originPos;
    [SerializeField] private float time = 1;
    [SerializeField] private float MoveX= 600f;
    private void Awake()
    {
        Instance = this;
        originPos =transform.localPosition ;
    }
    public void MoveStart()
    {
        if (image == null) return;
        image.DOKill();
        Vector2 targetPosition = originPos + new Vector2(MoveX, 0);
        image.DOAnchorPos(targetPosition, time).SetEase(Ease.OutQuad);
    }

    public void MoveEnd()
    {
        if (image == null) return;
        image.DOKill();
        image.DOAnchorPos(originPos, time).SetEase(Ease.OutQuad);
    }
}
