using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GCarController : MonoBehaviour
{
    public Transform _CarTrans;
    //Vector3 temp_pos = new Vector3();
    public Testrotation _TestRotation;
    public GameObject _Car;

    public int i = 0;

    // Use this for initialization
    //void Start()
    //{
    //    GameObject temp_obj = GameObject.Find("GarageMyCar").gameObject;
    //    if (temp_obj != null)
    //        _CarTrans = temp_obj.transform;
    //}

    //// Update is called once per frame
    //void Update () {

    //}

    void OnDrag(Vector2 delta)
    {
        //if (_TestRotation == null)
        //{
        //    _Car = GameObject.Find("GarageMyCar").gameObject;
        //    if (_Car != null)
        //    {
        //        //_CarTrans = temp_obj.transform;
        //        _TestRotation = _Car.GetComponent<Testrotation>();
        //    }
        //}

        //string temp_txt = string.Format("X : {0}, Y : {1}", delta.x, delta.y);

        //Debug.Log(temp_txt);
        //temp_pos = _CarTrans.position;
        //temp_pos.y += delta.y;
        //temp_pos.x += delta.x;
        //_CarTrans.localPosition = temp_pos;

        //Quaternion rotation = Quaternion.identity;
        //rotation.eulerAngles = new Vector3(0, delta.y, 0);
        //_CarTrans.localRotation *= rotation;

        _TestRotation.RotationCar(delta);

        //_CarTrans.Rotate(0, delta.y * 100.0f, 0, Space.Self);
    }

    void OnPress(bool isDown)
    {
        _TestRotation.SetTouch(isDown);
    }
}
