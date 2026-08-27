using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/ObjectDetail/MedicInfor")]

public class medicineInfor : objectBaseInfor
{
    public int HealingValue;

    public override bool Use()
    {
        if (InventoryManager.instance.player.currHP != InventoryManager.instance.player.HP)
        {
            InventoryManager.instance.player.RecoverHP(HealingValue);
            InventoryManager.instance.player.animator.Play("useMedic");
            return true;
        }
        return false;
    }
}
