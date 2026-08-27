using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/SharptriangleSkill")]
public class SharptriangleSkill : sillInfor
{
    player player;
    
    public override void Use()
    {
        player= InventoryManager.instance.player;
        base.Use();
        player.animator.Play("useSharpTriangleSkill");
        player.isUseSharptriangleSkill = true;
        player.rigidbody.drag = 10;
        player.crashParticle.Play();
        player.rigidbody.AddForce(player.toward * 50, ForceMode2D.Impulse);
        
    }
}
