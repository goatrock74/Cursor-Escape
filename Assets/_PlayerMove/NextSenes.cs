using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSenes : MonoBehaviour
{
    [SerializeField] private int SceneNumder;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(FadeOUt());
        }
    }

    private IEnumerator FadeOUt()
    {
            FadeInOut1.instance.FadeOut();
        yield return new WaitForSeconds(2);
            SceneManager.LoadScene(SceneNumder);
    }
}
