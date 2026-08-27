using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy4 : enemy
{
    public override void Attack()
    {
        animator.Play("attack");
        rigidbody.AddForce(toward * atkForce * 10);
    }
}
