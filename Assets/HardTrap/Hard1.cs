using DG.Tweening; // DOTween 필수 사용
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DropAndVanishEffect : MonoBehaviour
{
    private TilemapCollider2D collider;
    private TilemapRenderer sprite;
    [SerializeField] private GameObject stairs;
    public static DropAndVanishEffect instance;
    private void Awake()
    {
        collider = GetComponent<TilemapCollider2D>();
        sprite = GetComponent<TilemapRenderer>();
        stairs.SetActive(false);
        instance = this;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collider.enabled = false;
            sprite.enabled = false;
            StartCoroutine(Wait());
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        stairs.SetActive(true);
    }
    public void Retrue()
    {
        collider.enabled = true;
        sprite.enabled = true;
        stairs.SetActive(false);
    }
}