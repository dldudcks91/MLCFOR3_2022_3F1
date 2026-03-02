using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DragableUI : MonoBehaviour
{
    public List<GameObject> _mListStageSprite;
    public Transform _mPivotTrans;
    float _mEachInterval = 130.0f;
    //float _mCenterInterval = 300.0f;
    int _mMaxStage = 50;
    //Vector3 _mCenterScale = new Vector3(1.2f, 1.2f, 1.2f);
    //Vector3 _mAroundScale = new Vector3(0.5f, 0.5f, 0.5f);

    float _mCenterScaleval = 1.2f;
    float _mAroundScaerval = 0.5f;

    Vector3[] OriPosition;
    Transform[] OriTrans;

    GameObject _mSelectStageSprite = null;
    int _mSelectStageSpriteNum = -1;

    public float _mOffset = 1.0f;

    int DraggingCnt = 0;
    int CurDragIngCnt = 0;

    //float _dTime = 0;
    //float dTimeOffset = 10.0f;

    // Use this for initialization
    void Start()
    {
        Init();
    }

    public int num = 0;
    // Update is called once per frame
    void Update()
    {
        SetScaleStage();
        SetPosStage(400.0f);
    }

    void SetCenterSpreite(int num)
    {
        _mSelectStageSprite = _mListStageSprite[num];
        _mSelectStageSpriteNum = num;

        OriTrans[_mSelectStageSpriteNum].localPosition = Vector3.zero;
        OriTrans[_mSelectStageSpriteNum].localScale = Vector3.one * _mCenterScaleval;

        //ReArraySprite(Offset);
    }
    public float temptemp_ = 0;

    void SetPosStage(float Offset)
    {
        for (int i = 0; i < OriTrans.Length; i++)
        {
            float distance = Mathf.Abs(_mPivotTrans.position.y - OriTrans[i].position.y);
            float Dis = OriTrans[i].position.y;

            if (i == 0)
                continue;

            if (distance < 2.0f) // 안쪽
            {
                if (Dis > 0)
                {
                    //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    //temp_Pos.y += _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval));
                    //OriTrans[i].localPosition = temp_Pos;

                    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    temp_Pos.y += OriTrans[i].localScale.y * Offset;
                    OriTrans[i].localPosition = temp_Pos;
                }
                else
                {
                    //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    //temp_Pos.y -= _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval)); ;
                    //OriTrans[i].localPosition = temp_Pos;

                    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    temp_Pos.y -= OriTrans[i].localScale.y * Offset;
                    OriTrans[i].localPosition = temp_Pos;
                }
            }
            else
            {
                if (Dis > 0)
                {
                    //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    //temp_Pos.y += _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval));
                    //OriTrans[i].localPosition = temp_Pos;

                    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    temp_Pos.y += OriTrans[i].localScale.y * Offset;
                    OriTrans[i].localPosition = temp_Pos;
                }
                else
                {
                    //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    //temp_Pos.y -= _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval)); ;
                    //OriTrans[i].localPosition = temp_Pos;

                    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
                    temp_Pos.y -= OriTrans[i].localScale.y * Offset;
                    OriTrans[i].localPosition = temp_Pos;
                }
            }




            //if (distance < 2.0f) // 안쪽
            //{
            //    if (Dis > 0)
            //    {
            //        //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //        //temp_Pos.y += _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval));
            //        //OriTrans[i].localPosition = temp_Pos;

            //        Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //        temp_Pos.y += OriTrans[i].localScale.y * Offset;
            //        OriTrans[i].localPosition = temp_Pos;
            //    }
            //    else
            //    {
            //        //Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //        //temp_Pos.y -= _mEachInterval + (((0.2f - distance) / 0.2f) * (_mCenterInterval - _mEachInterval)); ;
            //        //OriTrans[i].localPosition = temp_Pos;

            //        Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //        temp_Pos.y -= OriTrans[i].localScale.y * Offset;
            //        OriTrans[i].localPosition = temp_Pos;
            //    }
            //}
            //else    //  바깥쪽
            //{
            //    //if (Dis > 0)
            //    //{
            //    //    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //    //    temp_Pos.y += _mEachInterval;
            //    //    OriTrans[i].localPosition = temp_Pos;
            //    //}
            //    //else
            //    //{
            //    //    Vector3 temp_Pos = OriTrans[i - 1].localPosition;
            //    //    temp_Pos.y -= _mEachInterval;
            //    //    OriTrans[i].localPosition = temp_Pos;
            //    //}
            //}
        }
    }

    void SetScaleStage()
    {
        //float Centerfloat = 100.0f;
        //int CenterNum = -1;

        //for (int i = 0; i < OriTrans.Length; i++)
        //{
        //    float distance = Mathf.Abs(_mPivotTrans.position.y - OriTrans[i].position.y);

        //    if (distance > 0 && distance < Centerfloat)
        //    {
        //        Centerfloat = distance;
        //        CenterNum = i;
        //    }
        //}

        //SetCenterSpreite(CenterNum);

        for (int i = 0; i < OriTrans.Length; i++)
        {
            Vector3 temp_v = OriTrans[i].position;
            float distance = Mathf.Abs(_mPivotTrans.position.y - OriTrans[i].position.y);

            //if (distance < 0.05f)
            //{
            //    SetCenterSpreite(i);
            //}

            if (distance < 0.2f)
            {
                //  Scale
                Vector3 temp_vector = Vector3.one;
                float temp_float = _mAroundScaerval + (((0.2f - distance) / 0.2f) * (_mCenterScaleval - _mAroundScaerval));
                temp_vector *= temp_float;
                OriTrans[i].localScale = temp_vector;
            }
            else
            {
                //  Scale
                Vector3 temp_scale = Vector3.one;
                OriTrans[i].localScale = temp_scale * _mAroundScaerval;
            }
        }
    }

    void Init()
    {
        OriTrans = new Transform[_mListStageSprite.Count];
        for (int i = 0; i < _mListStageSprite.Count; i++)
        {
            OriTrans[i] = _mListStageSprite[i].transform;
        }

        OriPosition = new Vector3[_mListStageSprite.Count];

        for (int i = 0; i < OriTrans.Length; i++)
        {
            OriPosition[i] = OriTrans[i].localPosition;
        }

        SetCenterSpreite(0);

        for (int i = 1; i < OriTrans.Length; i++)
        {
            if (i <= OriTrans.Length - 2)
            {
                Vector3 temp = OriTrans[i - 1].localPosition;
                temp.y -= _mEachInterval;
                OriTrans[i].localPosition = temp;
            }
        }
    }

    void OnDrag(Vector2 delta)
    {
        int temp_num = 0;
        temp_num = (int)(delta.y * 0.1f);
        temp_num = CurDragIngCnt + temp_num;

        Debug.Log("Cnt : " + temp_num.ToString() + "Delta.Y : " + delta.y.ToString());

        if (temp_num < 0 || temp_num > _mMaxStage)
            return;

        DraggingCnt = temp_num;
    }
}
