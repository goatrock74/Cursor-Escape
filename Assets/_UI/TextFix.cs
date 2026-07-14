using UnityEngine;

public class TextFix : MonoBehaviour
{
    void OnEnable()
    {
        if (TryGetComponent(out Febucci.UI.TypewriterByCharacter typewriter))
        {
            typewriter.StartShowingText(); // 타자기 강제 시작
        }
    }
}
