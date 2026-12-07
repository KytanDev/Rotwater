using UnityEngine;
using UnityEngine.InputSystem;

// The flashlight is independent of the four held equipment slots.
public class FlashlightInput : MonoBehaviour
{
    [SerializeField] private ItemData flashlightItem;
    [SerializeField] private Light lamp;
    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.fKey.wasPressedThisFrame || lamp == null) return;
        if (InventoryManager.Instance != null && flashlightItem != null && InventoryManager.Instance.HasItem(flashlightItem))
            lamp.enabled = !lamp.enabled;
    }
}
