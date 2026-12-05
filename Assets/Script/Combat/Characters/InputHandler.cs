using UnityEngine;
using UnityEngine.InputSystem;

public enum InputType
{
    DODGE,
    PARRY,
    CROSS
}
public class InputBattleHandler : MonoBehaviour
{

    private void OnEnable()
    {
        InputManager.Instance.Actions.Battle.Dodge.performed += OnDodgePerformed;
        InputManager.Instance.Actions.Battle.Perry.performed += OnPerryPerformed;
        InputManager.Instance.Actions.Battle.Cross.performed += OnCrossPerformed;
    }

    private void OnDisable()
    {
        InputManager.Instance.Actions.Battle.Dodge.performed -= OnDodgePerformed;
        InputManager.Instance.Actions.Battle.Perry.performed -= OnPerryPerformed;
        InputManager.Instance.Actions.Battle.Cross.performed -= OnCrossPerformed;
    }

    

    private void OnDodgePerformed(InputAction.CallbackContext context)
    {
        DispatchBattleEvent(InputType.DODGE);
    }

    private void OnPerryPerformed(InputAction.CallbackContext context)
    {
        DispatchBattleEvent(InputType.PARRY);
    }

    private void OnCrossPerformed(InputAction.CallbackContext context)
    {
        DispatchBattleEvent(InputType.CROSS);
    }

    private void DispatchBattleEvent(InputType inputType)
    {
        if (InputManager.Instance == null || InputManager.Instance.Actions == null)
        {
            Debug.LogError("InputManager non inizializzato: impossibile inviare l'evento di battaglia.", this);
            return;
        }
        if (EventManager.Instance == null || EventManager.Instance.battleEvent == null)
        {
            Debug.LogError("InputManager non inizializzato: impossibile inviare l'evento di battaglia.", this);
            return;
        }

        EventManager.Instance.battleEvent.InvokePlayerInputEvent(inputType);
    }
}
