public enum ObectType
{
    NONE = 0,
    ENEMYCAR_,
    MAP_,
}

public enum EnemyStateType
{
    NONE,
    EMERGENCY_AVOID,
    EMERGENCY_RETURN,
    ITEM,
    OBSTACLE,
    PASSIVE,
}

public enum BumpType
{
    NONE,
    ACTIVE,
    DESTROY,
    PASS,
}

public enum OilType
{
    NONE,
    ACTIVE,
    PASS,
}

public enum BarrierType
{
    NONE,
    ACTIVE,
    PASS,
}

public enum ItemType
{
    NONE = 0,
    OIL,
    COMPONENT,
}

public enum ButtonType
{
    NONE = 0,
    PAUSE_STAGE,
    PAUSE_RESUME,
    PAUSE_REPLAY,
    CLEAR_STAGE,
    CLEAR_RANK,
    CLEAR_NEXT,
    FAIL_STAGE,
    FAIL_RANK,
    FAIL_REPLAY,
    FAIL_CONTINUE,
    MAINTITLE_START,
    MENUOPTION_BACK,
    MENUOPTION_EFFECT,
    MENUOPTION_BGM,
    MENUOPTION_RANK,
    MENUOPTION_FACEBOOKPAGE,
    MENUOPTION_INAPP,
    LOBBY_BACK,
    LOBBY_OPTION,
    MENUOPTION_TUTORIAL,
    MENUOPTION_BEESIDE,
    MENUOPTION_ACHIVE,
    CREDIT_BACK,
    MISSION_START,
    INFINITE_BACK,
    MAINTITLE_OPTION,
    ANYPAGE_GARAGE,
    GARAGE_BACK,
    KEYSTORE,
    MAINTITLE_INFINITY,
    MAINTITLE_MULTIPLAY,
    INFINITE_START,
    KEYSTORE_EXIT,
    MAINTITLE_HOWTO,
    VS_SEARCH,
    VS_Back,
    VS_START,
    VS_PAUSEEXIT,
    INFINITE_MENU,
    INFINITE_RANK,
    INFINITE_REPLAY,
    VS_RANK,
}

public enum PopupBtn
{
    STAGE = 1,
    RANK,
    NEXT,
    REPLAY,
    RESUME,
    CONTINUE,
    START,
}

public enum IngamePopupType
{
    NONE = 0,
    PAUSE,
    CLEAR,
    FAIL,
}

public enum PAGE
{
    P_NONE,
    P_LOBBY,
    P_OPTION,
    P_MAINTITLE,
    P_CREDIT,
    P_INFINITE,
    P_GARAGE,
    P_VS,
};

public enum MapType
{
    NONE = 0,
    GENERAL,
    BLANK,
}

public enum GeneralObj
{
    NONE = 0,
    ITEM,
    CAR,
}

public enum CarType
{
    NONE = 0,
    SLOW,
    SLIP,
    DESTROY,
    ADS,
}

public enum ComponentType
{ 
    NONE = 0,
    NUT,
}

public enum Item
{ 
    NONE = 0,
    BOLT,
    MUFFLER,
    NUT,
    OILCAN,
    PIPIE,
    WHEEL,
}

public enum ObstacleType
{
    NONE = -1,
    SPEEDBUMP = 0,
    OIL = 1,
    OBSTACLE = 2,
    NOOBS = 3,
}

public enum StageType
{
    NONE = 0,
    S_ = 1,
    S_T = 2,
    S_O = 3,
    S_O_T = 4,
}

public enum UserInfoType
{ 
    NONE = 0,
    STAGE,
    SCORE,
    DESTORY,
    GET_ITEMCOUNT,
    GET_OILITEMCOUNT,
    CONSUME_OILCOUNT,
    COMBOCOUNT,
    MAXCOMBOCOUNT,
    PLAYTIME,
    FEVERCOUNT,
    CRASHCOUNT,
    ISTIME,
    ISOIL,
    ISDESTROY,
    ISCLEAR,
}

public enum GoogleNetworkState
{ 
    NONE = 0,
    SAVE_ERROR_NOFILE,
    SAVE_ERROR_SAVEFAIL,
    SAVE_SUCCESS,
    LOAD_ERROR_NOFILE,
    LOAD_ERROR_LOADFAIL,
    LOAD_SUCCESS,
    DELETE_DATA_ERROR,
    DELETE_DATA_SUCCESS,
    LOAD_INITSUCCESS,
}

