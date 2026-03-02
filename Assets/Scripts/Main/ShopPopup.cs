using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class ShopPopup : MonoSingleton<ShopPopup>
{
    //public CUIListView _ProductlistView;
    public List<ProductItem> _ProductItems;
    private List<PRODUCT_INFO> _productInfo = new List<PRODUCT_INFO>();

    //public GameObject _Camera;

    public bool _IsActiveShop = false;

    public UILabel _WelcomeShopTxt;
    public UILabel _Keyval;

    public GameObject _NoADsBtn;
    public GameObject _NoADsBtnCover;
    public UILabel _NoADsBtnCoverLabel;

    protected override void Awake()
    {
        //_ProductlistView.OnGetItemCount = OnGetActiveItemCount;
        //_ProductlistView.OnUpdateItem = OnUpdateActiveItem;
        //_ProductlistView.Init();

        Init();
    }

    public int OnGetActiveItemCount()
    {
        return _productInfo.Count;
    }

    public void OnUpdateActiveItem(int index, GameObject item)
    {
        item.GetComponent<ProductItem>().Init(_productInfo[index]);
    }

    void OnEnable()
    {
        AndroidEscape.instance.CState = CurrentState.STORE;
        GameInfoManager.instance._IsActive = true;
        //Init();
        //_Camera.SetActive(true);
        _IsActiveShop = true;
    }

    void ResetUserkeyInfo()
    {
        //  상품을 구매하고 저장을 해야 함
#if !UNITY_EDITOR && UNITY_ANDROID
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 7      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
        StartCoroutine(SaveGooglePlayGame());
#elif !UNITY_EDITOR && UNITY_IOS
        StartCoroutine(SaveAppleGameCenter());
#elif UNITY_EDITOR
        MainMenu.instance._LoadingObj.SetActive(false);
        _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
#endif
        Debug.Log("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ 3 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    }

    public override void Init()
    {
        _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString();

        //SetInfo();
        GameDataManager.instance.SetTextLanguage(_WelcomeShopTxt, 500);

        //_ProductlistView.Refresh();
        for (int i = 0; i < _ProductItems.Count; i++)
        {
            switch (_ProductItems[i]._ShopProduct)
            {
                case SHOP_PRODUCT.NONE: break;
                case SHOP_PRODUCT.PRODUCT_1:
                    {
                        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 2      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%        " + UserDataManager.instance._UserInfo._IsNoADs.ToString());

                        if (UserDataManager.instance._UserInfo._IsNoADs)
                        {
                            _NoADsBtn.GetComponent<BoxCollider>().enabled = false;
                            _NoADsBtnCover.SetActive(true);
                            GameDataManager.instance.SetTextLanguage(_NoADsBtnCoverLabel, 727);
                        }

                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, 505);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("no_ads");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("no_ads");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$2.19";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_2:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 200", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("2120key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("200key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$1.09";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_3:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 1,050", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("8720key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("1050key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$5.49";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_4:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 2,120", temp_txt);

                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);
                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("200key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("2120key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$10.99";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_5:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 4,280", temp_txt);

                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);
                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("4280key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("4280key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$21.99";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_6:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 6,480", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("11000key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("6480key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$32.99";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_7:
                    {
                        
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 8,720", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //UnityEngine.Purchasing.Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("1050key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("8720key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$43.99";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_8:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 11,000", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("6480key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("11000key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$54.99";
                    }
                    break;

                case SHOP_PRODUCT.PRODUCT_9:
                    {
                        string temp_txt = GameDataManager.instance.GetTextLanguage(504);
                        temp_txt = string.Format("{0} 23,000", temp_txt);
                        GameDataManager.instance.SetTextLanguage(_ProductItems[i]._ProductTitle, temp_txt);

                        if (NetworkManager.instance.CheckNetwork())
                        {
                            //Product temp_product1 = InAppPurchaser.instance.storeController.products.WithID("23000key");
                            Product temp_product1 = InAppPurchaser.instance.GetProduct("23000key");
                            //GameDataManager.instance.SetTextLanguage(_ProductItems[i]._Price, temp_product1.metadata.localizedPriceString);
                            _ProductItems[i]._Price.text = temp_product1.metadata.localizedPriceString.ToString();
                        }
                        else
                            _ProductItems[i]._Price.text = "$109.99";
                    }
                    break;
            }
        }
        
    }

    public override void OnDisable()
    {
        _IsActiveShop = false;
        GameInfoManager.instance._IsActive = false;

        switch (MainMenu.instance._curPage)
        {
            case PAGE.P_LOBBY: { AndroidEscape.instance.CState = CurrentState.STAGE_PAGE; } break;
            case PAGE.P_INFINITE: { AndroidEscape.instance.CState = CurrentState.INFINITY_PAGE; } break;
            case PAGE.P_VS: { AndroidEscape.instance.CState = CurrentState.MULTI_PAGE; } break;
            case PAGE.P_GARAGE: { AndroidEscape.instance.CState = CurrentState.GARAGE; } break;
        }
    }

    public void ClosePopup()
    {
        GameInfoManager.instance._IsActive = false;
        Destroy(gameObject);
        //gameObject.SetActive(false);
        //_Camera.SetActive(false);
        //_IsActiveShop = false;
    }

    //IEnumerator Purchasing()
    //{
    //    float temp_time = 0;
    //    while (true)
    //    {
    //        temp_time += Time.deltaTime;

    //        if(temp_time >= )

    //        yield return null;
    //    }
    //}

    public void OnPurchase(GameObject obj)
    {
        if (!NetworkManager.instance.CheckNetwork())
        {
            ShowToastPopup();
            return;
        }

        //  누르는 순간 팝업 떠야함
        Debug.Log("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ 1 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");


#if !UNITY_EDITOR && UNITY_ANDROID
                Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@     purchase     @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        SHOP_PRODUCT temp_product = obj.GetComponent<ProductItem>()._ShopProduct;

        switch (obj.GetComponent<ProductItem>()._ShopProduct)
        {
            case SHOP_PRODUCT.NONE:
                break;
            case SHOP_PRODUCT.PRODUCT_1:
                {
                    NoticePopup.instance.InAppPurchase = "Do you really want to buy it?";
                }
                break;
            case SHOP_PRODUCT.PRODUCT_2:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID1);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_3:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID2);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_4:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID3);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_5:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID4);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_6:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID5);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_7:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID6);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_8:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID7);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_9:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID8);
                }
                break;
            default:
                break;
        }
