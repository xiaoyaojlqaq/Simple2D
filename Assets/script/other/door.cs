using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class door : MonoBehaviour
{
    public int enterDoor;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                SetKeyBarActive(false);

                int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
                if (LoadScene.instance != null)
                {
                    LoadScene.instance.LoadScene1(nextSceneIndex);
                }
                else
                {
                    SceneManager.LoadScene(nextSceneIndex);
                }

                if (doorManager.instance != null)
                {
                    doorManager.instance.enterDoor = enterDoor;
                    doorManager.instance.isFinishBeginner = true;
                }

                gameObject.SetActive(false);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            if (doorManager.instance != null)
            {
                doorManager.instance.enterDoor = enterDoor;
            }

            SetKeyBarActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            SetKeyBarActive(false);
        }
    }

    void SetKeyBarActive(bool active)
    {
        if (InventoryManager.instance != null &&
            InventoryManager.instance.keyBarGameobject != null)
        {
            InventoryManager.instance.keyBarGameobject.SetActive(active);
        }
    }
}
