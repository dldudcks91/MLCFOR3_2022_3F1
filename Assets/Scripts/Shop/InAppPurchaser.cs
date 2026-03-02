using System;
using UnityEngine;
using UnityEngine.Purchasing;
using System.Collections.Generic;
using System.Collections;

public class InAppPurchaser : MonoSingleton<InAppPurchaser>, IStoreListener
{
    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

    //public int f;

    #region 상품ID
    // 상품ID는 구글 개발자 콘솔에 등록한 상품ID와 동일하게 해주세요.
    public const string ConsumProductID1 = "200key";
    public const string ConsumProductID2 = "1050key";
    public const string ConsumProductID3 = "2120key";
    public const string ConsumProductID4 = "4280key";
    public const string ConsumProductID5 = "6480key";
    public const string ConsumProductID6 = "8720key";
    public const string ConsumProductID7 = "11000key";
    public const string ConsumProductID8 = "23000key";

    public const string NonConsumProductID1 = "no_ads";

    //  식별자 코드
    public const string kProductNameConsumable1 = "consum_200key";
    public const string kProductNameConsumable2 = "consum_1050key";
    public const string kProductNameConsumable3 = "consum_2120key";
    public const string kProductNameConsumable4 = "consum_4280key";
    public const string kProductNameConsumable5 = "consum_6480key";
    public const string kProductNameConsumable6 = "consum_8720key";
    public const string kProductNameConsumable7 = "consum_11000key";
    public const string kProductNameConsumable8 = "consum_23000key";

    public const string kProductNameNonConsumable1 = "nonconsum_no_ads";

    bool _existRestoreContent = false;
    bool _isRestore = false;

    public GameObject _OptionPopup;
    protected override void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    #endregion

    void Start()
    {
        // If we haven't set up the Unity Purchasing reference
        if (m_StoreController == null)
        {
            // Begin to configure our connection to Purchasing
            InitializePurchasing();
        }
    }

    public void OnInit()
    {
        // If we haven't set up the Unity Purchasing reference
        if (m_StoreController == null)
        {
            // Begin to configure our connection to Purchasing
            InitializePurchasing();
        }
    }

