using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName ="bagObject",menuName ="bagObject/ObjectDetail/BoomInfor")]

public class bombInfor : objectBaseInfor
{
    public GameObject boomGameObject;
    
    public override bool Use()
    {
        GameObject boomGameObject2 = Instantiate(boomGameObject, player.playerTrans.position, Quaternion.identity);
        boomGameObject2.GetComponent<Rigidbody2D>().AddForce(player.toward * 900);
        return true;
    }
}
