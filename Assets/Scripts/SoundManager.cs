using UnityEngine;
using System.Collections;

public enum UEFFCLIP
{
    //EFF_FEVER = 0,  //  피버 음성
    //EFF_WARNNING,   //  경고음
    //EFF_SLIDE_LONG,
    //EFF_CLEAR,  //  성공
    //EFF_FAIL,   //  실패
    //EFF_CLEAR_VOICE,
    //EFF_FAIL_VOICE,
    //EFF_SKILL_BOOSTER,  //  스킬 부스터
    //EFF_SKILL_SLOW, //  스킬 슬로우

    EFF_CLEAR = 0,  //  성공
    EFF_FAIL,   //  실패
    EFF_FEVER,  //  피버 음성
    EFF_PARTS,  //  파츠 장착
    EFF_MULTIDRRR,  //  멀티 또르르
    EFF_CLEAR_VOICE,    //  성공 음성
    EFF_FAIL_VOICE,     //  실패 음성
    EFF_SKILL_BOOSTER,  //  스킬 부스터
    EFF_SKILL_SLOW, //  스킬 슬로우
    EFF_PARTS_UPGRADE,  //  차량 업그레이드
    EFF_PARTS_VANISH,   //  파츠 사라짐
    EFF_PARTS_TADA,     //  업그레이드 완료
    EFF_FEVER_VOICE_1,  //  피버음성1
    EFF_FEVER_VOICE_2,  //  피버음성2
    EFF_FEVER_VOICE_3,  //  피버음성3
    EFF_SKILL_BOOSTER_2,    //  부스터 음성
}

public enum COMMONEFFCLIP
{
    //EFF_BOMB = 0,   //  차 폭발
    //EFF_GETOIL, //  겟 오일
    //EFF_GETITEM,    //  겟 아이템
    //EFF_BUTTON, //  버튼음 v
    //EFF_SLIDE_LONG, //  차 부딛
    //EFF_SLIDE_SHORT,    //  차 미끌
    //EFF_STARTCAR,   //  차 출발     v
    //EFF_HEY,    //  차 부딛 헤이
    //EFF_CLEAR_FIRWORK,  //  클리어 폭죽
    //EFF_OBS_BARI,   //  바리케이스 띵~
    //EFF_OBS_ECT,    //  장애물 밟! v
    //EFF_ENEMY_EXPLO,    //  적차 파괴

    EFF_BUTTON = 0, //  버튼음 v
    EFF_BOMB,   //  차 폭발
    EFF_GETOIL, //  겟 오일
    EFF_GETITEM,    //  겟 아이템
    EFF_SLIDE_LONG, //  차 부딛
    EFF_SLIDE_SHORT,    //  차 미끌
    EFF_STARTCAR,   //  차 출발     v
    EFF_CLEAR_FIRWORK,  //  클리어 폭죽
    EFF_OBS_BARI,   //  바리케이스 띵~
    EFF_ENEMY_EXPLO,    //  적차 파괴
    EFF_OIL_LEAK,   //  오일부족
    EFF_GETKEY, //  키 획득
    EFF_MULTIFINDDONE,  //  멀치 찾기 완료
    EFF_HEY,    //  차 부딛 헤이
    EFF_OBS_ECT,    //  장애물 밟! v
    EFF_WARNNING_TIME,  //  시간부족
}

public enum BGMCLIP
{
    BGM_MANU = 0,
    BGM_INGAME_0,
    BGM_INGAME_1,
    BGM_INGAME_2,
    BGM_INGAME_3,
    BGM_INGAME_4,
    BGM_INGAME_5,
}

