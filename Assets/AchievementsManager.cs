using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using GooglePlayGames; // Removed - Google Play Games Services disabled
using UnityEngine.SocialPlatforms;

public class AchievementsManager : MonoBehaviour
{
    public static AchievementsManager Instance;

    private XintanaProfile profile;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        profile = Rad_SaveManager.profile;
    }

    public void LoginAndShowAchievements()
    {
        Social.localUser.Authenticate((bool success) =>
        {
            if (success)
            {
                Debug.Log("Login Sucess");
                ShowAchievements();
            }
            else
            {
                Debug.Log("Login failed");
            }
        });
    }

    public void ShowAchievements()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementKillsAchievements()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementGemsComboAchievements(int value)
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementLevelAchievements(int value)
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementScoreAchievements(float value)
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementShareScoreAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementCoinsEarnedAchievements(int value)
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementGemsEarnedAchievements(int value)
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void ReviveAdAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void TokenAdAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void IncrementAdsWatchedAchievements()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void BuyDoubleScoreAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void BuyReviveAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }

    public void BuyAllSwordsAchievement()
    {
        // PlayGamesPlatform removed - Google Play Games Services disabled
    }
}
