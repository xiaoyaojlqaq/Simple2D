using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestryObejct : MonoBehaviour
{
    public static DontDestryObejct instance;
    public GameObject[] DontDestryGameObject;
    public bool isStatic;
    private bool isCleaning;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        if (!isStatic)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
        foreach (GameObject persistentObject in DontDestryGameObject)
        {
            if (persistentObject != null)
            {
                DontDestroyOnLoad(persistentObject);
            }
        }
    }

    private void OnDestroy()
    {
        if (!isStatic)
        {
            destryObjects();
        }
    }

    public void destryObjects()
    {
        if (isCleaning)
        {
            return;
        }

        isCleaning = true;
        foreach (GameObject persistentObject in DontDestryGameObject)
        {
            if (persistentObject != null)
            {
                Destroy(persistentObject);
            }
        }

        Destroy(gameObject);
    }
}
