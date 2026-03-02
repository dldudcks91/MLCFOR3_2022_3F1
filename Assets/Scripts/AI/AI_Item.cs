using UnityEngine;
using System.Collections;

public class AI_Item : AI_Enemy
{
    public ItemType _type = ItemType.NONE;
    public Item _item = Item.NONE;
    public Transform _ObjTrans;
    public bool _IsFeverVer = false;
    public GameObject _ComboRound;
    public bool _IsOil = false;
    //private Rigidbody _rigidBody;
    private static Vector3 _rot = new Vector3(0f, 120f, 0f);
    public MeshRenderer _IconRenderer;

    // Use this for initialization
    public override void Start()
    {
        base.Start();
        Trans = GetComponent<Transform>();
        _PlayerCar = GameObject.FindWithTag("Player").transform;
        tempRenderers = gameObject.GetComponentsInChildren<Renderer>(true);
        //_rigidBody = Trans.GetComponent<Rigidbody>();
        //_gameManagerInstance = GameManager.instance;
    }

    //float temp_deltaTime = 0.0f;

    //private GameManager _gameManagerInstance;
    float temp_prob = 0.0f;
    new public void LateUpdate()
    {
        if (!_gameManagerInstance._IsGamePlaying) return;
        if (!_isDrive) return;

        if (Trans.position.z <= _gameManagerInstance._PlayerTrans.position.z - 5.0f)
        {
            //if (_IsFeverVer)
            //    GameInfoManager.instance.ReadyFeverItemRemove(gameObject);
            //else
            MapPoolManager.instance.Remove(gameObject, gameObject.name);
        }

        temp_deltaTime = Time.smoothDeltaTime;

        if (_gameManagerInstance.IsPlayerDie)
        {
            currentSpeed = 2.0f;
            maxspeeed = 8.0f;
            //maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;
            temp_direction = _VForward;
        }
        else
        {
            //currentSpeed = 12.0f;
            //currentSpeed = _gameManagerInstance.PlayerCurspeed * 0.8f;
            currentSpeed = _gameManagerInstance.PlayerCurspeed - 2;
            maxspeeed = _gameManagerInstance.PlayerCurspeed - 2;
            temp_direction = _VBack;
        }

        currentSpeed += acceleration;
        currentSpeed = Mathf.Min(currentSpeed, maxspeeed);
        Trans.Translate(temp_direction * currentSpeed * temp_deltaTime, Space.Self);
        //_rigidBody.MovePosition(Trans.position + (temp_direction * currentSpeed * temp_deltaTime));

        if (!_IsOil)
            _ObjTrans.Rotate(_rot * temp_deltaTime, Space.Self);

        if (_gameManagerInstance._Magnet && !_gameManagerInstance.IsPlayerDie)
        {
            if (_gameManagerInstance._PlayerTrans.position.z <= Trans.position.z)   //  내 차보다 앞에 있는 아이템만
            {
                if (Vector3.Distance(_gameManagerInstance._PlayerTrans.position, Trans.position) < _gameManagerInstance._MagnetDistance)    //   자석 범위안에 오면 빨아들임
                    transform.position += (_gameManagerInstance._PlayerTrans.position - Trans.position).normalized * temp_deltaTime * 15.0f;
            }
        }
    }

    protected virtual IEnumerator stateDriving()
    {
        while (true)
        {
            float temp_deltaTime = Time.deltaTime;

            Vector3 curpos = Trans.position;
            currentSpeed += acceleration;
            currentSpeed = Mathf.Min(currentSpeed, maxspeeed);
            Trans.Translate(_VForward * currentSpeed * temp_deltaTime, Space.Self);

            _ObjTrans.Rotate(0, 120.0f * temp_deltaTime, 0, Space.Self);

            yield return null;
        }

        //yield return null;
    }

    public void TakeItem()
    {
        //ItemManager.instance.RemoveItem(this);
        _IsFeverVer = false;
        StopCoroutine("CheckRender");
        MapPoolManager.instance.Remove(gameObject, gameObject.name);
    }

    int temp_Score = 10;
    bool temp_addscore = false;
    int temp_ItemCnt = -1;
    int temp_FeverCnt = -1;
    int temp_ComboCnt = -1;
    int temp_OilCnt = -1;

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            
                temp_Score = 10;

            switch (_type)
            {
                case ItemType.NONE: { } break;
                case ItemType.COMPONENT:
                    {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETITEM);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETITEM);
#endif
                        //  업정 정보 갱신 (부품 아이템)
                        GameInfoManager.instance.SetUserInfo(UserInfoType.GET_ITEMCOUNT, 1);
#if ACHIEVEMENT
                        //  업적 (부품 수집가)

