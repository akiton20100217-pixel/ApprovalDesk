using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

public class TitleButtonManager : MonoBehaviour
{
    [Header("*** Button Setting ***")]
    [SerializeField] private Button _StartButton;
    [SerializeField] private Button _SettingButton;
    [SerializeField] private Button _TutorialButton;
    [SerializeField] private Button _ExitButton;

    [Header("*** Class Setting ***")] [SerializeField]
    private TitleManager _titleManager;
    void Start()
    {
        RegisterPointerUpEvent(_StartButton, OnStartButtonPointerUp);
        RegisterPointerUpEvent(_SettingButton, OnSettingButtonPointerUp);
        RegisterPointerUpEvent(_TutorialButton, OnTutorialButtonPointerUp);
        RegisterPointerUpEvent(_ExitButton, OnExitButtonPointerUp);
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
    
    private void OnStartButtonPointerUp(BaseEventData data)
    {
        _titleManager.OnGameStartButton();
    }

    private void OnSettingButtonPointerUp(BaseEventData data)
    {
        _titleManager.OnSettingsButton();
    }

    private void OnTutorialButtonPointerUp(BaseEventData data)
    {
        _titleManager.OnTutorialButton();
    }

    private void OnExitButtonPointerUp(BaseEventData data)
    {
        _titleManager.OnExitButton();
    }
}
