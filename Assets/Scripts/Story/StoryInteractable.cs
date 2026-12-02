using UnityEngine;
using UnityEngine.Events;

// A reusable E interaction for research, switches, doors and evidence.
public class StoryInteractable : MonoBehaviour
{
    [SerializeField] private string objectiveID;
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private int requiredAmount = 1;
    [SerializeField] private bool once = true;
    [SerializeField] private UnityEvent onInteract;
    private bool used;

    public void Interact()
    {
        if (once && used) return;
        var quests = QuestManager.Instance;
        if (!string.IsNullOrEmpty(objectiveID) && !(quests?.CanReport(objectiveID) ?? false)) return;
        if (requiredItem != null && (InventoryManager.Instance == null || InventoryManager.Instance.GetItemQuantity(requiredItem) < requiredAmount)) return;
        used = true;
        onInteract?.Invoke();
        quests?.ReportProgress(objectiveID);
    }
}
