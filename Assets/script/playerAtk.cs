using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAtk : Atk
{
    public player player;
    public override void GetInfor()
    {
        atk = player.currAtk;
        force = player.atkForce;
        toward = player.toward;
    }
}
