using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/skillInfor/PixelBlockSkill")]
public class PixelBlockSkill : sillInfor
{
    public GameObject pixelBlockPrefab;
    public override void Use()
    {
        base.Use();
        Vector2 toward2 = Camera.main.ScreenToWorldPoint(Input.mousePosition) - player.playerTrans.position;
        GameObject gameObject = Instantiate(pixelBlockPrefab, player.playerTrans.position, Quaternion.identity);
        gameObject.GetComponent<Rigidbody2D>().AddForce(toward2.normalized * 50, ForceMode2D.Impulse);
    }
}
