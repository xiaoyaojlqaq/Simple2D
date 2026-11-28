using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager
{
    private static ObjectPoolManager instance;

    public static ObjectPoolManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ObjectPoolManager();
            }
            return instance;
        }
    }

    Dictionary<string, Stack<GameObject>> objectPool=new Dictionary<string, Stack<GameObject>>();

    public void PutInPool(string poolName,GameObject gameObject)
    {
        if (gameObject == null || !gameObject.activeSelf)
        {
            return;
        }

        gameObject.SetActive(false);
        if (!objectPool.ContainsKey(poolName))
        {
            Stack<GameObject> stack = new Stack<GameObject>();
            stack.Push(gameObject);
            objectPool.Add(poolName, stack);
            return;
        }

        objectPool[poolName].Push(gameObject);
        
    }

    public GameObject TakeOutPool(string poolName,GameObject prefab)
    {
        if (!objectPool.ContainsKey(poolName) || (objectPool.ContainsKey(poolName) && objectPool[poolName].Count == 0))
        {
            GameObject gameObject1= GameObject.Instantiate(prefab);
            return gameObject1;
        }
        GameObject gameObject = objectPool[poolName].Pop();
        gameObject.SetActive(true);
        return gameObject;
    }

    public void ClearPool()
    {
        objectPool.Clear();
    }
}
