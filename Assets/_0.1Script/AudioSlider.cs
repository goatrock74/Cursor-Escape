using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI; // Slider 컴포넌트 접근을 위해 추가

public class AudioSlider : MonoBehaviour
{
    [SerializeField]
    private AudioMixer mixer;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private TextMeshProUGUI valueText;
    [SerializeField]
    private AudioMixMode mixMode;

    // [추가] 에디터에서 해당 Slider 컴포넌트를 연결해 주세요.
    // 씬이 시작할 때 저장된 값으로 슬라이더 손잡이 위치를 맞춰주기 위함입니다.
    [SerializeField]
    private Slider volumeSlider;

    // 볼륨 노출용 파라미터 이름 (유니티 믹서에서 Expose한 이름과 일치해야 합니다)
    [SerializeField]
    private string mixerVolumeParameter = "Volume";

    // PlayerPrefs에 저장할 때 사용할 키 이름
    private string saveKey;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        // 오디오 파라미터 이름별로 각각 저장되도록 키 이름 지정
        saveKey = "SavedVolume_" + mixerVolumeParameter;
    }

    private void Start()
    {
        // [추가] 게임 시작 및 씬 전환 시 기존에 저장된 볼륨 불러오기
        // 저장된 값이 없다면 기본값인 1f (100%)로 설정합니다.
        float savedVolume = PlayerPrefs.GetFloat(saveKey, 1f);

        // UI 슬라이더의 위치를 저장되었던 값으로 동기화합니다.
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
        }

        // 실제 오디오 시스템에 볼륨 적용
        ApplyVolume(savedVolume);
    }

    // 슬라이더 조작 시 호출되는 함수
    public void OnChangeSlider(float value)
    {
        // 볼륨 변경 및 UI 텍스트 업데이트
        ApplyVolume(value);

        // [추가] 변경된 볼륨 값을 기기에 실시간 저장
        PlayerPrefs.SetFloat(saveKey, value);
        PlayerPrefs.Save();
    }

    // [추가] 실제 내부 볼륨 연산 및 적용을 담당하는 로직 분리
    private void ApplyVolume(float value)
    {
        // 텍스트 표시 (소수점 1자리)
        float percentage = value * 100f;
        if (valueText != null)
        {
            valueText.SetText($"{percentage.ToString("N1")}%");
        }

        switch (mixMode)
        {
            case AudioMixMode.LinearAudioSourceVolume:
                if (audioSource != null)
                {
                    audioSource.volume = value;
                }
                break;

            case AudioMixMode.LinearMixerVolume:
                if (mixer != null)
                {
                    if (value <= 0)
                    {
                        mixer.SetFloat(mixerVolumeParameter, -80f);
                    }
                    else
                    {
                        mixer.SetFloat(mixerVolumeParameter, Mathf.Log10(value) * 20);
                    }
                }
                break;

            case AudioMixMode.LogriathmicMixerVolume:
                if (mixer != null)
                {
                    float clampedValue = Mathf.Clamp(value, 0.0001f, 10f);
                    mixer.SetFloat(mixerVolumeParameter, Mathf.Log10(clampedValue) * 20);
                }
                break;
        }
    }

    public enum AudioMixMode
    {
        LinearAudioSourceVolume,
        LinearMixerVolume,
        LogriathmicMixerVolume
    }
}