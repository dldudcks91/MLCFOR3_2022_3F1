using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiLobbyEnemyCar : MonoBehaviour
{
    public List<GameObject> _ListAntenna;
    public List<GameObject> _ListBrake;
    public List<GameObject> _ListBumper;
    public List<GameObject> _ListGauge;
    public List<GameObject> _ListMuffler;
    public List<GameObject> _ListSpoiler;

    public GameObject _GaugeObj;

    //public bool _IsLightOn = false;

    // Use this for initialization
    void Start()
    {
        //SetCostomParts();
    }

    public void SetCostomParts(int boosterlv, int slowlv, int lucklv, int magnetlv, int bumperlv, int timelv)
    {
        //  
        for (int i = 0; i < _ListAntenna.Count; i++)
            _ListAntenna[i].SetActive(false);

        if (lucklv != 0)
        {
            if (lucklv >= 10) _ListAntenna[4].SetActive(true);
            else if (lucklv >= 8) _ListAntenna[3].SetActive(true);
            else if (lucklv >= 6) _ListAntenna[2].SetActive(true);
            else if (lucklv >= 4) _ListAntenna[1].SetActive(true);
            else if (lucklv >= 1) _ListAntenna[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBrake.Count; i++)
            _ListBrake[i].SetActive(false);

        if (slowlv != 0)
        {
            if (slowlv >= 10) _ListBrake[4].SetActive(true);
            else if (slowlv >= 8) _ListBrake[3].SetActive(true);
            else if (slowlv >= 6) _ListBrake[2].SetActive(true);
            else if (slowlv >= 4) _ListBrake[1].SetActive(true);
            else if (slowlv >= 1) _ListBrake[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBumper.Count; i++)
            _ListBumper[i].SetActive(false);

        if (bumperlv != 0)
        {
            if (bumperlv >= 10) _ListBumper[4].SetActive(true);
            else if (bumperlv >= 8) _ListBumper[3].SetActive(true);
            else if (bumperlv >= 6) _ListBumper[2].SetActive(true);
            else if (bumperlv >= 4) _ListBumper[1].SetActive(true);
            else if (bumperlv >= 1) _ListBumper[0].SetActive(true);
        }

        //  
        if (!UserDataManager.instance._UserInfo._IsMagnet)
        {
            _GaugeObj.SetActive(true);

            for (int i = 0; i < _ListGauge.Count; i++)
                _ListGauge[i].SetActive(false);

            if (magnetlv != 0)
            {
                if (magnetlv >= 10)
                {
                    for (int i = 0; i < _ListGauge.Count; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (magnetlv >= 8)
                {
                    for (int i = 0; i < _ListGauge.Count - 1; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (magnetlv >= 6)
                {
                    for (int i = 0; i < _ListGauge.Count - 2; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (magnetlv >= 4)
                {
                    for (int i = 0; i < _ListGauge.Count - 3; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (magnetlv >= 1)
                {
                    for (int i = 0; i < _ListGauge.Count - 4; i++)
                        _ListGauge[i].SetActive(true);
                }
            }
        }
        else
            _GaugeObj.SetActive(false);

        //  
        for (int i = 0; i < _ListMuffler.Count; i++)
            _ListMuffler[i].SetActive(false);

        if (boosterlv != 0)
        {
            if (boosterlv >= 10) _ListMuffler[4].SetActive(true);
            else if (boosterlv >= 8) _ListMuffler[3].SetActive(true);
            else if (boosterlv >= 6) _ListMuffler[2].SetActive(true);
            else if (boosterlv >= 4) _ListMuffler[1].SetActive(true);
            else if (boosterlv >= 1) _ListMuffler[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListSpoiler.Count; i++)
            _ListSpoiler[i].SetActive(false);

        if (timelv != 0)
        {
            if (timelv >= 10) _ListSpoiler[4].SetActive(true);
            else if (timelv >= 8) _ListSpoiler[3].SetActive(true);
            else if (timelv >= 6) _ListSpoiler[2].SetActive(true);
            else if (timelv >= 4) _ListSpoiler[1].SetActive(true);
            else if (timelv >= 1) _ListSpoiler[0].SetActive(true);
        }
    }

    public void SetCostomParts()
    {
        //  
        for (int i = 0; i < _ListAntenna.Count; i++)
            _ListAntenna[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._LuckyLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._LuckyLevel >= 10) _ListAntenna[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 8) _ListAntenna[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 6) _ListAntenna[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 4) _ListAntenna[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._LuckyLevel >= 1) _ListAntenna[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBrake.Count; i++)
            _ListBrake[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._SlowLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._SlowLevel >= 10) _ListBrake[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 8) _ListBrake[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 6) _ListBrake[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 4) _ListBrake[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._SlowLevel >= 1) _ListBrake[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListBumper.Count; i++)
            _ListBumper[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._BumperLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._BumperLevel >= 10) _ListBumper[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 8) _ListBumper[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 6) _ListBumper[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 4) _ListBumper[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BumperLevel >= 1) _ListBumper[0].SetActive(true);
        }

        //  
        if (!UserDataManager.instance._UserInfo._IsMagnet)
        {
            _GaugeObj.SetActive(true);

            for (int i = 0; i < _ListGauge.Count; i++)
                _ListGauge[i].SetActive(false);

            if (UserDataManager.instance._UserInfo._MagnetLevel != 0)
            {
                if (UserDataManager.instance._UserInfo._MagnetLevel >= 10)
                {
                    for (int i = 0; i < _ListGauge.Count; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 8)
                {
                    for (int i = 0; i < _ListGauge.Count - 1; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 6)
                {
                    for (int i = 0; i < _ListGauge.Count - 2; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 4)
                {
                    for (int i = 0; i < _ListGauge.Count - 3; i++)
                        _ListGauge[i].SetActive(true);
                }
                else if (UserDataManager.instance._UserInfo._MagnetLevel >= 1)
                {
                    for (int i = 0; i < _ListGauge.Count - 4; i++)
                        _ListGauge[i].SetActive(true);
                }
            }
        }
        else
            _GaugeObj.SetActive(false);

        //  
        for (int i = 0; i < _ListMuffler.Count; i++)
            _ListMuffler[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._BoosterLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._BoosterLevel >= 10) _ListMuffler[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 8) _ListMuffler[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 6) _ListMuffler[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 4) _ListMuffler[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._BoosterLevel >= 1) _ListMuffler[0].SetActive(true);
        }

        //  
        for (int i = 0; i < _ListSpoiler.Count; i++)
            _ListSpoiler[i].SetActive(false);

        if (UserDataManager.instance._UserInfo._TimeLevel != 0)
        {
            if (UserDataManager.instance._UserInfo._TimeLevel >= 10) _ListSpoiler[4].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 8) _ListSpoiler[3].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 6) _ListSpoiler[2].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 4) _ListSpoiler[1].SetActive(true);
            else if (UserDataManager.instance._UserInfo._TimeLevel >= 1) _ListSpoiler[0].SetActive(true);
        }
    }
}
