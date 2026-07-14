using UnityEngine;

public class Restart : MonoBehaviour
{
    private void Start()
    {
        // 씬이 시작될 때 데스 카운트를 0으로 초기화합니다.
        PlayerPrefs.SetInt("DeathCount", 0);
        PlayerPrefs.Save(); // 안전하게 즉시 저장!
    }
}