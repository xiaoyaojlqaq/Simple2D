using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class beginnerStartAnimation : MonoBehaviour
{

    public void PlayerCantMove()
    {
        InventoryManager.instance.player.isMove = false;
    }
    public void PlayerCanMove()
    {
        InventoryManager.instance.player.isMove = true;
    }
}
