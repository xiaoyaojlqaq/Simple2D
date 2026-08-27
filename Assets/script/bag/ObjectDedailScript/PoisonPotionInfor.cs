using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/ObjectDetail/PoisonPotion")]
public class PoisonPotionInfor : objectBaseInfor
{
    public GameObject poisonObject;

    public override bool Use()
    {
        Vector2 toward = Camera.main.ScreenToWorldPoint(Input.mousePosition) - player.playerTrans.position;
        GameObject gameObject = Instantiate(poisonObject, player.playerTrans.position, Quaternion.identity);
        gameObject.GetComponent<Rigidbody2D>().AddForce(toward.normalized * 22, ForceMode2D.Impulse);
        return true;
    }
}
