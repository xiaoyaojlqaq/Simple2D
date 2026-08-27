using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerBirthplace : MonoBehaviour
{
    public int pos;
    void Start()
    {
        if (pos == doorManager.instance.enterDoor)
        {
            GameObject.Find("PLAYER").transform.position = transform.position;
        }
    }   
}