    private bool IsInitialized()
    {
        // Only say we are initialized if both the Purchasing references are set.
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    public void InitializePurchasing()
    {
        // If we have already connected to Purchasing ...
        if (IsInitialized())
            return;

        // Create a builder, first passing in a suite of Unity provided stores.
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(NonConsumProductID1, ProductType.NonConsumable, new IDs { { NonConsumProductID1, AppleAppStore.Name }, { NonConsumProductID1, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID1, ProductType.Consumable, new IDs { { ConsumProductID1, AppleAppStore.Name }, { ConsumProductID1, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID2, ProductType.Consumable, new IDs { { ConsumProductID2, AppleAppStore.Name }, { ConsumProductID2, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID3, ProductType.Consumable, new IDs { { ConsumProductID3, AppleAppStore.Name }, { ConsumProductID3, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID4, ProductType.Consumable, new IDs { { ConsumProductID4, AppleAppStore.Name }, { ConsumProductID4, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID5, ProductType.Consumable, new IDs { { ConsumProductID5, AppleAppStore.Name }, { ConsumProductID5, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID6, ProductType.Consumable, new IDs { { ConsumProductID6, AppleAppStore.Name }, { ConsumProductID6, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID7, ProductType.Consumable, new IDs { { ConsumProductID7, AppleAppStore.Name }, { ConsumProductID7, GooglePlay.Name }, });
        builder.AddProduct(ConsumProductID8, ProductType.Consumable, new IDs { { ConsumProductID8, AppleAppStore.Name }, { ConsumProductID8, GooglePlay.Name }, });

        UnityPurchasing.Initialize(this, builder);
    }

    //public Dictionary<string, Product> temp_Products = new Dictionary<string, Product>();
    public List<Product> temp_Products = new List<Product>();



    public Product GetProduct(string id)
    {
        return m_StoreController.products.WithID(id);
    }

    public void BuyProductID(string productId)
    {
        try
        {
            if (IsInitialized())
            {
                Product p = m_StoreController.products.WithID(productId);

                if (p != null && p.availableToPurchase)
                {
                    Debug.Log(string.Format("Purchasing product asychronously: '{0}'", p.definition.id));
                    m_StoreController.InitiatePurchase(p);
                }
                else
                {
                    Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                }
            }
            else
            {
                Debug.Log("BuyProductID FAIL. Not initialized.");
            }
        }
        catch (Exception e)
        {
            Debug.Log("BuyProductID: FAIL. Exception during purchase. " + e);
        }
    }

    //public void RestorePurchase()
    //{
    //    if (!IsInitialized())
    //    {
    //        Debug.Log("RestorePurchases FAIL. Not initialized.");
    //        return;
    //    }

    //    if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
    //    {
    //        Debug.Log("RestorePurchases started ...");

    //        var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();

    //        apple.RestoreTransactions
    //            (
    //                (result) => { Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore."); }
    //            );
    //    }
    //    else
    //    {
    //        Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
    //    }
    //}

    public void RestorePurchase()
    {
        // If Purchasing has not yet been set up ...
        if (!IsInitialized())
        {
            // ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
#if !IS_RELEASE
            Debug.Log("RestorePurchases FAIL. Not initialized.");
#endif
            return;
        }

        // If we are running on an Apple device ... 
        if (Application.platform == RuntimePlatform.IPhonePlayer ||
            Application.platform == RuntimePlatform.OSXPlayer)
        {
            // ... begin restoring purchases
#if !IS_RELEASE
            Debug.Log("RestorePurchases started ...");
#endif
            _isRestore = true;

            // Fetch the Apple store-specific subsystem.
            var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
            // Begin the asynchronous process of restoring purchases. Expect a confirmation response in the Action<bool> below, and ProcessPurchase if there are previously purchased products to restore.
            apple.RestoreTransactions((result) =>
            {
                // The first phase of restoration. If no more responses are received on ProcessPurchase then no purchases are available to be restored.
#if !IS_RELEASE
                Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
#endif
                _isRestore = false;

                if (!_existRestoreContent)      //  구매 복원할 항목이 없습니다.
                    _OptionPopup.GetComponent<ShopPopup>().ShowToastPopup(730);
            });
        }
        // Otherwise ...
        else
        {
            // We are not running on an Apple device. No work is necessary to restore purchases.
#if !IS_RELEASE
            Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
#endif
        }
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // Purchasing has succeeded initializing. Collect our Purchasing references.
        Debug.Log("OnInitialized: PASS");

        // Overall Purchasing system, configured with products for this application.
        m_StoreController = controller;
        // Store specific subsystem, for accessing device-specific store features.
        m_StoreExtensionProvider = extensions;
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error + " message:" + message);
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        bool IsNoADs = false;
        int temp_Key = 0;

        switch (args.purchasedProduct.definition.id)
        {
            case NonConsumProductID1:
                {
                    if (_isRestore)
                        _existRestoreContent = true;

                    Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 4      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%");

                    IsNoADs = true;
                    Debug.Log("no_ads");
                }
                break;

            case ConsumProductID1:
                {
                    temp_Key = 200;
                    Debug.Log("200key");
                }
                break;

            case ConsumProductID2:
                {
                    temp_Key = 1050;
                    Debug.Log("1050key");
                }
                break;

            case ConsumProductID3:
                {
                    temp_Key = 2120;
                    Debug.Log("2120key");
                }
                break;

            case ConsumProductID4:
                {
                    temp_Key = 4280;
                    Debug.Log("4280key");
                }
                break;

            case ConsumProductID5:
                {
                    temp_Key = 6480;
                    Debug.Log("6480key");
                }
                break;

            case ConsumProductID6:
                {
                    temp_Key = 8720;
                    Debug.Log("8720key");
                }
                break;

            case ConsumProductID7:
                {
                    temp_Key = 11000;
                    Debug.Log("11000key");
                }
                break;

            case ConsumProductID8:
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

        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%     ADs 3      %%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%  "  + IsNoADs.ToString());

        NetworkManager.instance.RenewalUserKeyData(IsNoADs);

        return PurchaseProcessingResult.Complete;
    }

    //public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    //{
    //    // A consumable product has been purchased by this user.
    //    if (String.Equals(args.purchasedProduct.definition.id, kProductIDConsumable, StringComparison.Ordinal))
    //    {
    //        Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
    //        // The consumable item has been successfully purchased, add 100 coins to the player's in-game score.
    //        ScoreManager.score += 100;
    //    }
    //    // Or ... a non-consumable product has been purchased by this user.
    //    else if (String.Equals(args.purchasedProduct.definition.id, kProductIDNonConsumable, StringComparison.Ordinal))
    //    {
    //        Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
    //        // TODO: The non-consumable item has been successfully purchased, grant this item to the player.
    //    }
    //    // Or ... a subscription product has been purchased by this user.
    //    else if (String.Equals(args.purchasedProduct.definition.id, kProductIDSubscription, StringComparison.Ordinal))
    //    {
    //        Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
    //        // TODO: The subscription item has been successfully purchased, grant this to the player.
    //    }
    //    // Or ... an unknown product has been purchased by this user. Fill in additional products here....
    //    else
    //    {
    //        Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
    //    }

    //    // Return a flag indicating whether this product has completely been received, or if the application needs 
    //    // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
    //    // saving purchased products to the cloud, and when that save is delayed. 
    //    return PurchaseProcessingResult.Complete;
    //}

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        //  실패 해도 팝업 꺼야함
        Debug.Log("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ 2 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        MainMenu.instance._LoadingObj.SetActive(false);

        // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
        // this reason with the user to guide their troubleshooting actions.
        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));

        //if (failureReason == PurchaseFailureReason.DuplicateTransaction)
        //{
        //    NetworkManager.instance.RenewalUserKeyData(true);
        //}
    }
}

