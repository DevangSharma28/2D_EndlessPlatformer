using UnityEngine;

public class PowerSystem : MonoBehaviour
{
    public Power Selected { get; private set; }
    public Power Active { get; private set; }
    public float SecondsLeft { get; private set; }
    public bool IsActive => SecondsLeft > 0f;
    public bool HasShield => IsActive && Active == Power.Shield;
    public float SpeedMultiplier => IsActive && Active == Power.Boost ? 3f : 1f;

    public void SelectNext()
    {
        Selected = Selected == Power.Boost ? Power.Shield : Power.Boost;
    }

    public bool Activate(Progress progress, RunnerTuning tuning)
    {
        if (IsActive || !progress.UsePower(Selected))
            return false;

        Active = Selected;
        SecondsLeft = Active == Power.Boost ? tuning.boostSeconds : tuning.shieldSeconds;
        return true;
    }

    public void Tick(float seconds)
    {
        SecondsLeft = Mathf.Max(0f, SecondsLeft - seconds);
    }

    public void Clear()
    {
        SecondsLeft = 0f;
    }
}
