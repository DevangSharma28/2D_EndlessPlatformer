using UnityEngine;

public enum LevelItemType
{
    Coin,
    Obstacle,
    HangingPlatform
}

public class LevelItem : MonoBehaviour
{
    public LevelItemType type;
}