#elif !UNITY_EDITOR && UNITY_IOS
                Debug.Log("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@     purchase     @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        SHOP_PRODUCT temp_product = obj.GetComponent<ProductItem>()._ShopProduct;


        switch (obj.GetComponent<ProductItem>()._ShopProduct)
        {
            case SHOP_PRODUCT.NONE:
                break;
            case SHOP_PRODUCT.PRODUCT_1:
                {
                    NoticePopup.instance.InAppPurchase = "Do you really want to buy it?";
                }
                break;
            case SHOP_PRODUCT.PRODUCT_2:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID1);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_3:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID2);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_4:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID3);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_5:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID4);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_6:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID5);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_7:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID6);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_8:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID7);
                }
                break;
            case SHOP_PRODUCT.PRODUCT_9:
                {
        MainMenu.instance._LoadingObj.SetActive(true);
                    InAppPurchaser.instance.BuyProductID(InAppPurchaser.ConsumProductID8);
                }
                break;
            default:
                break;
        }
#elif UNITY_EDITOR

        bool IsNoADs = false;
        int temp_Key = 0;

        switch (obj.GetComponent<ProductItem>()._ShopProduct)
        {
            case SHOP_PRODUCT.PRODUCT_1:
                {
                    NoticePopup.instance.InAppPurchase = "Do you really want to buy it?";

                    //IsNoADs = true;
                    //Debug.Log("no_ads");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_2:
                {
                    temp_Key = 200;
                    Debug.Log("200key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_3:
                {
                    temp_Key = 1050;
                    Debug.Log("1050key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_4:
                {
                    temp_Key = 2120;
                    Debug.Log("2120key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_5:
                {
                    temp_Key = 4280;
                    Debug.Log("4280key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_6:
                {
                    temp_Key = 6480;
                    Debug.Log("6480key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_7:
                {
                    temp_Key = 8720;
                    Debug.Log("8720key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_8:
                {
                    temp_Key = 11000;
                    Debug.Log("11000key");
                }
                break;

            case SHOP_PRODUCT.PRODUCT_9:
                {
                    temp_Key = 23000;
                    Debug.Log("23000key");
                }
                break;
        }

        //  구입 완료하였다면 키 지급을 하여야 함.
        //  임시 키 정보에 저장을 해서 보내야 함.
        GameInfoManager.instance._TempUserKeyInfo._IsSaved = true;
        GameInfoManager.instance._TempUserKeyInfo._KeyMoney = temp_Key;
        NetworkManager.instance.RenewalUserKeyData(IsNoADs);
#endif
    }

    public void ExitPopup()
    {
        MainMenu.instance._StageLight.SetActive(true);
        MainMenu.instance._InfiLight.SetActive(true);
        MainMenu.instance._VSLight.SetActive(true);
        //GameObject temp_Shop = GameObject.Find("ShopPopup_T(Clone)");
        //MainMenu.instance._ShopPopup.SetActive(false);
        //DestroyImmediate(temp_Shop);

        DestroyImmediate(gameObject);
    }

    //  토스트 팝업

    public GameObject _ToastPopup;
    public UILabel _ToastTxt_1;
    public UILabel _ToastTxt_2;

    public void ShowToastPopup()
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, 723);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, 723);

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

        //  팝업 보여줘야 함
        if (_ToastPopup.activeSelf)
        {
            _ToastPopup.SetActive(false);
            _ToastPopup.SetActive(true);
        }
        else
            _ToastPopup.SetActive(true);
    }

    public void ShowToastPopup(int index)
    {
        GameDataManager.instance.SetTextLanguage(_ToastTxt_1, index);
        GameDataManager.instance.SetTextLanguage(_ToastTxt_2, index);

        _ToastPopup.GetComponent<ToastPopup>()._Delay = 0.85f;

        //  팝업 보여줘야 함
        if (_ToastPopup.activeSelf)
        {
            _ToastPopup.SetActive(false);
            _ToastPopup.SetActive(true);
        }
        else
            _ToastPopup.SetActive(true);
    }


    IEnumerator SaveAppleGameCenter()
    {
        GameInfoManager.instance._IsAppleDataSave = false;
        if (NetworkManager.instance.CheckNetwork())
        {
            AGCManager.instance.GameSaveForIOS();    //  데이터 저장

            while (true)    //  아이 클라우드 데이터 저장 완료
            {
                if (GameInfoManager.instance._IsAppleDataSave)
                {
                    MainMenu.instance._LoadingObj.SetActive(false); //  로딩 없애기
                    _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
                    break;
                }

                yield return null;
            }
        }
        else
        {
            //  오프라인 입니다.
        }

        yield return new WaitForSeconds(2.0f);
    }



    //IEnumerator SaveAppleGameCenter()
    //{
    //    GameInfoManager.instance._IsAppleDataSave = false;
    //    if (NetworkManager.instance.CheckNetwork())
    //    {
    //        if (AGCManager.instance._IsLogin)    //  게임센터에 로그인이 되어있는가
    //        {
    //            AGCManager.instance.GameSaveForIOS();    //  데이터 저장

    //            while (true)    //  아이 클라우드 데이터 저장 완료
    //            {
    //                if (GameInfoManager.instance._IsAppleDataSave)
    //                {
    //                    MainMenu.instance._LoadingObj.SetActive(false); //  로딩 없애기
    //                    _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //        else
    //        {
    //            AGCManager.instance.InitializeAGC();  //  로그인 시도

    //            while (true)    //  로그인이 되면
    //            {
    //                if (AGCManager.instance._IsLogin)
    //                {
    //                    AGCManager.instance.GameSaveForIOS();    //  데이터 저장
    //                    break;
    //                }

    //                yield return null;
    //            }

    //            while (true)    //  아이 클라우드 데이터 저장 완료
    //            {
    //                if (GameInfoManager.instance._IsAppleDataSave)
    //                {
    //                    MainMenu.instance._LoadingObj.SetActive(false); //  로딩 없애기
    //                    _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
    //                    break;
    //                }

    //                yield return null;
    //            }
    //        }
    //    }
    //    else
    //    {
    //        //  오프라인 입니다.
    //    }

    //    yield return new WaitForSeconds(2.0f);
    //}

    IEnumerator SaveGooglePlayGame()
    {
#if !UNITY_EDITOR && UNITY_ANDROID
        GameInfoManager.instance._IsGoogleDataSave = false;
        if (NetworkManager.instance.CheckNetwork())
        {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 7      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
            if (Social.localUser.authenticated) //  구글에 로그인이 되어있는가
            {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 8      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                GameInfoManager.instance.SaveGame();    //  데이터 저장

                //  구글 클라우드 데이터 로드 완료
                while (true)
                {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 9      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                    if (GameInfoManager.instance._IsGoogleDataSave)
                    {

        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 10      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                        Init();
                        MainMenu.instance._LoadingObj.SetActive(false); //  로딩 없애기
                        _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
                        break;
                    }

                    yield return null;
                }
            }
            else
            {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 11      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                GPGSManager.instance.InitializeGPGS();  //  로그인 시도
                //  로그인이 되면
                while (true)
                {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 12      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                    if (Social.localUser.authenticated)
                    {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 13      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                        GameInfoManager.instance.SaveGame();    //  데이터 저장
                        break;
                    }

                    yield return null;
                }

                //  구글 클라우드 데이터 로드 완료
                while (true)
                {
                    if (GameInfoManager.instance._IsGoogleDataSave)
                    {
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 14      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  ");
                        Init();
                        MainMenu.instance._LoadingObj.SetActive(false); //  로딩 없애기
                        _Keyval.text = UserDataManager.instance._UserInfo._KeyMoney.ToString(); //  키 갯수 갱신
                        break;
                    }

                    yield return null;
                }
            }
        }

#endif
        yield return null;
    }
}

