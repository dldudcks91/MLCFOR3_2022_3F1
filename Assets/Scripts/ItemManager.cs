using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoSingleton<ItemManager>
{
    public List<AI_Item> _lItems;
    private GameManager _gameManagerInstance;
    private static Vector3 _rot = new Vector3(0f, 120f, 0f);
    private float temp_deltaTime = 0.0f;
    protected Vector3 _VForward = Vector3.forward;
    protected Vector3 _VBack = Vector3.back;
    public Vector3 temp_direction;
    // Use this for initialization
    void Start ()
    {
        _gameManagerInstance = GameManager.instance;
    }
	
	// Update is called once per frame
	void LateUpdate ()
    {
        if (!_gameManagerInstance._IsGamePlaying) return;

        temp_deltaTime = Time.smoothDeltaTime;

        for (int i = 0; i < _lItems.Count; i++)
        {
            if (!_lItems[i]._isDrive) return;

            if (_gameManagerInstance.IsPlayerDie)
            {
                _lItems[i].currentSpeed = 2.0f;
                _lItems[i].maxspeeed = 8.0f;
                temp_direction = _VForward;
            }
            else
            {
                _lItems[i].currentSpeed = _gameManagerInstance.PlayerCurspeed - 2;
                _lItems[i].maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;
                temp_direction = _VBack;
            }

            _lItems[i].currentSpeed += _lItems[i].acceleration;
            _lItems[i].currentSpeed = Mathf.Min(_lItems[i].currentSpeed, _lItems[i].maxspeeed);
            _lItems[i].Trans.Translate(temp_direction * _lItems[i].currentSpeed * temp_deltaTime, Space.Self);

            if (!_lItems[i]._IsOil)
                _lItems[i]._ObjTrans.Rotate(_rot * temp_deltaTime, Space.Self);
        }

        for (int i = 0; i < _lItems.Count; i++)
        {
            if (_lItems[i].Trans.position.z <= -10)
                _lItems[i].TakeItem();
        }
    }

    public void RemoveItem(AI_Item item)
    {
        _lItems.Remove(item);
    }

    public void AddItem(AI_Item item)
    {
        _lItems.Add(item);
    }
}
