using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class backGround : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector2(player.playerTrans.position.x, transform.position.y); 
    }
}
