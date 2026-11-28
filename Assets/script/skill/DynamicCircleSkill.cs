using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/DynamicCircleSkill")]
public class DynamicCircleSkill : sillInfor
{
    public override void Use()
    {
        skillManager manager = skillManager.instance;
        if (manager == null)
        {
            return;
        }

        manager.ResolveSkillObjects();
        if (manager.DynamicCircleGameObject == null)
        {
            Debug.LogWarning("DynamicCircleObject is missing from the scene.");
            return;
        }

        base.Use();
        manager.DynamicCircleGameObject.SetActive(true);
    }
}
