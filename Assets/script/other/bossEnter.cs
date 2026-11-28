using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class bossEnter : MonoBehaviour
{
    PlayableDirector playableDirector;
    bool isPlayed;
    new GameObject camera;
    // Start is called before the first frame update
    void Start()
    {
        playableDirector=GetComponent<PlayableDirector>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player")&&!isPlayed)
        {
            InventoryManager.instance.player.isMove = false;
            camera = GameObject.Find("Main Camera");
            camera.SetActive(false);
            playableDirector.Play();
            StartCoroutine(CanMove(InventoryManager.instance.player));
            isPlayed = true;
        }
    }
    

    IEnumerator CanMove(player player1)
    {
        yield return new WaitForSeconds((float)playableDirector.duration);
        player1.isMove = true;
        camera.SetActive(true);
        StopCoroutine(CanMove(player1));
    }
}
