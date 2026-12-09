using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipController : MonoBehaviour
{

    [SerializeField]
    private List<Animator> fireAnims;


    private int fireCount = 5;
    private bool[] flag = {true, true, true, true, true};

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 5; i ++) {
            fireAnims[i].enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayFireAnim(int prize) {

        int selected = UnityEngine.Random.Range(0, fireCount); 
        int count = 0;
        if(prize > 0) fireCount --;

        for (int i = 0; i < 5; i ++) {
            
            if(count == selected && flag[i] == true) {

                if(prize > 0) {
                    flag[i] = false;
                    fireAnims[i].enabled = true;
                    fireAnims[i].Play("fire");
                    fireAnims[i].transform.GetChild(0).GetComponent<TextMesh>().text = "+" + (prize/100.0).ToString("F2");

                    StartCoroutine(hideText(fireAnims[i].transform.GetChild(0).gameObject));
                } else {
                    fireAnims[i].transform.GetChild(0).GetComponent<TextMesh>().text = "miss";
                    StartCoroutine(hideText(fireAnims[i].transform.GetChild(0).gameObject));
                }

                

                break;
            }

            if(flag[i]) count ++;
        }
    }

    IEnumerator hideText(GameObject text) {

        float duration = 3.0f, timeElapsed = 0;

         while (timeElapsed < duration)
            {
                float t = timeElapsed / duration;

                if (text == null) break;

                text.transform.localPosition = Vector3.Lerp(new Vector3(0f, 0f, 0f), new Vector3(0f, 1f, 0f), t);

                if(timeElapsed > 2)
                    text.GetComponent<TextMesh>().color = new Color(0.6f, 0.33f, 0.25f, Mathf.Lerp(1f, 0f, t)) ;

                timeElapsed += Time.deltaTime;
                yield return null;
            }
    }



    
        


}
