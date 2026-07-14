using TMPro;
using UnityEngine;

public class MetallicTextEffect : MonoBehaviour
{
    private TMP_Text _text;

    void Start()
    {
        _text = GetComponent<TMP_Text>();
        ApplyMetallicGradient();
    }

    void ApplyMetallicGradient()
    {
        _text.colorGradientPreset = null;
        _text.colorGradient = new VertexGradient(
            new Color(1f, 1f, 1f, 1f),      // 상단 왼쪽 (밝음)
            new Color(1f, 1f, 1f, 1f),      // 상단 오른쪽
            new Color(0.6f, 0.6f, 0.65f),   // 하단 왼쪽 (어두움)
            new Color(0.6f, 0.6f, 0.65f)    // 하단 오른쪽
        );
        _text.enableVertexGradient = true;
    }
}
