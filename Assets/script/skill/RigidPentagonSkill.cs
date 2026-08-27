using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/RigidPentagonSkill")]
public class RigidPentagonSkill : sillInfor
{
   // public bool isHasPentagon;
    public override void Use()
    {
        base.Use();
        skillManager.instance.pentagonPrefab.SetActive(true);
    }
}
