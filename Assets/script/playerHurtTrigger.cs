using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerHurtTrigger : MonoBehaviour
{
    public player player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("attackPlayerColl"))
        {
            Atk atk = collision.GetComponent<Atk>();
            if (atk == null || player == null)
            {
                return;
            }

            atk.GetInfor();
            player.Hurt(atk.atk, atk.toward, atk.force);
        }
    }
}
