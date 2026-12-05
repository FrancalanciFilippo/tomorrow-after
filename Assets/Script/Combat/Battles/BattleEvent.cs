public class BattleEvent
{
    public event System.Action<InputType> InputPlayerEvent;

    public void InvokePlayerInputEvent(InputType inputType)
    {
        InputPlayerEvent?.Invoke(inputType);
    }

    public event System.Action ActionInsuccessfulEvent;
    public void InvokeActionInsuccessfulEvent()
    {
        ActionInsuccessfulEvent?.Invoke();
    }


}