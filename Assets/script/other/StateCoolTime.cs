using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StateCoolTime : MonoBehaviour
{
    Image image;
    public float timer;
    public float time;
    // Start is called before the first frame update
    private void Awake()
    {
        image=GetComponent<Image>();
    }
    void Start()
    {
        image.fillAmount = 0;
        timer =0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (image != null && time > 0)
        {
            image.fillAmount = Mathf.Clamp01(timer / time);
        }

        if (timer >= time)
        {
            ResetPlayerValue();
            Destroy(transform.parent.gameObject);
        }
    }
    public virtual void ResetPlayerValue()
    {

    }
}
