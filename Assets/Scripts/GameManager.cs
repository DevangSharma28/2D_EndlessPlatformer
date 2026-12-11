using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] RunnerTuning tuning;
    [SerializeField] PlayerController player;
    [SerializeField] LevelGenerator level;
    [SerializeField] PowerSystem powers;
    [SerializeField] GameUI ui;
    [SerializeField] GameFeedback feedback;
    [SerializeField] Camera gameCamera;

    enum State { Menu, Run, Pause, GameOver }

    State state;
    Progress progress;
    int coins;
    float farthestPoint;
    Vector3 cameraStart;

    public bool IsRunning => state == State.Run;
    public PowerSystem Powers => powers;

    void Start()
    {
        Application.targetFrameRate = 30;
        Physics2D.reuseCollisionCallbacks = true;
        cameraStart = gameCamera.transform.position;
        progress = Progress.Load();
        ui.SetUp(this, progress, tuning);
        feedback.ApplySettings(progress);
        ShowMenu();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (!IsRunning)
        {
            if (state == State.Pause && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                Resume();
            return;
        }

        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Pause();
                return;
            }
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                Jump();
            if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.leftCtrlKey.wasPressedThisFrame)
                Slide();
            if (keyboard.eKey.wasPressedThisFrame)
                UsePower();
            if (keyboard.qKey.wasPressedThisFrame)
                SwitchPower();
        }

        powers.Tick(Time.deltaTime);
        ui.ShowRun(Distance(), coins, powers);
    }

    void LateUpdate()
    {
        if (!IsRunning)
            return;

        farthestPoint = Mathf.Max(farthestPoint, player.Distance);
        level.Follow(player.Distance);
        gameCamera.transform.position = cameraStart + Vector3.right * player.transform.position.x;
    }

    int Distance()
    {
        return Mathf.FloorToInt(Mathf.Max(farthestPoint, player.Distance));
    }

    public void StartRun()
    {
        Time.timeScale = 1f;
        coins = 0;
        farthestPoint = 0f;
        powers.Clear();
        feedback.ClearEffects();
        level.ResetLevel();
        player.ResetPlayer();
        gameCamera.transform.position = cameraStart;
        state = State.Run;
        ui.Open(ui.hud);
        ui.ShowRun(0, 0, powers);
    }

    public void EndRun()
    {
        if (!IsRunning)
            return;

        int distance = Distance();
        state = State.GameOver;
        progress.RecordRun(distance, coins);
        feedback.Hit(progress);
        player.StopPlayer();
        ui.ShowResult(distance, coins);
    }

    public void ShowMenu()
    {
        if (state == State.Pause)
            progress.RecordRun(Distance(), coins);

        Time.timeScale = 1f;
        state = State.Menu;
        powers.Clear();
        feedback.ClearEffects();
        level.ResetLevel();
        player.ResetPlayer();
        player.StopPlayer();
        gameCamera.transform.position = cameraStart;
        ui.Open(ui.menu);
    }

    public void Pause()
    {
        if (!IsRunning)
            return;

        state = State.Pause;
        Time.timeScale = 0f;
        ui.Open(ui.pause);
    }

    public void Resume()
    {
        if (state != State.Pause)
            return;

        Time.timeScale = 1f;
        state = State.Run;
        ui.Open(ui.hud);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused)
            Pause();
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void Jump()
    {
        if (IsRunning)
            player.QueueJump();
    }

    public void Slide()
    {
        if (IsRunning)
            player.QueueSlide();
    }

    public void SwitchPower()
    {
        if (IsRunning && !powers.IsActive)
            powers.SelectNext();
    }

    public void UsePower()
    {
        if (IsRunning && powers.Activate(progress, tuning))
            feedback.Power(player.transform.position + Vector3.up, powers.HasShield);
    }

    public void PlayJump()
    {
        feedback.Jump();
    }

    public void CollectCoin(Vector3 position)
    {
        coins++;
        feedback.Coin(position);
    }

    public void ApplySettings()
    {
        feedback.ApplySettings(progress);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
