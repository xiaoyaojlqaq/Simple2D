using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class box : MonoBehaviour
{
    bool isOpen;
    public GameObject[] dropObject;
    public GameObject[] skillObject;
    public Sprite openedSprite;
    private void Start()
    {
        isOpen = false;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player") && !isOpen)
        {
            InventoryManager.instance.keyBarGameobject.SetActive(true);
            if (Input.GetKey(KeyCode.F))
            {
                isOpen = true;
                int dropObjectNumber = Random.Range(2, 5);
                for (int i = 0; i <= dropObjectNumber; i++)
                {
                    GameObject dropGameObject = Instantiate(dropObject[Random.Range(0, dropObject.Length)], transform.position, Quaternion.identity);
                    dropGameObject.GetComponent<Rigidbody2D>().AddForce((new Vector2(Random.Range(-1f, 1f), Random.Range(0.2f, 1f))).normalized * 10, ForceMode2D.Impulse);
                }
                GameObject skillObject1 = Instantiate(skillObject[Random.Range(0, skillObject.Length)], transform.position, Quaternion.identity);
                skillObject1.GetComponent<Rigidbody2D>().AddForce((new Vector2(Random.Range(-1f, 1f), Random.Range(0.2f, 1f))).normalized * 10, ForceMode2D.Impulse);
                InventoryManager.instance.keyBarGameobject.SetActive(false);
                GetComponent<SpriteRenderer>().sprite = openedSprite;
            }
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
