using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicCircleObject : MonoBehaviour
{
    public float time;
    float timer;
    player player;
    public int recoveryHPNumb;
    private void OnEnable()
    {
        player = transform.GetComponentInParent<player>();
        timer = time;
        StartCoroutine(RecoveryHP());
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    IEnumerator RecoveryHP()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            player.RecoverHP(recoveryHPNumb);
        }
    }
}
