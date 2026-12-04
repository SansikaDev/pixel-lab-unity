using System.Collections;
using UnityEngine;

/// <summary>
/// Owns the current level, the program being edited, and the run/step loop.
/// Star counts stay in memory until the play session ends.
/// </summary>
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    static readonly string[] SpeedNames = { "Slow", "Normal", "Fast" };

    GridWorld world;
    RobotView robot;
    GameUi ui;
    Camera viewCamera;
    ProgramModel model;
    ProgramRunner runner;
    LevelDefinition level;
    int[] stars;
    int levelIndex = -1;
    int repeatCount = ProgramModel.MinRepeatCount;
    int speedIndex = 1;
    bool inProgress;
    bool autoRunning;
    bool animating;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        stars = new int[LevelData.Count];
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Initialize(GridWorld grid, RobotView robotView, GameUi gameUi, Camera cam)
    {
        world = grid;
        robot = robotView;
        ui = gameUi;
        viewCamera = cam;
        model = new ProgramModel();
        runner = new ProgramRunner(world);
        ui.Bind(this);
        ui.SetSpeedLabel("Speed: " + SpeedNames[speedIndex]);
        ui.SetRepeatCount(repeatCount);
        ui.SetSoundLabel(SoundFx.Muted);
        ShowLevelSelect();
    }

    public void ToggleSound()
    {
        ui.SetSoundLabel(SoundFx.ToggleMuted());
    }

    public void ShowLevelSelect()
    {
        HaltMotion();
        if (level != null)
        {
            world.ResetRun();
            robot.Snap(world.RobotPosition, world.RobotAngle);
            ui.SetHighlight(null);
        }

        ui.ShowSelect(stars, level != null);
    }

    public void ResumeLevel()
    {
        if (level == null)
            return;

        ui.ShowPlay(levelIndex + 1, level.hint);
        ui.SetRepeatCount(repeatCount);
        ui.SetSpeedLabel("Speed: " + SpeedNames[speedIndex]);
        ui.HideNext();
        AfterEdit(null);
    }

    public void SelectLevel(int index)
    {
        if (index < 0 || index >= LevelData.Count)
            return;

        HaltMotion();
        levelIndex = index;
        level = LevelData.Get(index);
        model.Clear();
        repeatCount = ProgramModel.MinRepeatCount;
        world.Load(level);
        world.Frame(viewCamera);
        robot.Snap(world.RobotPosition, world.RobotAngle);
        ui.ShowPlay(index + 1, level.hint);
        ui.SetSpeedLabel("Speed: " + SpeedNames[speedIndex]);
        ui.SetRepeatCount(repeatCount);
        ui.HideNext();
        AfterEdit(null);
    }

    public void ShowResults()
    {
        HaltMotion();
        int total = 0;
        for (int i = 0; i < stars.Length; i++)
            total += stars[i];
        ui.ShowResults(total, stars.Length * 3);
    }

    public void AddForward()
    {
        if (!Ready(true))
            return;
        string error;
        bool ok = model.TryAddForward(Limit(), out error);
        EditSimple(ok, error);
    }

    public void AddTurnLeft()
    {
        if (!Ready(true))
            return;
        string error;
        bool ok = model.TryAddTurnLeft(Limit(), out error);
        EditSimple(ok, error);
    }

    public void AddTurnRight()
    {
        if (!Ready(true))
            return;
        string error;
        bool ok = model.TryAddTurnRight(Limit(), out error);
        EditSimple(ok, error);
    }

    public void AddRepeat()
    {
        if (!Ready(level != null && level.allowRepeat))
            return;
        bool ok = model.TryAddRepeat(repeatCount, Limit(), out string error);
        EditSimple(ok, error);
    }

    public void AddIf()
    {
        if (!Ready(level != null && level.allowIf))
            return;
        bool ok = model.TryAddIf(Limit(), out string error);
        EditSimple(ok, error);
    }

    public void AddElse()
    {
        if (!Ready(level != null && level.allowIf))
            return;
        bool ok = model.TryAddElse(out string error);
        EditSimple(ok, error);
    }

    public void AddEnd()
    {
        if (!Ready(true))
            return;
        bool ok = model.TryAddEnd(out string error);
        EditSimple(ok, error);
    }

    public void Undo()
    {
        if (!Ready(true))
            return;
        model.Undo();
        CancelRun();
        AfterEdit(null);
    }

    public void ClearProgram()
    {
        if (!Ready(true))
            return;
        model.Clear();
        CancelRun();
        AfterEdit(null);
    }

    public void DeleteCommand(Command command)
    {
        if (!Ready(true))
            return;
        model.Delete(command);
        CancelRun();
        AfterEdit(null);
    }

    public void ChangeRepeat(int delta)
    {
        if (!Ready(level != null && level.allowRepeat))
            return;
        repeatCount += delta;
        if (repeatCount < ProgramModel.MinRepeatCount)
            repeatCount = ProgramModel.MinRepeatCount;
        if (repeatCount > ProgramModel.MaxRepeatCount)
            repeatCount = ProgramModel.MaxRepeatCount;
        ui.SetRepeatCount(repeatCount);
    }

    public void CycleSpeed()
    {
        speedIndex = (speedIndex + 1) % SpeedNames.Length;
        ui.SetSpeedLabel("Speed: " + SpeedNames[speedIndex]);
    }

    public void Run()
    {
        if (!Ready(true) || autoRunning || animating)
            return;
        autoRunning = true;
        StartCoroutine(RunRoutine());
    }

    public void Step()
    {
        if (!Ready(true) || autoRunning || animating)
            return;
        StartCoroutine(StepRoutine());
    }

    public void Stop()
    {
        bool wasGoing = inProgress || autoRunning || animating;
        HaltMotion();
        if (level == null)
            return;

        world.ResetRun();
        robot.Snap(world.RobotPosition, world.RobotAngle);
        ui.SetHighlight(null);
        ui.HideNext();
        ApplyIdleTools();
        ui.SetStatus(wasGoing ? "Stopped before the goal" : "");
    }

    public void Next()
    {
        if (levelIndex >= LevelData.Count - 1)
            ShowResults();
        else
            SelectLevel(levelIndex + 1);
    }

    IEnumerator RunRoutine()
    {
        if (model.CommandCount == 0)
        {
            autoRunning = false;
            ui.SetStatus("Add a command first.");
            yield break;
        }

        EnsureStarted();
        ApplyRunningTools();
        while (autoRunning)
        {
            StepResult result = runner.Step();
            robot.SyncTarget(world.RobotPosition, world.RobotAngle);
            ui.SetHighlight(runner.Current);
            PlayStepSound(result.kind);
            animating = true;
            yield return robot.StartCoroutine(robot.Present(result, Delay()));
            animating = false;
            if (world.FlushPickups())
            {
                SoundFx.Berry();
                RefreshBerryHud();
            }
            if (!autoRunning)
                yield break;
            if (FinishIfNeeded(result))
                yield break;
        }
    }

    IEnumerator StepRoutine()
    {
        if (model.CommandCount == 0)
        {
            ui.SetStatus("Add a command first.");
            yield break;
        }

        animating = true;
        EnsureStarted();
        ApplyRunningTools();
        StepResult result = runner.Step();
        robot.SyncTarget(world.RobotPosition, world.RobotAngle);
        ui.SetHighlight(runner.Current);
        PlayStepSound(result.kind);
        yield return robot.StartCoroutine(robot.Present(result, Delay()));
        animating = false;
        if (world.FlushPickups())
        {
            SoundFx.Berry();
            RefreshBerryHud();
        }
        if (FinishIfNeeded(result))
            yield break;
        ApplyIdleTools();
    }

    bool FinishIfNeeded(StepResult result)
    {
        if (result.kind == StepKind.Goal)
        {
            Succeed();
            return true;
        }

        if (result.kind == StepKind.Trap)
        {
            EndRun();
            Sparkles.Splash(robot.transform.position);
            SoundFx.Trap();
            world.ResetRun();
            robot.Snap(world.RobotPosition, world.RobotAngle);
            RefreshBerryHud();
            ui.SetHighlight(null);
            ui.SetStatus("Splash! Fell into a puddle and walked back to the start");
            return true;
        }

        if (result.kind == StepKind.Done)
        {
            EndRun();
            ui.SetHighlight(null);
            SoundFx.Fail();
            if (world.IsOnGoal() && !world.HasEnoughBerries())
            {
                int need = world.BerriesRequired - world.BerriesCollected;
                ui.SetStatus("Home early! Pick " + need + " more berries, then come back.");
            }
            else
                ui.SetStatus("Ran out of commands");
            return true;
        }

        return false;
    }

    void Succeed()
    {
        EndRun();
        int earned = 1;
        if (model.CommandCount <= level.commandLimit)
            earned = 2;
        if (model.CommandCount <= level.optimalCommands)
            earned = 3;
        if (earned > stars[levelIndex])
            stars[levelIndex] = earned;

        SoundFx.Goal();
        robot.Celebrate();
        ui.SetStatus("Home at last! Cleared with " + model.CommandCount + " commands. Stars: " + earned + "/3");
        ui.ShowNext(levelIndex >= LevelData.Count - 1 ? "Results" : "Next level");
    }

    static void PlayStepSound(StepKind kind)
    {
        switch (kind)
        {
            case StepKind.Move:
            case StepKind.Goal:
            case StepKind.Trap:
                SoundFx.Step();
                break;
            case StepKind.Bump:
                SoundFx.Bump();
                break;
            case StepKind.Turn:
                SoundFx.Turn();
                break;
            case StepKind.Loop:
            case StepKind.Branch:
                SoundFx.Tick();
                break;
        }
    }

    void EndRun()
    {
        autoRunning = false;
        animating = false;
        inProgress = false;
        ApplyIdleTools();
    }

    void EnsureStarted()
    {
        if (inProgress)
            return;
        world.ResetRun();
        robot.Snap(world.RobotPosition, world.RobotAngle);
        RefreshBerryHud();
        runner.Begin(model.Root);
        inProgress = true;
        ui.HideNext();
        ui.SetStatus("");
    }

    void EditSimple(bool ok, string error)
    {
        if (ok)
            CancelRun();
        AfterEdit(ok ? null : error);
    }

    void CancelRun()
    {
        if (!inProgress)
            return;
        inProgress = false;
        world.ResetRun();
        robot.Snap(world.RobotPosition, world.RobotAngle);
        RefreshBerryHud();
        ui.SetHighlight(null);
        ui.HideNext();
    }

    void AfterEdit(string error)
    {
        ui.RebuildProgram(model.Lines, true);
        ui.SetCounter(model.CommandCount, level.commandLimit);
        RefreshBerryHud();
        ApplyIdleTools();
        if (!string.IsNullOrEmpty(error))
            ui.SetStatus(error);
        else if (model.InsideBlock)
            ui.SetStatus("Inside a block. Press End to close it.");
        else
            ui.SetStatus("");
    }

    void RefreshBerryHud()
    {
        ui.SetBerries(world.BerriesCollected, world.BerriesRequired, world.BerryTotal);
    }

    void ApplyIdleTools()
    {
        if (level == null)
            return;
        ui.SetProgramInteractable(true);
        ui.ApplyTools(
            level.allowRepeat,
            level.allowIf,
            model.CommandCount >= level.commandLimit,
            model.CanEnd,
            model.CanElse,
            false);
    }

    void ApplyRunningTools()
    {
        ui.SetProgramInteractable(false);
        ui.ApplyTools(level.allowRepeat, level.allowIf, true, false, false, true);
    }

    bool Ready(bool allowed)
    {
        return allowed && level != null && !autoRunning && !animating;
    }

    int Limit()
    {
        return level.commandLimit;
    }

    float Delay()
    {
        if (speedIndex == 0)
            return GameConfig.SlowDelay;
        if (speedIndex == 2)
            return GameConfig.FastDelay;
        return GameConfig.NormalDelay;
    }

    void HaltMotion()
    {
        autoRunning = false;
        animating = false;
        inProgress = false;
        StopAllCoroutines();
        if (robot != null)
            robot.StopAllCoroutines();
    }
}
