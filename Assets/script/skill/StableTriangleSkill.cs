using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/StableTriangleSkill")]
public class StableTriangleSkill : sillInfor
{
    public override void Use()
    {
        InventoryManager.instance.player.animator.Play("useStableTriangleSkill");
        base.Use();
    }
}
