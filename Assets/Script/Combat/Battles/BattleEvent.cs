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


    public event System.Action ActionSuccessfulEvent;
    public void InvokeActionSuccessfulEvent()
    {
        ActionSuccessfulEvent?.Invoke();
    }

    public event System.Action<int> ActionFailedEvent;
    public void InvokeActionFailedEvent(int damage)
    {
        ActionFailedEvent?.Invoke(damage);
    }


}