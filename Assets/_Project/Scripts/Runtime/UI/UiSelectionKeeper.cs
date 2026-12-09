using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FeverDream.UI
{
    /// <summary>
    /// Keeps a menu usable with the keyboard and a gamepad. A mouse click on empty space clears the UI selection, after
    /// which arrow keys and the stick do nothing; this puts the last button of this menu back.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiSelectionKeeper : MonoBehaviour
    {
        private GameObject last;

        private void OnDisable()
        {
            last = null;
        }

        private void Update()
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }
            var current = eventSystem.currentSelectedGameObject;
            if (current != null && current.activeInHierarchy)
            {
                if (current.transform.IsChildOf(transform))
                {
                    last = current;
                }
                return;
            }
            if (last != null && last.activeInHierarchy && last.TryGetComponent(out Selectable selectable) && selectable.IsInteractable())
            {
                eventSystem.SetSelectedGameObject(last);
            }
        }
    }
}