public enum STARTVOCALCLIP
{ 
    VOCAL_0 = 0,
    VOCAL_1,
    VOCAL_2,
    VOCAL_3,
    VOCAL_4,
    VOCAL_5,
    VOCAL_6,
    VOCAL_7,
    VOCAL_8,
    VOCAL_9,
    VOCAL_10,
    VOCAL_11,
    VOCAL_12,
    VOCAL_13,
    VOCAL_14,
    VOCAL_15,
    VOCAL_16,
    VOCAL_17,
    VOCAL_18,
    VOCAL_19,
    VOCAL_20,
    VOCAL_21,
    VOCAL_22,
    VOCAL_23,
    VOCAL_24,
    VOCAL_25,
    VOCAL_26,
}

public enum PROLOGUECLIP
{
    ECAR_BOMB = 0,
    FIND_ITEM,
    PENCIL,
    MUBBLE,
}

public enum ANDORIDCLIP
{
    EFF_BUTTON, //  버튼음 v
    EFF_BOMB = 0,   //  차 폭발
    EFF_GETOIL, //  겟 오일
    EFF_GETITEM,    //  겟 아이템
    EFF_SLIDE_LONG, //  차 부딛
    EFF_SLIDE_SHORT,    //  차 미끌
    EFF_STARTCAR,   //  차 출발     v
    EFF_CLEAR_FIRWORK,  //  클리어 폭죽
    EFF_OBS_BARI,   //  바리케이스 띵~
    EFF_ENEMY_EXPLO,    //  적차 파괴
    EFF_OIL_LEAK,   //  오일부족
    EFF_GETKEY, //  키 획득
    EFF_MULTIFINDDONE,  //  멀치 찾기 완료
    EFF_HEY,    //  차 부딛 헤이
    EFF_OBS_ECT,    //  장애물 밟! v
    EFF_WARNNING_TIME,  //  시간부족
}

public enum EFFCLIP
{
    EFF_CLEAR = 0,  //  성공
    EFF_FAIL,   //  실패
    EFF_FEVER,  //  피버 음성
    EFF_PARTS,  //  파츠 장착
    EFF_MULTIDRRR,  //  멀티 또르르
    EFF_CLEAR_VOICE,    //  성공 음성
    EFF_FAIL_VOICE,     //  실패 음성
    EFF_SKILL_BOOSTER,  //  스킬 부스터
    EFF_SKILL_SLOW, //  스킬 슬로우
}

public class AudioSourceInfo
{
    public int ID = 0;
    public bool IsStop = false;
    public float Volume = 0.0f;
    public AudioSource bgmSource;

    public AudioSourceInfo(int x, bool y, float z, AudioSource source)
    {
        ID = x;
        IsStop = y;
        Volume = z;
        bgmSource = source;
    }
}

public class SoundManager : MonoSingleton<SoundManager>
{
    public enum BUTTONSOUND
    {
        SOUND_ONE,
        SOUND_TWO,
        SOUND_THREE,
    };

    public enum SOUNDTYPE
    {
        CLICK,
        MISSIONFAIL,
        MISSIONSUCCESS,
        RESULT,
        NUM
    };

    public AudioSourceInfo _bs1;
    public AudioSourceInfo _bs2;

    //public bool IsBGMSound = true;
    //public bool IsEffectSound = true;

    //	Resource
    public AudioSource _bgmStorage1;
    public AudioSource _bgmStorage2;
    public AudioSource _EfmStorage;
    //public AudioSource _EfmvoiceStorage;
        
    public AudioSource _WarnningStorage;    //  경고음은 따로 소스를 둠
    public AudioSource _LoopEfmStorage;

    public AudioSource _EFFVolmeStorage;    //  이펙트 볼륨

    //bool _IsWarnBGM = false;

    float BGM_MaxVolume = 0.75f;

    public AudioClip[] _arrAudioClip;   //  BGM
    public AudioClip[] _EffectAClip;    //  이펙트 사운드
    public AudioClip[] _StartVocalClip; //  스타트 목소리
    public AudioClip[] _CommonEffClip;  //  안드로이드 공통 이펙트 사운드

