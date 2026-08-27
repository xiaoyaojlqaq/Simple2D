using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ObjectDetali
{
    public int number;

    public objectBaseInfor scriptableObject;

    public ObjectDetali(int num,objectBaseInfor scriptable)
    {
        number = num;
        scriptableObject = scriptable;
    }

}
