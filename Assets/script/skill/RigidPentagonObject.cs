using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidPentagonObject : MonoBehaviour
{
    public RigidPentagonSkill RigidPentagonSkillInfor;

    private void OnEnable()
    {
        print(1);
       // RigidPentagonSkillInfor.isHasPentagon = true;
        RigidPentagonSkillInfor.isCanUse = false;
    }
    private void OnDisable()
    {
        print(2);
        // RigidPentagonSkillInfor.isHasPentagon = false;
        RigidPentagonSkillInfor.isCanUse = true;
    }
}
