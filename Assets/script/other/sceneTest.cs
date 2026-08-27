using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneTest : MonoBehaviour
{
    public Transform transfor11;
    public GameObject enemy;
    public GameObject enemy2;
    public GameObject enemy3;
    public GameObject enemy4;
    public GameObject[] allSkills;
    public GameObject[] allObject;

    public void addAllObject()
    {
        for (int i = 0; i < allObject.Length; i++)
        {
            Instantiate(allObject[i], transfor11.position, Quaternion.identity);
        }
    }


    public void addenemy()
    {
        Instantiate(enemy, transfor11.position, Quaternion.identity);
    }
    public void addenemy2()
    {
        Instantiate(enemy2, transfor11.position, Quaternion.identity);
    }
    public void addenemy3()
    {
        Instantiate(enemy3, transfor11.position, Quaternion.identity);
    }
    public void addenemy4()
    {
        Instantiate(enemy4, transfor11.position, Quaternion.identity);
    }
    public void addAllSkill()
    {
        for(int i = 0;i<allSkills.Length;i++)
        {
            Instantiate(allSkills[i], transfor11.position, Quaternion.identity);
        }
    }

    public void loadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }
}
