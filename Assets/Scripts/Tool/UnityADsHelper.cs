using UnityEngine;
using UnityEngine.Advertisements;

public class UnityADsHelper : MonoSingleton<UnityADsHelper>, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public enum ADsTYPE
    {
        NONE,
        ADSCAR,
        PLAYCNT,
    }

    public ADsTYPE _type = ADsTYPE.NONE;

    public void ShowRewardedAd()
    {
        Advertisement.Load("rewardedVideo", this);
    }

    public void ShowSkipedAd(ADsTYPE type)
    {
        _type = type;
        Advertisement.Load("skipedVideo", this);
    }

    // IUnityAdsLoadListener
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Advertisement.Show(placementId, this);
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.LogError("Failed to load ad for " + placementId + ": " + error + " - " + message);
    }

    // IUnityAdsShowListener
    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        switch (_type)
        {
            case ADsTYPE.ADSCAR:
                {
                    switch (showCompletionState)
                    {
                        case UnityAdsShowCompletionState.COMPLETED:
                            {
                                Debug.Log("The ad was successfully shown.");
                                _type = ADsTYPE.NONE;
                                NoticePopup.instance.ClosePopupToADs();
                            }
                            break;
                        case UnityAdsShowCompletionState.SKIPPED:
                            {
                                Debug.Log("The ad was skipped before reaching the end.");
                                _type = ADsTYPE.NONE;
                                NoticePopup.instance.ClosePopupToADs();
                            }
                            break;
                    }
                }
                break;
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.LogError("The ad failed to be shown: " + error + " - " + message);
    }
}
