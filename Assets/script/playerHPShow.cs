using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerHPShow : MonoBehaviour
{
    public player player;
    public Image image;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            if (InventoryManager.instance != null)
            {
                player = InventoryManager.instance.player;
            }

            if (player == null)
            {
                player = FindObjectOfType<player>();
            }
        }

        Show();
    }
    void Show()
    {
        if (player == null || image == null || player.HP <= 0)
        {
            return;
        }

        image.fillAmount = Mathf.Clamp01((float)player.currHP / player.HP);
    }
}
