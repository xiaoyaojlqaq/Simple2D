using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class platform : MonoBehaviour
{

    public BoxCollider2D boxCollider;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (collision.transform.position.y > transform.position.y)
            {
                if (Input.GetKey(KeyCode.S))
                {
                    collision.GetComponentInParent<player>().isCanJump = false;
                    boxCollider.isTrigger = true;
                }
            }
            else
            {
                boxCollider.isTrigger = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            boxCollider.isTrigger = false;
        }
    }
}
