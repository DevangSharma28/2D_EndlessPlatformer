using UnityEngine;

public enum Power
{
    Boost,
    Shield
}

[System.Serializable]
public class Progress
{
    const string SaveKey = "EndlessPlatformer.Progress";

    public int earnedBalance;
    public int purchasedBalance;
    public int boosts = 1;
    public int shields = 1;
    public long totalDistance;
    public int bestDistance;
    public long totalEarnedCoins;
    public int bestEarnedCoins;
    public bool music = true;
    public bool sound = true;
    public bool haptics = true;

    public long Balance => (long)earnedBalance + purchasedBalance;

    public static Progress Load()
    {
        string json = PlayerPrefs.GetString(SaveKey);
        return string.IsNullOrEmpty(json) ? new Progress() : JsonUtility.FromJson<Progress>(json);
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public void RecordRun(int distance, int coins)
    {
        totalDistance += distance;
        bestDistance = Mathf.Max(bestDistance, distance);
        totalEarnedCoins += coins;
        bestEarnedCoins = Mathf.Max(bestEarnedCoins, coins);
        earnedBalance += coins;
        Save();
    }

    public int PowerCount(Power power)
    {
        return power == Power.Boost ? boosts : shields;
    }

    public bool BuyPower(Power power, int price)
    {
        if (Balance < price)
            return false;

        int earnedToSpend = Mathf.Min(earnedBalance, price);
        earnedBalance -= earnedToSpend;
        purchasedBalance -= price - earnedToSpend;

        if (power == Power.Boost)
            boosts++;
        else
            shields++;

        Save();
        return true;
    }

    public bool UsePower(Power power)
    {
        if (PowerCount(power) == 0)
            return false;

        if (power == Power.Boost)
            boosts--;
        else
            shields--;

        Save();
        return true;
    }

    public void AddSandboxCoins(int coins)
    {
        purchasedBalance += coins;
        Save();
    }
}
