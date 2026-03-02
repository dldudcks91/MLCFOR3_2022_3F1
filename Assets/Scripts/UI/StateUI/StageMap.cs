using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StageMap : MonoBehaviour
{
    public List<StageBtn> _LBtn;
    public SplineWalker _Car;

    public List<MeshRenderer> _StageOMileObjrenderer;
    public List<MeshRenderer> _StageHMileObjrenderer;

    // Use this for initialization
    //void Start()
    //{
    //    Init();
    //}

    //// Update is called once per frame
    //void Update () {

    //}

    void Init()
    {
        int temp_LastStage = UserDataManager.instance.GetUserLastStage();

        //  유저 정보를 가져옴

        //  차량의 위치 변경
        //_Car.SetStartCarPos(temp_LastStage);

        //  카메라의 위치 변경

        //  스테이지 오브젝트의 색상 변경
        for (int i = 0; i < _LBtn.Count;  i++)
        {
            if (_LBtn[i]._mStageNum <= temp_LastStage)
            {
                _LBtn[i].SetClearColorBtn();
            }
        }
    }

    public void SetStageMap()
    {
        int temp_LastStage = UserDataManager.instance.GetUserLastStage();
        //int temp_LastStage = 59;
        //  유저 정보를 가져옴

        //  차량의 위치 변경
        //_Car.SetStartCarPos(temp_LastStage);

        //  카메라의 위치 변경

        //  스테이지 오브젝트의 색상 변경
        for (int i = 0; i < _LBtn.Count; i++)
        {
            if (_LBtn[i]._mStageNum <= temp_LastStage)
            {
                if (_LBtn[i]._mStageNum == 1)
                    SetClearMileObj_One();

                if (_LBtn[i]._mStageNum == 100)
                    SetClearMileObj_Hundred();

                _LBtn[i].SetClearColorBtn();
            }
        }
    }


    Color temp_Ccolor = new Color();
    public void SetClearMileObj_One()
    {
        temp_Ccolor.r = 10.0f / 255.0f;
        temp_Ccolor.g = 23.0f / 255.0f;
        temp_Ccolor.b = 60.0f / 255.0f;
        temp_Ccolor.a = 1.0f;

        for (int i = 0; i < _StageOMileObjrenderer.Count; i++)
        {
            _StageOMileObjrenderer[i].material.color = temp_Ccolor;
            _StageOMileObjrenderer[i].material.SetColor("_EmissionColor", Color.black);
        }
    }

    public void SetClearMileObj_Hundred()
    {
        temp_Ccolor.r = 10.0f / 255.0f;
        temp_Ccolor.g = 23.0f / 255.0f;
        temp_Ccolor.b = 60.0f / 255.0f;
        temp_Ccolor.a = 1.0f;

        for (int i = 0; i < _StageHMileObjrenderer.Count; i++)
        {
            _StageHMileObjrenderer[i].material.color = temp_Ccolor;
            _StageHMileObjrenderer[i].material.SetColor("_EmissionColor", Color.black);
        }
    }
}
