using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class DashCoolTime : MonoBehaviour
{
    [SerializeField]
    private string skillName;
    [SerializeField]
    private float maxCooldownTime;
    [SerializeField]
    private TextMeshProUGUI textCooldowmTime;
    [SerializeField]
    private Image imageCooldownTime;

    private float currentCooldownTime;
    private bool isCooldown;

    private void Awake()
    {
        SetCooldownIs(false);
    }

    public void UseSkill()
    {
        if (!gameObject.activeInHierarchy)  // Check if active
        {
            Debug.LogWarning("SkillIcon is inactive!");
            return;
        }

        if (isCooldown == true)
        {
            textCooldowmTime.text = ($"{currentCooldownTime:F1}");
            return;
        }
        StartCoroutine(nameof(OnCooldownTime), maxCooldownTime);
    }
    private IEnumerator OnCooldownTime(float maxCooldownTime)
    {
        currentCooldownTime = maxCooldownTime;
        SetCooldownIs(true);
        while (currentCooldownTime > 0)
        {
            currentCooldownTime -= Time.deltaTime;
            //image ui의 fillAmount를 조절해 채워지는 이미지 모양 설정
            imageCooldownTime.fillAmount = currentCooldownTime / maxCooldownTime;
            //Text UI에 쿨다운 시간 표시
            textCooldowmTime.text = currentCooldownTime.ToString("F1");

            yield return null;
        }

        SetCooldownIs(false);
    }

    private void SetCooldownIs(bool boolean)
    {
        isCooldown = boolean;
        textCooldowmTime.enabled = boolean;  // Only disable the visual elements
        imageCooldownTime.enabled = boolean;  // NOT the GameObject itself
                                              // Don't disable gameObject.SetActive(false)
    }
}
