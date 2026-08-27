using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/ObjectDetail/SpeedPotionInfor")]

public class SpeedPotionInfor : objectBaseInfor
{
    public float Speed;
    public float time;
    public override bool Use()
    {
        if (InventoryManager.instance.player.currSpeed == InventoryManager.instance.player.speed)
        {
            InventoryManager.instance.player.currSpeed += Speed;
            InventoryManager.instance.player.animator.Play("useSpeedPotion");
            GameObject stateImage2 = Instantiate(stateImageGameObject, InventoryManager.instance.PlayerStateCanvas.transform);
            stateImage2.GetComponentInChildren<StateCoolTime>().time = time;
            stateImage2.GetComponentInParent<Image>().sprite = stateImage;
            return true;
        }
        return false;
    }
}
