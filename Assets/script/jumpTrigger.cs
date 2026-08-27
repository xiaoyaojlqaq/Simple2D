using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpTrigger : MonoBehaviour
{
    public player player;
    const string collTliemaptag="collTilemap";
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.CompareTag(collTliemaptag))
        {
            player.rigidbody.drag = 10;
            player.isCanJump=true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag(collTliemaptag))
        {
            player.rigidbody.drag = 0;
            player.isCanJump=false;
        }
    }
}
