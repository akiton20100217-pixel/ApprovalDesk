using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

public class ResultButton : MonoBehaviour
{
    [Header("*** Button Setting ***")]
    [SerializeField] private Button _RestartButton;
    [SerializeField] private Button _TitleButton;

    [Header("*** Class Setting ***")] [SerializeField]
    private ResultManager _resultManager;
    void Start()
    {
        RegisterPointerUpEvent(_RestartButton, OnReStartButtonPointerUp);
        RegisterPointerUpEvent(_TitleButton, OnTitleButtonPointerUp);
    }

    private void RegisterPointerUpEvent(Button button, UnityAction<BaseEventData> action)
    {
        if (button == null) 
            return;

        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerUp;
        entry.callback.AddListener(action);

        trigger.triggers.Add(entry);
    }

    private void OnReStartButtonPointerUp(BaseEventData data)
    {
        _resultManager.OnReStartButton();
    }

    private void OnTitleButtonPointerUp(BaseEventData data)
    {
        _resultManager.OnTitleButton();
    }
}

