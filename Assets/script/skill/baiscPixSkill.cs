using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/baiscPixSkill")]
public class baiscPixSkill : sillInfor
{
    public GameObject[] objects1;

    public override void Use()
    {
        base.Use();
        InventoryManager.instance.player.animator.Play("useBaiscPixSkill");
    }

    public void Use2()
    {
        Vector2 pos=new Vector2(player.playerTrans.position.x, player.playerTrans.position.y+3);
        Instantiate(objects1[Random.Range(0, objects1.Length)], pos, Quaternion.identity);
    }
}