                        if (!UserDataManager.instance._UserInfo.achievement_achi_08_6)
                        {
                            temp_ItemCnt = UserDataManager.instance._UserInfo._GetItemCnt + GameInfoManager.instance._TempUserInfo._GetItemCnt;
#if !UNITY_EDITOR && UNITY_ANDROID
                        if (!UserDataManager.instance._UserInfo.achievement_achi_08_6 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_6); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___vi_2); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_5 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_6); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_4 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_6); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_3 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_6); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_2 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_6); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_1 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_5); }
#elif !UNITY_EDITOR && UNITY_IOS
                        if (!UserDataManager.instance._UserInfo.achievement_achi_08_6 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_6); AGCManager.instance.SetAchievements("collector_VI"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_5 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_5); AGCManager.instance.SetAchievements("collector_V"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_4 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_4); AGCManager.instance.SetAchievements("collector_IV"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_3 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_3); AGCManager.instance.SetAchievements("collector_III"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_2 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_2); AGCManager.instance.SetAchievements("collector_II"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_08_1 && temp_ItemCnt >= UserDataManager.instance.achievement_achi_08_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COLLECTOR_1); AGCManager.instance.SetAchievements("collector_I"); }
#elif UNITY_EDITOR
                            
#endif
                        }
#endif
                        if (_IsFeverVer)
                        {
                            GameInfoManager.instance._AccFeverScore += 5;   //  피버 아이템은 반
                            _gameManagerInstance.GetItemEffect(_item, Trans.position, _IsFeverVer);
                        }
                        else
                        {
                            _gameManagerInstance.FeverCombo++;

                            if (_gameManagerInstance._ComboCnt > 0)
                            {
                                temp_Score *= _gameManagerInstance._ComboCnt;

                                if (_gameManagerInstance._ComboCnt > 1)
                                    _gameManagerInstance.GetItemCombo(Trans, _gameManagerInstance._ComboCnt);
                            }

                            if (_gameManagerInstance._AdditionScore != 0)
                            {
                                temp_prob = Random.Range(0, 100);

                                if (temp_prob < 30.0f)
                                {
                                    temp_addscore = true;
                                    temp_Score += _gameManagerInstance._AdditionScore;
                                }
                            }

                            _gameManagerInstance.CurGoalScore += temp_Score;

                            if (_gameManagerInstance._CurGoalScore >= _gameManagerInstance._MaxGoalScore)
                                Time.timeScale = 0.5f;
                            else
                            {
                                if (_gameManagerInstance.FeverCombo >= 10)
                                {
                                    _gameManagerInstance.FeverCombo = 0;
                                    _gameManagerInstance.SetFever(true);
                                    GameInfoManager.instance.SetUserInfo(UserInfoType.FEVERCOUNT, 1);   //  피버 횟수 증가
#if ACHIEVEMENT
                                    //  업적 (달려!달려!)

                                    if (!UserDataManager.instance._UserInfo.achievement_achi_06_5)
                                    {
                                        temp_FeverCnt = UserDataManager.instance._UserInfo._TotalFeverCnt + GameInfoManager.instance._TempUserInfo._FeverCnt;
#if !UNITY_EDITOR && UNITY_ANDROID
                                    if (!UserDataManager.instance._UserInfo.achievement_achi_06_5 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__v); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_4 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__iv); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_3 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__iii); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_2 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__ii); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_1 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement__i); }
#elif !UNITY_EDITOR && UNITY_IOS
                                    if (!UserDataManager.instance._UserInfo.achievement_achi_06_5 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_5); AGCManager.instance.SetAchievements("runrun_V"); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_4 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_4); AGCManager.instance.SetAchievements("runrun_IV"); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_3 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_3); AGCManager.instance.SetAchievements("runrun_III"); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_2 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_2); AGCManager.instance.SetAchievements("runrun_II"); }
                                    else if (!UserDataManager.instance._UserInfo.achievement_achi_06_1 && temp_FeverCnt >= UserDataManager.instance.achievement_achi_06_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.RUNRUN_1); AGCManager.instance.SetAchievements("runrun_I"); }
#elif UNITY_EDITOR

#endif
                                    }
#endif
                                }
                            }

                            if (temp_addscore)
                            {
                                temp_addscore = false;
                                _gameManagerInstance.AddGearHudForSkill(Trans, temp_Score.ToString());
                            }
                            else
                                _gameManagerInstance.AddGearHud(Trans, temp_Score.ToString());

                            _gameManagerInstance.GetItemEffect(_item, Trans.position, _IsFeverVer);
                            _gameManagerInstance._ComboCnt++;

                            //  업적 정보 갱신 (점수)
                            GameInfoManager.instance.SetUserInfo(UserInfoType.SCORE, temp_Score);

                            //  업적 정보 갱신 (콤보)
                            GameInfoManager.instance.SetUserInfo(UserInfoType.COMBOCOUNT, 1);

                            if (_gameManagerInstance._ComboCnt >= _gameManagerInstance._maxcombocnt)
                                _gameManagerInstance._maxcombocnt = _gameManagerInstance._ComboCnt;