    public AudioClip[] _PrologueClip;   //  프롤로그 사운드

    

    // Use this for initialization
    void Start()
    {
        //gameObject.AddComponent<AudioListener>();
        _bs1 = new AudioSourceInfo(1, true, 0.0f, _bgmStorage1);
        _bs2 = new AudioSourceInfo(2, true, 0.0f, _bgmStorage2);

        //  Android Sound Setting
#if !UNITY_EDITOR && UNITY_ANDROID
            AndroidSoundInit();
#elif UNITY_EDITOR

#endif
    }

    protected override void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame

    bool _Is1 = false;
    bool _Is2 = false;
    void Update()
    {
        if (GameInfoManager.instance._IsNoOilFray)
        {
            if (GameInfoManager.instance._IsPause)
            {
                if (!_Is1)
                {
                    _EfmStorage.Pause();
                    Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%% 1 %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
                    _Is1 = true;
                    _Is2 = false;
                }

                if (BGM_MaxVolume != 0.1875f)
                    BGM_MaxVolume += Time.smoothDeltaTime;

                if (BGM_MaxVolume >= 0.1875f)
                    BGM_MaxVolume = 0.1875f;
            }
            else
            {
                if (!_Is2)
                {
                    _EfmStorage.Play();
                    Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%% 2 %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");
                    _Is2 = true;
                    _Is1 = false;
                }

                if (BGM_MaxVolume != 0.0f)
                    BGM_MaxVolume -= Time.smoothDeltaTime;

                if (BGM_MaxVolume <= 0.0f)
                    BGM_MaxVolume = 0.0f;
            }
        }
        else if (GameInfoManager.instance._IsPause)
        {
            if (BGM_MaxVolume != 0.1875f)
                BGM_MaxVolume -= Time.smoothDeltaTime;

            if (BGM_MaxVolume <= 0.1875f)
                BGM_MaxVolume = 0.1875f;
        }
        else
            BGM_MaxVolume = 0.75f;

        if (LocalDatabase.instance._IsOnBGM == 1)
        {
            //if (_IsWarnBGM) //  warnning
            //{
            //    if (_WarnningStorage.volume >= 1.0f)
            //        _WarnningStorage.volume = 1.0f;
            //    else
            //        _WarnningStorage.volume += Time.deltaTime;
            //}
            //else
            //{
            //    if (_WarnningStorage.volume <= 0.0f)
            //        _WarnningStorage.Stop();
            //    else
            //        _WarnningStorage.volume -= Time.deltaTime;
            //}

            if (_bs1 != null)   //	bgmStorage1		
            {
                if (_bs1.IsStop)
                {
                    if (_bs1.Volume > 0.0f) _bs1.Volume -= Time.smoothDeltaTime;
                    if (_bs1.Volume <= 0.0f) ClearbgmStorage(_bs1.ID);
                    _bgmStorage1.volume = _bs1.Volume;
                }
                else
                {
                    _bs1.Volume += Time.deltaTime;
                    if (_bs1.Volume > BGM_MaxVolume) _bs1.Volume = BGM_MaxVolume;
                    _bgmStorage1.volume = _bs1.Volume;
                }
            }
            
            if (_bs2 != null)   //	bgmStorage2
            {
                if (_bs2.IsStop)
                {
                    if (_bs2.Volume > 0.0f) _bs2.Volume -= Time.smoothDeltaTime;
                    if (_bs2.Volume < 0.0f) ClearbgmStorage(_bs2.ID);
                    _bgmStorage2.volume = _bs2.Volume;
                }
                else
                {
                    _bs2.Volume += Time.deltaTime;
                    if (_bs2.Volume > BGM_MaxVolume) _bs2.Volume = BGM_MaxVolume;
                    _bgmStorage2.volume = _bs2.Volume;
                }
            }

            if (GameInfoManager.instance._IsAdsSound)
            {
                if (_bs1 != null)   //	bgmStorage1		
                    _bgmStorage1.volume = 0;

                if (_bs2 != null)   //	bgmStorage2
                    _bgmStorage2.volume = 0;
            }
        }
        else
        {
            ClearbgmStorage(_bs1.ID);
            ClearbgmStorage(_bs2.ID);
        }

        //  스킬 사운드
        if (_EFFVolmeStorage.isPlaying)
        {
            if (GameManager.instance._IsInvincibility)
            {
                if (_EFFVolmeStorage.volume < 0.5f)
                    _EFFVolmeStorage.volume += Time.smoothDeltaTime * 1.5f;

                if (_EFFVolmeStorage.volume >= 0.5f)
                    _EFFVolmeStorage.volume = 0.5f;
            }
            else
            {
                if (_EFFVolmeStorage.volume > 0.0f)
                    _EFFVolmeStorage.volume -= Time.smoothDeltaTime * 1.5f;

                if (_EFFVolmeStorage.volume <= 0.0f)
                    _EFFVolmeStorage.Stop();
            }
        }
    }

