using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/ObjectDetail/JumpPotionInfor")]
public class JumpPotionInfor : objectBaseInfor
{
    public float jumpForce;
    public float time;

    public override bool Use()
    {
        if(InventoryManager.instance.player.currJumpForce== InventoryManager.instance.player.jumpForce)
        {
            InventoryManager.instance.player.currJumpForce += jumpForce;
            InventoryManager.instance.player.animator.Play("useJumpPotion");
            GameObject stateImage2= Instantiate(stateImageGameObject, InventoryManager.instance.PlayerStateCanvas.transform);
            stateImage2.GetComponentInChildren<StateCoolTime>().time = time;
            stateImage2.GetComponentInParent<Image>().sprite = stateImage;
            return true;
        }
        return false;
    }
}
