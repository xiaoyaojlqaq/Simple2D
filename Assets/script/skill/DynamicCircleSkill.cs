using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/DynamicCircleSkill")]
public class DynamicCircleSkill : sillInfor
{
    public override void Use()
    {
        base.Use();
        skillManager.instance.DynamicCircleGameObject.SetActive(true);
    }
}
