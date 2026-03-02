using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickUI : MonoBehaviour
{
    UI2DSpriteAnimation _SpriteAnimation;

	// Use this for initialization
	void Start ()
    {
        _SpriteAnimation = GetComponent<UI2DSpriteAnimation>();
	}
	
	// Update is called once per frame
	void Update ()
    {
        if (!_SpriteAnimation.isPlaying)
        {
            Destroy(gameObject);
        }
	}
}