#if ACHIEVEMENT
                            //  업적 (콤보 마스터)

                            if (!UserDataManager.instance._UserInfo.achievement_achi_07_5)
                            {
                                //int temp_ComboCnt = UserDataManager.instance._UserInfo._ComboCnt + GameInfoManager.instance._TempUserInfo._ComboCnt;
                                temp_ComboCnt = _gameManagerInstance._maxcombocnt;
#if !UNITY_EDITOR && UNITY_ANDROID
                            if (!UserDataManager.instance._UserInfo.achievement_achi_07_5 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_5); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_4 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_5); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_3 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_5); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_2 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_5); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_1 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_4); }
#elif !UNITY_EDITOR && UNITY_IOS
                            if (!UserDataManager.instance._UserInfo.achievement_achi_07_5 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_5); AGCManager.instance.SetAchievements("combomaster_V"); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_4 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_4); AGCManager.instance.SetAchievements("combomaster_IV"); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_3 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_3); AGCManager.instance.SetAchievements("combomaster_III"); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_2 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_2); AGCManager.instance.SetAchievements("combomaster_II"); }
                            else if (!UserDataManager.instance._UserInfo.achievement_achi_07_1 && temp_ComboCnt >= UserDataManager.instance.achievement_achi_07_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.COMBO_MASTER_1); AGCManager.instance.SetAchievements("combomaster_I"); }
#elif UNITY_EDITOR

#endif
                            }
#endif
                        }
                    }
                    break;

                case ItemType.OIL:
                    {
#if !UNITY_EDITOR && UNITY_ANDROID
                        SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_GETOIL);
#elif UNITY_EDITOR || UNITY_IOS
                        SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_GETOIL);
#endif
                        GameInfoManager.instance.SetUserInfo(UserInfoType.GET_OILITEMCOUNT, 1); //  업정 정보 갱신
                        _gameManagerInstance.CurFuel += 5;

                        if (_gameManagerInstance.CurFuel >= _gameManagerInstance._MaxFuel)
                            _gameManagerInstance.CurFuel = _gameManagerInstance._MaxFuel;

                        _gameManagerInstance.GetItemEffect(_item, Trans.position, _IsFeverVer);
#if ACHIEVEMENT
                        //  업적 (많을 수록 좋잖아?)

                        if (!UserDataManager.instance._UserInfo.achievement_achi_04_6)
                        {
                            temp_OilCnt = UserDataManager.instance._UserInfo._GetOilCnt + GameInfoManager.instance._TempUserInfo._GetOilCnt;

#if !UNITY_EDITOR && UNITY_ANDROID
                        if (!UserDataManager.instance._UserInfo.achievement_achi_04_6 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_6); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___vi); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_5 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_5); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___v_3); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_4 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_4); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iv_3); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_3 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_3); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___iii_3); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_2 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_2); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___ii_3); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_1 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_1); GPGSManager.instance.UnlockAchievement(GPGSIds.achievement___i_2); }
#elif !UNITY_EDITOR && UNITY_IOS
                        if (!UserDataManager.instance._UserInfo.achievement_achi_04_6 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_6) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_6); AGCManager.instance.SetAchievements("themore_VI"); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_5 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_5) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_5);AGCManager.instance.SetAchievements("themore_V" ); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_4 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_4) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_4);AGCManager.instance.SetAchievements("themore_IV" ); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_3 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_3) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_3);AGCManager.instance.SetAchievements("themore_III" ); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_2 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_2) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_2);AGCManager.instance.SetAchievements("themore_II" ); }
                        else if (!UserDataManager.instance._UserInfo.achievement_achi_04_1 && temp_OilCnt >= UserDataManager.instance.achievement_achi_04_1) { UserDataManager.instance.RenewalUserAchievement(ACHIEVEMENT.THE_MORE_1); AGCManager.instance.SetAchievements("themore_I" ); }
#elif UNITY_EDITOR

#endif
                        }
#endif
                    }
                    break;
            }

            TakeItem();
        }

        if (col.gameObject.CompareTag("Enemy"))
        {
            _gameManagerInstance.StartEffectPlay("eff4_enemyeat", Trans.position);
            TakeItem();
        }

        if (col.gameObject.CompareTag("DangerCar"))
        {
            _gameManagerInstance.StartEffectPlay("eff4_enemyeat", Trans.position);
            TakeItem();
        }
    }
}
