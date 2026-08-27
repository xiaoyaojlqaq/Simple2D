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
        Show();
    }
    void Show()
    {
        image.fillAmount = (float)player.currHP / (float)player.HP;
    }
}
