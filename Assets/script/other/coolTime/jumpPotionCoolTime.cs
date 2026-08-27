using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpPotionCoolTime : StateCoolTime
{

    public override void ResetPlayerValue()
    {
        InventoryManager.instance.player.currJumpForce = InventoryManager.instance.player.jumpForce;
    }
}
