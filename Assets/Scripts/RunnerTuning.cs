using UnityEngine;

[CreateAssetMenu(menuName = "Endless Platformer/Runner Tuning")]
public class RunnerTuning : ScriptableObject
{
    [Header("Movement")]
    public float runSpeed = 6f;
    public float jumpSpeed = 9.3f;
    public float slideSeconds = 0.85f;
    public float fallHeight = -5f;

    [Header("Powers")]
    public float boostSeconds = 3f;
    public float shieldSeconds = 5f;
    public int boostPrice = 15;
    public int shieldPrice = 10;

    [Header("Level")]
    [Range(4, 8)] public int visibleChunks = 4;
}
