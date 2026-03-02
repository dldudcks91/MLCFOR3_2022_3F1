using UnityEngine;
using System.Collections;

public class EnemyCarController : MonoBehaviour
{
    float speed = 0.0f;
    float speedOffset = 3.0f;
    float MaxSpeed = 7.00f;
    //float ssspeed = 3.0f;
    //Vector2 offset;
    public Transform trans;

    public bool IsLeft = false;
    public bool IsRight = false;

    //public Camera maincamera;

    float StartTime;

    public float _TimeSec = 0.0f;

    public bool _IsStop = false;

    // Use this for initialization
    void Start()
    {
        trans = GetComponent<Transform>();
        //maincamera = Camera.main;

        StartTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (_IsStop)
        {
            return;
        }
        else
        {
            _TimeSec += Time.deltaTime;

            speed = (Time.time - StartTime) * speedOffset;

            if (speed >= MaxSpeed)
                speed = MaxSpeed;

            Vector3 temp_v3 = trans.position;
            temp_v3.y += speed;

            //if (IsLeft)
            //{
            //    temp_v3.x -= ssspeed;
            //}
            //else if (IsRight)
            //{
            //    temp_v3.x += ssspeed;
            //}

            trans.position = temp_v3;
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Wall"))
        {
            Debug.Log("kwang!!!!!!!!");
        }
        else if (col.gameObject.CompareTag("Enemy"))
        {
            StartTime = Time.time;
        }
        else if (col.gameObject.CompareTag("Goal"))
        {
            //Time.timeScale = 0.0f;
            //  End Game
        }
    }

    //void OnCollisionStay()
    //{

    //}

    //void OnCollisionExit()
    //{

    //}
}

