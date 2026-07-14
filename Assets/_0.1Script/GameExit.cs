using UnityEngine;

public class GameExit : MonoBehaviour
{
    // 유니티 버튼에서 인식하려면 반드시 public void여야 하고 매개변수가 없어야 합니다.
    public void Exit()
    {
#if UNITY_EDITOR
        // 에디터에서 재생 멈춤
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 빌드된 게임 종료
        Application.Quit();
#endif
    }
}