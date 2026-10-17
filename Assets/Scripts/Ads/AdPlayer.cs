using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace BlockPuzzle.Ads
{
    public class AdPlayer : MonoBehaviour
    {
        // public test google ad
        private const string RewardedId = "ca-app-pub-3940256099942544/5224354917";

        private RewardedAd _ad;
        private bool _loading;
        private bool _earned;
        private Action _onRewarded;

        public bool IsReady => _ad != null && _ad.CanShowAd();

        private void Start()
        {
            MobileAds.Initialize(status => MobileAdsEventExecutor.ExecuteInUpdate(Load));
        }

        public bool TryShow(Action onRewarded)
        {
            if (!IsReady)
            {
                Load();
                return false;
            }

            _earned = false;
            _onRewarded = onRewarded;
            _ad.Show(reward => MobileAdsEventExecutor.ExecuteInUpdate(() => _earned = true));
            return true;
        }

        private void Load()
        {
            if (_loading) 
                return;

            _loading = true;
            _ad?.Destroy();
            _ad = null;

            RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
                MobileAdsEventExecutor.ExecuteInUpdate(() => OnLoaded(ad, error)));
        }

        private void OnLoaded(RewardedAd ad, LoadAdError error)
        {
            _loading = false;

            if (error != null || ad == null)
            {
                Debug.LogWarning("Rewarded ad failed to load: " + error);
                return;
            }

            _ad = ad;
            _ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(OnAdDone);
            _ad.OnAdFullScreenContentFailed += _ => MobileAdsEventExecutor.ExecuteInUpdate(OnAdDone);
        }

        private void OnAdDone()
        {
            if (_earned)
                _onRewarded?.Invoke();
            _onRewarded = null;
            Load();
        }
    }
}