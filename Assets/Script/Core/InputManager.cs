using UnityEngine;
using UnityEngine.InputSystem;

public enum InputManagerMode
{
    Overworld,
    UI,
    Battle
}

public class InputManager : SingletonBase<InputManager>
{
    private InputSystem_Actions inputActions;

    public InputManagerMode CurrentMode { get; private set; }
    public InputSystem_Actions Actions => inputActions;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        inputActions = new InputSystem_Actions();
        SetMode(InputManagerMode.Overworld);
    }

    public void SetMode(InputManagerMode mode)
    {
        if (inputActions == null)
        {
            Debug.LogError("InputManager non è inizializzato.", this);
            return;
        }

        InputActionMap selectedMap;
        switch (mode)
        {
            case InputManagerMode.Overworld:
                selectedMap = inputActions.Player.Get();
                break;
            case InputManagerMode.UI:
                selectedMap = inputActions.UI.Get();
                break;
            case InputManagerMode.Battle:
                selectedMap = inputActions.Battle.Get();
                break;
            default:
                Debug.LogError($"Modalità input non supportata: {mode}.", this);
                return;
        }

        inputActions.asset.Disable();
        selectedMap.Enable();
        CurrentMode = mode;
    }

    protected override void OnDestroy()
    {
        if (Instance == this && inputActions != null)
        {
            inputActions.asset.Disable();
            inputActions.Dispose();
            inputActions = null;
        }

        base.OnDestroy();
    }
}
