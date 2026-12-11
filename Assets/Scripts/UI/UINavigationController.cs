using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace platform.UI
{
    public class UINavigationController : MonoBehaviour
    {
        [SerializeField] Selectable defaultSelectable;

        EventSystem eventSystem;
        InputSystemUIInputModule uiInputModule;
        Vector2 lastPointerPosition;

        void Awake()
        {
            eventSystem = GetComponent<EventSystem>();
            uiInputModule = GetComponent<InputSystemUIInputModule>();
        }

        void Start()
        {
            if (eventSystem != null)
            {
                eventSystem.SetSelectedGameObject(null);
            }

            if (Mouse.current != null)
            {
                lastPointerPosition = Mouse.current.position.ReadValue();
            }
        }

        void Update()
        {
            if (eventSystem == null) return;

            HandlePointerDeselect();
            HandleGamepadOrKeyboardSelect();
        }

        void HandlePointerDeselect()
        {
            if (eventSystem.currentSelectedGameObject == null) return;

            if (Mouse.current != null)
            {
                Vector2 currentMousePos = Mouse.current.position.ReadValue();
                if ((currentMousePos - lastPointerPosition).sqrMagnitude > 4f)
                {
                    lastPointerPosition = currentMousePos;
                    eventSystem.SetSelectedGameObject(null);
                    return;
                }
            }

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }

        void HandleGamepadOrKeyboardSelect()
        {
            if (eventSystem.currentSelectedGameObject != null) return;
            if (defaultSelectable == null || !defaultSelectable.IsInteractable()) return;
            if (uiInputModule == null || uiInputModule.move == null) return;

            Vector2 navInput = uiInputModule.move.action.ReadValue<Vector2>();
            if (navInput.sqrMagnitude > 0.25f)
            {
                eventSystem.SetSelectedGameObject(defaultSelectable.gameObject);
            }
        }
    }
}