    public void ClearbgmStorage(int storagenum)
    {
        if (storagenum == 1)
        {
            _bs1.IsStop = true;
            _bs1.Volume = 0.0f;
            _bgmStorage1.Stop();
            _bgmStorage1.clip = null;
        }
        else if (storagenum == 2)
        {
            _bs2.IsStop = true;
            _bs2.Volume = 0.0f;
            _bgmStorage2.Stop();
            _bgmStorage2.clip = null;
        }
    }

    public void PlayEFM(string path, Vector3 position, float volume)
    {
        if (LocalDatabase.instance._IsOnEFM != 1) return;
        AudioClip sound = Resources.Load(path) as AudioClip;
        AudioSource.PlayClipAtPoint(sound, position, volume);
    }

    //AudioSource temp_LoopSource = null;
    public void PlayEFM(PROLOGUECLIP audioclip, float vol, bool Isloop)
    {
        if (LocalDatabase.instance._IsOnEFM != 1)
            return;

        if (Isloop)
        {
            _LoopEfmStorage.clip = _PrologueClip[(int)audioclip];
            _LoopEfmStorage.volume = vol;
            _LoopEfmStorage.Play();
        }
        else
        {
            _EfmStorage.PlayOneShot(_PrologueClip[(int)audioclip], vol);
        }
    }

    public void StopLoopSound()
    {
        _LoopEfmStorage.volume = 1.0f;
        _LoopEfmStorage.Stop();
    }

    public void UnPauseLoopSound()
    {
        _LoopEfmStorage.UnPause();
    }

    public void PauseLoopSound()
    {
        _LoopEfmStorage.Pause();
    }

    public void PlayEFM(PROLOGUECLIP audioclip, float vol) { if (LocalDatabase.instance._IsOnEFM != 1) return; _EfmStorage.PlayOneShot(_PrologueClip[(int)audioclip], vol); }
    public void PlayEFM(STARTVOCALCLIP audioclip) { if (LocalDatabase.instance._IsOnEFM != 1) return; _EfmStorage.PlayOneShot(_StartVocalClip[(int)audioclip]); }
    public void PlayEFM(COMMONEFFCLIP audioclip) { if (LocalDatabase.instance._IsOnEFM != 1) return; _EfmStorage.PlayOneShot(_CommonEffClip[(int)audioclip]); }
    public void PlayEFM(UEFFCLIP audioclip) { if (LocalDatabase.instance._IsOnEFM != 1) return; _EfmStorage.PlayOneShot(_EffectAClip[(int)audioclip]); }

    
    public void PlayEFMForVolme(UEFFCLIP audioclip)
    {
        if (LocalDatabase.instance._IsOnEFM != 1)
            return;

        _EFFVolmeStorage.volume = 0.0f;
        //_EFFVolmeStorage.clip = _EffectAClip[(int)audioclip];
        //_EFFVolmeStorage.Play();
        _EFFVolmeStorage.PlayOneShot(_EffectAClip[(int)audioclip]);
    }

