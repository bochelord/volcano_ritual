using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{

    [Header("Panels")]
    public GameObject roulettePanel;
    public GameObject noShellsPanel;
    public GameObject freeShellpanel;
    public GameObject blockButtonsPanel;
    public GameObject quitPanel;
    [Header("Main Menu")]
    public Text attackValue;
    public Text highscoreMainMenuText;
    public Text hpText;
    public Text levelText;
    public Text shellsText;
    public Text expText;
    public Text gemsText;
    public Slider expSlider;
    public GameObject[] itemsImages;
    [Header("Xintana Weapons Images")]
    public GameObject redXintana;
    public GameObject greenXintana;
    public GameObject blueXintana;
    public GameObject yellowXintana;
    public GameObject blackXintana;

    private bool _mainMenu = false;

    private ChestRoulette _chestManager;
    private AnalyticsManager _analyticsManager;
    private PlayerManager _playerManager;
    private TutorialManager _tutorialManager;
    private XintanaProfile xintanaProfile;
    void Awake()
    {
        _chestManager = FindObjectOfType<ChestRoulette>();
        _analyticsManager = FindObjectOfType<AnalyticsManager>();
        _playerManager = FindObjectOfType<PlayerManager>();
        _tutorialManager = FindObjectOfType<TutorialManager>();
    }
    void Start()
    {
        xintanaProfile = Rad_SaveManager.profile;
        CheckInventory();
        SetMainMenuStats();
        if (!AudioManager.Instance.musicPlayer.isPlaying || AudioManager.Instance.musicPlayer.clip != AudioManager.Instance.musicMainMenu)
        {
            AudioManager.Instance.PlayMainMenuMusic();
        }

        // Starts Tutorial when first time played
        if (xintanaProfile.firstTimePlayed)
        {
            //Debug.Log("Tutorial Starts in Main menu manager");
            _tutorialManager.StartTutorial();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (_mainMenu)
        {
            gemsText.text = Rad_SaveManager.profile.gems.ToString();
        }
    }

    private void PlayRouletteMusic()
    {
        if (AudioManager.Instance.audioEnabled)
        {
            AudioManager.Instance.musicPlayer.clip = AudioManager.Instance.musicRoulette;
            AudioManager.Instance.musicPlayer.Play();
        }
    }
    public void CheckXintanaWeapon()
    {

        switch (Rad_SaveManager.profile.weaponEquipped)
        {
            case WeaponType.black:
                redXintana.SetActive(false);
                greenXintana.SetActive(false);
                blueXintana.SetActive(false);
                yellowXintana.SetActive(false);
                blackXintana.SetActive(true);
                break;
            case WeaponType.blue:
                redXintana.SetActive(false);
                greenXintana.SetActive(false);
                blueXintana.SetActive(true);
                yellowXintana.SetActive(false);
                blackXintana.SetActive(false);
                break;
            case WeaponType.green:
                redXintana.SetActive(false);
                greenXintana.SetActive(true);
                blueXintana.SetActive(false);
                yellowXintana.SetActive(false);
                blackXintana.SetActive(false);
                break;
            case WeaponType.red:

                redXintana.SetActive(true);
                greenXintana.SetActive(false);
                blueXintana.SetActive(false);
                yellowXintana.SetActive(false);
                blackXintana.SetActive(false);
                break;
            case WeaponType.yellow:
                redXintana.SetActive(false);
                greenXintana.SetActive(false);
                blueXintana.SetActive(false);
                yellowXintana.SetActive(true);
                blackXintana.SetActive(false);
                break;
        }

    }
    public void CheckInventory()
    {
        CheckXintanaWeapon();
        for (int i = 0; i < itemsImages.Length; i++)
        {
            InventorySlot item = itemsImages[i].GetComponent<MainMenuInventory>().item;
            switch (item)
            {
                case InventorySlot.BlackWeapon:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_blacksword") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                case InventorySlot.BlueWeapon:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_bluesword") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                case InventorySlot.DoubleScore:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_x2") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                case InventorySlot.EthernalGrattitude:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_supportdevs") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                case InventorySlot.ExtraLife:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_1up") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                case InventorySlot.GreenWeapon:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_greensword") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
                //case InventorySlot.NoAds:
                //    if (SIS.DBManager.GetPurchase("si_noads") > 0)
                //    {
                //        itemsImages[i].SetActive(true);
                //    }
                //    break;
                case InventorySlot.YellowWeapon:
                    // SIS namespace removed
                    // if (SIS.DBManager.GetPurchase("si_yellowsword") > 0)
                    // {
                    //     itemsImages[i].SetActive(true);
                    // }
                    break;
            }
        }
    }

    public void Button_EquipRedWeapon()
    {
        Rad_SaveManager.profile.weaponEquipped = WeaponType.red;
        CheckXintanaWeapon();
    }
    public void Button_EquipYellowWeapon()
    {
        Rad_SaveManager.profile.weaponEquipped = WeaponType.yellow;
        CheckXintanaWeapon();
    }
    public void Button_EquipGreenWeapon()
    {
        Rad_SaveManager.profile.weaponEquipped = WeaponType.green;
        CheckXintanaWeapon();
    }
    public void Button_EquipBlueWeapon()
    {
        Rad_SaveManager.profile.weaponEquipped = WeaponType.blue;
        CheckXintanaWeapon();
    }
    public void Button_EquipBlackWeapon()
    {
        Rad_SaveManager.profile.weaponEquipped = WeaponType.black;
        CheckXintanaWeapon();
    }

    public void Button_ShowRoulettePanel()
    {

        if (Rad_SaveManager.profile.shells > 0)
        {
            _chestManager.StartRoulettePanel();
        }
        else
        {
            // Ads removed - show no shells panel
            ShowNoShellsCoroutine(1.5f);
        }

    }
    public void Button_ShowFreeShellAd()
    {
        // Ads removed - this button should be disabled or removed
    }


    public void Show_QuitPanel()
    {
        quitPanel.SetActive(true);
        quitPanel.transform.DOMoveY(0f, 0.4f).SetEase(Ease.OutBack);
    }

    public void Button_Quit()
    {
        Application.Quit();
    }

    public void Button_CancelQuit()
    {
        quitPanel.transform.DOMoveY(100f, 0.4f).SetEase(Ease.OutBack).OnComplete(() => { quitPanel.SetActive(false); });


    }

    public void Button_Shop()
    {
        if (_chestManager.state == RouletteState.READY)
        {
            //SceneManager.LoadScene("XintanaLegendsGo_Shop");
            AsyncLoadLevel.LoadScene("XintanaLegendsGo_Shop");
        }
    }
    public void Button_Play()
    {
        //SceneManager.LoadScene("LoadingScreen");
        AsyncLoadLevel.LoadScene("combinationDisplay_safe_portrait");
    }

    public void Button_Settings()
    {
        //SceneManager.LoadScene("SettingsScreen");
        AsyncLoadLevel.LoadScene("SettingsScreen");
    }

    public void Button_Bestiary()
    {
        //SceneManager.LoadScene("XintanaLegendsGo_Pokedex");
        AsyncLoadLevel.LoadScene("XintanaLegendsGo_Pokedex");
    }


    public void ShowFreeShellPanel()
    {
        blockButtonsPanel.SetActive(true);
        freeShellpanel.transform.DOLocalMoveY(0f, 1f).SetEase(Ease.OutBack);
    }
    public void HideFreeShellPanel()
    {
        blockButtonsPanel.SetActive(false);
        freeShellpanel.transform.DOLocalMoveY(1000f, 1f).SetEase(Ease.OutBack);
    }

    public void HideRoulette()
    {
        _chestManager.rouletteOn = false;
        _chestManager.StopDoublePriceCoroutine();
        AudioManager.Instance.PlayMainMenuMusic();
        roulettePanel.transform.DOLocalMoveX(-840f, 0.75f).SetEase(Ease.OutBack);
        _chestManager.rouletteTitle.transform.DOLocalMoveX(3000f, 0.75f).SetEase(Ease.OutBack);
        _chestManager.chest1.transform.DOLocalMoveX(2100f, 0.75f).SetEase(Ease.OutBack);
        _chestManager.chest2.transform.DOLocalMoveX(-2110f, 0.75f).SetEase(Ease.OutBack);
        _chestManager.chest3.transform.DOLocalMoveX(2110f, 0.75f).SetEase(Ease.OutBack);
        _chestManager.CloseChests();
        SetMainMenuStats();
    }
    public void SetMainMenuStats()
    {
        attackValue.text = _playerManager.attack.ToString("f2");
        highscoreMainMenuText.text = Rad_SaveManager.profile.highscore.ToString();
        hpText.text = _playerManager.GetMaxLife().ToString("f2");
        levelText.text = "Level " + _playerManager.level.ToString();
        shellsText.text = Rad_SaveManager.profile.shells.ToString();
        expText.text = _playerManager.experience.ToString() + "/" + _playerManager.GetExperienceToLevelUp().ToString();
        float _tempValue = _playerManager.experience / _playerManager.GetExperienceToLevelUp();
        expSlider.value = _tempValue;
    }

    public void ShowNoShellsCoroutine(float time)
    {
        StartCoroutine(ShowNoShellsPanelCoroutine(time));
    }
    IEnumerator ShowNoShellsPanelCoroutine(float time)
    {
        ShowNoShellsPanel();
        yield return new WaitForSeconds(time);
        HideNoShellsPanel();
    }

    private void ShowNoShellsPanel()
    {
        noShellsPanel.transform.DOLocalMoveY(0f, 1f).SetEase(Ease.OutBack);
    }
    private void HideNoShellsPanel()
    {
        noShellsPanel.transform.DOLocalMoveY(1000f, 1f).SetEase(Ease.OutBack);
    }
}
