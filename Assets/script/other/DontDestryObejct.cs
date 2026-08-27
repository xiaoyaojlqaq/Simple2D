using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestryObejct : MonoBehaviour
{
    public static DontDestryObejct instance;
    public GameObject[] DontDestryGameObject;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        foreach (GameObject gameObject2 in DontDestryGameObject)
        {
            DontDestroyOnLoad(gameObject2);
        }
    }

    public void destryObjects()
    {
        foreach (GameObject gameObject1 in DontDestryGameObject)
        {
            Destroy(gameObject);
            Destroy(gameObject1);
        }
    }
}