    public void StopEFMForVolme()
    {
        _EFFVolmeStorage.volume = 0.0f;
        _EFFVolmeStorage.Stop();
    }

    public void PlayEFM(AudioClip sound) { if (LocalDatabase.instance._IsOnEFM != 1) return; _EfmStorage.PlayOneShot(sound); }
    public void PlayEFM(AudioClip sound, Vector3 position, float volume) { if (LocalDatabase.instance._IsOnEFM != 1) return; AudioSource.PlayClipAtPoint(sound, position, volume); }
    public void PlayButtonEFM(AudioClip sound, float volume = 1) { if (LocalDatabase.instance._IsOnEFM != 1) return; AudioSource.PlayClipAtPoint(sound, Vector3.zero, volume); }

    public void PlayBGM(BGMCLIP audioclip)
    {
        if (LocalDatabase.instance._IsOnBGM == 1)
        {
            if (_bs1.IsStop)
            {
                if (_bs2.bgmSource.clip == _arrAudioClip[(int)audioclip]) return;
                if (!_bs2.IsStop) _bs2.IsStop = true;

                _bs1.bgmSource.clip = _arrAudioClip[(int)audioclip];
                _bs1.IsStop = false;

                if (_bs1.bgmSource.isPlaying == false)
                {
                    _bs1.bgmSource.Play();
                    _bs1.bgmSource.loop = true;
                }
            }
            else if (_bs2.IsStop)
            {
                if (_bs1.bgmSource.clip == _arrAudioClip[(int)audioclip]) return;
                if (!_bs1.IsStop) _bs1.IsStop = true;

                _bs2.bgmSource.clip = _arrAudioClip[(int)audioclip];
                _bs2.IsStop = false;

                if (_bs2.bgmSource.isPlaying == false)
                {
                    _bs2.bgmSource.Play();
                    _bs2.bgmSource.loop = true;
                }
            }
        }
    }

    public void PlayBGM(AudioClip audioclip)
    {
        if (LocalDatabase.instance._IsOnBGM == 1)
        {
            if (_bs1.IsStop)
            {
                if (_bs2.bgmSource.clip == audioclip) return;
                if (!_bs2.IsStop) _bs2.IsStop = true;

                _bs1.bgmSource.clip = audioclip;
                _bs1.IsStop = false;

                if (_bs1.bgmSource.isPlaying == false)
                {
                    _bs1.bgmSource.Play();
                    _bs1.bgmSource.loop = true;
                }
            }
            else if (_bs2.IsStop)
            {
                if (_bs1.bgmSource.clip == audioclip) return;
                if (!_bs1.IsStop) _bs1.IsStop = true;

                _bs2.bgmSource.clip = audioclip;
                _bs2.IsStop = false;

                if (_bs2.bgmSource.isPlaying == false)
                {
                    _bs2.bgmSource.Play();
                    _bs2.bgmSource.loop = true;
                }
            }
        }
    }

    //public void OnBGMSound()
    //{
    //    if (IsBGMSound) IsBGMSound = false;
    //    else IsBGMSound = true;
    //}

    public void playSound(SoundManager.SOUNDTYPE type)
    {
        string soundPath = "";
        switch (type)
        {
            case SOUNDTYPE.CLICK: soundPath = "Sound/u_click_b_ver2"; break;
            case SOUNDTYPE.MISSIONFAIL: soundPath = "Sound/Missionfinish"; break;
            case SOUNDTYPE.MISSIONSUCCESS: soundPath = "Sound/u_mission_success"; break;
            case SOUNDTYPE.RESULT: soundPath = "Sound/Result"; break;
        }

        if (soundPath.Length == 0)
            return;

        //if (GameOption.instance.bEffectSound)
            PlayEFM(soundPath, Vector3.zero, 1.0f);
    }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    //  Android Sound Player

