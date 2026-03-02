using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpponentCarController : MonoBehaviour
{
    public Sprite[] carSprites;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public void SetCarNumber(int carNum)
    {
        GetComponent<SpriteRenderer>().sprite = carSprites[carNum - 1];
    }
}
