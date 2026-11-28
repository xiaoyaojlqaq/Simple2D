using System;
using System.Collections.Generic;

[Serializable]
public class ItemStackSaveData
{
    public string itemId;
    public int number;
}

[Serializable]
public class InventorySaveData
{
    public int version = 1;
    public List<ItemStackSaveData> bagItems = new List<ItemStackSaveData>();
    public List<ItemStackSaveData> quickItems = new List<ItemStackSaveData>();
}
