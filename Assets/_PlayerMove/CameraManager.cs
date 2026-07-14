using UnityEngine;
using System.Collections;
using Unity.Cinemachine;
using DG.Tweening;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera camera1;
    [SerializeField] private CinemachineCamera camera2;
    [SerializeField] private Transform camera2Pivot;
    [SerializeField] private PlayerDead playerDead;
    [SerializeField] private float switchDuration = 5f;

    private bool hasTriggered = false;

    private void Start()
    {
        if (playerDead == null)
        {
            Debug.LogError("PlayerDead를 Inspector에서 할당해주세요!");
            return;
        }
        SetCamera1Active();
    }

    private void Update()
    {
        if (playerDead.IsDead && !hasTriggered)
        {
            hasTriggered = true;

            if (playerDead.DeathCount == 1)
            {
                StartCoroutine(DeadCameraRoutine());
            }
            else
            {
                SetCamera1Active(); // 두 번째부터는 1번 카메라 강제 유지
            }
        }
        else if (!playerDead.IsDead && hasTriggered)
        {
            hasTriggered = false;
        }
    }

    private IEnumerator DeadCameraRoutine()
    {
        // 🔥 [근본적 해결] 부자연스럽게 스르륵 내려가는 연출을 완전히 차단합니다.
        // 1번 카메라 오브젝트를 즉시 꺼버리면, 시네머신은 대기 시간 없이 2번 카메라로 '즉시(Cut)' 화면을 바꿉니다!
        camera1.gameObject.SetActive(false);
        Debug.Log("첫 번째 죽음: 2번 카메라로 즉시(Cut) 전환 완료.");

        // 2번 카메라로 화면이 딱 바뀐 순간 쾅! 하고 흔들어줍니다.
        if (camera2Pivot != null)
        {
            camera2Pivot.DOShakePosition(1.5f, 0.5f, 14, 90f, false, true);
        }

        // 브릿지 연출을 보여주는 시간 동안 대기
        yield return new WaitForSeconds(switchDuration);

        // 🔥 [부드러운 복귀] 복귀할 때는 플레이어가 이미 시작지점에 가 있으므로,
        // 다시 1번 카메라를 켜서 2번 카메라로부터 스르륵 부드럽게 복귀하도록 만듭니다.
        camera1.gameObject.SetActive(true);
        SetCamera1Active();
        Debug.Log("1번 카메라로 부드럽게 복귀합니다.");
    }

    private void SetCamera1Active()
    {
        camera1.gameObject.SetActive(true);
        camera1.Priority = 10;
        camera2.Priority = 0;
    }
}