    //EFF_BUTTON;
    //EFF_BOMB;
    //EFF_GETOIL;
    //EFF_GETITEM;
    //EFF_SLIDE_LONG;
    //EFF_SLIDE_SHORT;
    //EFF_STARTCAR;
    //EFF_CLEAR_FIRWORK;
    //EFF_OBS_BARI;
    //EFF_ENEMY_EXPLO;
    //EFF_OIL_LEAK;
    //EFF_GETKEY;
    //EFF_MULTIFINDDONE;
    //EFF_HEY;  
    //EFF_OBS_ECT;   
    //EFF_WARNNING_TIME;

    //int AndIndex_EFF_BOMB;
    //int AndIndex_EFF_GETOIL;
    //int AndIndex_GETITEM;
    //int AndIndex_SLIDE_LONG;
    //int AndIndex_SLIDE_SHORT;
    //int AndIndex_BUTTON;
    //int AndIndex_EFF_STARTCAR;
    //int AndIndex_EFF_HEY;
    //int AndIndex_EFF_CLEAR_FIRWORK;
    //int AndIndex_EFF_OBS_BARI;
    //int AndIndex_EFF_OBS_ECT;
    //int AndIndex_EFF_ENEMY_EXPLO;

    int AndIndex_EFF_BUTTON;
    int AndIndex_EFF_BOMB;
    int AndIndex_EFF_GETOIL;
    int AndIndex_EFF_GETITEM;
    int AndIndex_EFF_SLIDE_LONG;
    int AndIndex_EFF_SLIDE_SHORT;
    int AndIndex_EFF_STARTCAR;
    int AndIndex_EFF_CLEAR_FIRWORK;
    int AndIndex_EFF_OBS_BARI;
    int AndIndex_EFF_ENEMY_EXPLO;
    int AndIndex_EFF_OIL_LEAK;
    int AndIndex_EFF_GETKEY;
    int AndIndex_EFF_MULTIFINDDONE;
    int AndIndex_EFF_HEY;
    int AndIndex_EFF_OBS_ECT;
    int AndIndex_EFF_WARNNING_TIME;

    public void AndroidSoundInit()
    {
        //AndIndex_EFF_BOMB = AudioCenter.loadSound("bomb");
        //AndIndex_EFF_GETOIL = AudioCenter.loadSound("get_item_1");
        //AndIndex_GETITEM = AudioCenter.loadSound("get_item_2");
        //AndIndex_BUTTON = AudioCenter.loadSound("button1");
        //AndIndex_SLIDE_LONG = AudioCenter.loadSound("slide");
        //AndIndex_SLIDE_SHORT = AudioCenter.loadSound("slide_short");
        //AndIndex_EFF_STARTCAR = AudioCenter.loadSound("scar_start");
        //AndIndex_EFF_HEY = AudioCenter.loadSound("p_hey");
        //AndIndex_EFF_CLEAR_FIRWORK = AudioCenter.loadSound("ClearFirework");
        //AndIndex_EFF_OBS_BARI = AudioCenter.loadSound("bari");
        //AndIndex_EFF_OBS_ECT = AudioCenter.loadSound("oops3");
        //AndIndex_EFF_ENEMY_EXPLO = AudioCenter.loadSound("bomb2");

        AndIndex_EFF_BUTTON = AudioCenter.loadSound("button1");
        AndIndex_EFF_BOMB = AudioCenter.loadSound("in_car_bomb2");
        AndIndex_EFF_GETOIL = AudioCenter.loadSound("in_get_oil");
        AndIndex_EFF_GETITEM = AudioCenter.loadSound("in_get_item");
        AndIndex_EFF_SLIDE_LONG = AudioCenter.loadSound("in_car_slide_2");
        AndIndex_EFF_SLIDE_SHORT = AudioCenter.loadSound("in_car_slide_1");
        AndIndex_EFF_STARTCAR = AudioCenter.loadSound("in_car_start");
        AndIndex_EFF_CLEAR_FIRWORK = AudioCenter.loadSound("in_clear_fire");
        AndIndex_EFF_OBS_BARI = AudioCenter.loadSound("in_bari");
        AndIndex_EFF_ENEMY_EXPLO = AudioCenter.loadSound("in_ecar_bomb");
        AndIndex_EFF_OIL_LEAK = AudioCenter.loadSound("in_low_oil");
        AndIndex_EFF_GETKEY = AudioCenter.loadSound("in_get_key");
        AndIndex_EFF_MULTIFINDDONE = AudioCenter.loadSound("in_search_done");
        AndIndex_EFF_HEY = AudioCenter.loadSound("hey_09");
        AndIndex_EFF_OBS_ECT = AudioCenter.loadSound("oops_05");
        AndIndex_EFF_WARNNING_TIME = AudioCenter.loadSound("in_no_time");
    }

