using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/RigidPentagonSkill")]
public class RigidPentagonSkill : sillInfor
{
   // public bool isHasPentagon;
    public override void Use()
    {
        skillManager manager = skillManager.instance;
        if (manager == null)
        {
            return;
        }

        manager.ResolveSkillObjects();
        if (manager.pentagonPrefab == null)
        {
            Debug.LogWarning("RigidPentagonObject is missing from the scene.");
            return;
        }

        base.Use();
        manager.pentagonPrefab.SetActive(true);
    }
}
