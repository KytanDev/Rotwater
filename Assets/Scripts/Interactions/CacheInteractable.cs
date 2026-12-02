
using UnityEngine;
using UnityEngine.Events;

public class CacheInteractable : MonoBehaviour
{
    [Header("Cache")]
    [SerializeField] private GameObject contentsPrefab;
    [SerializeField] private Transform contentsSpawnPoint;
    [SerializeField] private CrowbarMinigame crowbarMinigame;

    [SerializeField] private string objectiveID;
    [SerializeField] private UnityEvent onOpened;
    private bool isOpen;

    public bool IsOpen => isOpen;

    public void Interact()
    {
        if (isOpen || crowbarMinigame == null || (!string.IsNullOrEmpty(objectiveID) && !(QuestManager.Instance?.CanReport(objectiveID) ?? false)))
            return;

        if (crowbarMinigame.IsActive)
            return;

        crowbarMinigame.Begin(OpenCache, OnMinigameFinished);
    }

    private void OpenCache()
    {
        if (isOpen)
            return;

        isOpen = true;

        Debug.Log("Cache successfully opened!");

        if (contentsPrefab != null && contentsSpawnPoint != null)
        {
            Instantiate(
                contentsPrefab,
                contentsSpawnPoint.position,
                contentsSpawnPoint.rotation
            );
        }
        onOpened?.Invoke();
        QuestManager.Instance?.ReportProgress(objectiveID);
    }

    private void OnMinigameFinished()
    {
        Debug.Log("Crowbar interaction finished.");
    }
}
