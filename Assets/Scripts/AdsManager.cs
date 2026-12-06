using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    private const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    private const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedId = "ca-app-pub-3940256099942544/5224354917";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private float lastInterstitialTime = -180f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            LoadInterstitial();
            LoadRewarded();
        });
    }

    public void ShowMenuBanner()
    {
        if (bannerView != null) { bannerView.Show(); return; }
        bannerView = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        bannerView.LoadAd(new AdRequest());
    }

    public void HideBanner()
    {
        bannerView?.Hide();
    }

    private void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error == null) interstitialAd = ad;
        });
    }

    public void TryShowInterstitialBetweenLevels(Action onClosed)
    {
        bool cooldownPassed = (Time.unscaledTime - lastInterstitialTime) >= 180f;

        if (cooldownPassed && interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                lastInterstitialTime = Time.unscaledTime;
                LoadInterstitial();
                onClosed?.Invoke();
            };
            interstitialAd.Show();
        }
        else
        {
            onClosed?.Invoke();
        }
    }

    private void LoadRewarded()
    {
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error == null) rewardedAd = ad;
        });
    }

    public void ShowRewardedForCoins(Action onRewardGranted)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                if (SaveSystem.Instance != null)
                    SaveSystem.Instance.AddCoins(2);

                onRewardGranted?.Invoke();
            });
            LoadRewarded();
        }
    }
}