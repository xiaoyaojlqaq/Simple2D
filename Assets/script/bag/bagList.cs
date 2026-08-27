using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "bagObject", menuName = "bagObject/Baglist")]
public class bagList : ScriptableObject
{
    public List<ObjectDetali> bag_List;
}