    int GetFindAndroidSoundIndex(COMMONEFFCLIP clip)
    {
        int temp_index = -1;

        switch (clip)
        {
            case COMMONEFFCLIP.EFF_BUTTON: { temp_index = AndIndex_EFF_BUTTON; } break;
            case COMMONEFFCLIP.EFF_BOMB: { temp_index = AndIndex_EFF_BOMB; } break;
            case COMMONEFFCLIP.EFF_GETOIL: { temp_index = AndIndex_EFF_GETOIL; } break;
            case COMMONEFFCLIP.EFF_GETITEM: { temp_index = AndIndex_EFF_GETITEM; } break;
            case COMMONEFFCLIP.EFF_SLIDE_LONG: { temp_index = AndIndex_EFF_SLIDE_LONG; } break;
            case COMMONEFFCLIP.EFF_SLIDE_SHORT: { temp_index = AndIndex_EFF_SLIDE_SHORT; } break;
            case COMMONEFFCLIP.EFF_STARTCAR: { temp_index = AndIndex_EFF_STARTCAR; } break;
            case COMMONEFFCLIP.EFF_CLEAR_FIRWORK: { temp_index = AndIndex_EFF_CLEAR_FIRWORK; } break;
            case COMMONEFFCLIP.EFF_OBS_BARI: { temp_index = AndIndex_EFF_OBS_BARI; } break;
            case COMMONEFFCLIP.EFF_ENEMY_EXPLO: { temp_index = AndIndex_EFF_ENEMY_EXPLO; } break;
            case COMMONEFFCLIP.EFF_OIL_LEAK: { temp_index = AndIndex_EFF_OIL_LEAK; } break;
            case COMMONEFFCLIP.EFF_GETKEY: { temp_index = AndIndex_EFF_GETKEY; } break;
            case COMMONEFFCLIP.EFF_MULTIFINDDONE: { temp_index = AndIndex_EFF_MULTIFINDDONE; } break;
            case COMMONEFFCLIP.EFF_HEY: { temp_index = AndIndex_EFF_HEY; } break;
            case COMMONEFFCLIP.EFF_OBS_ECT: { temp_index = AndIndex_EFF_OBS_ECT; } break;
            case COMMONEFFCLIP.EFF_WARNNING_TIME: { temp_index = AndIndex_EFF_WARNNING_TIME; } break;
        }

        return temp_index;
    }

    public void PlayEFMForAndroid(COMMONEFFCLIP clip) { if (LocalDatabase.instance._IsOnEFM != 1) return; AudioCenter.playSound(GetFindAndroidSoundIndex(clip)); }
    public void StopEFMForAndroid(COMMONEFFCLIP clip) { if (LocalDatabase.instance._IsOnEFM != 1) return; AudioCenter.stopSound(GetFindAndroidSoundIndex(clip)); }

    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
}
