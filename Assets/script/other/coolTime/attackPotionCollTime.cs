using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class attackPotionCollTime : StateCoolTime
{
    public override void ResetPlayerValue()
    {
        InventoryManager.instance.player.currAtk = InventoryManager.instance.player.atk;
    }
}
