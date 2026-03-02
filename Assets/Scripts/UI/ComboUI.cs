using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ComboUI : MonoBehaviour
{
    //public AI_Player _Ai_Player;

    public GameObject _UnitsObj;
    public GameObject _TensObj;
    public GameObject _HundredsObj;

    public List<Texture> _NumsList;
    private List<Material> _MaterialList;

    public GameObject _mCombo;
    public GameObject _mUUnit;
    public GameObject _mTUnit;
    public GameObject _mTTen;
    public GameObject _mHUnit;
    public GameObject _mHTen;
    public GameObject _mHHundred;

    public bool _IsCreate = false;

    void OnEnable()
    {
        if (_MaterialList == null)
            return;

        //if (_Ai_Player == null)
        //{
        //    _Ai_Player = GameManager.instance._Player.GetComponent<AI_Player>();
        //    StartCoroutine("PlayUIAnimation");
        //}
        //else
        //{
        //    StartCoroutine("PlayUIAnimation");
        //}

        if (_IsCreate)
            StartCoroutine("PlayUIAnimation");
        else
            _IsCreate = true;
    }

    void Awake()
    {
        _MaterialList = new List<Material>();

        _MaterialList.Add(_mCombo.GetComponent<Renderer>().material);// 0
        _MaterialList.Add(_mUUnit.GetComponent<Renderer>().material);// 1
        _MaterialList.Add(_mTUnit.GetComponent<Renderer>().material);// 2
        _MaterialList.Add(_mTTen.GetComponent<Renderer>().material);//  3
        _MaterialList.Add(_mHUnit.GetComponent<Renderer>().material);// 4
        _MaterialList.Add(_mHTen.GetComponent<Renderer>().material);//  5
        _MaterialList.Add(_mHHundred.GetComponent<Renderer>().material);//  6
    }

    // Use this for initialization
    void Start()
    {
        _MaterialList = new List<Material>();

        _MaterialList.Add(_mCombo.GetComponent<Renderer>().material);// 0
        _MaterialList.Add(_mUUnit.GetComponent<Renderer>().material);// 1
        _MaterialList.Add(_mTUnit.GetComponent<Renderer>().material);// 2
        _MaterialList.Add(_mTTen.GetComponent<Renderer>().material);//  3
        _MaterialList.Add(_mHUnit.GetComponent<Renderer>().material);// 4
        _MaterialList.Add(_mHTen.GetComponent<Renderer>().material);//  5
        _MaterialList.Add(_mHHundred.GetComponent<Renderer>().material);//  6
    }

    //// Update is called once per frame
    //void Update () {

    //}

    IEnumerator PlayUIAnimation()
    {
        Color temp_Color = Color.white;
        float temp_a = 0.0f;

        while (true)
        {
            temp_a += Time.smoothDeltaTime * 3.0f;

            if (temp_a >= 1.0f)
            {
                temp_a = 1.0f;
                break;
            }

            temp_Color.a = temp_a;

            for (int i = 0; i < _MaterialList.Count; i++)
                _MaterialList[i].SetColor("_Color", temp_Color);

            yield return null;
        }

        while (true)
        {
            //temp_Color.a -= Time.deltaTime * GameManager.instance._Player.GetComponent<AI_Player>().currentSpeed * 0.5f;
            temp_a -= Time.smoothDeltaTime * 1.0f;
            temp_Color.a = temp_a;

            for (int i = 0; i < _MaterialList.Count; i++)
                _MaterialList[i].SetColor("_Color", temp_Color);

            if (temp_a <= 0.0f)
                break;

            yield return null;
        }

        RemoveObj();

        yield return null;
    }

    void RemoveObj()
    {
        StopCoroutine("PlayUIAnimation");
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    public void Init(int num)
    {
        _UnitsObj.SetActive(false);
        _TensObj.SetActive(false);
        _HundredsObj.SetActive(false);

        int temp_hundred = 0;
        int temp_ten = 0;
        int temp_unit = 0;

        temp_hundred = (int)(num * 0.01f);

        if (temp_hundred == 0)
            temp_ten = (int)(num * 0.1f);
        else
            temp_ten = ((int)(num * 0.1f)) % 10;

        temp_unit = num % 10;

        int temp_Cip = GetCipher(temp_hundred, temp_ten, temp_unit);

        switch (temp_Cip)
        {
            case 1:
                {
                    _UnitsObj.SetActive(true);
                    _MaterialList[1].mainTexture = _NumsList[temp_unit];
                }
                break;

            case 10:
                {
                    _TensObj.SetActive(true);
                    _MaterialList[2].mainTexture = _NumsList[temp_unit];
                    _MaterialList[3].mainTexture = _NumsList[temp_ten];
                }
                break;

            case 100:
                {
                    _HundredsObj.SetActive(true);
                    _MaterialList[4].mainTexture = _NumsList[temp_unit];
                    _MaterialList[5].mainTexture = _NumsList[temp_ten];
                    _MaterialList[6].mainTexture = _NumsList[temp_hundred];
                }
                break;
        }

        Color temp_Color = Color.white;
        temp_Color.a = 0.0f;

        for (int i = 0; i < _MaterialList.Count; i++)
        {
            _MaterialList[i].SetColor("_Color", temp_Color);
        }
    }

    int GetCipher(int hundred, int ten, int unit)
    {
        int temp_Cipher;    //	1 : uint 10 : ten 100 : hund

        if (hundred == 0)
        {
            if (ten == 0)
                temp_Cipher = 1;
            else
                temp_Cipher = 10;
        }
        else
            temp_Cipher = 100;

        return temp_Cipher;
    }
}
