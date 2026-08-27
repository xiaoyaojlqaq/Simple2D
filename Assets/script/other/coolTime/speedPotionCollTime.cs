using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class speedPotionCollTime : StateCoolTime
{
    public override void ResetPlayerValue()
    {
        InventoryManager.instance.player.currSpeed = InventoryManager.instance.player.speed;
    }
}
