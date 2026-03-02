using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProloguePage_1 : MonoBehaviour
{
    public Transform _EnemyObj;
    public Transform _PlayerObj;

    public Transform _Bomb;

    public Vector3 _EnemyPos = new Vector3(-95, -32, 0);
    public Vector3 _CurEnemyPos = new Vector3();

    public Vector3 _PlayerPos = new Vector3(208.4f, 25.4f, 0);
    public Vector3 _CurPlayerPos = new Vector3();

    public Vector3 _BombScale = new Vector3();
    public float _BomobVal = 0.0f;

    public TypewriterEffect _TextEffect;

    public GameObject _Text;

    // Use this for initialization
    void Start()
    {
        init();
    }

    //// Update is called once per frame
    //void Update()
    //{

    //}

    public void init()
    {
        _Bomb.gameObject.SetActive(false);
        _Bomb.localScale = Vector3.zero;
        _BombScale = Vector3.zero;
    }

    IEnumerator OnPencilWrite()
    {
        while (true)
        {
            if (!_TextEffect.isActive)
            {
                SoundManager.instance.PauseLoopSound();
                break;
            }

            yield return null;
        }
    }

    public IEnumerator OnStartAnimation()
    {
        _CurEnemyPos = _EnemyObj.localPosition;
        _CurPlayerPos = _PlayerObj.localPosition;

        bool _IsBombMax = false;

        float temp_dTime = 0.0f;

        bool _Isp = false;
        bool _IsE = false;

        _Text.SetActive(true);

        //  텍스트
        SoundManager.instance.PlayEFM(PROLOGUECLIP.PENCIL, 1.0f, true);
        StartCoroutine(OnPencilWrite());

        while (true)
        {
            _CurPlayerPos.x += Time.smoothDeltaTime * 100.0f;


            if (_CurPlayerPos.x >= 208.4f)
            {
                _CurPlayerPos.x = 208.4f;

                if (!_Isp)
                {
                    _PlayerObj.localPosition = _CurPlayerPos;
                    _Isp = true;
                }
            }

            _CurEnemyPos.x += Time.smoothDeltaTime * 120.0f;
            

            if (_CurEnemyPos.x >= -95)
            {
                _CurEnemyPos.x = -95;

                if (!_IsE)
                {
                    _EnemyObj.localPosition = _CurEnemyPos;
                    _IsE = true;
                }
            }

            _EnemyObj.localPosition = _CurEnemyPos;
            _PlayerObj.localPosition = _CurPlayerPos;

            if (_Isp && _IsE)
            {
                break;
            }

            yield return null;
        }

        while (true)
        {
            _CurEnemyPos.x += Time.smoothDeltaTime * 150.0f;

            if (_CurEnemyPos.x >= -95)
            {
                _CurEnemyPos.x = -95;
                _EnemyObj.localPosition = _CurEnemyPos;
                break;
            }

            _EnemyObj.localPosition = _CurEnemyPos;
            yield return null;
        }

        yield return new WaitForSeconds(1.0f);
        _Bomb.gameObject.SetActive(true);

        //  적차 쾅!
        SoundManager.instance.PlayEFM(PROLOGUECLIP.ECAR_BOMB, 1.0f);

        while (true)
        {
            _BomobVal = Time.smoothDeltaTime * 2.0f;

            _BombScale.x += _BomobVal;
            _BombScale.y += _BomobVal;
            _BombScale.z += _BomobVal;

            _Bomb.localScale = _BombScale;

            if (_BombScale.x >= 1.0f)
            {
                _Bomb.localScale = _BombScale;
                break;
            }

            yield return null;
        }

        while (true)
        {
            if(temp_dTime >= 4.0f)
            {
                PrologueManager.instance.NextPage();
                break;
            }

            temp_dTime += Time.smoothDeltaTime;

            if (_IsBombMax)
            {
                _BomobVal = Time.smoothDeltaTime * 0.25f;

                _BombScale.x -= _BomobVal;
                _BombScale.y -= _BomobVal;
                _BombScale.z -= _BomobVal;

                _Bomb.localScale = _BombScale;

                if (_BombScale.x <= 1.0f)
                {
                    _Bomb.localScale = _BombScale;
                    _IsBombMax = false;
                }
            }
            else
            {
                _BomobVal = Time.smoothDeltaTime * 0.25f;

                _BombScale.x += _BomobVal;
                _BombScale.y += _BomobVal;
                _BombScale.z += _BomobVal;

                _Bomb.localScale = _BombScale;

                if (_BombScale.x >= 1.1f)
                {
                    _Bomb.localScale = _BombScale;
                    _IsBombMax = true;
                }
            }

            yield return null;
        }
    }
}
