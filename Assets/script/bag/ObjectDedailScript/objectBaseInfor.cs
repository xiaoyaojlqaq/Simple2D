using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objectBaseInfor : ScriptableObject
{
    public new string name;
    public int maxNumber;
    public Sprite IconSprite;
    public Sprite stateImage;
    public GameObject stateImageGameObject;
    public string description;
    public virtual bool Use()
    {
        return false;
    }
}
