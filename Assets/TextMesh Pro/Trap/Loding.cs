using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class Loding : MonoBehaviour
{

    [SerializeField] private LayerMask targetlayer;
    [SerializeField] private Vector2 size = new Vector2(0,0);
    [SerializeField] private Vector2 pos = new Vector2(0,0);
    [SerializeField] private float force;
    private Collider2D _player;
    private Rigidbody2D _rigid;
    private void FixedUpdate()
    {
        _player = Physics2D.OverlapBox((Vector2)transform.position + pos, size, 0f ,targetlayer);
        if (_player)
        {
            StartCoroutine(Pool());
        }
    }

    private IEnumerator Pool()
    {
        if(_player.TryGetComponent(out Rigidbody2D rigid))
        {
            Vector2 dir = _player.gameObject.transform.position - transform.position;
            dir *= -1;
            rigid.AddForce(dir * force, ForceMode2D.Force);

        }
        yield return null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube((Vector2)transform.position + pos, size);
    }
}
