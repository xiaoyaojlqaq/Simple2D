using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/ObjectDetail/AttackPotionInfor")]
public class AttackPotionInfor : objectBaseInfor
{
    public int increaseAtk;
    public float time;
    public override bool Use()
    {
        if (InventoryManager.instance.player.currAtk == InventoryManager.instance.player.atk)
        {
            InventoryManager.instance.player.currAtk += increaseAtk;
            InventoryManager.instance.player.animator.Play("useAttackPotion");
            GameObject stateImage2 = Instantiate(stateImageGameObject, InventoryManager.instance.PlayerStateCanvas.transform);
            stateImage2.GetComponentInChildren<StateCoolTime>().time = time;
            stateImage2.GetComponentInParent<Image>().sprite = stateImage;
            return true;
        }
        return false;
    }
}
