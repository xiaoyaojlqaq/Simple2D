using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sillInfor : ScriptableObject
{
    public new string name;
    public int coolTime;
    public float timer;
    public Sprite SkillSoltImage;
    public bool isCanUse;
    public string description;
    public virtual void Use()
    {
        isCanUse = false;
    }
}
