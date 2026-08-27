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
                InventoryManager.instance.keyBarGameobject.SetActive(false);
                doorManager.instance.enterDoor = enterDoor;
                LoadScene.instance.LoadScene1(SceneManager.GetActiveScene().buildIndex+1);
                doorManager.instance.isFinishBeginner = true;
                gameObject.SetActive(false);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            doorManager.instance.enterDoor = enterDoor;
            InventoryManager.instance.keyBarGameobject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            InventoryManager.instance.keyBarGameobject.SetActive(false);
        }
    }
}
