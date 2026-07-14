using DG.Tweening;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BGMoveUP : MonoBehaviour
{
    private Transform startTrm;
    private Rigidbody2D rigid;
    [SerializeField] private float time = 1f;
    [SerializeField] private float length = 1f;
    private void Awake()
    {
        startTrm = transform;
        rigid = GetComponent<Rigidbody2D>();
        Move();
    }

    private void Move()
    {

        rigid.DOMoveY(length, time)
             .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
    }
}
