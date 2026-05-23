using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class EventSystemInputModuleGuard
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded += (_, __) => RepairSceneEventSystems();
        RepairSceneEventSystems();
    }

    private static void RepairSceneEventSystems()
    {
        var eventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        EventSystem primary;

        if (eventSystems.Length > 0)
        {
            primary = eventSystems[0];
            for (var i = 1; i < eventSystems.Length; i++)
            {
                eventSystems[i].enabled = false;
                Object.Destroy(eventSystems[i].gameObject);
            }
        }
        else
        {
            var go = new GameObject("EventSystem");
            primary = go.AddComponent<EventSystem>();
        }

        var goPrimary = primary.gameObject;
        var legacyModule = goPrimary.GetComponent<StandaloneInputModule>();
        if (legacyModule)
        {
            legacyModule.enabled = false;
            Object.Destroy(legacyModule);
        }

        var inputModule = goPrimary.GetComponent<InputSystemUIInputModule>();
        if (!inputModule)
            inputModule = goPrimary.AddComponent<InputSystemUIInputModule>();

        if (!inputModule.actionsAsset)
            inputModule.AssignDefaultActions();
    }
}
