using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Screens")]
    public GameObject menu;
    public GameObject hud;
    public GameObject pause;
    public GameObject gameOver;
    public GameObject shop;
    public GameObject settings;
    public GameObject scores;

    [Header("Run")]
    [SerializeField] Text distanceText;
    [SerializeField] Text coinText;
    [SerializeField] Text powerText;
    [SerializeField] Button usePowerButton;
    [SerializeField] Button switchPowerButton;
    [SerializeField] Text resultText;

    [Header("Menu")]
    [SerializeField] Text walletText;
    [SerializeField] Text boostShopText;
    [SerializeField] Text shieldShopText;
    [SerializeField] Text shopMessage;
    [SerializeField] Text musicText;
    [SerializeField] Text soundText;
    [SerializeField] Text hapticsText;
    [SerializeField] Text scoreText;

    Progress saveData;

    GameManager game;
    RunnerTuning tuning;
    GameObject currentScreen;
    int shownDistance = -1;
    int shownCoins = -1;
    int shownPowerSeconds = -1;
    int shownPowerCount = -1;
    Power shownPower;
    Rect safeArea;
    Vector2Int screenSize;

    public void SetUp(GameManager manager, Progress progress, RunnerTuning runnerTuning)
    {
        game = manager;
        saveData = progress;
        FitHudToScreen();
        tuning = runnerTuning;
    }

    public void Open(GameObject screen)
    {
        if (currentScreen != null)
            currentScreen.SetActive(false);

        currentScreen = screen;
        currentScreen.SetActive(true);
    }

    public void ShowRun(int distance, int coins, PowerSystem power)
    {
        FitHudToScreen();

        if (distance != shownDistance)
        {
            shownDistance = distance;
            distanceText.text = $"{distance} m";
        }

        if (coins != shownCoins)
        {
            shownCoins = coins;
            coinText.text = $"{coins} coins";
        }

        int seconds = Mathf.CeilToInt(power.SecondsLeft);
        Power selection = power.IsActive ? power.Active : power.Selected;
        int count = saveData.PowerCount(selection);
        if (selection != shownPower || seconds != shownPowerSeconds || count != shownPowerCount)
        {
            shownPower = selection;
            shownPowerSeconds = seconds;
            shownPowerCount = count;
            powerText.text = seconds > 0 ? $"{selection}  {seconds}s" : $"{selection}  ×{count}";
            usePowerButton.interactable = seconds == 0 && count > 0;
            switchPowerButton.interactable = seconds == 0;
        }
    }

    void FitHudToScreen()
    {
        var size = new Vector2Int(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        if (size == screenSize && area == safeArea)
            return;

        screenSize = size;
        safeArea = area;
        var rect = (RectTransform)hud.transform;
        rect.anchorMin = new Vector2(area.xMin / size.x, area.yMin / size.y);
        rect.anchorMax = new Vector2(area.xMax / size.x, area.yMax / size.y);
    }

    public void ShowResult(int distance, int coins)
    {
        resultText.text = $"{distance} m   ·   {coins} coins\nBest distance  {saveData.bestDistance} m";
        Open(gameOver);
    }

    public void OpenShop()
    {
        UpdateShop("");
        Open(shop);
    }

    public void BuyBoost()
    {
        Buy(Power.Boost, tuning.boostPrice);
    }

    public void BuyShield()
    {
        Buy(Power.Shield, tuning.shieldPrice);
    }

    void Buy(Power power, int price)
    {
        bool bought = saveData.BuyPower(power, price);
        UpdateShop(bought ? $"{power} added." : "You need more coins.");
    }

    public void BuySmallBundle()
    {
        BuySandboxBundle(50);
    }

    public void BuyLargeBundle()
    {
        BuySandboxBundle(150);
    }

    void BuySandboxBundle(int coins)
    {
        saveData.AddSandboxCoins(coins);
        UpdateShop($"{coins} sandbox coins added.");
    }

    void UpdateShop(string message)
    {
        walletText.text = $"{saveData.Balance} coins\n{saveData.earnedBalance} earned   ·   {saveData.purchasedBalance} purchased";
        boostShopText.text = $"Boost  ·  {tuning.boostPrice} coins   ({saveData.boosts} owned)";
        shieldShopText.text = $"Shield  ·  {tuning.shieldPrice} coins   ({saveData.shields} owned)";
        shopMessage.text = message;
    }

    public void OpenSettings()
    {
        RefreshSettings();
        Open(settings);
    }

    public void ToggleMusic()
    {
        saveData.music = !saveData.music;
        SaveSettings();
    }

    public void ToggleSound()
    {
        saveData.sound = !saveData.sound;
        SaveSettings();
    }

    public void ToggleHaptics()
    {
        saveData.haptics = !saveData.haptics;
        SaveSettings();
    }

    void SaveSettings()
    {
        saveData.Save();
        RefreshSettings();
        game.ApplySettings();
    }

    void RefreshSettings()
    {
        musicText.text = saveData.music ? "Music  ·  On" : "Music  ·  Off";
        soundText.text = saveData.sound ? "Sound effects  ·  On" : "Sound effects  ·  Off";
        hapticsText.text = saveData.haptics ? "Haptics  ·  On" : "Haptics  ·  Off";
    }

    public void OpenScores()
    {
        scoreText.text =
            $"Total distance   {saveData.totalDistance} m\n" +
            $"Best distance   {saveData.bestDistance} m\n" +
            $"Total earned coins   {saveData.totalEarnedCoins}\n" +
            $"Best earned coins   {saveData.bestEarnedCoins}";
        Open(scores);
    }
}