public enum GameMode
{
    NONE = 0,
    STAGE,
    INFINITY,
    MULTIPLAY,
}

public enum SKILLTYPE
{ 
    NONE = 0,
    BOOSTER,
    SLOW,
    TIME,
    BUMPER,
    LUCKY,
    MAGNET,
    BOOSTER_SLOW,
}

public enum MULTIOBJECTTYPE
{ 
    NONE = 10,

    SLOW_NONE,
    SLOW_AVOIDER,
    SLOW_STALKER,
    SLIP_NONE,
    SLIP_AVOIDER,
    SLIP_STALKER,
    DESTROY_NONE,
    DESTROY_AVOIDER,
    DESTROY_STALKER,
}

public enum LANGUAGE
{
    DEFULT = 0,
    KOR,    //  한국어
    ENG, //  영어
    CHI, //  중국어 번체
    ZHO, //  중국어 간체
    ITA, //  이탈리아어
    SPA, //  스페인어
    POR, //  포르투갈어
    RUS, //  러시아어
    IND, //  인도네시아어
    JPN, //  일본어
    FRM, //  프랑스어
    GMH, //  독일어
}

public enum SHOP_PRODUCT
{
    NONE = 0,
    PRODUCT_1,
    PRODUCT_2,
    PRODUCT_3,
    PRODUCT_4,
    PRODUCT_5,
    PRODUCT_6,
    PRODUCT_7,
    PRODUCT_8,
    PRODUCT_9,
}

public enum TIMELECKSOUND
{
    NONE = 0,
    FAST_SND,
    SLOW_SND,
}

public enum SAVE_RESULT
{
    NONE = 0,
    STAGE_WIN,
    STAGE_LOSE,
    MULTI_WIN,
    MULTI_LOSE,
    INFINITY_WIN,
}

public enum ACHIEVEMENT
{
    NONE = 0,
    //  이제 게임을 시작하지
    START_GAME,
    //  운전의 달인
    DRIVER_MASTER_1,
    DRIVER_MASTER_2,
    DRIVER_MASTER_3,
    DRIVER_MASTER_4,
    DRIVER_MASTER_5,
    //  오래된 친구
    OLD_FRIEND_1,
    OLD_FRIEND_2,
    OLD_FRIEND_3,
    OLD_FRIEND_4,
    OLD_FRIEND_5,
    //  많을 수록 좋잖아?!
    THE_MORE_1,
    THE_MORE_2,
    THE_MORE_3,
    THE_MORE_4,
    THE_MORE_5,
    THE_MORE_6,
    //  뛰어난 추격자
    OUTSTANDING_CHASER_1,
    OUTSTANDING_CHASER_2,
    OUTSTANDING_CHASER_3,
    OUTSTANDING_CHASER_4,
    OUTSTANDING_CHASER_5,
    //  달려 달려
    RUNRUN_1,
    RUNRUN_2,
    RUNRUN_3,
    RUNRUN_4,
    RUNRUN_5,
    //  콤보 마스터
    COMBO_MASTER_1,
    COMBO_MASTER_2,
    COMBO_MASTER_3,
    COMBO_MASTER_4,
    COMBO_MASTER_5,
    //  부품수집가
    COLLECTOR_1,
    COLLECTOR_2,
    COLLECTOR_3,
    COLLECTOR_4,
    COLLECTOR_5,
    COLLECTOR_6,
    //  조심해
    BECAREFUL_1,
    BECAREFUL_2,
    BECAREFUL_3,
    BECAREFUL_4,
    BECAREFUL_5,
    BECAREFUL_6,
    //  끈기 있는 도전자
    CHALLENGER_1,
    CHALLENGER_2,
    CHALLENGER_3,
    CHALLENGER_4,
    CHALLENGER_5,
    //  반가운 손님
    NICE_GUEST,
    //  승자의 여유
    MARGIN_1,
    MARGIN_2,
    MARGIN_3,
    MARGIN_4,
    MARGIN_5,
    //  무한 질주
    GALLOP_1,
    GALLOP_2,
    GALLOP_3,
    GALLOP_4,
    GALLOP_5,
}
