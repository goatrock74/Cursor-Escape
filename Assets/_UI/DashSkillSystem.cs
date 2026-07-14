using UnityEngine;

public class DashSkillSystem : MonoBehaviour
{
    [SerializeField]
    public DashCoolTime skill;

    private void Update()
    {
        // 왼쪽 Shift 키를 '누른 순간' 작동합니다.
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
                if (skill != null)
                {
                    // [핵심] 기존 코드처럼 DashCoolTime 스크립트에 있는 UseSkill 함수를 직접 실행합니다!
                    skill.UseSkill();
                }
        }
    }
}